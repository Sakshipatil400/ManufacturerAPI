using Manufacturing.Data.Models;
using Manufacturing.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : ControllerBase
    {
        private readonly ManufacturingContext _context;

        public LocationController(ManufacturingContext context)
        {
            _context = context;
        }

        // GET: api/Location
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var locations = await _context.Locations.ToListAsync();
            return Ok(locations);
        }

        // GET: api/Location/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location == null)
            {
                return NotFound();
            }

            return Ok(location);
        }

        // POST: api/Location
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Location location)
        {
            if (location == null)
            {
                return BadRequest("Location data is invalid.");
            }

            try
            {
                _context.Locations.Add(location);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(Get), new { id = location.Id }, location);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/Location/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, [FromBody] Location location)
        {
            if (id != location.Id)
            {
                return BadRequest();
            }

            _context.Entry(location).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Locations.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Location/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                return NotFound();
            }

            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

