using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reinteraface
{
    internal interface IBankAccount
    {
        void depoist(decimal amount);
        void Withdraw(decimal amount);
        decimal getbalance(); 
    }
    public class SavingsAccount : IBankAccount
    {
        private decimal balance;

        public void depoist(decimal amount)
        {
            balance += amount;
        }

        public decimal getbalance()
        {
            return balance;
        }

        public void Withdraw(decimal amount)
        {
            balance -= amount;
        }
    }
}
