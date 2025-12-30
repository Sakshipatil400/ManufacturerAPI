using Manufacturing.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly ManufacturingContext _context;

        public DashboardController(ManufacturingContext context)
        {
            _context = context;
        }

        // GET: api/Dashboard/metrics
        [HttpGet("metrics")]
        public async Task<IActionResult> GetDashboardMetrics()
        {
            try
            {
                // Count the number of Machines
                var machineCount = await _context.Machines.CountAsync();

                // Count the number of Components
                var componentCount = await _context.Components.CountAsync();

                // Count the number of Locations
                var locationCount = await _context.Locations.CountAsync();

                // Count the number of Machine Manufacturers
                var manufacturerCount = await _context.MachineManufacturers.CountAsync();

                // Return all counts as an object
                var dashboardMetrics = new
                {
                    MachineCount = machineCount,
                    ComponentCount = componentCount,
                    LocationCount = locationCount,
                    ManufacturerCount = manufacturerCount
                };

                return Ok(dashboardMetrics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server error", error = ex.Message });
            }
        }
    }
}
