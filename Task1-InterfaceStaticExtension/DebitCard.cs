using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceStaticExtension
{
    sealed class DebitCard : Card
    {
        public override bool Withdraw(decimal amount)
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
        public override string ToString()
        {
            return $"Debit Card | Id: {Id} | Number: {this.MaskCardNumber()} | Balance: {Balance} | Bonus {Bonus}";
        }
    }
}
