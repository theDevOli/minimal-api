using MinimalApi.Domain.Entity;

namespace MinimalApi.Domain.RepositoriesContract;

public interface IVehicleRepository
{
    Task<IEnumerable<Vehicle>> GetVehiclesAsync(int page, int pageItems, string? name, string? brand);
    Task<Vehicle?> GetVehicleByIdAsync(Guid id);
    Task<Vehicle?> AddVehicleAsync(Vehicle vehicle);
    Task<Vehicle> UpdateVehicleAsync(Vehicle vehicle);
    Task<bool> DeleteVehicleAsync(Vehicle vehicle);
}
