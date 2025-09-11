using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;

namespace MinimalApi.Application.ServicesContracts;

public interface IVehicleService
{
    Task<IEnumerable<Vehicle>> GetVehiclesAsync(int page, int pageItems, string? name, string? brand);
    Task<Vehicle?> GetVehicleByIdAsync(Guid id);
    Task<Vehicle?> AddVehicleAsync(VehicleDto dto);
    Task<Vehicle?> UpdateVehicleAsync(Vehicle vehicle);
    Task<bool> DeleteVehicleAsync(Vehicle vehicle);
}
