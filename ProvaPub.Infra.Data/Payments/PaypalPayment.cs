using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Infra.Data.Payments
{
    public class PaypalPayment : IPaymentStrategy
    {
        public string Method => "paypal";

        public async Task Pay(decimal value, int customerId)
        {
            Console.WriteLine($"Pago com paypal valor: {value} cliente: {customerId}");
        }
    }
}
