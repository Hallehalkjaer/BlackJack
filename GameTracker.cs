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
        private bool playerBusted = false;
        private bool gameEnded = false;

        private string PlayerCommand = "";
        public GameTracker() {
            Player1 = new Player();
            Dealer = new Dealer();
            Deck = CardDeck.Instance;
            StartGame();
            while (!gameEnded) { PlayGame(); }
        }

        private void StartGame()
        {
            Deal();
            StartPlayerTurn();
        }
        private void PlayGame()
        {
            StartPlayerTurn();
        }
        private void StartPlayerTurn()
        {
            Console.WriteLine("Type \"H\" to Hit or \"S\" to Stand?");
            PlayerCommand = Console.ReadLine();
            if (PlayerCommand != null && PlayerCommand == "H")
            {
                if (Player1.Hit())
                {
                    EndGame();
                }
            }
            if (PlayerCommand != null && PlayerCommand == "S")
            {
                Player1.Stand();
                StartDealerTurn();
            }

        }
        private void StartDealerTurn()
        {
            Dealer.Play(true);
            EndGame();
        }

        private void Deal()
        {
            Player1.BeginningDraw();
            Dealer.BeginningDraw();
            Console.WriteLine("Dealer Has:  " + Dealer.hand[1].ToString());
            Console.WriteLine("Player Has:  " + Player1.hand[0].ToString() + " and " + Player1.hand[1].ToString());
        }
        public void EndGame()
        {
            Console.WriteLine(Player1.HandValue + "  To  " + Dealer.HandValue);
            Console.WriteLine( GameDeterminer.DetermineWinner(Player1.HandValue, Dealer.HandValue));
            gameEnded = true;
        }
    }
}
