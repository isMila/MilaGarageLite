using LiteDB;
using MilaGarageLite.Models;
using Rocket.Core.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MilaGarageLite.Data
{
    public class LiteDbDataProvider : IGarageDataProvider, IDisposable
    {
        private LiteDatabase _database;
        private ILiteCollection<VehicleInfo> _vehicles;

        public async Task InitializeAsync()
        {
            await Task.Run(() =>
            {
                string dbPath = Path.Combine(MilaGarageLite.Instance.Directory, "MilaGarageLite.db");
                _database = new LiteDatabase(dbPath);
                _vehicles = _database.GetCollection<VehicleInfo>("vehicles");

                _vehicles.EnsureIndex(v => v.PlayerId);
                _vehicles.EnsureIndex(v => v.Name, true);
            });
        }

        public async Task AddVehicleAsync(VehicleInfo vehicle)
        {
            await Task.Run(() => _vehicles.Insert(vehicle));
        }

        public async Task<List<VehicleInfo>> GetVehiclesForPlayerAsync(string playerId)
        {
            return await Task.Run(() => _vehicles.Query().Where(v => v.PlayerId == playerId).ToList());
        }

        public async Task<bool> RemoveVehicleAsync(string playerId, string vehicleName)
        {
            return await Task.Run(() =>
            {
                var count = _vehicles.DeleteMany(v => v.PlayerId == playerId && v.Name.Equals(vehicleName, StringComparison.InvariantCultureIgnoreCase));
                return count > 0;
            });
        }

        public async Task<bool> WipePlayerDataAsync(string playerId)
        {
            return await Task.Run(() =>
            {
                var count = _vehicles.DeleteMany(v => v.PlayerId == playerId);
                return count > 0;
            });
        }

        public Task SaveAsync()
        {
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _database?.Dispose();
        }
    }
}