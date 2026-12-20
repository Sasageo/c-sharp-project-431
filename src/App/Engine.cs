public static class Engine
{
    public static void GameStart(int gameNumber)
    {
        Console.WriteLine("Welcome to the Brain Games!");
        Console.Write("May I have your name? ");
        string? userName = Console.ReadLine();

        Console.WriteLine($"Hello, {userName}!");

        for (int i = 0; i < 3; i++)
        {
            string answer = "";
            switch (gameNumber)
            {
                case 2:
                    answer = GameEven.GameStart();
                    break;
                case 3:
                    answer = GameCalculator.GameStart();
                    break;
                case 4:
                    answer = GameGCD.GameStart();
                    break;
                case 5:
                    answer = GameProgression.GameStart();
                    break;
                case 6:
                    answer = GamePrime.GameStart();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            bool QA = Engine.GameCheck(answer.ToString(), userName);

            if (!QA)
            {
                break;
            }
            else if (i == 2)
            {
                Console.WriteLine($"Congratulations, {userName}!");
            }
        }
    }

    public static bool GameCheck(string answer, string userName)
    {
        Console.Write("Your answer: ");

        string userAnswer = Console.ReadLine();

        if (answer == userAnswer)
        {
            Console.WriteLine("Correct!");

            return true;
        }
        else
        {
            Console.WriteLine($"'{userAnswer}' is wrong answer ;(. Correct answer was '{answer}'.");
            Console.WriteLine($"Let's try again, {userName}!");
            return false;
        }
    }
}
