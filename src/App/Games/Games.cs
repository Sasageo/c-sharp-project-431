public static class Games
{
    public static void GameEven()
    {
        string userName = Cli.Greet();

        Console.WriteLine("Answer 'yes' if the number is even, otherwise answer 'no'.");

        Random random = new Random();
        for (int i = 0; i < 3; i++)
        {
            int num = random.Next(1, 100);

            bool QA = Engine.GameCheck((num % 2 == 0) ? "yes" : "no", $"{num}", userName);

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

    public static void GameCalc()

    {
        string userName = Cli.Greet();
        string operators = "+-*";
        Random randomOperator = new Random();
        Random randomNumber = new Random();

        Console.WriteLine("What is the result of the expression?");

        for (int i = 0; i < 3; i++)
        {
            char operatorChar = operators[randomOperator.Next(0, operators.Length)];
            int num1 = randomNumber.Next(0, 101);
            int num2 = randomNumber.Next(0, 101);

            int answer = 0;
            switch (operatorChar)
            {
                case '+':
                    answer = num1 + num2;
                    break;
                case '-':
                    answer = num1 - num2;
                    break;
                case '*':
                    answer = num1 * num2;
                    break;
                default:
                    break;
            }

            bool QA = Engine.GameCheck(
                answer.ToString(),
                $"{num1} {operatorChar} {num2}",
                userName
            );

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

    public static void GameGCD()
    {
        string userName = Cli.Greet();
        Random rand = new Random();
        Console.WriteLine("Find the greatest common divisor of given numbers.");

        for(int i = 0; i < 3; i++)
        {       
            int num1 = rand.Next(0, 101);
            int num2 = rand.Next(0, 101);
            string question = num1 + " " + num2;

            while(num2 != 0)
            {
                int temp = num2;
                num2 = num1%num2;
                num1 = temp;
            }

            int answer = num1;

            bool QA = Engine.GameCheck(
                answer.ToString(),
                question,
                userName
            );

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
}
