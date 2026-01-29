using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Infra.Data.Payments
{
    public class PaymentResolver:IPaymentResolver
    {
        private readonly IEnumerable<IPaymentStrategy> _payments;

        public PaymentResolver(IEnumerable<IPaymentStrategy> payments)
        {
            _payments = payments;
        }

        public IPaymentStrategy Resolve(string method)
        {
            var strategy =_payments.FirstOrDefault(p => p.Method == method);

            if (strategy == null) {
                throw new ArgumentException("Método de pagamento não encontrado!");
            }
            return strategy;
        }
    }

}
