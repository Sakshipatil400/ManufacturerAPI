using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using ManufacturingWeb.Services;
using Manufacturing.Data.Models;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetMachineStatusAsync()
    {
        var response = await _httpClient.GetStringAsync("https://localhost:7026/api/machines/status");
        return response; // Return as string, you can modify as per your needs
    }

    public async Task<string> GetComponentHealthAsync()
    {
        var response = await _httpClient.GetStringAsync("https://localhost:7026/api/components/health");
        return response;
    }

    public async Task<string> GetProductionMetricsAsync()
    {
        var response = await _httpClient.GetStringAsync("https://localhost:7026/api/production/metrics");
        return response;
    }

    public async Task<List<Notification>> GetNotificationsAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("https:///api/notifications");

            // Log the response to inspect its contents (use Console or a logger)
            Console.WriteLine("Response from API: " + response);

            // Check if the response is HTML, indicating an error
            if (response.StartsWith("<"))
            {
                throw new Exception("Received HTML response, not JSON.");
            }

            return JsonConvert.DeserializeObject<List<Notification>>(response);
        }
        catch (Exception ex)
        {
            // Log or handle the exception
            Console.WriteLine("Error: " + ex.Message);
            return null;
        }
    }

}
