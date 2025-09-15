using MinimalApi.Domain.Entity;

namespace MinimalApi.Domain.RepositoriesContract;

public interface IAdministratorRepository
{
    Task<Administrator?> LoginAsync(Login login);
    Task<Administrator?> AddAdministratorAsync(Administrator administrator);
    Task<IEnumerable<Administrator>> GetAdministratorsAsync(int page, int pageSize);
    Task<Administrator?> GetAdministratorByIdAsync(Guid id);
}
