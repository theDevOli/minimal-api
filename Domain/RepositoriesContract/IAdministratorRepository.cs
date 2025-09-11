using Domain.Entity;
using MinimalApi.Domain.Entity;

namespace MinimalApi.Domain.RepositoriesContract;

public interface IAdministratorRepository
{
    Task<Administrator?> LoginAsync(Login login);
}
