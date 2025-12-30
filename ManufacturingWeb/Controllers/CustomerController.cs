using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingWeb.Controllers
{
    public class CustomerController : Controller
    {
        private readonly HttpClient _client;

        // Constructor to inject IHttpClientFactory and create an HttpClient for API interaction  
        public CustomerController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("API"); // Use the HttpClient configured for the API  
        }

        // GET: Customer - Display all customers  
        public async Task<IActionResult> Index()
        {
            var customers = await _client.GetFromJsonAsync<List<Customer>>("api/Customer");
            return View(customers);  // Return a list of customers to the Index view  
        }

        // GET: Customer/Details/5 - Display details of a specific customer  
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _client.GetFromJsonAsync<Customer>($"api/Customer/{id}");
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);  // Return the customer details to the Details view  
        }

        // GET: Customer/Create - Show the form to create a new customer  
        public IActionResult Create()
        {
            return View();  // Show the Create view to the user  
        }

        // POST: Customer/Create - Handle the form submission to create a customer  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);  // Return the Create view with validation errors if any  
            }

            var json = JsonConvert.SerializeObject(customer);  // Serialize the customer to JSON  
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Customer", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after success  
            }

            ViewBag.Error = "Failed to save customer.";  // Show an error message if failed  
            return View(customer);  // Return the Create view with errors if failed  
        }

        // GET: Customer/Edit/5 - Show the form to edit an existing customer  
        public async Task<IActionResult> Edit(long id)
        {
            var customer = await _client.GetFromJsonAsync<Customer>($"api/Customer/{id}");

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);  // Return the Edit view with the customer's current data  
        }

        // POST: Customer/Edit/5 - Handle the form submission to update a customer  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Customer customer)
        {
            if (id != customer.Id)
            {
                return NotFound();  // Return a NotFound if IDs do not match  
            }

            if (!ModelState.IsValid)
            {
                return View(customer);  // Return the Edit view with validation errors if any  
            }

            var json = JsonConvert.SerializeObject(customer);  // Serialize the customer to JSON  
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"api/Customer/{id}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after success  
            }

            ViewBag.Error = "Failed to update customer.";  // Show an error message if failed  
            return View(customer);  // Return the Edit view with validation errors if any  
        }

        // GET: Customer/Delete/5 - Show the confirmation page to delete a customer  
        public async Task<IActionResult> Delete(long id)
        {
            var customer = await _client.GetFromJsonAsync<Customer>($"api/Customer/{id}");

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);  // Return the Delete view with the customer details  
        }

        // POST: Customer/Delete/5 - Handle the deletion of a customer  
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var response = await _client.DeleteAsync($"api/Customer/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));  // Redirect to the Index action after success  
            }

            ViewBag.Error = "Failed to delete customer.";  // Show an error message if failed  
            return RedirectToAction(nameof(Index));  // Return to the Index view in case of failure  
        }
    }
}
