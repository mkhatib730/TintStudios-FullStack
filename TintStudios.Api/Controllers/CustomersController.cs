using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TintStudios.Api.Data;
using TintStudios.Api.Models;

namespace TintStudios.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CustomersController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<Customer>>> GetAll()
        {
            var customers = await _db.Customers
                .OrderByDescending(c => c.Id)
                .ToListAsync();

            return Ok(customers);
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> Create(Customer customer)
        {
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
            return Ok(customer);
        }
    }
}
