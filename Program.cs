using System;

namespace TheConsoleLottery
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int wallet = 500;

            while (true)
            {
                var tickets = GetTickets(ref wallet);
                var winningNumbers = CreateWinningNumbers();
                var winningTickets = CheckResult(tickets, winningNumbers);

                if (winningTickets > 0)
                {
                    wallet += winningTickets * 50;
                    Console.WriteLine($"Grattis, du vann {winningTickets} gånger!");
                }

                Console.WriteLine($"Du har {wallet} kronor!");

                Console.WriteLine("Vill du köra igen? (y/n)");
                var response = Console.ReadKey();

                if (response.KeyChar == 'n' || response.KeyChar == 'N')
                {
                    break;
                }

                Console.Clear();
            }
        }

        public static int[] GetTickets(ref int wallet)
        {
            var tickets = new List<int>();

            Console.WriteLine("Välj några nummer mellan 1-50. Skriv 'exit' för att avsluta.");
            while (true)
            {
                string response = Console.ReadLine().ToLower().Trim();

                if (response == "exit")
                {
                    break;
                }

                if (int.TryParse(response, out var parseRespons)) //Kolla om det är en siffra
                {
                    if (parseRespons > 0 && parseRespons < 51) //Kolla om det är mellan 1-50
                    {
                        if (tickets.Contains(parseRespons)) //Kolla om det är en dublett
                        {
                            Console.WriteLine("Du har redan skrivit detta nummer!");
                        }
                        else
                        {
                            if (wallet >= 10)
                            {
                                wallet -= 10;
                                tickets.Add(parseRespons);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Numret måste vara mellan 1-50!");
                    }

                }
                else
                {
                    Console.WriteLine("Du får bara skriva in nummer mellan 1-50!");
                }
            }

            return tickets.ToArray();
        }

        public static int[] CreateWinningNumbers()
        {
            var random = new Random(5);
            var winningNumbers = new int[3];

            for (int i = 0; i < 3; i++)
            {
                winningNumbers[i] = random.Next(1, 51);
            }

            return winningNumbers;
        }

        public static int CheckResult(int[] tickets, int[] winningNumbers)
        {
            var winningTickets = 0;

            foreach (var ticket in tickets)
            {
                foreach (var number in winningNumbers)
                {
                    if (ticket == number)
                    {
                        winningTickets++;
                    }
                }
            }

            return winningTickets;
        }
    }
}
