using ProvaPub.Application.Abstractions;
using ProvaPub.Application.DTOs;
using ProvaPub.Application.Extensions;
using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IClock _clock;

        public CustomerService(ICustomerRepository customerRepository, IOrderRepository orderRepository, IClock clock)
        {
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _clock = clock;
        }

        public async Task<PaginatedList<CustomerDto>> ListCustomers(int page, int pageSize)
        {
                      
            return (await _customerRepository.ToPaginatedAsync(page, pageSize)).Map(c => c.ToDto());
        }

        public async Task<bool> CanPurchase(int customerId, decimal purchaseValue)
        {
            if (customerId <= 0) throw new ArgumentOutOfRangeException(nameof(customerId));

            if (purchaseValue <= 0) throw new ArgumentOutOfRangeException(nameof(purchaseValue));

            //Business Rule: Non registered Customers cannot purchase
            var customer = await _customerRepository.FindAsync(customerId);
            if (customer == null) throw new InvalidOperationException($"Customer Id {customerId} does not exists");

            //Business Rule: A customer can purchase only a single time per month
            var baseDate = DateTime.UtcNow.AddMonths(-1);
            var ordersInThisMonth = await _orderRepository.OrdersInThisMonth(customerId);
            if (ordersInThisMonth > 0)
                return false;

            //Business Rule: A customer that never bought before can make a first purchase of maximum 100,00
            var haveBoughtBefore = await _customerRepository.HaveBoughtBefore(customerId);
            if (!haveBoughtBefore && purchaseValue > 100)
                return false;

            //Business Rule: A customer can purchases only during business hours and working days
            var utcNow = _clock.UtcNow;
            if (utcNow.Hour < 8 || utcNow.Hour > 18 || utcNow.DayOfWeek == DayOfWeek.Saturday || utcNow.DayOfWeek == DayOfWeek.Sunday)
                return false;


            return true;
        }

    }
}
