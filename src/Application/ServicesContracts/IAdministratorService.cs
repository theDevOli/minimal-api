using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;

namespace MinimalApi.Application.ServicesContracts;

public interface IAdministratorService
{
    Task<Administrator?> LoginAsync(LoginDTO loginDto);
    Task<Administrator?> AddAdministratorAsync(AdministratorDTO administratorDTO);
    Task<IEnumerable<Administrator>> GetAdministratorsAsync(int page, int pageSize);
    Task<Administrator?> GetAdministratorByIdAsync(Guid id);
}
