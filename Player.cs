using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack
{
    public class Player
    {

        
        public List<Card> hand = new List<Card>();
        
        public void Hit()
        {
            hand.Add(CardDeck.Instance.DrawCard());
        }
        public void Stand()
        {
            // Logic for standing can be implemented here
        }
    }
}
