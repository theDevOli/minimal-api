using MinimalApi.Domain.Entity;
using Xunit;

namespace MinimalApi.Test.EntityTest;

public class LoginTest
{
    [Fact]
    public void SettersAndGettersTest_ShouldPass_WhenPropertiesAreValid()
    {
        // Arrange 
        string email = "login@email.com";
        string password = "123456";

        Login login = new();

        // Act
        login.Email = email;
        login.Password = password;

        // Assert
        Assert.Equal(email, login.Email);
        Assert.Equal(password, login.Password);
    }
}