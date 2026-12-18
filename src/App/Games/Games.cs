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

    public static void GameProgression()
    {
        string userName = Cli.Greet();
        Random rand = new Random();
        Console.WriteLine("What number is missing in the progression?");

        for(int i = 0; i < 3; i++)
        {
            int[] arr = ProgressionGenerate(rand.Next(5, 11));
            int empty = rand.Next(1, arr.Length-1);
            int answer = arr[empty];
            string question = "";

            for(int j = 0; j < arr.Length; j++)
            {
                if(j != arr.Length - 1 && j != empty)
                {
                    question += arr[j] + ", ";
                }
                else if(j == empty)
                {
                    question += "..." + ", ";
                }
                else
                {
                    question += arr[j];
                }
            }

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

    public static int[] ProgressionGenerate(int length)
    {
        Random rand = new Random();
        int[] arr = new int[length];
        arr[0] = rand.Next(1, 5);
        int step = rand.Next(2, 6);


        for(int i = 1; i < length; i++)
        {
            arr[i] = arr[0] + i * step;
        }

        return arr;
    }

    public static void GamePrime()
    {
        string userName = Cli.Greet();
        Random rand = new Random();
        Console.WriteLine("Answer 'yes' if given number is prime. Otherwise answer 'no'.");

        for(int i = 0; i < 3; i++)
        {
            int n = rand.Next(0, 101);
            
            string answer = "";

            if (IsPrime(n)) answer = "yes";
            else answer = "no";

            bool QA = Engine.GameCheck(
                answer.ToString(),
                n.ToString(),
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

    public static bool IsPrime(int n)
    {
        if(n < 2) return false;
        if(n == 2) return true;
        if(n % 2 == 0) return false;

        for (int i = 3; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

}
