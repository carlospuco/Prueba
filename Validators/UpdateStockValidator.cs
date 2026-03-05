using FluentValidation;
using ProductService.Models.Requests;

namespace ProductService.Validators;

public class UpdateStockValidator : AbstractValidator<UpdateStockRequest>
{
    public UpdateStockValidator()
    {
        RuleFor(x => x.Delta)
            .NotEqual(0).WithMessage("Delta cannot be zero.");
    }
}
