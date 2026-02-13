using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack
{
    public class Player
    {

        
        public List<Card> hand = new List<Card>();
        private int handValue;
        private bool busted = false;

        public int HandValue
        {
            get { return handValue; }
            set { handValue = value; }
        }

        public void BeginningDraw()
        {
            hand.Add(CardDeck.Instance.DrawCard());
            hand.Add(CardDeck.Instance.DrawCard());
            PrintHand();
        }
        public bool Hit()
        {
            Card gottenCard = CardDeck.Instance.DrawCard();
            Console.WriteLine("drew " + gottenCard + ".");
            hand.Add(gottenCard);

            PrintHand();
            if (HandCalculator.CalculateHandValue(hand) > 21)
            {
                busted = true;
                Stand();
            }
            return busted;
        }
        public void Stand()
        {
            CalculateHandValue();//i want stand to return the players hand value so i can compare it to the dealers hand value and determine the winner
        }
        private void PrintHand()
        {
            Console.WriteLine("Players Hand:");
            foreach (Card card in hand)
            {
                Console.Write(card.ToString() + ", ");
            }
            Console.WriteLine();
        }
        public void CalculateHandValue()
        {
            HandValue = HandCalculator.CalculateHandValue(hand);
        }
    }
}
