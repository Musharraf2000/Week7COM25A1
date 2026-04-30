using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week7COM25A1
{
    internal class CreditCardPayment : Payment
    {
        public CreditCardPayment(decimal amount) : base(amount)
        {
        }

        public override decimal CalculateFinalAmount()
        {
            return Amount + (Amount * 0.02m); 
        }
    }
}
