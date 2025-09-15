using MinimalApi.Application.Mapper;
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
    public async Task<Administrator?> AddAdministratorAsync(AdministratorDTO administratorDTO)
    {
        var administrator = administratorDTO.ToAdministrator();

        return await administratorRepository.AddAdministratorAsync(administrator);
    }

    public async Task<IEnumerable<Administrator>> GetAdministratorsAsync(int page, int pageSize)
    => await administratorRepository.GetAdministratorsAsync(page, pageSize);

    public async Task<Administrator?> GetAdministratorByIdAsync(Guid id)
    => await administratorRepository.GetAdministratorByIdAsync(id);

    public async Task<Administrator?> LoginAsync(LoginDTO dto)
    {
        var login = dto.ToLogin();
        return await administratorRepository.LoginAsync(login);
    }
}
