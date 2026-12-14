public static class Engine
{
    public static bool GameCheck(string answer, string question, string userName)
    {
        Console.WriteLine($"Question: {question}");

        Console.WriteLine("Your answer: ");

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
