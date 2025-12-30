using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Net.Http.Json;
using System.Text;

namespace ManufacturingWeb.Controllers
{
    public class MachinesController : Controller
    {
        private readonly HttpClient _client;

        public MachinesController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("API");
        }

        // GET: /Machines
        public async Task<IActionResult> Index()
        {
            var machines = await _client.GetFromJsonAsync<List<Machine>>("api/Machines");
            return View(machines);
        }

       

        // GET: /Machines/Create
        public async Task<IActionResult> Create()
        {
            // Load Locations and Manufacturers dynamically from API
            ViewBag.Locations = await _client.GetFromJsonAsync<List<Location>>("api/Location");
            ViewBag.Manufacturers = await _client.GetFromJsonAsync<List<MachineManufacturer>>("api/MachineManufacturer");

            return View();
        }

        // POST: /Machines/Create
        [HttpPost]
        public async Task<IActionResult> Create(Machine model)
        {
            if (!ModelState.IsValid)
            {
                // Reload dropdowns before returning view
                ViewBag.Locations = await _client.GetFromJsonAsync<List<Location>>("api/Location");
                ViewBag.Manufacturers = await _client.GetFromJsonAsync<List<MachineManufacturer>>("api/MachineManufacturer");

                return View(model); // now dropdowns are populated
            }

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Machines", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                var apiError = await response.Content.ReadAsStringAsync();
                ViewBag.Error = !string.IsNullOrEmpty(apiError) ? apiError : "Failed to save machine.";

                // Reload dropdowns before returning view
                ViewBag.Locations = await _client.GetFromJsonAsync<List<Location>>("api/Location");
                ViewBag.Manufacturers = await _client.GetFromJsonAsync<List<MachineManufacturer>>("api/MachineManufacturer");

                return View(model);
            }
        }

        [HttpGet]

        // GET: /Machines/Edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            var machine = await _client.GetFromJsonAsync<Machine>($"api/Machines/{id}");
            if (machine == null)
            {
                return NotFound();
            }

            // Load Locations and Manufacturers dynamically for the dropdowns
            ViewBag.Locations = await _client.GetFromJsonAsync<List<Location>>("api/Location");
            ViewBag.Manufacturers = await _client.GetFromJsonAsync<List<MachineManufacturer>>("api/MachineManufacturer");

            ViewBag.MachineTypes = Enum.GetValues(typeof(MachineType))
                             .Cast<MachineType>()
                             .Select(mt => new SelectListItem
                             {
                                 Value = ((int)mt).ToString(),
                                 Text = mt.ToString()
                             }).ToList();

            return View(machine);
        }

        // POST: /Machines/Edit/{id}
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Machine model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }

                // Reload dropdowns in case of validation errors
                ViewBag.Locations = await _client.GetFromJsonAsync<List<Location>>("api/Location");
                ViewBag.Manufacturers = await _client.GetFromJsonAsync<List<MachineManufacturer>>("api/MachineManufacturer");
                return View(model);
            }

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"api/Machines/{id}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                var apiError = await response.Content.ReadAsStringAsync();
                ViewBag.Error = !string.IsNullOrEmpty(apiError) ? apiError : "Failed to update machine.";

                // Reload dropdowns before returning to view
                ViewBag.Locations = await _client.GetFromJsonAsync<List<Location>>("api/Location");
                ViewBag.Manufacturers = await _client.GetFromJsonAsync<List<MachineManufacturer>>("api/MachineManufacturer");

                return View(model);
            }
        }

        public async Task<IActionResult> Delete(long id)
        {
            var machine = await _client.GetFromJsonAsync<Machine>($"api/Machines/{id}");

            if (machine == null)
            {
                return NotFound();
            }

            return View(machine);  // Return the Delete view with the customer details  
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var response = await _client.DeleteAsync($"api/Machines/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after success  
            }

            ViewBag.Error = "Failed to delete customer.";  // Show an error message if failed  
            return RedirectToAction(nameof(Index));  // Return to the Index view in case of failure  
        }





    }
}
