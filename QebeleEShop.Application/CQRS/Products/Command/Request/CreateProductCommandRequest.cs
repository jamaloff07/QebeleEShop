using MediatR;
using QebeleEShop.Application.CQRS.Products.Command.Response;
using QebeleEShop.Common.GlobalResponse;

namespace QebeleEShop.Application.CQRS.Products.Command.Request;

public class CreateProductCommandRequest : IRequest<ResponseModel<CreateProductCommandResponse>>
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int CategoryId { get; set; }

}

