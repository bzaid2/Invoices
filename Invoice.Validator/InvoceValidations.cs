using FluentValidation;

namespace Invoice.Validator
{
    public class InvoceValidations : AbstractValidator<Entities.Models.Invoice>
    {
        public InvoceValidations()
        {
            RuleFor(i => i.Total)
                .GreaterThan(0)
                .WithMessage("Total amount must be greater than zero.");
        }
    }
}
