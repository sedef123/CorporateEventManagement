using Microsoft.EntityFrameworkCore;
using CorporateEventManagement.Entities;
using Microsoft.AspNetCore.Mvc;
using CorporateEventManagement.DataAccess;
using CorporateEventManagement.API.DTOs;

namespace CorporateEventManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Dependency Injection: .NET'in Program.cs'te ayağa kaldırdığı veritabanını buraya çekiyoruz
        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // 1. READ (Tüm Kullanıcıları Getir) -> GET: api/user        
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var users = await _context.Users
            .Include(u => u.Department)
            .Include(u => u.Role)
            .Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.UserEmail,
                UserStatus = u.UserStatus,
                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department != null ? u.Department.DepartmentName : null,
                RoleId = u.RoleId,
                RoleName = u.Role != null ? u.Role.RoleName : null
            })
            .ToListAsync();
            return Ok(users);
        }

        // 2. READ (Tek Bir Kullanıcıyı ID ile Getir) -> GET: api/user/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            // Include kısımlarının modeldeki büyük harfli property'lerle birebir eşleştiğinden emin oluyoruz
            var user = await _context.Users
                .Include(u => u.Department) // Baş harfi büyük
                .Include(u => u.Role)       // Baş harfi büyük
                .Where(u => u.UserId == id) // Baş harfi büyük
                .Select(u => new UserDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Email = u.UserEmail,
                    UserStatus = u.UserStatus,
                    DepartmentId = u.DepartmentId,
                    DepartmentName = u.Department != null ? u.Department.DepartmentName : null,
                    RoleId = u.RoleId,
                    RoleName = u.Role != null ? u.Role.RoleName : null
                })
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == id); // u.UserId kısmının da modelle eşleştiğinden emin olalım

            if (user == null)
            {
                return NotFound($"User with ID {id} was not found.");
            }

            return Ok(user);
        }

        // 3. CREATE (Yeni Kullanıcı Ekle) -> POST: api/user
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] User user)
        {
            // Validation: Kullanıcı adı boş olamaz. Tablodaki Not null olan alanın kotrolünü yapıyoruz.
            if (string.IsNullOrEmpty(user.UserName))
            {
                return BadRequest("User name cannot be empty."); // 400 Bad Request
            }

            // İlişkili tabloların varlık kontrolü
            var departmentExists = await _context.Departments.AnyAsync(d => d.DepartmentId == user.DepartmentId);
            var roleExists = await _context.Roles.AnyAsync(r => r.RoleId == user.RoleId);

            if (!departmentExists || !roleExists)
            {
                return BadRequest("Invalid DepartmentId or RoleId.  Please provide existing relations.");
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
        }

        // 4. UPDATE (Mevcut Kullanıcıyı Güncelle) -> PUT: api/user/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] User updatedUser)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound($"User with ID {id} was not found.");
            }

            // Validation
            if (string.IsNullOrEmpty(updatedUser.UserEmail))
            {
                return BadRequest("User email cannot be empty.");
            }

            // İlişkili tabloların varlık kontrolü
            var departmentExists = await _context.Departments.AnyAsync(d => d.DepartmentId == updatedUser.DepartmentId);
            var roleExists = await _context.Roles.AnyAsync(r => r.RoleId == updatedUser.RoleId);

            if (!departmentExists || !roleExists)
            {
                return BadRequest("Invalid DepartmentId or RoleId.  Please provide existing relations.");
            }

            // Güncelleme işlemleri
            existingUser.UserName = updatedUser.UserName;
            existingUser.UserEmail = updatedUser.UserEmail;
            existingUser.UserStatus = updatedUser.UserStatus;
            existingUser.DepartmentId = updatedUser.DepartmentId;
            existingUser.RoleId = updatedUser.RoleId;

            await _context.SaveChangesAsync();
            return Ok(existingUser);
        }

        // 5. DELETE (Kullanıcıyı Sil) -> DELETE: api/user/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound($"User with ID {id} was not found.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"User with ID {id} deleted successfully." });
        }
    }
}