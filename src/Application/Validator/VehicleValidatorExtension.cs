using MinimalApi.Domain.ModelViews;
using MinimalApi.Application.DTO;
using MinimalApi.Domain.Entity;

namespace MinimalApi.Application.Validator;

public static class VehicleValidatorExtension
{
    public static ErrorMessages GetErrors(this Vehicle vehicle)
    {
        var errors = new ErrorMessages();

        if (string.IsNullOrWhiteSpace(vehicle.Name))
            errors.AddError("Vehicle name cannot be either empty nor null!");

        if (string.IsNullOrWhiteSpace(vehicle.Brand))
            errors.AddError("Vehicle brand cannot be either empty nor null!");

        if (vehicle.Year < 1950)
            errors.AddError("Vehicle is to old. Only vehicles after 1950 are accepted!");

        return errors;
    }
    public static ErrorMessages GetErrors(this Vehicle vehicle, Guid id)
    {
        var errors = new ErrorMessages();

        if (!vehicle.Id.Equals(id))
            errors.AddError("Vehicle Id from body is different from  Vehicle Id from Route!");

        if (string.IsNullOrWhiteSpace(vehicle.Name))
            errors.AddError("Vehicle name cannot be either empty nor null!");

        if (string.IsNullOrWhiteSpace(vehicle.Brand))
            errors.AddError("Vehicle brand cannot be either empty nor null!");

        if (vehicle.Year < 1950)
            errors.AddError("Vehicle is to old. Only vehicles after 1950 are accepted!");

        return errors;
    }

    public static ErrorMessages GetErrors(this VehicleDTO vehicle)
    {
        var errors = new ErrorMessages();

        if (string.IsNullOrWhiteSpace(vehicle.Name))
            errors.AddError("Vehicle name cannot be either empty nor null!");

        if (string.IsNullOrWhiteSpace(vehicle.Brand))
            errors.AddError("Vehicle brand cannot be either empty nor null!");

        if (vehicle.Year < 1950)
            errors.AddError("Vehicle is to old. Only vehicles after 1950 are accepted!");

        return errors;
    }
}
