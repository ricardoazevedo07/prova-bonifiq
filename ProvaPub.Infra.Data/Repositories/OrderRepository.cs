using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Application.DTOs;
using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;
using ProvaPub.Infra.Data.Context;

namespace ProvaPub.Infra.Data.Repositories
{
    public class OrderRepository: IOrderRepository
    {
        private readonly TestDbContext _ctx;
        public OrderRepository(TestDbContext ctx)
        {
                _ctx=ctx;
        }

        public async Task<Order> AddAsync(Order order)
        {
            var entity= ( await _ctx.Orders.AddAsync(order)).Entity;
            await _ctx.SaveChangesAsync();
            return entity;
           
        }

        public async Task<int> OrdersInThisMonth(int customerId)
        {
            var baseDate = DateTime.UtcNow.AddMonths(-1);
            var ordersInThisMonth = await _ctx.Orders.CountAsync(s => s.CustomerId == customerId && s.OrderDate >= baseDate);
            return ordersInThisMonth;
        }
    }
}
