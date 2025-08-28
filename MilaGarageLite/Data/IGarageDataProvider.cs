using MilaGarageLite.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MilaGarageLite.Data
{
    public interface IGarageDataProvider
    {
        Task InitializeAsync();
        Task SaveAsync();
        Task<List<VehicleInfo>> GetVehiclesForPlayerAsync(string playerId);
        Task AddVehicleAsync(VehicleInfo vehicle);
        Task<bool> RemoveVehicleAsync(string playerId, string vehicleName);
        Task<bool> WipePlayerDataAsync(string playerId);
    }
}