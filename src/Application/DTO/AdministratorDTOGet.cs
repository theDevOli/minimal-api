namespace MinimalApi.Application.DTO;

public class AdministratorDTOGet
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string Role { get; set; } = default!;
}
