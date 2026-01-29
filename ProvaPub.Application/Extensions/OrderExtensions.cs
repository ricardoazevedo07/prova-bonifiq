using ProvaPub.Application.DTOs;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Extensions
{
    public static class OrderExtensions
    {
        public static OrderDto ToDto(this Order entity)
        {
            if(entity == null) { return new OrderDto(); }
            var brazilTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
            var orderDateBrasil = TimeZoneInfo.ConvertTimeFromUtc(entity.OrderDate, brazilTimeZone);

            return new OrderDto { Id = entity.Id, Customer = entity.Customer.ToDto(), CustomerId = entity.CustomerId, OrderDate = orderDateBrasil, Value = entity.Value };
        }

        public static ICollection<OrderDto> ToDto(this ICollection<Order> entities)
        {
            if (entities == null)
            {
                return new List<OrderDto>();
            }
            return entities.Select(s => s.ToDto()).ToList();
        }

        public static Order ToEntity(this OrderDto dto)
        {
            return new Order { Id = dto.Id, Customer = dto.Customer.ToEntity(), CustomerId = dto.CustomerId, OrderDate = dto.OrderDate, Value = dto.Value };
        }

        public static ICollection<Order> ToEntity(this ICollection<OrderDto> dtos)
        {
            return dtos.Select(s => s.ToEntity()).ToList();
        }
    }
}
