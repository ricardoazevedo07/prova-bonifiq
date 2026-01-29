using Microsoft.EntityFrameworkCore;
using ProvaPub.Application.DTOs;
using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;
using ProvaPub.Infra.Data.Context;
using ProvaPub.Infra.Data.Extensions;

namespace ProvaPub.Infra.Data.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly TestDbContext _ctx;
        public CustomerRepository(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<Customer> FindAsync(int customerId)
        {
            return await _ctx.Customers.FindAsync(customerId);
        }

        public async Task<bool> HaveBoughtBefore(int customerId)
        {
            return await _ctx.Orders.AnyAsync(c => c.CustomerId == customerId);
        }

        public async Task<PaginatedList<Customer>> ToPaginatedAsync(int page, int pageSize)
        {
            return await _ctx.Customers.OrderBy(o => o.Id).ToPaginatedAsync(page, pageSize);
        }
    }
}
