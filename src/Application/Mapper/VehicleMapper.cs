using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;

namespace MinimalApi.Application.Mapper;

public static class VehicleMapper
{
    public static Vehicle ToVehicle(this VehicleDTO dto)
    => new()
    {
        Id = default,
        Name = dto.Name,
        Brand = dto.Brand,
        Year = dto.Year
    };
}
