using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TintStudios.Api.Data;
using TintStudios.Api.DTOs;
using TintStudios.Api.Models;

namespace TintStudios.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BookingsController(AppDbContext db)
        {
            _db = db;
        }

        // ✅ GET ALL BOOKINGS (includes Customer + Service so UI doesn't show "(no customer)")
        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            var bookings = await _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Service)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

            return Ok(bookings);
        }

        // ✅ CREATE BOOKING (auto creates customer if not found)
        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            if (dto == null) return BadRequest("Missing body.");
            if (string.IsNullOrWhiteSpace(dto.CustomerName)) return BadRequest("Customer name is required.");

            var customerName = dto.CustomerName.Trim();

            var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.FullName.ToLower() == customerName.ToLower());

            if (customer == null)
            {
                customer = new Customer
                {
                    FullName = customerName,
                    Phone = dto.Phone?.Trim() ?? "",
                    Email = dto.Email?.Trim() ?? "",
                    CreatedAt = DateTime.UtcNow
                };

                _db.Customers.Add(customer);
                await _db.SaveChangesAsync();
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(dto.Phone)) customer.Phone = dto.Phone.Trim();
                if (!string.IsNullOrWhiteSpace(dto.Email)) customer.Email = dto.Email.Trim();
                await _db.SaveChangesAsync();
            }

            var service = await _db.Services.FindAsync(dto.ServiceId);
            if (service == null) return BadRequest("Service not found");

            var booking = new Booking
            {
                CustomerId = customer.Id,
                ServiceId = service.Id,
                ScheduledAt = dto.ScheduledAt,
                Notes = dto.Notes?.Trim() ?? "",
                Status = "Scheduled",
                CreatedAt = DateTime.UtcNow
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            // ✅ Reload booking WITH includes so the UI immediately gets customer/service populated
            var created = await _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Service)
            .FirstOrDefaultAsync(b => b.Id == booking.Id);

            return Ok(created);
        }

        
        [HttpPatch("{id}/status/{status}")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var booking = await _db.Bookings.FindAsync(id);
            if (booking == null) return NotFound("Booking not found");

            var allowed = new[] { "Scheduled", "InProgress", "Completed", "Cancelled" };
            if (!allowed.Contains(status))
                return BadRequest("Invalid status");

            booking.Status = status;
            await _db.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _db.Bookings.FindAsync(id);
            if (booking == null) return NotFound("Booking not found.");

            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();
            return Ok($"Deleted booking {id}.");
        }


    }
}
