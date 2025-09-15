using Xunit;
using Moq;
using MinimalApi.Application.Services;
using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;
using MinimalApi.Domain.RepositoriesContract;
using MinimalApi.Application.Mapper;

namespace MinimalApi.Test.ServiceTest
{
    public class VehicleServiceTests
    {
        private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
        private readonly VehicleService _vehicleService;

        public VehicleServiceTests()
        {
            _vehicleRepositoryMock = new Mock<IVehicleRepository>();
            _vehicleService = new VehicleService(_vehicleRepositoryMock.Object);
        }

        [Fact]
        public async Task AddVehicleAsync_ShouldReturnVehicle()
        {
            // Arrange
            var dto = new VehicleDTO { Name = "Car A", Brand = "Brand A", Year = 2024 };
            var vehicle = dto.ToVehicle();
            _vehicleRepositoryMock.Setup(r => r.AddVehicleAsync(It.IsAny<Vehicle>()))
                                  .ReturnsAsync(vehicle);

            // Act
            var result = await _vehicleService.AddVehicleAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Car A", result.Name);
            _vehicleRepositoryMock.Verify(r => r.AddVehicleAsync(It.IsAny<Vehicle>()), Times.Once);
        }

        [Fact]
        public async Task DeleteVehicleAsync_ShouldReturnTrue_WhenVehicleExists()
        {
            // Arrange
            var vehicle = new Vehicle { Id = Guid.NewGuid(), Name = "Car A" };
            _vehicleRepositoryMock.Setup(r => r.GetVehicleByIdAsync(vehicle.Id))
                                  .ReturnsAsync(vehicle);
            _vehicleRepositoryMock.Setup(r => r.DeleteVehicleAsync(vehicle))
                                  .ReturnsAsync(true);

            // Act
            var result = await _vehicleService.DeleteVehicleAsync(vehicle.Id);

            // Assert
            Assert.True(result);
            _vehicleRepositoryMock.Verify(r => r.DeleteVehicleAsync(vehicle), Times.Once);
        }

        [Fact]
        public async Task DeleteVehicleAsync_ShouldReturnFalse_WhenVehicleDoesNotExist()
        {
            // Arrange
            _vehicleRepositoryMock.Setup(r => r.GetVehicleByIdAsync(It.IsAny<Guid>()))
                                  .ReturnsAsync((Vehicle?)null);

            // Act
            var result = await _vehicleService.DeleteVehicleAsync(Guid.NewGuid());

            // Assert
            Assert.False(result);
            _vehicleRepositoryMock.Verify(r => r.DeleteVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
        }

        [Fact]
        public async Task GetVehicleByIdAsync_ShouldReturnVehicle()
        {
            // Arrange
            var vehicle = new Vehicle { Id = Guid.NewGuid(), Name = "Car A" };
            _vehicleRepositoryMock.Setup(r => r.GetVehicleByIdAsync(vehicle.Id))
                                  .ReturnsAsync(vehicle);

            // Act
            var result = await _vehicleService.GetVehicleByIdAsync(vehicle.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(vehicle.Id, result!.Id);
        }

        [Fact]
        public async Task GetVehiclesAsync_ShouldReturnList()
        {
            // Arrange
            var vehicles = new List<Vehicle>
            {
                new Vehicle { Id = Guid.NewGuid(), Name = "Car 1" },
                new Vehicle { Id = Guid.NewGuid(), Name = "Car 2" }
            };
            _vehicleRepositoryMock.Setup(r => r.GetVehiclesAsync(1, 10, null, null))
                                  .ReturnsAsync(vehicles);

            // Act
            var result = await _vehicleService.GetVehiclesAsync(1, 10, null, null);

            // Assert
            Assert.Equal(2, ((List<Vehicle>)result).Count);
        }

        [Fact]
        public async Task UpdateVehicleAsync_ShouldReturnUpdatedVehicle_WhenExists()
        {
            // Arrange
            var id = Guid.NewGuid();
            var existingVehicle = new Vehicle { Id = id, Name = "Old Car", Brand = "BrandX", Year = 2020 };
            var updatedVehicle = new Vehicle { Id = id, Name = "New Car", Brand = "BrandY", Year = 2024 };

            _vehicleRepositoryMock.Setup(r => r.GetVehicleByIdAsync(id))
                                  .ReturnsAsync(existingVehicle);
            _vehicleRepositoryMock.Setup(r => r.UpdateVehicleAsync(existingVehicle))
                                  .ReturnsAsync(updatedVehicle);

            // Act
            var result = await _vehicleService.UpdateVehicleAsync(updatedVehicle);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("New Car", result!.Name);
            Assert.Equal("BrandY", result.Brand);
            Assert.Equal(2024, result.Year);
            _vehicleRepositoryMock.Verify(r => r.UpdateVehicleAsync(existingVehicle), Times.Once);
        }

        [Fact]
        public async Task UpdateVehicleAsync_ShouldReturnNull_WhenVehicleDoesNotExist()
        {
            // Arrange
            var updatedVehicle = new Vehicle { Id = Guid.NewGuid(), Name = "Car X" };
            _vehicleRepositoryMock.Setup(r => r.GetVehicleByIdAsync(updatedVehicle.Id))
                                  .ReturnsAsync((Vehicle?)null);

            // Act
            var result = await _vehicleService.UpdateVehicleAsync(updatedVehicle);

            // Assert
            Assert.Null(result);
            _vehicleRepositoryMock.Verify(r => r.UpdateVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
        }
    }
}
