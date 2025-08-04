using AutoMapper;
using Microservices.ProductAPI.Model;
using Microservices.ProductAPI.Model.Dto;


namespace Microservices.ProdcutAPI
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<ProductDto, Product>();
                config.CreateMap<Product, ProductDto>();
            });
            return mappingConfig;
        }
    }
}
