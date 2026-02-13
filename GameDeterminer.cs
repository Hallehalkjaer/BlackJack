using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack
{
    public static class GameDeterminer
    {
        public static string DetermineWinner(int player1, int player2)
        {
            if (player1 > 21)
            {
                return "Dealer Wins! Player Busted.";
            }
            else if (player2 > 21)
            {
                return "Player Wins! Dealer Busted.";
            }
            else if (player1 > player2)
            {
                return "Player Wins!";
            }
            else if (player2> player1)
            {
                return "Dealer Wins!";
            }
            else
            {
                return "It's a Tie!";
            }
        }
    }
}
