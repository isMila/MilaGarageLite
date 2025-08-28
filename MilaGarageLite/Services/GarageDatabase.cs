using MilaGarageLite.Data;
using MilaGarageLite.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MilaGarageLite.Services
{
    public class GarageDatabase
    {
        private readonly IGarageDataProvider _provider;

        public IGarageDataProvider DataProvider => _provider;

        public GarageDatabase(IGarageDataProvider provider)
        {
            _provider = provider;
        }

        public Task InitializeAsync() => _provider.InitializeAsync();
        public Task SaveAsync() => _provider.SaveAsync();
        public Task AddVehicleAsync(VehicleInfo vehicle) => _provider.AddVehicleAsync(vehicle);
        public Task<List<VehicleInfo>> GetVehiclesForPlayerAsync(string playerId) => _provider.GetVehiclesForPlayerAsync(playerId);
        public Task<bool> RemoveVehicleAsync(string playerId, string vehicleName) => _provider.RemoveVehicleAsync(playerId, vehicleName);
        public Task<bool> WipePlayerDataAsync(string playerId) => _provider.WipePlayerDataAsync(playerId);

        public async Task<VehicleInfo> GetVehicleByNameAsync(string playerId, string vehicleName)
        {
            var vehicles = await _provider.GetVehiclesForPlayerAsync(playerId);
            return vehicles.FirstOrDefault(v => v.Name.Equals(vehicleName, System.StringComparison.InvariantCultureIgnoreCase));
        }
    }
}