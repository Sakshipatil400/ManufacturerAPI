using Microsoft.AspNetCore.Mvc;
using Manufacturing.Data.Models;  // Reference to your models
using Manufacturing.Data.Data;   // Reference to your context
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ManufacturingAPI.Controllers
{
    // Route for the API (base URL: /api/MachineManufacturerApi)
    [Route("api/[controller]")]
    [ApiController]
    public class MachineManufacturerController : ControllerBase
    {
        private readonly ManufacturingContext _context;

        // Constructor to inject ManufacturingContext into the controller
        public MachineManufacturerController(ManufacturingContext context)
        {
            _context = context;
        }

        // GET: api/MachineManufacturerApi - Get all machine manufacturers
        [HttpGet]
        public async Task<ActionResult> GetMachineManufacturers()
        {
            var manufacturers = await _context.MachineManufacturers.ToListAsync();
            return Ok(manufacturers);  // Return the list of manufacturers in JSON format
        }

        // GET: api/MachineManufacturerApi/{id} - Get a specific machine manufacturer by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<MachineManufacturer>> GetMachineManufacturer(long id)
        {
            var manufacturer = await _context.MachineManufacturers.FindAsync(id);

            if (manufacturer == null)
            {
                return NotFound();
            }

            return Ok(manufacturer);  // Return the manufacturer details in JSON format
        }

        // POST: api/MachineManufacturerApi - Create a new machine manufacturer
        [HttpPost]
        public async Task<ActionResult<MachineManufacturer>> PostMachineManufacturer(MachineManufacturer manufacturer)
        {
            _context.MachineManufacturers.Add(manufacturer);
            await _context.SaveChangesAsync();

            // Returning CreatedAtAction to ensure the created resource is returned with a location header
            return CreatedAtAction("GetMachineManufacturer", new { id = manufacturer.Id }, manufacturer);
        }

        // PUT: api/MachineManufacturerApi/{id} - Update an existing machine manufacturer
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMachineManufacturer(long id, MachineManufacturer manufacturer)
        {
            if (id != manufacturer.Id)
            {
                return BadRequest();
            }

            // Mark the entity as modified
            _context.Entry(manufacturer).State = EntityState.Modified;

            try
            {
                // Save changes to the database
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If no matching record is found
                if (!MachineManufacturerExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // Return NoContent on successful update (standard for REST APIs)
            return NoContent();
        }

        // DELETE: api/MachineManufacturerApi/{id} - Delete a machine manufacturer by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMachineManufacturer(long id)
        {
            var manufacturer = await _context.MachineManufacturers.FindAsync(id);
            if (manufacturer == null)
            {
                return NotFound();
            }

            _context.MachineManufacturers.Remove(manufacturer);
            await _context.SaveChangesAsync();

            // Return NoContent for successful deletion
            return NoContent();
        }

        // Helper method to check if the machine manufacturer exists in the database
        private bool MachineManufacturerExists(long id)
        {
            return _context.MachineManufacturers.Any(e => e.Id == id);
        }
    }
}
