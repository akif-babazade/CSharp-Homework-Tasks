using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceStaticExtension
{
    sealed class CreditCard : Card
    {
        private decimal _limit;

        public decimal Limit
        {
            get { return _limit; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Limit cannot be negative.");
                }
                _limit = value;
            }
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }
            if (amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            decimal missing = amount - Balance;
            if (missing > _limit)
            {
                return false;
            }
            Balance = 0;
            _limit -= missing;
            return true;
        }
        public override string ToString()
        {
            return $"Credit Card | Id: {Id} | Number: {this.MaskCardNumber()} | Balance: {Balance} | Bonus {Bonus} | Limit: {Limit}";
        }
    }
}
