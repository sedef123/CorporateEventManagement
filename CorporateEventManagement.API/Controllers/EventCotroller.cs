using Microsoft.EntityFrameworkCore;
using CorporateEventManagement.Entities;
using Microsoft.AspNetCore.Mvc;
using CorporateEventManagement.DataAccess;
using CorporateEventManagement.API.DTOs;

namespace CorporateEventManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Dependency Injection: .NET'in Program.cs'te ayağa kaldırdığı veritabanını buraya çekiyoruz
        public EventController(AppDbContext context)
        {
            _context = context;
        }

        // 1. READ (Tüm Etkinlikleri Getir) -> GET: api/event        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventDto>>> GetAll()
        {
            var eventDtos = await _context.Events
            .AsNoTracking() // Hafızadaki döngü oluşturan takipleri tamamen kırar
            .Select(e => new EventDto
            {
                EventId = e.EventId,
                EventName = e.EventName,
                Budget = e.Budget,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                EventStatus = e.EventStatus
            })
            .ToListAsync();
            return Ok(eventDtos);
        }

        // 2. READ (Tek Bir Etkinliği ID ile Getir) -> GET: api/event/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EventDto>> GetById(int id)
        {
            var eventDto = await _context.Events
                .AsNoTracking()
                .Where(e => e.EventId == id)
                .Select(e => new EventDto
                {
                    EventId = e.EventId,
                EventName = e.EventName,
                Budget = e.Budget,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                EventStatus = e.EventStatus
                })
                .FirstOrDefaultAsync();

            if (eventDto == null)
            {
                return NotFound($"Event with ID {id} not found.");
            }

            return Ok(eventDto);
        }

        // 3. CREATE (Yeni Etkinlik Ekle) -> POST: api/event
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Event newEvent)
        {
            if (newEvent == null || string.IsNullOrEmpty(newEvent.EventName))
            {
                return BadRequest("Event name can not be empty.");
            }

            //Tarih ve Bütçe Validasyonu (CHECK Constraint'ler C# tarafında da korunsun)
            if (newEvent.StartDate >= newEvent.EndDate)
            {
                return BadRequest("Start date must be earlier than end date.");
            }
            if (newEvent.Budget < 0)
            {
                return BadRequest("Budget must be a non-negative value.");
            }

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            var createdEventDto = new EventDto
            {
                EventId = newEvent.EventId,
                EventName = newEvent.EventName,
                Budget = newEvent.Budget,
                StartDate = newEvent.StartDate,
                EndDate = newEvent.EndDate,
                EventStatus = newEvent.EventStatus
            };

            return CreatedAtAction(nameof(GetById), new { id = newEvent.EventId }, createdEventDto);
        }

        // 4. UPDATE (Mevcut Etkinliği Güncelle) -> PUT: api/event/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Event updatedEvent)
        {
            var existingEvent = await _context.Events.FindAsync(id);

            if (existingEvent == null)
            {
                return NotFound($"Event with ID {id} not found.");
            }

            // Validation
            if (string.IsNullOrEmpty(updatedEvent.EventName))
            {
                return BadRequest("Event name cannot be empty.");
            }
            if (updatedEvent.StartDate >= updatedEvent.EndDate)
            {
                return BadRequest("Start date must be earlier than end date.");
            }
            if (updatedEvent.Budget < 0)
            {
                return BadRequest("Budget must be a non-negative value.");
            }

            // Güncelleme işlemi
            existingEvent.EventName = updatedEvent.EventName;
            existingEvent.Budget = updatedEvent.Budget;
            existingEvent.StartDate = updatedEvent.StartDate;
            existingEvent.EndDate = updatedEvent.EndDate;
            existingEvent.EventStatus = updatedEvent.EventStatus;

            await _context.SaveChangesAsync();

            return Ok(new {message = $"Event with ID {id} has been updated successfully." });
        }

        // 5. DELETE (Etkinliği Sil) -> DELETE: api/event/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingEvent = await _context.Events.FindAsync(id);

            if (existingEvent == null)
            {
                return NotFound($"Event with ID {id} not found.");
            }

            _context.Events.Remove(existingEvent);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Event with ID {id} has been deleted successfully." });
        }
    }
}