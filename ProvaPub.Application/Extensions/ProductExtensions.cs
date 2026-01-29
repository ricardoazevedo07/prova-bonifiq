using ProvaPub.Application.DTOs;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Extensions
{
    public static class ProductExtensions
    {
        public static ProductDto ToDto(this Product entity)
        {
            return new ProductDto { Id = entity.Id, Name = entity.Name };
        }

        public static ICollection<ProductDto> ToDto(this ICollection<Product> entities)
        {
            return entities.Select(s => s.ToDto()).ToList();
        }

        public static Product ToEntity(this ProductDto dto)
        {
            return new Product { Id = dto.Id, Name = dto.Name };
        }

        public static ICollection<Product> ToEntity(this ICollection<ProductDto> dtos)
        {
            return dtos.Select(s => s.ToEntity()).ToList();
        }
    }
}
