using Manufacturing.Data.Data;
using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComponentOperationController : ControllerBase
    {
        private readonly ManufacturingContext _context;

        public ComponentOperationController(ManufacturingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _context.ComponentOperations
                .Include(x => x.Machine)
                .Include(x => x.Component)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var data = await _context.ComponentOperations
                .Include(x => x.Machine)
                .Include(x => x.Component)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ComponentOperation model)
        {
            _context.ComponentOperations.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, ComponentOperation model)
        {
            if (id != model.Id) return BadRequest();

            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var op = await _context.ComponentOperations.FindAsync(id);
            if (op == null) return NotFound();

            _context.ComponentOperations.Remove(op);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
