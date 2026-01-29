using ProvaPub.Application.DTOs;
using ProvaPub.Application.Extensions;
using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Services
{
    public class ProductService
    {
        //TestDbContext _ctx;
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            //_ctx = ctx;
            _productRepository = productRepository;
        }

        public async Task<PaginatedList<ProductDto>> ListProducts(int page, int pageSize)
        {    
            return (await _productRepository.ToPaginatedAsync(page, pageSize)).Map(c => c.ToDto());
            
        }

    }
}
