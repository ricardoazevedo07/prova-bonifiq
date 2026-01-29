using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Infra.Data.Payments
{
    public class CreditCardPayment : IPaymentStrategy
    {
        public string Method => "creditcard";

        public async Task Pay(decimal value, int customerId)
        {
            Console.WriteLine($"Pago com cartão de credito valor: {value} cliente: {customerId}");
        }
    }
}
