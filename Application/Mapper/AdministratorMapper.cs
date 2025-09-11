using Domain.Entity;
using MinimalApi.Application.DTO;

namespace Application.Mapper;

public static class AdministratorMapper
{
    public static Login FromDTO(this LoginDTO dto)
    => new Login { Email = dto.Email, Password = dto.Password };
}
