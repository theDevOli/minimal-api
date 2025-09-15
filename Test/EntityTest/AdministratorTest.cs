using MinimalApi.Domain.Entity;
using Xunit;

namespace MinimalApi.Test.EntityTest;

public class AdministratorTest
{
    [Fact]
    public void SettersAndGettersTest_ShouldPass_WhenPropertiesAreValid()
    {
        // Arrange 
        Guid id = Guid.NewGuid();
        string email = "administrator@email.com";
        string role = "adm";

        Administrator adm = new();

        // Act
        adm.Id = id;
        adm.Email = email;
        adm.Role = role;

        // Assert
        Assert.Equal(id, adm.Id);
        Assert.Equal(email, adm.Email);
        Assert.Equal(role, adm.Role);
    }
}