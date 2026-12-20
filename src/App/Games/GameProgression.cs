public static class GameProgression
{
    public static string GameStart()
    {
        int minLength = 5;
        int maxLength = 10;
        Random rand = new Random();
        Console.WriteLine("What number is missing in the progression?");
        
        int[] arr = ProgressionGenerate(rand.Next(minLength, maxLength + 1));
        int empty = rand.Next(1, arr.Length - 1);
        int answer = arr[empty];
        string question = "";

        for (int j = 0; j < arr.Length; j++)
        {
            if (j != arr.Length - 1 && j != empty)
            {
                question += arr[j] + " ";
            }
            else if (j == empty)
            {
                question += ".." + " ";
            }
            else
            {
                question += arr[j];
            }
        }

        Console.WriteLine($"Question: {question}");

        return answer.ToString();
    }

    public static int[] ProgressionGenerate(int length)
    {
        int start = 1;

        Random rand = new Random();
        int[] arr = new int[length];
        arr[0] = rand.Next(start, 5);
        int step = rand.Next(2, 6);

        for (int i = 1; i < length; i++)
        {
            arr[i] = arr[0] + i * step;
        }

        return arr;
    }
}
