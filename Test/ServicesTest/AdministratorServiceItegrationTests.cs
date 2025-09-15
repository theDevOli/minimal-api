
using Xunit;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Infrastructure.Db;
using MinimalApi.Infrastructure.Repositories;
using MinimalApi.Application.Services;
using MinimalApi.Application.DTO;

namespace MinimalApi.Test.ServiceTest;

public class AdministratorServiceIntegrationTests
{
    private static AdministratorService CreateService()
    {
        var options = new DbContextOptionsBuilder<Context>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new Context(options);
        var repo = new AdministratorRepository(context);
        return new AdministratorService(repo);
    }

    [Fact]
    public async Task AddAdministratorAsync_ShouldPersist()
    {
        var service = CreateService();
        var dto = new AdministratorDTO { Email = "test@test.com", Password = "123456", Role = "adm" };

        var admin = await service.AddAdministratorAsync(dto);
        var list = await service.GetAdministratorsAsync(1, 10);

        Assert.NotNull(admin);
        Assert.Single(list);
    }

    [Fact]
    public async Task GetAdministratorsAsync_ShouldReturnMultiple()
    {
        List<AdministratorDTO> dtos = new()
        {
            new(){ Email = "a1@test.com" ,Password="123456",Role="adm"},
            new(){ Email = "a2@test.com" ,Password="123456",Role="adm"}
        };
        var service = CreateService();

        await service.AddAdministratorAsync(dtos[0]);
        await service.AddAdministratorAsync(dtos[1]);

        var expectedList = await service.GetAdministratorsAsync(1, 10);

        Assert.Collection
        (
            expectedList,
            item => Assert.Equal(item.Email, dtos[0].Email),
            item => Assert.Equal(item.Email, dtos[1].Email)
        );
    }

    [Fact]
    public async Task GetAdministratorByIdAsync_ShouldReturnCorrectEntity()
    {
        var service = CreateService();
        var dto = new AdministratorDTO { Password = "123456", Email = "email@test.com", Role = "adm" };

        var admin = await service.AddAdministratorAsync(dto);
        var found = await service.GetAdministratorByIdAsync(admin!.Id);

        Assert.NotNull(found);
        Assert.Equal(admin!.Id, found!.Id);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnAdministrator_WhenCredentialsMatch()
    {
        var service = CreateService();
        var dto = new AdministratorDTO { Password = "123456", Email = "email@test.com", Role = "adm" };
        var admin = await service.AddAdministratorAsync(dto);

        var login = new LoginDTO { Email = "email@test.com", Password = "123456" };
        var result = await service.LoginAsync(login);

        Assert.NotNull(result);
        Assert.Equal(admin!.Email, result!.Email);
    }
}
