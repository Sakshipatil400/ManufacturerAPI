using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ManufacturingWeb.Controllers
{
    public class LocationController : Controller
    {
        private readonly HttpClient _client;

        public LocationController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("API"); // Use the HttpClient configured for the API
        }

        // GET: /Location
        public async Task<IActionResult> Index()
        {
            var locations = await _client.GetFromJsonAsync<List<Location>>("api/Location");
            return View(locations);
        }

        // GET: /Location/Create
        public IActionResult Create()
        {
            var newLocation = new Location(); // Create an empty Location object
            return View(newLocation);
        }

        // POST: /Location/Create
        [HttpPost]
        public async Task<IActionResult> Create(Location model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Location", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Failed to save location.";
            return View(model);
        }

        // GET: /Location/Edit/5
        public async Task<IActionResult> Edit(long id)
        {
            var location = await _client.GetFromJsonAsync<Location>($"api/Location/{id}");

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // POST: /Location/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(long id, Location model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
                return View(model);

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"api/Location/{id}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Failed to update location.";
            return View(model);
        }

        // GET: /Location/Delete/5
        public async Task<IActionResult> Delete(long id)
        {
            var location = await _client.GetFromJsonAsync<Location>($"api/Location/{id}");

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // POST: /Location/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var response = await _client.DeleteAsync($"api/Location/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Failed to delete location.";
            return RedirectToAction("Index");
        }
    }
}
