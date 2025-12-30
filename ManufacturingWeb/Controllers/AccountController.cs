using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;  // Add this namespace for IWebHostEnvironment
using System.Net.Http;
using System.Threading.Tasks;
using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Authorization;

namespace ManufacturingWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _env;  // Inject IWebHostEnvironment

        public AccountController(HttpClient httpClient, IWebHostEnvironment env)
        {
            _httpClient = httpClient;
            _env = env;  // Store it for later use
        }
        
        [HttpGet]
        public ActionResult Login()
        {
            // This action will render the login view (Login.cshtml)
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var loginModel = new { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync("https://localhost:7026/api/auth", loginModel);

            if (response.IsSuccessStatusCode)
            {
                var token = await response.Content.ReadAsStringAsync();

                // Use _env.IsDevelopment() to check the environment
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = !_env.IsDevelopment()  // Set Secure to true only in production
                };

                Response.Cookies.Append("AuthToken", token, cookieOptions);
              //  return RedirectToAction("Index");
                return RedirectToAction("Index", "Dashboard");

            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"Invalid login credentials: {errorMessage}";
                return View();
            }
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        // POST: Sign In Logic
        [HttpPost]
        public async Task<IActionResult> SignIn(string username, string password, string confirmPassword)
        {
            // Basic validation: ensure passwords match
            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match!";
                return View();
            }

            // Check if the user already exists in your database (Optional step, depending on your needs)
            var existingUserResponse = await _httpClient.GetAsync($"https://localhost:7026/api/auth/checkuser?username={username}");

            //if (existingUserResponse.IsSuccessStatusCode)
            //{
            //    ViewBag.Error = "Username already exists. Please choose a different one.";
            //    return View();
            //}

            var exists = await existingUserResponse.Content.ReadAsStringAsync();

            if (exists == "true")
            {
                ViewBag.Error = "Username already exists.";
                return View();
            }

            // Create the user and send the data to the Web API
            var registerModel = new RegisterModel
            {
                Username = username,
                Password = password
            };

            var response = await _httpClient.PostAsJsonAsync("https://localhost:7026/api/auth/register", registerModel);

            if (response.IsSuccessStatusCode)
            {
                // Redirect to the Login page after successful registration
                return RedirectToAction("Login");
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"Error: {errorMessage}";
                return View();
            }
          }
        public IActionResult Index()
        {
            var token = Request.Cookies["AuthToken"];
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login");

            // Optionally, validate the JWT token here if needed
            return View();
        }
    }
}
