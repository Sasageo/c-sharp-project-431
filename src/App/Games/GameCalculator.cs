public static class GameCalculator
{
    public static string GameStart()
    {
        int maxNumber = 100;
        string operators = "+-*";
        Random randomOperator = new Random();
        Random randomNumber = new Random();

        Console.WriteLine("What is the result of the expression?");

        char operatorChar = operators[randomOperator.Next(0, operators.Length)];
        int num1 = randomNumber.Next(0, maxNumber + 1);
        int num2 = randomNumber.Next(0, maxNumber + 1);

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

        Console.WriteLine($"Question: {num1} {operatorChar} {num2}");

        return answer.ToString();
    }
}
