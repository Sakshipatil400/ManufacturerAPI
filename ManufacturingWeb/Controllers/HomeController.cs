using System.Diagnostics;
using ManufacturingWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Manufacturing.Data.Data;   // ADD THIS (your DbContext namespace)
using Manufacturing.Data.Models; // Your entity models

namespace ManufacturingWeb.Controllers
{
    public class HomeController : Controller
    {
        public readonly ILogger<HomeController> _logger;
     

        // Inject DbContext into constructor
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
           
        }

        public IActionResult Index()
        {
            return View();
        }

      

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
