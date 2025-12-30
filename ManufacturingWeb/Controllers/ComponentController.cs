using Manufacturing.Data.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ManufacturingWeb.Controllers
{
    public class ComponentController : Controller
    {
        private readonly HttpClient _client;

        public ComponentController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("API"); // Assuming you configured API HttpClient
        }

        // Load dropdowns for Machines, Components, and Customers
        private async Task LoadDropdowns(Component model = null)
        {
            // Fetch the list of customers from your API or database
            var customers = await _client.GetFromJsonAsync<List<Customer>>("api/Customer");

            // Convert the list of customers into SelectListItems for the dropdown
            ViewBag.Customers = customers.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),                // Use customer Id as the value
                Text = c.Name,                          // Use customer Name as the display text
                Selected = c.Id == model?.CustomerId    // Set 'Selected' if the customer matches the model's CustomerId
            }).ToList();
        }

        // Index view showing components
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var components = await _client.GetFromJsonAsync<List<Component>>("api/Component");

            if (components == null)
            {
                ViewBag.Error = "No components found.";
                return View();
            }

            return View(components);
        }

        // Get the Create view
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();  // Load Customers for dropdown
            return View(new Component()); // Return an empty Component model to the view
        }

        // POST: Create a new component
        [HttpPost]
        public async Task<IActionResult> Create(Component model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model);  // Reload the dropdown options if the model is invalid
                return View(model);
            }

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Component", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            string errorMessage = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"Failed to save component: {errorMessage}";
            return View(model);
        }

        // Edit a component
        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            await LoadDropdowns();  // Load Customers for dropdown

            var component = await _client.GetFromJsonAsync<Component>($"api/Component/{id}");

            if (component == null)
                return NotFound();

            return View(component);  // Pass the component to the view
        }

        // POST: Edit a component
        [HttpPost]
        public async Task<IActionResult> Edit(long id, Component model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model);  // Reload the dropdown options if the model is invalid
                return View(model);
            }

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"api/Component/{id}", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            string errorMessage = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"Failed to update component: {errorMessage}";
            return View(model);
        }

        // Delete a component
        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            var component = await _client.GetFromJsonAsync<Component>($"api/Component/{id}");

            if (component == null)
                return NotFound();

            return View(component);
        }

        // POST: Confirm component deletion
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var response = await _client.DeleteAsync($"api/Component/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = "Failed to delete component.";
            return RedirectToAction("Index");
        }
    }
}
