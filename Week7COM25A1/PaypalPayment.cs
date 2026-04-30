using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week7COM25A1
{
    internal class PaypalPayment : Payment
    {
        public PaypalPayment(decimal amount) : base(amount)
        {
        }

        public override decimal CalculateFinalAmount()
        {
            return Amount + (Amount * 0.03m);
        }
    }
}
