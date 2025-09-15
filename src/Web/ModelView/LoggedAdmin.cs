
namespace MinimalApi.Web.ModelView;

public class LoggedAdmin
{
    public string Email { get; set; } = default!;
    public string Role { get; set; } = default!;
    public string Token { get; set; } = default!;
}
