using System.Linq.Expressions;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Interfaces
{
    public interface IRandomRepository
    {
        Task AddAsync(RandomNumber randomNumber);
        Task<bool> AnyAsync(Expression<Func<RandomNumber, bool>> predicate);
        Task<int> CountAsync();
        Task<IEnumerable<int>> GetAllNumbers();
    }
}
