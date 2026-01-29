using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;
using ProvaPub.Infra.Data.Context;

namespace ProvaPub.Infra.Data.Repositories
{
    public class RandomRepository : IRandomRepository
    {
        private readonly TestDbContext _ctx;
        public RandomRepository(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task AddAsync(RandomNumber randomNumber)
        {
            await _ctx.Numbers.AddAsync(randomNumber);
            await _ctx.SaveChangesAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<RandomNumber, bool>> predicate)
        {
            return await _ctx.Numbers.AnyAsync(predicate);
        }

        public async Task<int> CountAsync()
        {
            return await _ctx.Numbers.CountAsync();
        }

        public async Task<IEnumerable<int>> GetAllNumbers()
        {
            return await _ctx.Numbers.Select(s => s.Number).ToListAsync();
        }
    }
}
