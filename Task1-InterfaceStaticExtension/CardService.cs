using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceStaticExtension
{
    class CardService : ICardService
    {
        private Card[] _cards = new Card[0];

        public void AddCard(Card card)
        {
            if (GetCardByNumber(card.CardNumber) != null)
            {
                Console.WriteLine("Error: card with this number already exists!");
                return;
            }

            Array.Resize(ref _cards, _cards.Length + 1);
            _cards[_cards.Length - 1] = card;
        }

        public Card? GetCardByNumber(string cardNumber)
        {
            foreach (Card card in _cards)
            {
                if (card.CardNumber == cardNumber)
                {
                    return card;
                }
            }
            return null;
        }
    }
}

