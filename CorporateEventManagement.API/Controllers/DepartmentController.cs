using Microsoft.EntityFrameworkCore;
using CorporateEventManagement.Entities;
using Microsoft.AspNetCore.Mvc;
using CorporateEventManagement.DataAccess;
using CorporateEventManagement.API.DTOs;

namespace CorporateEventManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Dependency Injection: .NET'in Program.cs'te ayağa kaldırdığı veritabanını buraya çekiyoruz
        public DepartmentController(AppDbContext context)
        {
            _context = context;
        }

        // 1. READ (Tüm Listeyi Getir) -> GET: api/department        
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var departmentDtos =await _context.Departments
            .AsNoTracking() // Hafızadaki döngü oluşturan takipleri tamamen kırar
            .Include(d => d.Users) // Departmana ait kullanıcıları da dahil et
            .Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName,
                Users = d.Users.Select(u => new DepartmentUserDto
                {
                    UserId = u.UserId,
                }).ToList()
            })
            .ToListAsync();
            return Ok(departmentDtos);
        }

        // 2. READ (Tek Bir Departmanı ID ile Getir) -> GET: api/department/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
            {
                return NotFound($"Department with ID {id} was not found.");
            }

            return Ok(department);
        }

        // 3. CREATE (Yeni Departman Ekle) -> POST: api/department
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Department department)
        {
            if (string.IsNullOrEmpty(department.DepartmentName))
            {
                return BadRequest("Department name cannot be empty."); // 400 Bad Request
            }


            _context.Departments.Add(department); //Elimde yeni bir departman nesnesi var, bunu takibe al ve durumunu 'Added' (Eklenecek) olarak işaretle.
            await _context.SaveChangesAsync();  //Bu metot tetiklendiğinde EF Core hafızayı kontrol eder: "Durumu eklenecek, silinecek veya güncellenecek olan neler var?" diye bakar. Bizim sıraya aldığımız departmanı görür.
                                                //Ve bu departmanı veritabanına ekler. Eğer departman nesnesinin Id'si otomatik artan (Identity) bir kolon ise, EF Core bu Id'yi veritabanından alır ve department.Id'ye atar.

            return CreatedAtAction(nameof(GetById), new { id = department.DepartmentId }, department);
        }

        // 4. UPDATE (Mevcut Departmanı Güncelle) -> PUT: api/department/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Department updatedDepartment)
        {
            var existingDepartment = await _context.Departments.FindAsync(id);

            if (existingDepartment == null)
            {
                return NotFound($"Department with ID {id} was not found."); // $ işareti string interpolation için kullanılır. Yani değişkenleri string içine gömerek yazmamızı sağlar. Mesela istenen departman bulunamadığında kullanıcıya "Department with ID 5 was not found." gibi bir mesaj dönebiliriz.
            }

            if (string.IsNullOrEmpty(updatedDepartment.DepartmentName))
            {
                return BadRequest("Department name cannot be empty.");
            }

            // Güncellenen departman nesnesinin adını mevcut departman nesnesine atıyoruz
            existingDepartment.DepartmentName = updatedDepartment.DepartmentName;

            await _context.SaveChangesAsync();
            return Ok(existingDepartment); // 200 OK
        }

        // 5. DELETE (Departmanı Sil) -> DELETE: api/department/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound($"Department with ID {id} was not found.");
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Department with ID {id} deleted successfully." });
        }
    }
}