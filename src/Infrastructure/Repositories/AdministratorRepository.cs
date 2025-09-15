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
    public async Task<Administrator?> AddAdministratorAsync(Administrator administrator)
    {
        await context.Administrators.AddAsync(administrator);
        var isAdded = await context.SaveChangesAsync() > 0;

        if (!isAdded)
            return null;

        return administrator;
    }

    public async Task<Administrator?> GetAdministratorByIdAsync(Guid id)
    => await context.Administrators.FirstOrDefaultAsync(a=>a.Id == id);
    

    public async Task<IEnumerable<Administrator>> GetAdministratorsAsync(int page, int pageSize)
    {
        var query = context.Administrators.AsQueryable();

        return await query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();
    }

    public async Task<Administrator?> LoginAsync(Login login)
    {
        return await context.Administrators
            .FirstOrDefaultAsync(a => a.Email == login.Email && a.Password == login.Password);
    }
}
