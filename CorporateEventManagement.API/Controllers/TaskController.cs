using Microsoft.EntityFrameworkCore;
using CorporateEventManagement.Entities;
using Microsoft.AspNetCore.Mvc;
using CorporateEventManagement.DataAccess;
using CorporateEventManagement.API.DTOs;

namespace CorporateEventManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Dependency Injection: .NET'in Program.cs'te ayağa kaldırdığı veritabanını buraya çekiyoruz
        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        // 1. READ: Tüm Görevleri Atanan Kullanıcılarla Getir -> GET: api/task        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll()
        {
            var tasks = await _context.Tasks
            .AsNoTracking() // Hafızadaki döngü oluşturan takipleri tamamen kırar
            .Include(t => t.Event) // Göreve bağlı etkinliği de dahil et
            .Include(t => t.Users) // Göreve atanan kullanıcıları da dahil et
            .Select(t => new TaskDto
            {
                TaskId = t.TaskId,
                Title = t.Title,
                Description = t.Description,
                Deadline = t.Deadline,
                TaskStatus = t.TaskStatus,
                Priority = t.Priority,
                EventId = t.EventId,
                EventName = t.Event != null ? t.Event.EventName : null,
                AssignedUsers = t.Users.Select(u => new AssignedUserDto
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        UserEmail = u.UserEmail
                    }).ToList()
            })
            .ToListAsync();
            return Ok(tasks);
        }

        // 2. CREATE: Yeni Görev Ekle -> POST: api/task
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CorporateEventManagement.Entities.Task newTask)
        {
            if (newTask == null || string.IsNullOrEmpty(newTask.Title))
            {
                return BadRequest("Task title cannot be empty.");
            }

            _context.Tasks.Add(newTask);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Task created successfully.", taskId = newTask.TaskId });
        }

        // 3. ASSIGN: Göreve Kullanıcı Ata (Body üzerinden güvenli yöntem) -> POST: api/task/assign
        [HttpPost("assign")]
        public async Task<ActionResult> AssignUser([FromBody] AssignUserRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid request data.");
            }

            // Parametreleri artık request nesnesinin içinden alıyoruz
            var task = await _context.Tasks
                .Include(t => t.Users)
                .FirstOrDefaultAsync(t => t.TaskId == request.TaskId);

            var user = await _context.Users.FindAsync(request.UserId);

            if (task == null || user == null)
            {
                return NotFound("Task or User not found.");
            }

            // Eğer kullanıcı zaten atanmadıysa ekle
            if (!task.Users.Any(u => u.UserId == request.UserId))
            {
                task.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = $"User {user.UserName} successfully assigned to task '{task.Title}'." });
        }

        // 4. GET ASSIGNMENTS: Tüm görev atamalarını listele -> GET: api/task/assign
        [HttpGet("assign")]
        public async Task<ActionResult<IEnumerable<AssignmentOverviewDto>>> GetAssignments()
        {
            var assignments = await _context.Tasks
                .AsNoTracking()
                .Include(t => t.Users) // Ara tablodan kullanıcıları çekiyoruz
                .Where(t => t.Users.Any()) // Sadece en az bir kullanıcı atanmış görevleri getirir (İsteğe bağlı)
                .Select(t => new AssignmentOverviewDto
                {
                    TaskId = t.TaskId,
                    TaskTitle = t.Title,
                    AssignedUsers = t.Users.Select(u => new AssignedUserDto
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        UserEmail = u.UserEmail
                    }).ToList()
                })
                .ToListAsync();

            return Ok(assignments);
        }

        // 5. DELETE: Görevden Kullanıcıyı Kaldır -> DELETE: api/task/assign
        [HttpDelete("assign")]
        public async Task<ActionResult> UnassignUser([FromBody] AssignUserRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid request data.");
            }

            // Görevi, atanan kullanıcı listesiyle birlikte veritabanından çekiyoruz
            var task = await _context.Tasks
                .Include(t => t.Users)
                .FirstOrDefaultAsync(t => t.TaskId == request.TaskId);

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            // Kullanıcıyı buluyoruz
            var user = await _context.Users.FindAsync(request.UserId);

            if (task == null || user == null)
            {
                return NotFound("Task or User not found.");
            }

            // Kullanıcı bu göreve gerçekten atanmış mı kontrol ediyoruz
            var userToRemove = task.Users.FirstOrDefault(u => u.UserId == request.UserId);
            if (userToRemove != null)
            {
                // İlişkiyi listeden kaldırıyoruz (EF Core arka planda ara tablodan silecektir)
                task.Users.Remove(userToRemove);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"User {userToRemove.UserName} successfully unassigned from task '{task.Title}'." });
            }
            else
            {
                return BadRequest("The user is not assigned to this task.");
            }
        }

    }
}