using Manufacturing.Data.Data;
using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MachinesController : ControllerBase
    {
        private readonly ManufacturingContext _context;

        public MachinesController(ManufacturingContext context)
        {
            _context = context;
        }

        // GET: api/Machines
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var machines = await _context.Machines
                .Include(m => m.MachineManufacturer)
                .Include(m => m.Location)
                .ToListAsync();

            return Ok(machines);
        }

        // POST: api/Machines
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Machine machine)
        {
            try
            {
                // 1. Validate Location
                var locationExists = await _context.Locations.AnyAsync(l => l.Id == machine.LocationId);
                if (!locationExists)
                {
                    return BadRequest(new
                    {
                        message = $"Invalid LocationId: {machine.LocationId}. Location not found."
                    });
                }

                // 2. Validate Manufacturer
                var manufacturerExists = await _context.MachineManufacturers.AnyAsync(m => m.Id == machine.MachineManufacturerId);
                if (!manufacturerExists)
                {
                    return BadRequest(new
                    {
                        message = $"Invalid MachineManufacturerId: {machine.MachineManufacturerId}. Manufacturer not found."
                    });
                }

                // 3. Insert machine
                _context.Machines.Add(machine);
                await _context.SaveChangesAsync();

                // 4. Return with full details
                var savedMachine = await _context.Machines
                    .Include(m => m.Location)
                    .Include(m => m.MachineManufacturer)
                    .FirstOrDefaultAsync(m => m.Id == machine.Id);

                return Ok(savedMachine);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server error", error = ex.Message });
            }
        }

        // GET: api/Machines/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var machine = await _context.Machines
                .Include(m => m.MachineManufacturer)
                .Include(m => m.Location)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (machine == null)
            {
                return NotFound(new { message = $"Machine with ID {id} not found." });
            }

            return Ok(machine);
        }

        // PUT: api/Machines/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Machine machine)
        {
            if (id != machine.Id)
            {
                return BadRequest(new { message = "Machine ID mismatch." });
            }

            // 1. Validate Location
            var locationExists = await _context.Locations.AnyAsync(l => l.Id == machine.LocationId);
            if (!locationExists)
            {
                return BadRequest(new
                {
                    message = $"Invalid LocationId: {machine.LocationId}. Location not found."
                });
            }

            // 2. Validate Manufacturer
            var manufacturerExists = await _context.MachineManufacturers.AnyAsync(m => m.Id == machine.MachineManufacturerId);
            if (!manufacturerExists)
            {
                return BadRequest(new
                {
                    message = $"Invalid MachineManufacturerId: {machine.MachineManufacturerId}. Manufacturer not found."
                });
            }

            try
            {
                _context.Entry(machine).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // Return updated machine details
                var updatedMachine = await _context.Machines
                    .Include(m => m.Location)
                    .Include(m => m.MachineManufacturer)
                    .FirstOrDefaultAsync(m => m.Id == machine.Id);

                return Ok(updatedMachine);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await MachineExists(id))
                {
                    return NotFound(new { message = "Machine not found." });
                }
                else
                {
                    throw;
                }
            }
        }

        // Helper method to check if machine exists
        private async Task<bool> MachineExists(int id)
        {
            return await _context.Machines.AnyAsync(e => e.Id == id);
        }

        // DELETE: api/CustomerApi/{id} - Delete a customer
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMachine(long id)
        {
            var Machine = await _context.Machines.FindAsync(id);
            if (Machine == null)
            {
                return NotFound();
            }

            _context.Machines.Remove(Machine);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
