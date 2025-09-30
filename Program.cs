namespace BlackJack2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till Blackjack!");
            Random random = new Random();

            int playerTotal = random.Next(2, 12) + random.Next(2, 12); //Ger mig 2 kort i starten!
            int dealerTotal = random.Next(2, 12) + random.Next(2, 12); 

            Console.WriteLine("Ditt start kort: " + playerTotal);
            Console.WriteLine("Dealern visar: " + dealerTotal);

            
            while (true)
            {
                Console.Write("Vill du ta mer kort (f) eller stanna (s)? "); //f = fler kort, s = stanna
                string choice = Console.ReadLine()!.ToLower(); //Gör inputen till små bokstäver men kan även skriva med stora bokstäver

                if (choice == "f")
                {
                    int newCard = random.Next(2, 12); 
                    playerTotal += newCard;
                    Console.WriteLine("Du drog upp: " + newCard + " (total: " + playerTotal + ")");

                    if (playerTotal > 21)
                    {
                        Console.WriteLine("Du Förlorar! Dealern vinner.");
                        return;
                    }
                }
                else if (choice == "s") //stanna
                {
                    break;
                }
            }

            
            while (dealerTotal < 17)
            {
                int newCard = random.Next(2, 12);
                dealerTotal += newCard;
                Console.WriteLine("Dealern drar upp: " + newCard + " (total: " + dealerTotal + ")");
            }

            
            Console.WriteLine("Din total: " + playerTotal);
            Console.WriteLine("Dealerns total: " + dealerTotal);

            if (dealerTotal > 21 || playerTotal > dealerTotal)
            {
                Console.WriteLine("Du vann!");
            }
            else if (playerTotal == dealerTotal)
            {
                Console.WriteLine("Oavgjort!");
            }
            else
            {
                Console.WriteLine("Dealern vann!");
            }
        }
    }
}
