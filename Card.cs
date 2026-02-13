using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
public enum Suits{
    Diamond, Clubs, Spades, Hearts
}
public enum CardValue{ 
	One,Two, Three, Four, Five,Six,Seven,Eight,Nine,Ten, Jack, Queen,King
}
namespace BlackJack
{
    public class Card
    {
        

        private string suit;

		public string Suit
		{
			get { return suit; }
			set { suit = value; }
		}
		private string cardValue;

		public string Value
		{
			get { return cardValue; }
			set { cardValue = value; }
		}

        public Card(string suit,string cardValue)
		{
			Suit = suit;
			this.cardValue = cardValue;
		}

		public override string ToString()
		{
			return Value + " of " + Suit;
        }


    }
}
