using Manufacturing.Data.Models;
namespace ManufacturingWeb.Services
{
    public interface IApiService
    {
        Task<string> GetMachineStatusAsync();
        Task<string> GetComponentHealthAsync();
        Task<string> GetProductionMetricsAsync();
        Task<List<Notification>> GetNotificationsAsync();
    }

}
