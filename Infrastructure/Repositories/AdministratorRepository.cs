using Domain.Entity;
using MinimalApi.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entity;
using MinimalApi.Domain.RepositoriesContract;

namespace MinimalApi.Infrastructure.Repositories;

public class AdministratorRepository
(
    Context context
)
: IAdministratorRepository
{
    public async Task<Administrator?> LoginAsync(Login login)
    {
        return await context.Administrators
            .FirstOrDefaultAsync(a => a.Email == login.Email && a.Password == login.Password);
    }
}
