public static class GameGCD
{
    public static string GameStart()
    {
        int maxNumber = 100;
        Random rand = new Random();
        Console.WriteLine("Find the greatest common divisor of given numbers.");

        int num1 = rand.Next(0, maxNumber + 1);
        int num2 = rand.Next(0, maxNumber + 1);
        string question = num1 + " " + num2;

        while (num2 != 0)
        {
            int temp = num2;
            num2 = num1 % num2;
            num1 = temp;
        }

        int answer = num1;

        Console.WriteLine($"Question: {question}");

        return answer.ToString();
    }
}
