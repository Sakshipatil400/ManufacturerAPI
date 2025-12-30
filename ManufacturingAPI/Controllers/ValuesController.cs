using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManufacturingAPI.Controllers
{
   
        [Authorize]  // This ensures that the controller requires authentication
        [Route("api/[controller]")]
        [ApiController]
        public class ValuesController : ControllerBase
        {
            // GET api/values
            [HttpGet]
            public IActionResult Get()
            {
                return Ok(new { Message = "This is a protected route!" });
            }
        }
}

