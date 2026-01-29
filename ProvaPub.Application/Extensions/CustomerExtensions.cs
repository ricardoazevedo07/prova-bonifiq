using ProvaPub.Application.DTOs;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Extensions
{
    public static class CustomerExtensions
    {
        public static CustomerDto ToDto(this Customer entity)
        {
            if(entity == null)
            {
                return new CustomerDto();
            }
            return new CustomerDto { Id = entity.Id, Name = entity.Name, Orders = entity.Orders.ToDto() };
        }

        public static ICollection<CustomerDto> ToDto(this ICollection<Customer> entities)
        {
            if (entities == null) { return new List<CustomerDto>(); }
            return entities.Select(s => s.ToDto()).ToList();
        }

        public static Customer ToEntity(this CustomerDto dto)
        {
            if(dto == null) { return new Customer(); }
            return new Customer { Id = dto.Id, Name = dto.Name, Orders = dto.Orders.ToEntity() };
        }

        public static ICollection<Customer> ToEntity(this ICollection<CustomerDto> Dtos)
        {
            if (Dtos == null) { return new List<Customer>(); }
            return Dtos.Select(s => s.ToEntity()).ToList();
        }

    }
}
