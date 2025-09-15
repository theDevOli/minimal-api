using MinimalApi.Application.DTO;
using MinimalApi.Domain.ModelViews;

namespace MinimalApi.Application.Validator;

public static class AdministratorValidatorExtension
{
    public static ErrorMessages GetError(this AdministratorDTO dto)
    {
        var error = new ErrorMessages();

        if (string.IsNullOrEmpty(dto.Email))
            error.AddError("Email cannot be either empty nor null!");

        if (string.IsNullOrEmpty(dto.Password))
            error.AddError("Password cannot be either empty nor null!");

        return error;
    }
}
