using Moq;
using ProvaPub.Application.Abstractions;
using ProvaPub.Application.Interfaces;
using ProvaPub.Application.Services;
using ProvaPub.Domain.Entities;

namespace TestProject
{
    public class CanPurchaseTest
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly CustomerService _service;
        private readonly Mock<IClock> _clock;
        public CanPurchaseTest()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _clock = new Mock<IClock>();

            _service = new CustomerService(
                _customerRepositoryMock.Object,
                _orderRepositoryMock.Object, 
                _clock.Object);
        }
        [Fact]
        public async Task CanPurchase_ShouldThrow_WhenCustomerIdIsInvalid()
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
                () => _service.CanPurchase(0, 50));
        }

        [Fact]
        public async Task CanPurchase_ShouldThrow_WhenValueIdIsInvalid()
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
                () => _service.CanPurchase(1, 0));
        }

        [Fact]
        public async Task CanPurchase_ShouldThrow_WhenCustomerDoesNotExist()
        {
            _customerRepositoryMock
                .Setup(r => r.FindAsync(It.IsAny<int>()))
                .ReturnsAsync((Customer)null);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CanPurchase(1, 50));
        }

        [Fact]
        public async Task CanPurchase_ShouldReturnFalse_WhenCustomerBoughtThisMonth()
        {
            _customerRepositoryMock
                .Setup(r => r.FindAsync(1))
                .ReturnsAsync(new Customer { Id = 1 });

            _orderRepositoryMock
                .Setup(r => r.OrdersInThisMonth(1))
                .ReturnsAsync(1);

            var result = await _service.CanPurchase(1, 50);

            Assert.False(result);
        }

        [Fact]
        public async Task CanPurchase_ShouldReturnFalse_WhenFirstPurchaseAboveLimit()
        {
            _customerRepositoryMock
                .Setup(r => r.FindAsync(1))
                .ReturnsAsync(new Customer { Id = 1 });

            _orderRepositoryMock
                .Setup(r => r.OrdersInThisMonth(1))
                .ReturnsAsync(0);

            _customerRepositoryMock
                .Setup(r => r.HaveBoughtBefore(1))
                .ReturnsAsync(false);

            var result = await _service.CanPurchase(1, 150);

            Assert.False(result);
        }
       

        [Theory]
        [InlineData(2024, 5, 6, 10)] // Segunda 10h
        [InlineData(2024, 5, 7, 8)]  // Terça 8h (limite inferior)
        [InlineData(2024, 5, 8, 18)] // Quarta 18h (limite superior)
        [InlineData(2024, 5, 9, 15)] // Quinta 15h
        [InlineData(2024, 5, 10, 11)] // Sexta 11h
        public async Task CanPurchase_ShouldReturnTrue_WhenBusinessHourAndWeekday(
    int year,
    int month,
    int day,
    int hour)
        {
            // Arrange
            _clock
                .Setup(c => c.UtcNow)
                .Returns(new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc));

            _customerRepositoryMock
                .Setup(r => r.FindAsync(1))
                .ReturnsAsync(new Customer { Id = 1 });

            _orderRepositoryMock
                .Setup(r => r.OrdersInThisMonth(1))
                .ReturnsAsync(0);

            _customerRepositoryMock
                .Setup(r => r.HaveBoughtBefore(1))
                .ReturnsAsync(true);

            // Act
            var result = await _service.CanPurchase(1, 50);

            // Assert
            Assert.True(result);
        }


    

    [Theory]
        [InlineData(2026, 1, 4, 10)] // Domingo 10h
        [InlineData(2026, 1, 6, 7)]  // Terça 7h (limite inferior)
        [InlineData(2026, 1, 7, 19)] // Quarta 19h (limite superior)
        [InlineData(2026, 1, 10, 15)] // Sabado 15h
     
        public async Task CanPurchase_ShouldReturnFalse_WhenOutsideBusinessHoursOrWeekend(
    int year,
    int month,
    int day,
    int hour)
        {
            // Arrange
            _clock
                .Setup(c => c.UtcNow)
                .Returns(new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc));

            _customerRepositoryMock
                .Setup(r => r.FindAsync(1))
                .ReturnsAsync(new Customer { Id = 1 });

            _orderRepositoryMock
                .Setup(r => r.OrdersInThisMonth(1))
                .ReturnsAsync(0);

            _customerRepositoryMock
                .Setup(r => r.HaveBoughtBefore(1))
                .ReturnsAsync(true);

            // Act
            var result = await _service.CanPurchase(1, 50);

            // Assert
            Assert.False(result);
        }


    }
}