string userName = Cli.Greet();
while (true)
{
    Console.WriteLine("Please enter the game number and press Enter.");
    Console.WriteLine("1 - Greet");
    Console.WriteLine("2 - Even");
    Console.WriteLine("3 - Calculator");
    Console.WriteLine("4 - GCD");
    Console.WriteLine("5 - Progression");
    Console.WriteLine("6 - Prime");
    Console.WriteLine("0 - Exit");

    Console.Write("Your choice: ");
    string? choice = Console.ReadLine();

    if (!int.TryParse(choice, out int gameNumber))
    {
        Console.WriteLine("Invalid choice. Please try again.");
        continue;
    }

    switch (gameNumber)
    {
        case 1:
            userName = Cli.Greet();
            break;
        case 2:
            Games.GameEven(userName);
            break;
        case 3:
            Games.GameCalc(userName);
            break;
        case 4:
            Games.GameGCD(userName);
            break;
        case 5:
            Games.GameProgression(userName);
            break;
        case 6:
            Games.GamePrime(userName);
            break;
        case 0:
            Console.WriteLine("Exiting the game. Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}
