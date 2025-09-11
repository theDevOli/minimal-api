using Application.Mapper;
using Domain.Entity;
using MinimalApi.Application.DTO;
using MinimalApi.Application.ServicesContracts;
using MinimalApi.Domain.Entity;
using MinimalApi.Domain.RepositoriesContract;

namespace MinimalApi.Application.Services;

public class AdministratorService
(
    IAdministratorRepository administratorRepository
)
: IAdministratorService
{
    public async Task<Administrator?> LoginAsync(LoginDTO dto)
    {
        var login = dto.FromDTO();
        return await administratorRepository.LoginAsync(login);
    }
}
