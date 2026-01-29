using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Infra.Data.Payments
{
    public class PixPayment : IPaymentStrategy
    {
        public string Method => "pix";

        public async Task Pay(decimal value, int customerId)
        {
            Console.WriteLine($"Pago com pix valor: {value} cliente: {customerId}");
        }
    }
}
