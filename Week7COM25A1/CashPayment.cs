using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week7COM25A1
{
    internal class CashPayment:Payment
    {
        public CashPayment(decimal amount) : base(amount)
        {
        }
        public override decimal CalculateFinalAmount()
        {
            return Amount;
        }
    }
}
