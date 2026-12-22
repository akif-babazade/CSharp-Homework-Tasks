using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceStaticExtension
{
    abstract class Card
    {
        private const int CardNumberLength = 16;

        private string _cardNumber = "";

        public int Id { get; set; }
        public decimal Balance { get; set; }
        public decimal Bonus { get; set; }
        public string CardNumber
        {
            get { return _cardNumber; }
            set
            {
                if (value == null || value.Length != CardNumberLength)
                {
                    throw new ArgumentException("Card number must be 16 digits long.");
                }

                foreach (char c in value)
                {
                    if (c < '0' || c > '9')
                    {
                        throw new ArgumentException("Card number must contain only digits.");
                    }
                }
                _cardNumber = value;
            }
        }
        public abstract bool Withdraw(decimal amount);
    }
}
