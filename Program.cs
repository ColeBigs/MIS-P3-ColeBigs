using System;
using System.IO;

// Extras
// RockPaperScissors
// LoadGame
// SaveFile
//Restore session
// More gil variance
class Program
{
    static double userGil = 50;
    static double userWin = 0;
    static double userLoss = 0;
    static string saveFile = "savefile.txt";

    static void Main()
    {
        Console.Clear();
        Console.WriteLine("Welcome to Jeff's Jolly Jackpot Land!!\n");
        Console.WriteLine("Would you like to load a previous save? (Y/N)");
        string loadChoice = Console.ReadLine()?.ToUpper();


        if (loadChoice == "Y")
        {
            LoadGameData();
        }
        else
        {
            userGil = 50;
            userWin = 0;
            userLoss = 0;
            Console.WriteLine("\nStarting a new game session!");
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Welcome to Jeff's Jolly Jackpot Land!! \n");
            Console.WriteLine("Choose your game by picking a number:");
            Console.WriteLine("1. Spin the Wheel");
            Console.WriteLine("2. Black Jack");
            Console.WriteLine("3. Rock Paper Scissors");
            Console.WriteLine("4. Save Game File");
            Console.WriteLine("5. Exit Session\n");

            string userChoice = Console.ReadLine();

            if (userChoice == "1")
            {
                SpinTheWheel.Run(ref userGil, ref userWin, ref userLoss);
            }
            else if (userChoice == "2")
            {
                BlackJack.Run(ref userGil, ref userWin, ref userLoss);
            }
            else if (userChoice == "3")
            {
                RockPaperScissors.Run(ref userGil, ref userWin, ref userLoss);
            }
            else if (userChoice == "4")
            {
                SaveGameData();
            }
            else if (userChoice == "5")
            {
                Console.WriteLine("Thanks for playing, see you soon!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid Choice. Please try again.");
            }

            if (userGil >= 300)
            {
                Console.WriteLine("\nCongratulations! Rent will be paid!");
                break;
            }

            if (userGil <= 0)
            {
                Console.WriteLine("\nUnfortunately rent will not be paid. Hope you have a backup plan.");
                break;
            }

            Console.WriteLine("\nHit any key to return to menu.");
            Console.ReadKey();
        }
    }

    static void SaveGameData()
    {
        try
        {
            using (StreamWriter sw = new StreamWriter(saveFile))
            {
                sw.WriteLine(userGil);
                sw.WriteLine(userWin);
                sw.WriteLine(userLoss);
            }
            Console.WriteLine("Game data saved successfully!");
        }
        catch
        {
            Console.WriteLine("Error saving game data.");
        }
        Console.WriteLine("Press any key to continue.");
        Console.ReadKey();
    }

    static void LoadGameData()
    {
        if (File.Exists(saveFile))
        {
            try
            {
                string[] lines = File.ReadAllLines(saveFile);
                if (lines.Length >= 3)
                {
                    userGil = double.Parse(lines[0]);
                    userWin = double.Parse(lines[1]);
                    userLoss = double.Parse(lines[2]);
                    Console.WriteLine("\nPrevious game data loaded successfully!");
                }
            }
            catch
            {
                Console.WriteLine("\nCould not load save file. Starting new session.");
                userGil = 50;
                userWin = 0;
                userLoss = 0;
            }
        }
        else
        {
            Console.WriteLine("\nNo save file found. Starting new session.");
            userGil = 50;
            userWin = 0;
            userLoss = 0;
        }
        Console.WriteLine("Press any key to continue.");
        Console.ReadKey();
    }
}
class SpinTheWheel
{
    public static void Run(ref double userGil, ref double userWin, ref double userLoss)
    {
        Random rand = new Random();
        bool playing = true;

        while (playing)
        {
            if (userGil <= 0)
            {
                Console.WriteLine("\nYou have no gil left. Game over.");
                return;
            }
            if (userGil >= 300)
            {
                Console.WriteLine("\nYou've reached 300 gil! You win!");
                return;
            }

            Console.Clear();
            Console.WriteLine("Spin The Wheel!\n");
            Console.WriteLine("1. Earn 50 gil");
            Console.WriteLine("2. Randomly gain or lose 100 gil");
            Console.WriteLine("3. Lose 25 gil");
            Console.WriteLine("4. Lose all gil");
            Console.WriteLine("5. Nothing happens\n");

            Console.WriteLine("Press S to spin, R to return to menu, E to exit game.");
            string choice = Console.ReadLine()?.ToUpper();

            if (choice == "E") break;
            else if (choice == "R") return;
            else if (choice == "S")
            {
                int spinResult = rand.Next(1, 6);
                Console.WriteLine($"\nWheel landed on {spinResult}!");

                switch (spinResult)
                {
                    case 1:
                        userGil += 50;
                        userWin++;
                        Console.WriteLine("You earned 50 gil!");
                        break;
                    case 2:
                        if (rand.Next(0, 2) == 0)
                        {
                            userGil += 100;
                            userWin++;
                            Console.WriteLine("You gained 100 gil!");
                        }
                        else
                        {
                            userGil -= 100;
                            userLoss++;
                            Console.WriteLine("You lost 100 gil!");
                        }
                        break;
                    case 3:
                        userGil -= 25;
                        userLoss++;
                        Console.WriteLine("You lost 25 gil.");
                        break;
                    case 4:
                        userGil = 0;
                        userLoss++;
                        Console.WriteLine("You lost all your gil!");
                        break;
                    default:
                        Console.WriteLine("Nothing happened.");
                        break;
                }

                if (userGil >= 300)
                {
                    Console.WriteLine("\nYou reached 300 gil! You won!");
                    return;
                }
                if (userGil <= 0)
                {
                    userGil = 0;
                    Console.WriteLine("\nYou’re out of gil! Game over.");
                    return;
                }

                Console.WriteLine($"\nGil: {userGil} | Wins: {userWin} | Losses: {userLoss}");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }

            Console.WriteLine("\nPress any key to continue.");
            Console.ReadKey();
        }
    }
}

class BlackJack
{
    public static void Run(ref double userGil, ref double userWin, ref double userLoss)
    {
        Random rand = new Random();
        bool playing = true;

        while (playing)
        {
            if (userGil <= 0)
            {
                Console.WriteLine("\nYou have no gil left. Game over.");
                return;
            }
            if (userGil >= 300)
            {
                Console.WriteLine("\nYou've reached 300 gil! You win the jackpot!");
                return;
            }

            Console.Clear();
            Console.WriteLine("Welcome to Blackjack!\n");
            Console.WriteLine("Try to get as close to 21 as possible without going over.");
            Console.WriteLine("If you beat the dealer, you win 75% of your bet!");
            Console.WriteLine("If you lose, you lose 75% of your bet!\n");

            Console.WriteLine($"Current Gil: {userGil}");
            Console.Write("Enter your bet amount (or type R to return to menu, E to exit): ");
            string betInput = Console.ReadLine()?.ToUpper();

            if (betInput == "R") return;
            if (betInput == "E") break;

            double bet;
            if (!double.TryParse(betInput, out bet) || bet <= 0)
            {
                Console.WriteLine("Invalid bet. Press any key to continue.");
                Console.ReadKey();
                continue;
            }

            if (bet > userGil)
            {
                Console.WriteLine("You cannot bet more than you have!");
                Console.ReadKey();
                continue;
            }

            int playerTotal = 0;
            int dealerTotal = 0;
            bool playerBust = false;

            Console.WriteLine("\nPress any key to draw your first card.");
            Console.ReadKey();

            // Player's turn
            while (true)
            {
                int roll = rand.Next(0, 9);
                playerTotal += roll;
                Console.WriteLine($"You drew a {roll}. Your total: {playerTotal}");

                if (playerTotal == 21)
                {
                    Console.WriteLine("BLACKJACK! You win this round!");
                    double winnings = bet * 0.75;
                    userGil += winnings;
                    userWin++;
                    goto EndRound;
                }

                if (playerTotal > 21)
                {
                    Console.WriteLine("You busted! Dealer wins.");
                    double loss = bet * 0.75;
                    userGil -= loss;
                    userLoss++;
                    playerBust = true;
                    goto EndRound;
                }

                Console.Write("Will you hit or stay? (H/S): ");
                string choice = Console.ReadLine()?.ToUpper();
                if (choice != "H") break;
            }

            // Dealer's turn
            if (!playerBust)
            {
                while (dealerTotal < 17)
                {
                    int roll = rand.Next(0, 9);
                    dealerTotal += roll;
                }

                Console.WriteLine($"\nDealer's total: {dealerTotal}");

                if (dealerTotal > 21)
                {
                    Console.WriteLine("Dealer busts! You win!");
                    double winnings = bet * 0.75;
                    userGil += winnings;
                    userWin++;
                }
                else if (dealerTotal >= playerTotal)
                {
                    Console.WriteLine("Dealer wins the round!");
                    double loss = bet * 0.75;
                    userGil -= loss;
                    userLoss++;
                }
                else
                {
                    Console.WriteLine("You win the round!");
                    double winnings = bet * 0.75;
                    userGil += winnings;
                    userWin++;
                }
            }

        EndRound:
            if (userGil >= 300)
            {
                Console.WriteLine("\nYou’ve reached 300 gil! You win!");
                return;
            }

            if (userGil <= 0)
            {
                userGil = 0;
                Console.WriteLine("\nYou’re out of gil! Game over.");
                return;
            }

            Console.WriteLine($"\nGil: {userGil} | Wins: {userWin} | Losses: {userLoss}");
            Console.WriteLine("\nPress any key to continue.");
            Console.ReadKey();
        }
    }
}

class RockPaperScissors
{
    public static void Run(ref double userGil, ref double userWin, ref double userLoss)
    {
        Random rand = new Random();
        bool playing = true;

        while (playing)
        {
            if (userGil <= 0)
            {
                Console.WriteLine("\nYou have no gil left. Game over.");
                return;
            }
            if (userGil >= 300)
            {
                Console.WriteLine("\nYou've reached 300 gil! You win the jackpot!");
                return;
            }

            Console.Clear();
            Console.WriteLine("Rock, Paper, Scissors!");
            Console.WriteLine("Press S to start, R to return to menu, E to exit game.");
            string menuChoice = Console.ReadLine()?.ToUpper();

            if (menuChoice == "E") break;
            if (menuChoice == "R") return;
            if (menuChoice != "S") continue;

            Console.WriteLine("\nChoose one: (R)ock, (P)aper, or (S)cissors");
            string playerChoice = Console.ReadLine()?.ToUpper();

            string[] options = { "R", "P", "S" };
            string systemChoice = options[rand.Next(0, 3)];

            Console.WriteLine($"\nYou threw {ConvertChoice(playerChoice)}, Computer threw {ConvertChoice(systemChoice)}.");

            if (playerChoice == systemChoice)
            {
                Console.WriteLine("It's a tie! No gil change.");
            }
            else if ((playerChoice == "R" && systemChoice == "S") ||
                     (playerChoice == "P" && systemChoice == "R") ||
                     (playerChoice == "S" && systemChoice == "P"))
            {
                Console.WriteLine("You win! +15 gil");
                userGil += 15;
                userWin++;
            }
            else
            {
                Console.WriteLine("You lose! -20 gil");
                userGil -= 20;
                userLoss++;
            }

            if (userGil >= 300)
            {
                Console.WriteLine("\nYou’ve reached 300 gil! You win the jackpot!");
                return;
            }
            if (userGil <= 0)
            {
                userGil = 0;
                Console.WriteLine("\nYou’re out of gil! Game over.");
                return;
            }

            Console.WriteLine($"\nGil: {userGil} | Wins: {userWin} | Losses: {userLoss}");
            Console.WriteLine("\nPress any key to continue.");
            Console.ReadKey();
        }
    }

    static string ConvertChoice(string c)
    {
        if (c == "R") return "Rock";
        if (c == "P") return "Paper";
        if (c == "S") return "Scissors";
        return "Unknown";
    }
}
