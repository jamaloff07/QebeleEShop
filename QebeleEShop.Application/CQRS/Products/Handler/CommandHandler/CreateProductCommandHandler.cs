using MediatR;
using QebeleEShop.Application.CQRS.Products.Command.Request;
using QebeleEShop.Application.CQRS.Products.Command.Response;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Domain.Entities;
using QebeleEShop.Repository.Common;

namespace QebeleEShop.Application.CQRS.Products.Handler.CommandHandler;

class CreateProductCommandHandler : IRequestHandler<CreateProductCommandRequest, ResponseModel<CreateProductCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<CreateProductCommandResponse>> Handle(CreateProductCommandRequest request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            CategoryId = request.CategoryId,
            CreatedDate = DateTime.UtcNow
        };
        await _unitOfWork.ProductRepository.AddAsync(product);
        await _unitOfWork.Save();
        var response = new CreateProductCommandResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
        };
        return new ResponseModel<CreateProductCommandResponse>(response);

    }
}
