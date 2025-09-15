using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;

namespace MinimalApi.Application.Mapper;

public static class AdministratorMapper
{
    public static Login ToLogin(this LoginDTO dto)
    => new()
    {
        Email = dto.Email,
        Password = dto.Password
    };

    public static Administrator ToAdministrator(this AdministratorDTO dto)
    => new()
    {
        Id = default,
        Email = dto.Email,
        Password = dto.Password,
        Role = dto.Role.ToString(),
    };

    public static AdministratorDTOGet ToDTO(this Administrator administrator)
    => new()
    {
        Id = administrator.Id,
        Email = administrator.Email,
        Role = administrator.Role,
    };

    public static IEnumerable<AdministratorDTOGet> ToDTO(this IEnumerable<Administrator> administrators)
    {
        foreach (var administrator in administrators)
        {
            yield return new()
            {
                Id = administrator.Id,
                Email = administrator.Email,
                Role = administrator.Role,
            };
        }
    }
}
