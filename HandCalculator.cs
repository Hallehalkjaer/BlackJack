using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack
{
    public static class HandCalculator
    {
        
        
        public static int CalculateHandValue(List<Card> hand)
        {
            int handValue = 0;
            List<bool> hasAce = new List<bool>();
            foreach (var card in hand)
            {
                int cardIndex = CardDeck.Instance.cardNumbers.IndexOf(card.Value);
                if (card.Value == "A")
                {
                    hasAce.Add(true);
                }

                if (cardIndex <= 10 && cardIndex != 0)
                {
                    handValue += CardDeck.Instance.cardNumbers.IndexOf(card.Value) + 1;
                }
                switch (cardIndex)
                {
                    case 11:
                        handValue += 10;
                        break;
                    case 12:
                        handValue += 10;
                        break;
                    case 13:
                        handValue += 10;
                        break;
                    default:
                        break;
                }
            }
            if (hasAce.Count > 0 && handValue + 10 * hasAce.Count <= 21)
            {
                handValue += 10;
            }
            else if (hasAce.Count > 0)
            {
                handValue += 1;
            }
            return handValue;
        }
    }
}
