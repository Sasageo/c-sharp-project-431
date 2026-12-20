public static class GameEven
{
    public static string GameStart()
    {
        Console.WriteLine("Answer 'yes' if the number is even, otherwise answer 'no'.");
        int maxNumber = 100;
        Random random = new Random();
        int num = random.Next(1, maxNumber + 1);

        Console.WriteLine($"Question: {num}");

        return (num % 2 == 0) ? "yes" : "no";
    }
}
