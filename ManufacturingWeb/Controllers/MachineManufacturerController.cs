using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingWeb.Controllers
{
    public class MachineManufacturerController : Controller
    {
        private readonly HttpClient _client;

        // Constructor to inject IHttpClientFactory and create HttpClient for API communication  
        public MachineManufacturerController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("API"); // Use the HttpClient configured for the API  
        }

        // GET: MachineManufacturer - Display a list of all machine manufacturers  
        public async Task<IActionResult> Index()
        {
            var manufacturers = await _client.GetFromJsonAsync<List<MachineManufacturer>>("api/MachineManufacturer");
            return View(manufacturers);  // Return manufacturers to the view  
        }

        // GET: MachineManufacturer/Details/5 - Display details of a specific manufacturer  
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var manufacturer = await _client.GetFromJsonAsync<MachineManufacturer>($"api/MachineManufacturer/{id}");
            if (manufacturer == null)
            {
                return NotFound();
            }

            return View(manufacturer);  // Return manufacturer details to the view  
        }

        // GET: MachineManufacturer/Create - Show the form to create a new manufacturer  
        public IActionResult Create()
        {
            return View();  // Return the Create view to the user  
        }

        // POST: MachineManufacturer/Create - Handle the creation of a new manufacturer  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MachineManufacturer manufacturer)
        {
            if (!ModelState.IsValid)
            {
                return View(manufacturer);  // Return the Create view with validation errors if any  
            }

            var json = JsonConvert.SerializeObject(manufacturer);  // Serialize the manufacturer to JSON  
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/MachineManufacturer", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after success  
            }

            ViewBag.Error = "Failed to save manufacturer.";  // Show an error message if failed  
            return View(manufacturer);  // Return the Create view with errors if failed  
        }

        // GET: MachineManufacturer/Edit/5 - Show the form to edit an existing manufacturer  
        //[HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(long id)
        {
            var manufacturer = await _client.GetFromJsonAsync<MachineManufacturer>($"api/MachineManufacturer/{id}");

            if (manufacturer == null)
            {
                return NotFound();
            }

            return View(manufacturer);  // Return the Edit view with the manufacturer's current data  
        }

        // POST: MachineManufacturer/Edit/5 - Handle the edit form submission  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, MachineManufacturer manufacturer)
        {
            if (id != manufacturer.Id)
            {
                return NotFound();  // Return a NotFound if IDs do not match  
            }

            if (!ModelState.IsValid)
            {
                return View(manufacturer);  // Return the Edit view with validation errors if any  
            }

            var json = JsonConvert.SerializeObject(manufacturer);  // Serialize the manufacturer to JSON  
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"api/MachineManufacturer/{id}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after success  
            }

            ViewBag.Error = "Failed to update manufacturer.";  // Show an error message if failed  
            return View(manufacturer);  // Return the Edit view with validation errors if any  
        }

        // GET: MachineManufacturer/Delete/5 - Show the confirmation page to delete a manufacturer  
        public async Task<IActionResult> Delete(long id)
        {
            var manufacturer = await _client.GetFromJsonAsync<MachineManufacturer>($"api/MachineManufacturer/{id}");

            if (manufacturer == null)
            {
                return NotFound();
            }

            return View(manufacturer);  // Return the Delete view with the manufacturer details  
        }

        // POST: MachineManufacturer/Delete/5 - Handle the deletion of a manufacturer  
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var response = await _client.DeleteAsync($"api/MachineManufacturer/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after success  
            }

            ViewBag.Error = "Failed to delete manufacturer.";  // Show an error message if failed  
            return RedirectToAction(nameof(Index));  // Return to the Index view in case of failure  
        }
    }
}
