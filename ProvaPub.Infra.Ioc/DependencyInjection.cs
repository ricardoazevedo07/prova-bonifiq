using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProvaPub.Application.Abstractions;
using ProvaPub.Application.Interfaces;
using ProvaPub.Application.Services;
using ProvaPub.Domain.Interfaces;
using ProvaPub.Infra.Data;
using ProvaPub.Infra.Data.Context;
using ProvaPub.Infra.Data.Payments;
using ProvaPub.Infra.Data.Repositories;

namespace ProvaPub.Infra.Ioc
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            
            services.AddScoped<RandomService>();
            services.AddScoped<CustomerService>();
            services.AddScoped<ProductService>();
            services.AddScoped<OrderService>();

            services.AddScoped<IRandomRepository, RandomRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();

            services.AddScoped<IClock, SystemClock>();

            services.AddScoped<IPaymentStrategy, PixPayment>();
            services.AddScoped<IPaymentStrategy, CreditCardPayment>();
            services.AddScoped<IPaymentStrategy, PaypalPayment>();
            services.AddScoped<IPaymentResolver, PaymentResolver>();

            services.AddDbContext<TestDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ctx")));

            return services;
        }
    }
}
