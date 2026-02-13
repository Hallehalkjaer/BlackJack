using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack
{
    public class Dealer
    {
        public List<Card> hand = new List<Card>();
        private int handValue;

        public int HandValue
        {
            get { return handValue; }
            set { handValue = value; }
        }

        public void BeginningDraw()
        {
            hand.Add(CardDeck.Instance.DrawCard());
            hand.Add(CardDeck.Instance.DrawCard());
        }
        public void Hit()
        {
            hand.Add(CardDeck.Instance.DrawCard());
            CalculateHandValue();
        }
        public void Play(bool playerStanded)
        {
            
            while (HandValue < 17)
            {
                if (playerStanded)
                {
                    Console.Write("Dealer has: "); PrintHand();
                }
                Hit();
            }
            Stand();
        }


        public void Stand()
        {
            CalculateHandValue();//i want stand to return the dealers hand value so i can compare it to the players hand value and determine the winner
        }

        private void CalculateHandValue()
        {
           HandValue = HandCalculator.CalculateHandValue(hand);
        }
        public void PrintHand()
        {
            foreach (Card card in hand)
            {
                Console.Write(card.ToString() + ", ");
            }
            Console.WriteLine("\n");
        }
    }
}
