using MinimalApi.Application.ServicesContracts;
using MinimalApi.Application.DTO;
using MinimalApi.Application.Mapper;
using MinimalApi.Domain.Entity;
using MinimalApi.Domain.RepositoriesContract;

namespace MinimalApi.Application.Services;

public class VehicleService
(
    IVehicleRepository vehicleRepository
)
: IVehicleService
{
    public async Task<Vehicle?> AddVehicleAsync(VehicleDTO dto)
    {
        Vehicle vehicle = dto.ToVehicle();

        return await vehicleRepository.AddVehicleAsync(vehicle);
    }

    public async Task<bool> DeleteVehicleAsync(Guid id)
    {
        var vehicle = await vehicleRepository.GetVehicleByIdAsync(id);

        if (vehicle is null)
            return false;

        return await vehicleRepository.DeleteVehicleAsync(vehicle);
    }

    public Task<Vehicle?> GetVehicleByIdAsync(Guid id)
    {
        return vehicleRepository.GetVehicleByIdAsync(id);
    }

    public Task<IEnumerable<Vehicle>> GetVehiclesAsync(int page, int pageSize, string? name, string? brand)
    {
        return vehicleRepository.GetVehiclesAsync(page, pageSize, name, brand);
    }

    public async Task<Vehicle?> UpdateVehicleAsync(Vehicle updateVehicle)
    {
        var vehicle = await vehicleRepository.GetVehicleByIdAsync(updateVehicle.Id);

        if (vehicle is null)
            return null;

        vehicle.Name = updateVehicle.Name;
        vehicle.Brand = updateVehicle.Brand;
        vehicle.Year = updateVehicle.Year;

        await vehicleRepository.UpdateVehicleAsync(vehicle);
        return updateVehicle;
    }
}
