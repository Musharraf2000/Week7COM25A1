using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week7COM25A1
{
    internal abstract class Payment
    {
        private decimal amount;

        protected Payment(decimal amount)
        {
            this.amount = amount;
        }

        public decimal Amount { get => amount; set => amount = value; }

        public abstract decimal CalculateFinalAmount();
    }
}
