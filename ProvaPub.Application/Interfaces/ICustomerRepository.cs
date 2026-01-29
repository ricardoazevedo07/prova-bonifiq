using ProvaPub.Application.DTOs;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer> FindAsync(int customerId);
        Task<bool> HaveBoughtBefore(int customerId);
        Task<PaginatedList<Customer>> ToPaginatedAsync(int page, int pageSize);
    }
}
