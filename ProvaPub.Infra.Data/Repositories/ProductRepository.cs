using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProvaPub.Application.DTOs;
using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;
using ProvaPub.Infra.Data.Context;
using ProvaPub.Infra.Data.Extensions;

namespace ProvaPub.Infra.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly TestDbContext _ctx;
        public ProductRepository(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<PaginatedList<Product>> ToPaginatedAsync(int page, int pageSize)
        {
            return await _ctx.Products.OrderBy(o => o.Id).ToPaginatedAsync(page, pageSize);
        }
    }
}
