using ProvaPub.Application.DTOs;
using ProvaPub.Application.Extensions;
using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;
using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentResolver _paymentResolver;

        public OrderService(IOrderRepository orderRepository, IPaymentResolver paymentResolver)
        {
            _orderRepository = orderRepository;
            _paymentResolver = paymentResolver;
        }

        public async Task<OrderDto> PayOrder(string paymentMethod, decimal paymentValue, int customerId)
        {
            //if (paymentMethod == "pix")
            //{
            //    //Faz pagamento...
            //}
            //else if (paymentMethod == "creditcard")
            //{
            //    //Faz pagamento...
            //}
            //else if (paymentMethod == "paypal")
            //{
            //    //Faz pagamento...
            //}
            var metod = _paymentResolver.Resolve(paymentMethod);
            metod.Pay(paymentValue, customerId);
            return await InsertOrder(new Order() //Retorna o pedido para o controller
            {
                Value = paymentValue,
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow
            });


        }

        public async Task<OrderDto> InsertOrder(Order order)
        {
            //Insere pedido no banco de dados
            return (await _orderRepository.AddAsync(order)).ToDto();
        }
    }
}
