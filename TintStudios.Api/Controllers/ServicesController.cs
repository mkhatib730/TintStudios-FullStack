using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TintStudios.Api.Data;
using TintStudios.Api.Models;

namespace TintStudios.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ServicesController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/Services
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var services = await _db.Services.ToListAsync();
            return Ok(services);
        }

        // POST: api/Services
        [HttpPost]
        public async Task<IActionResult> Create(Service service)
        {
            // basic safety
            service.Id = 0;

            _db.Services.Add(service);
            await _db.SaveChangesAsync();
            return Ok(service);
        }

        // DELETE: api/Services/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (service == null) return NotFound("Service not found.");

            var hasBookings = await _db.Bookings.AnyAsync(b => b.ServiceId == id);
            if (hasBookings)
            {
                return BadRequest("Cannot delete this service because bookings exist for it. Delete those bookings first, or remove/adjust the relationship.");
            }

            _db.Services.Remove(service);
            await _db.SaveChangesAsync();
            return Ok($"Deleted service {id}.");
        }
    }
}
