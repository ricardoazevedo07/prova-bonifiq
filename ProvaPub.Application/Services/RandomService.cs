using ProvaPub.Application.Interfaces;
using ProvaPub.Domain.Entities;

namespace ProvaPub.Application.Services
{
    public class RandomService
    {
        private readonly IRandomRepository _randomRepository;
        const int max = 100;
        public RandomService(IRandomRepository randomRepository)
        {
            _randomRepository = randomRepository;
        }

        //Para consertar o bug eu utilizei a injeção de dependecia como Scoped.
        //Na minha visão não havia sentido para randomService ser singleton.
        //Trouxe a geração de numero aleatorio para dentro do GetRandom, isso evita que ele gera sempre o mesmo
        //numero todas as vezes. Como o dominio é pequeno (apenas 100 numeros) optei por consultar se o limite de numeros
        //gerados já foi atingido e se o numero já existir no banco eu gero um novo numero que tenho certeza que não consta no banco.
        //SE o dominio fosse maior (2 bilhoes de registros por exemplo) eu optaria por outra abordagem com menor consumo de memoria por parte da aplicação.
        //
        public async Task<int> GetRandom()
        {
            bool maximumLimitReached = await _randomRepository.CountAsync() == max;
            if (maximumLimitReached)
            {
                throw new InvalidOperationException("Todos os números já foram utilizados.");
            }

            var number = Random.Shared.Next(max);
            if (await CheckIfNumberAlreadyExists(number))
            {
                number = await GenerateAvailableNumber();
            }

            _randomRepository.AddAsync(new RandomNumber() { Number = number });

            return number;
        }

        private async Task<bool> CheckIfNumberAlreadyExists(int number)
        {
            return await _randomRepository.AnyAsync(a => a.Number == number);
        }
        private async Task<int> GenerateAvailableNumber()
        {
            var numbersInDatabase = await _randomRepository.GetAllNumbers();
            var available = Enumerable
                                    .Range(0, max)
                                    .Except(numbersInDatabase)
                                    .ToList();

            return available[Random.Shared.Next(available.Count)];
        }

    }
}