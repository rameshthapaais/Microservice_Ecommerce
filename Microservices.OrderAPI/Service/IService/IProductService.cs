


using Microservices.OrderAPI.Models.Dto;

namespace Microservices.ShoppingCartAPI.Service.IService
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
