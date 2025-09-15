using MinimalApi.Domain.Entity;
using Xunit;

namespace MinimalApi.Test.EntityTest;

public class VehicleTest
{
    [Fact]
    public void SettersAndGettersTest_ShouldPass_WhenPropertiesAreValid()
    {
        // Arrange 
        Guid id = Guid.NewGuid();
        string name = "Ka";
        string brand = "Ford";
        int year = 2020;

        Vehicle vehicle = new();

        // Act
        vehicle.Id = id;
        vehicle.Name = name;
        vehicle.Brand = brand;
        vehicle.Year = year;

        // Assert
        Assert.Equal(id, vehicle.Id);
        Assert.Equal(name, vehicle.Name);
        Assert.Equal(brand, vehicle.Brand);
        Assert.Equal(year, vehicle.Year);
    }
}