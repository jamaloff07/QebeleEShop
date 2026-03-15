using MediatR;
using QebeleEShop.Application.CQRS.Products.Query.Requset;
using QebeleEShop.Application.CQRS.Products.Query.Response;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Repository.Common;

namespace QebeleEShop.Application.CQRS.Products.Handler.QueryHandler;

class GetAllProductQueryHandler : IRequestHandler<GetAllProductQueryRequest, Pagination<GetAllProductQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllProductQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pagination<GetAllProductQueryResponse>> Handle(GetAllProductQueryRequest request, CancellationToken cancellationToken)
    {
        var products = _unitOfWork.ProductRepository.GetAll();
        var totalCount = products.Count();
        var paginatedProducts = products.Skip((request.Page - 1) * request.Limit).Take(request.Limit).ToList();
        var response = paginatedProducts.Select(c => new GetAllProductQueryResponse
        {
            Id = c.Id,
            Name = c.Name,
            Price = c.Price,
        }).ToList();
        return new Pagination<GetAllProductQueryResponse>(response, totalCount, request.Page, request.Limit);
    }
}