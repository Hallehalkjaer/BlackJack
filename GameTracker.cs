using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack
{
    public class GameTracker
    {
        private Player Player1;
        private Dealer Dealer;
        private CardDeck Deck;
        private string PlayerCommand;
        public GameTracker() {
            SetupGame();
        }

        private void SetupGame()
        {
            Player1 = new Player();
            Dealer = new Dealer();
            Deck = CardDeck.Instance;
            Deal();
            StartPlayerTurn();
        }

        private void StartPlayerTurn()
        {
            PlayerCommand = Console.ReadLine();
            if (PlayerCommand != null && PlayerCommand == "Hit")
            {
                Player1.Hit();
            }
            if (PlayerCommand != null && PlayerCommand == "Stand")
            {
                StartDealerTurn();
            }
        }
        private void StartDealerTurn()
        {
            Dealer.Play();
        }

        private void Deal()
        {
            for (int i = 0; i < 2; i++)
            {
                Player1.Hit();
                Dealer.Hit();
            }
            Console.WriteLine("Dealer Has:  ",Dealer.hand[1]);
            Console.WriteLine("Player Has:  " + Player1.hand[0] + " and " + Player1.hand[1]);
        }
    }
}
