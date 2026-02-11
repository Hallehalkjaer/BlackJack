using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack
{
    public class Dealer
    {
        public List<Card> hand = new List<Card>();
        public void Hit()
        {
            hand.Add(CardDeck.Instance.DrawCard());
        }
        public void Play()
        {
            if (CalculateHandValue() < 17)
            {
                Hit();
            }
            else
            {
                Stand();
            }
        }

        private void Stand()
        {
            throw new NotImplementedException();
        }

        private int CalculateHandValue()
        {
            return HandCalculator.CalculateHandValue(hand);
        } 
    }
}
