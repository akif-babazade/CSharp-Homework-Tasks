using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceStaticExtension
{
    interface ICardService
    {
        void AddCard(Card card);

        Card? GetCardByNumber(string cardNumber);
    }
}
