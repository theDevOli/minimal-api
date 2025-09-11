using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;

namespace MinimalApi.Application.ServicesContracts;

public interface IAdministratorService
{
    Task<Administrator?> LoginAsync(LoginDTO loginDto);
}
