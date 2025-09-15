using Xunit;
using Moq;
using MinimalApi.Application.Services;
using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;
using MinimalApi.Domain.RepositoriesContract;

namespace MinimalApi.Test.ServiceTest;

public class AdministratorServiceUnitTests
{
    private readonly Mock<IAdministratorRepository> _mockRepo;

    public AdministratorServiceUnitTests()
    {
        _mockRepo = new Mock<IAdministratorRepository>();
    }
    
    [Fact]
    public async Task AddAdministratorAsync_ShouldCallRepository_AndReturnEntity()
    {
        // Arrange
        var id = Guid.NewGuid();
        var email = "email@test.com";
        var password = "123456";
        var role = "adm";
        var dto = new AdministratorDTO { Email = email, Password = password, Role = role };
        var expected = new Administrator { Id = id, Password = password, Email = email, Role = role };

        
        _mockRepo.Setup(r => r.AddAdministratorAsync(It.IsAny<Administrator>()))
                .ReturnsAsync(expected);

        var service = new AdministratorService(_mockRepo.Object);

        // Act
        var result = await service.AddAdministratorAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected.Email, result!.Email);
        _mockRepo.Verify(r => r.AddAdministratorAsync(It.IsAny<Administrator>()), Times.Once);
    }

    [Fact]
    public async Task GetAdministratorsAsync_ShouldReturnList()
    {
        // Arrange
        var expected = new List<Administrator>
        {
            new Administrator { Id = Guid.NewGuid(), Email = "a1@test.com" },
            new Administrator { Id = Guid.NewGuid(), Email = "a2@test.com" }
        };

        
        _mockRepo.Setup(r => r.GetAdministratorsAsync(1, 10))
                .ReturnsAsync(expected);

        var service = new AdministratorService(_mockRepo.Object);

        // Act
        var result = await service.GetAdministratorsAsync(1, 10);

        // Assert
        Assert.Collection
        (
            result,
            item => Assert.Equal(item.Email, expected[0].Email),
            item => Assert.Equal(item.Email, expected[1].Email)
        );
    }

    [Fact]
    public async Task GetAdministratorByIdAsync_ShouldReturnEntity()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Administrator { Id = id, Email = "daniel@test.com" };

        
        _mockRepo.Setup(r => r.GetAdministratorByIdAsync(id))
                .ReturnsAsync(expected);

        var service = new AdministratorService(_mockRepo.Object);

        // Act
        var result = await service.GetAdministratorByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result!.Id);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnAdministrator_WhenValidCredentials()
    {
        // Arrange
        var dto = new LoginDTO { Email = "daniel@test.com", Password = "1234" };
        var expected = new Administrator { Id = Guid.NewGuid(), Email = dto.Email };

        
        _mockRepo.Setup(r => r.LoginAsync(It.IsAny<Login>()))
                .ReturnsAsync(expected);

        var service = new AdministratorService(_mockRepo.Object);

        // Act
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Email, result!.Email);
    }
}
