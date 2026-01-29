using ProvaPub.Application.DTOs;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Extensions
{
    public static class RandomExtensions
    {
        public static RandomNumberDto ToDto(this RandomNumber entity)
        {
            return new RandomNumberDto { Id = entity.Id, Number = entity.Number };
        }

        public static ICollection<RandomNumberDto> ToDto(this ICollection<RandomNumber> entities)
        {
            return entities.Select(s => s.ToDto()).ToList();
        }

        public static RandomNumber ToEntity(this RandomNumberDto dto)
        {
            return new RandomNumber { Id = dto.Id, Number = dto.Number };
        }

        public static ICollection<RandomNumber> ToEntity(this ICollection<RandomNumberDto> dtos)
        {
            return dtos.Select(s => s.ToEntity()).ToList();
        }
    }
}
