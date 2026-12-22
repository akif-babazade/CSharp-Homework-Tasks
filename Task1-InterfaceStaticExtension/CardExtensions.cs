using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceStaticExtension
{
    static class CardExtensions
    {
        public static string MaskCardNumber(this Card card)
        {
            string first = card.CardNumber.Substring(0, 4);
            string last = card.CardNumber.Substring(12, 4);
            return $"{first}********{last}";
        }
    }
}
