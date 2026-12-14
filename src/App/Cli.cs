public static class Cli
{
    public static string Greet()
    {
        Console.WriteLine("Welcome to the Brain Games!");
        Console.WriteLine("Please enter your name:");
        string? userName = Console.ReadLine();

        Console.WriteLine($"Hello, {userName}!");

        return userName;
    }
}
