public static class GamePrime
{
    public static string GameStart()
    {
        int maxNumber = 100;
        Random rand = new Random();
        Console.WriteLine("Answer 'yes' if given number is prime. Otherwise answer 'no'.");

        int n = rand.Next(0, maxNumber + 1);

        string answer = "";

        if (IsPrime(n))
            answer = "yes";
        else
            answer = "no";

        Console.WriteLine($"Question: {n}");

        return answer;
    }

    public static bool IsPrime(int n)
    {
        if (n < 2)
            return false;
        if (n == 2)
            return true;
        if (n % 2 == 0)
            return false;

        for (int i = 3; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }
}
