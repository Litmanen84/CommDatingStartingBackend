using System.ComponentModel.DataAnnotations;

namespace CommDating.API.Middlewares;
public class MinimumAgeAttribute : ValidationAttribute
{
    private readonly int _minimumAge;

    public MinimumAgeAttribute(int minimumAge)
    {
        _minimumAge = minimumAge;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime birthdate)
        {
            var today = DateTime.Today;
            int age = today.Year - birthdate.Year;
            if (birthdate > today.AddYears(-age)) age--;

            if (age < _minimumAge)
                return new ValidationResult($"User must be at least {_minimumAge} years old.");
        }
        else
        {
            return new ValidationResult("Invalid birthdate format.");
        }

        return ValidationResult.Success;
    }
}

