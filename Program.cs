using System;

namespace Number_Guessing_Game
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "🎯 Number Guessing Game";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==============================================");
            Console.WriteLine("🎉 Welcome from Number Guessing Game!");
            Console.WriteLine("==============================================");
            Console.ResetColor();

            Console.Write("\nWould you like to play? (yes/no): ");
            string response = Console.ReadLine().Trim().ToLower();

            while (response == "yes")
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("==============================================");
                Console.WriteLine("🎮 Choose Your Level");
                Console.WriteLine("==============================================");
                Console.ResetColor();

                Console.WriteLine("  🟢 1. Easy   → (number 1 – 10)");
                Console.WriteLine("  🟡 2. Medium → (number 1 – 50)");
                Console.WriteLine("  🔴 3. Hard   → (number 1 – 100)");
                Console.WriteLine("  ❌ 4. Exit   → Quit the game");
                Console.Write("\n👉 Enter your choice (1–4): ");

                string choice = Console.ReadLine().Trim();

                switch (choice)
                {
                    case "1":
                        StartGame("🟢 Easy", 1, 10);
                        break;
                    case "2":
                        StartGame("🟡 Medium", 1, 50);
                        break;
                    case "3":
                        StartGame("🔴 Hard", 1, 100);
                        break;
                    case "4":
                        Console.WriteLine("\n👋 Exiting the game. Thank you for playing!");
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("⚠️ Invalid choice. Please select 1, 2, 3, or 4.");
                        Console.ResetColor();
                        continue;
                }

                Console.Write("\nDo you like to play again? (yes/no): ");
                response = Console.ReadLine().Trim().ToLower();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nGoodbye! 👋 Thank you for playing Number Guessing Game!");
            Console.ResetColor();
        }

        static void StartGame(string levelName, int min, int max)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"==============================================");
            Console.WriteLine($"🎯 {levelName} Level Selected!");
            Console.WriteLine($"==============================================");
            Console.ResetColor();

            Random rand = new Random();
            int numberToGuess = rand.Next(min, max + 1);
            List<int> guesses = new List<int>();
            int attempts = 0;

            Console.WriteLine($"\nGuess a number between {min} and {max}!");
            Console.WriteLine("💡 Type '000' if you want to give up.\n");

            while (true)
            {
                Console.Write("🔢 Your guess: ");
                string input = Console.ReadLine();
                
                if (input == "000")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n😔 You gave up! The correct number is: {numberToGuess}");
                    Console.ResetColor();
                    break;
                }

                if (int.TryParse(input, out int guess))
                {
                    attempts++;
                    guesses.Add(guess);

                    if (guess < numberToGuess && guess >= min && guess <= max)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("⬆️ Too low! Try higher number.\n");
                        Console.ResetColor();
                    }
                    else if (guess > numberToGuess && guess >= min && guess <= max)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("⬇️ Too high! Try lower number.\n");
                        Console.ResetColor();
                    }
                    else if (guess == numberToGuess && guess >= min && guess <= max)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n🎉 Congratulations! You guessed right in {attempts} attempts!");
                        Console.ResetColor();

                        Console.WriteLine("🧩 Your guesses:");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(string.Join(", ", guesses));
                        Console.ResetColor();

                        Console.WriteLine("\n------------------------------------------------\n");
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"⚠️ Please guess a number within the range {min} to {max}.\n");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("⚠️ Invalid input. Please enter a valid number.\n");
                    Console.ResetColor();
                }
            }
        }
    }
}
