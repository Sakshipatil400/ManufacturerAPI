using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using Manufacturing.Data.Models;
using System.Text.Json;

namespace ManufacturingWeb.Controllers
{
    public class DashboardController : Controller
    {
        private readonly HttpClient _httpClient;

        public DashboardController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET: Dashboard
        public async Task<IActionResult> Index()
        {
            // API endpoint for dashboard metrics
            var apiUrl = "https://localhost:7026/api/dashboard/metrics";  // Replace with your actual API URL

            // Make the API call to get the dashboard metrics
            var response = await _httpClient.GetStringAsync(apiUrl);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true // Allows case-insensitive matching
            };

            var dashboardMetrics = System.Text.Json.JsonSerializer.Deserialize<DashboardMetrics>(response, options);


            // Pass the data to the view
            return View(dashboardMetrics);
        }
    }

    // Model for the Dashboard metrics
   
}
