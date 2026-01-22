using FluentValidation;
using Invoice.Entities.Models;

namespace Invoice.Validator
{
    public class PersonValidations : AbstractValidator<Person>
    {
        public PersonValidations()
        {
            RuleFor(p => p.MiddleName)
                .NotNull()
                .NotEmpty()
                .MinimumLength(3)
                .WithMessage("Middle name is required.");

            RuleFor(p => p.LastName)
                .NotNull()
                .NotEmpty()
                .MinimumLength(3)
                .WithMessage("Last name is required.");

            RuleFor(p => p.Identification)
                .NotNull()
                .NotEmpty()
                .MinimumLength(5)
                .WithMessage("URL Identification is required.");

            RuleFor(p => p.Name)
                .NotNull()
                .NotEmpty()
                .MinimumLength(3)
                .WithMessage("Name is required.");
        }
    }
}
