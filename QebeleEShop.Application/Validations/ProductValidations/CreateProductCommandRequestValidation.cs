using FluentValidation;
using QebeleEShop.Application.CQRS.Products.Command.Request;

namespace QebeleEShop.Application.Validations.ProductValidations;

public class CreateProductCommandRequestValidation : AbstractValidator<CreateProductCommandRequest>
{
    public CreateProductCommandRequestValidation()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Product adı boş olamaz")
            .MinimumLength(3).WithMessage("Product adı en az 3 karakter olmalıdır")
            .MaximumLength(50).WithMessage("Product adı en fazla 50 karakter olmalıdır");
        RuleFor(request => request.Price)
            .NotEmpty().WithMessage("Price bos ola bilmez")
            .GreaterThan(0).WithMessage("Price 0 ve ya menfi ola bilmez!");
        RuleFor(request => request.CategoryId)
            .NotEmpty().WithMessage("Category Id Bos ola bilmez")
            .GreaterThan(-1).WithMessage("Id 0 dan baslayir");
    }
}
