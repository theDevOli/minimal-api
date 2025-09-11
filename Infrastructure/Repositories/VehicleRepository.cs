using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entity;
using MinimalApi.Domain.RepositoriesContract;
using MinimalApi.Infrastructure.Db;

namespace MinimalApi.Infrastructure.Repositories;

public class VehicleRepository
(
    Context context
) : IVehicleRepository
{
    public async Task<Vehicle?> AddVehicleAsync(Vehicle vehicle)
    {
        await context.Vehicles.AddAsync(vehicle);

        bool isAdded = await context.SaveChangesAsync() > 0;
        if (!isAdded)
            return null;

        return vehicle;
    }

    public async Task<bool> DeleteVehicleAsync(Vehicle vehicle)
    {
        context.Vehicles.Remove(vehicle);

        return await context.SaveChangesAsync() > 0;
    }

    public async Task<Vehicle?> GetVehicleByIdAsync(Guid id)
    => await context.Vehicles.FirstOrDefaultAsync(v => v.Id == id);

    public async Task<IEnumerable<Vehicle>> GetVehiclesAsync
    (int page = 1, int pageItems = 10, string? name = null, string? brand = null)
    {
        var query = context.Vehicles.AsQueryable();

        if (!string.IsNullOrEmpty(name))
            query = query
                .Where(v => v.Name.Contains(name, StringComparison.CurrentCultureIgnoreCase));

        if (!string.IsNullOrEmpty(brand))
            query = query
                .Where(v => v.Brand.Contains(brand, StringComparison.CurrentCultureIgnoreCase));

        query = query
                    .Skip((page - 1) * pageItems)
                    .Take(pageItems);

        return await query.ToListAsync();
    }

    public async Task<Vehicle> UpdateVehicleAsync(Vehicle vehicle)
    {
        context.Vehicles.Update(vehicle);

        await context.SaveChangesAsync();
        
        return vehicle;
    }
}
