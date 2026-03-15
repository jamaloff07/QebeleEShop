using MediatR;
using QebeleEShop.Application.CQRS.Products.Query.Response;
using QebeleEShop.Common.GlobalResponse;

namespace QebeleEShop.Application.CQRS.Products.Query.Requset;

public class GetAllProductQueryRequest : IRequest<Pagination<GetAllProductQueryResponse>>
{
    public int Limit { get; set; } = 15;
    public int Page { get; set; } = 1;
}
