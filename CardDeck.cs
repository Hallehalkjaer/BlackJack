using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq.Expressions;
using System.Text;

namespace BlackJack
{
    public class CardDeck
    {

        private static CardDeck instance = null;
        private static readonly object padlock = new object();
        
        public static CardDeck Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new CardDeck();
                    }
                    return instance;
                }
            }
        }



        private List<Card> readyDeck = new List<Card>();

        public List<Card> ReadyDeck
        {
            get { return readyDeck; }
            set { readyDeck = value; }
        }

        public readonly ImmutableArray<string> cardNumbers =
        ["A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K",];
        private readonly ImmutableArray<string> suits =
        ["Hearts", "Spades", "Clubs", "Diamond"];
        public CardDeck()
        {
            CreateDeck();
        }
        public void CreateDeck()
        {
            CreateCards(ReadyDeck);
            ShuffleDeck();
        }
        public void PrintDeck()
        {
            foreach (Card card in readyDeck)
            {
                Console.Write(card.Value); Console.WriteLine(card.Suit);
            }
        }
        private void CreateCards(List<Card> cards)
        {

            foreach (string card in cardNumbers)
            {
                foreach(string suit in suits) { 
                    cards.Add(new Card(suit, card));
                }
                
            }
        }
        private void ShuffleDeck()
        {
            readyDeck.Shuffle();
        }

        public Card DrawCard()
        {
            if (readyDeck.Count == 0)
            {
                throw new InvalidOperationException("No cards left in the deck.");
            }
            Card drawnCard = readyDeck[0];
            readyDeck.RemoveAt(0);
            return drawnCard;
        }

    }
}
