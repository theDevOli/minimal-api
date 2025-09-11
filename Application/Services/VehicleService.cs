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
    public async Task<Vehicle?> AddVehicleAsync(VehicleDto dto)
    {
        Vehicle vehicle = dto.ToVehicle();

        return await vehicleRepository.AddVehicleAsync(vehicle);
    }

    public Task<bool> DeleteVehicleAsync(Vehicle vehicle)
    {
        throw new NotImplementedException();
    }

    public Task<Vehicle?> GetVehicleByIdAsync(Guid id)
    {
        return vehicleRepository.GetVehicleByIdAsync(id);
    }

    public Task<IEnumerable<Vehicle>> GetVehiclesAsync(int page, int pageItems, string? name, string? brand)
    {
        return vehicleRepository.GetVehiclesAsync(page, pageItems, name, brand);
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
