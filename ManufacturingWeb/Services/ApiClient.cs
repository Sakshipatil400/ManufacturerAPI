using Manufacturing.Data.Models;

public class ApiClient
{
    private readonly HttpClient _client;

    public ApiClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<List<Machine>> GetMachinesAsync()
    {
        return await _client.GetFromJsonAsync<List<Machine>>("api/Machines");
    }

    public async Task<HttpResponseMessage> CreateMachineAsync(Machine machine)
    {
        return await _client.PostAsJsonAsync("api/Machines", machine);
    }
}

