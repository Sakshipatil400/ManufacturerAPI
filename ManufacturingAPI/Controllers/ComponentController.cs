using Manufacturing.Data.Models;
using Manufacturing.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComponentController : ControllerBase
    {
        private readonly ManufacturingContext _context;

        public ComponentController(ManufacturingContext context)
        {
            _context = context;
        }

        // Get list of components
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var components = await _context.Components
                .Include(c => c.Customer)
                .ToListAsync();
            return Ok(components);
        }

        // Get specific component by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var component = await _context.Components
                .Include(c => c.Customer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (component == null) return NotFound();
            return Ok(component);
        }

        // Add a new component
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Component component)
        {
            if (component == null)
                return BadRequest("Component is null.");

            // Validate Customer FK
            if (!await _context.Customers.AnyAsync(c => c.Id == component.CustomerId))
                return BadRequest("Invalid CustomerId.");

            _context.Components.Add(component);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = component.Id }, component);
        }

        // Update component
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, [FromBody] Component component)
        {
            if (id != component.Id)
                return BadRequest();

            if (!await _context.Customers.AnyAsync(c => c.Id == component.CustomerId))
                return BadRequest("Invalid CustomerId.");

            _context.Entry(component).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Components.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // Delete component
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var component = await _context.Components.FindAsync(id);
            if (component == null) return NotFound();

            _context.Components.Remove(component);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
