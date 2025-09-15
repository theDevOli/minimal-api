
using Xunit;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Application.Services;
using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;
using MinimalApi.Infrastructure.Db;
using MinimalApi.Infrastructure.Repositories;

namespace MinimalApi.Test.ServiceTest;

public class VehicleServiceIntegrationTests
{
    private static VehicleService CreateService()
    {
        var options = new DbContextOptionsBuilder<Context>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new Context(options);
        var repository = new VehicleRepository(context);
        return new VehicleService(repository);
    }

    [Fact]
    public async Task AddVehicleAsync_ShouldAddVehicleToDatabase()
    {
        // Arrange
        var service = CreateService();
        var dto = new VehicleDTO { Name = "Carro A", Brand = "BrandX", Year = 2024 };

        // Act
        var result = await service.AddVehicleAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Carro A", result.Name);
    }

    [Fact]
    public async Task GetVehicleByIdAsync_ShouldReturnCorrectVehicle()
    {
        // Arrange
        var service = CreateService();
        var vehicledto = new VehicleDTO { Name = "Carro B", Brand = "BrandY", Year = 2023 };

        var vehicle = await service.AddVehicleAsync(vehicledto);

        // Act
        var result = await service.GetVehicleByIdAsync(vehicle!.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(vehicle.Id, result!.Id);
    }

    [Fact]
    public async Task GetVehiclesAsync_ShouldReturnAllVehicles()
    {
        // Arrange
        var service = CreateService();
        var dtos = new List<VehicleDTO>
                {
                    new(){ Name = "Carro A", Brand = "BrandY", Year = 2023 },
                    new(){ Name = "Carro B", Brand = "BrandY", Year = 2023 },
                };

        var v1 = await service.AddVehicleAsync(dtos[0]);
        var v2 = await service.AddVehicleAsync(dtos[1]);

        // Act
        var result = await service.GetVehiclesAsync(1, 10, null, null);

        // Assert
        Assert.Collection
        (
            result,
            item => Assert.Equal(item.Id, v1!.Id),
            item => Assert.Equal(item.Id, v2!.Id)
        );
    }

    [Fact]
    public async Task UpdateVehicleAsync_ShouldModifyVehicle()
    {
        // Arrange
        var newName = "New Car";
        var newYear = 2024;

        var service = CreateService();

        var vehicledto = new VehicleDTO { Name = "Carro B", Brand = "BrandY", Year = 2023 };

        var vehicle = await service.AddVehicleAsync(vehicledto);
        var updated = new Vehicle { Id = vehicle!.Id, Name = newName, Brand = "BrandY", Year = newYear };

        // Act
        var result = await service.UpdateVehicleAsync(updated);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(newName, updated!.Name);
        Assert.Equal(newYear, updated.Year);
    }

    [Fact]
    public async Task DeleteVehicleAsync_ShouldRemoveVehicle()
    {
        // Arrange
        var service = CreateService();

        var vehicledto = new VehicleDTO { Name = "Carro B", Brand = "BrandY", Year = 2023 };

        var vehicle = await service.AddVehicleAsync(vehicledto);

        // Act
        var result = await service.DeleteVehicleAsync(vehicle!.Id);

        // Assert
        Assert.True(result);
    }
}
