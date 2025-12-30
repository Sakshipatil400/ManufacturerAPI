using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;

namespace ManufacturingWeb.Controllers
{
    public class ComponentOperationController : Controller
    {
        private readonly HttpClient _client;

        public ComponentOperationController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("API");
        }

        public async Task LoadDropdowns()
        {
            // Fetch the list of machines from the API
            var machines = await _client.GetFromJsonAsync<List<Machine>>("api/Machines");

            // Convert the list of machines into a list of SelectListItem
            ViewBag.Machines = machines.Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),       // Use the machine ID as the value
                Text = m.MachineName           // Use the machine name as the display text
            }).ToList();  // Convert it to a List<SelectListItem>

            // Fetch the list of components from the API
            var components = await _client.GetFromJsonAsync<List<Component>>("api/Component");
            ViewBag.Components = components.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),       // Use the component ID as the value
                Text = c.ComponentName         // Use the component name as the display text
            }).ToList();
        }

        public async Task<IActionResult> Index()
        {
            var data = await _client.GetFromJsonAsync<List<ComponentOperation>>("api/ComponentOperation");
            return View(data);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new ComponentOperation());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ComponentOperation model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var json = JsonConvert.SerializeObject(model);
            var res = await _client.PostAsync("api/ComponentOperation",
                new StringContent(json, Encoding.UTF8, "application/json"));

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(long id)
        {
            await LoadDropdowns();
            var op = await _client.GetFromJsonAsync<ComponentOperation>($"api/ComponentOperation/{id}");
            return View(op);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(long id, ComponentOperation model)
        {
            if (id != model.Id)
                return BadRequest();

            var json = JsonConvert.SerializeObject(model);
            await _client.PutAsync($"api/ComponentOperation/{id}",
                new StringContent(json, Encoding.UTF8, "application/json"));

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(long id)
        {
            var op = await _client.GetFromJsonAsync<ComponentOperation>($"api/ComponentOperation/{id}");
            return View(op);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(long id)
        {
            await _client.DeleteAsync($"api/ComponentOperation/{id}");
            return RedirectToAction("Index");
        }
    }
}
