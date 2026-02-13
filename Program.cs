using BlackJack;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        CardDeck deck = new CardDeck();
        deck.PrintDeck();
        GameTracker tracker = new GameTracker();


    }
}