namespace MostSequence
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter numbers (space separated):");
            string[] input = Console.ReadLine().Split(' ');
            int n = input.Length;
            int[] numbers = new int[n];
            for (int i = 0; i < n; i++)
            {
                numbers[i] = int.Parse(input[i]);
            }
            int maxLength = 1;
            int currentLength = 1;
            List<int> maxNumbers = new List<int>();
            maxNumbers.Add(numbers[0]);
            for (int i = 1; i < n; i++)
            {
                if (numbers[i] == numbers[i - 1])
                {
                    currentLength++;

                    if (currentLength > maxLength)
                    {
                        maxLength = currentLength;
                        maxNumbers.Clear();
                        maxNumbers.Add(numbers[i]);
                    }
                    else if (currentLength == maxLength)
                    {
                        if (!maxNumbers.Contains(numbers[i]))
                            maxNumbers.Add(numbers[i]);
                    }
                }
                else
                {
                    currentLength = 1;
                }
            }
            if (maxNumbers.Count == 1)
            {
                Console.WriteLine($"The number {maxNumbers[0]} is the most frequent consecutive (occurs {maxLength} times)");
            }
            else
            {
                Console.WriteLine($"The numbers {string.Join(", ", maxNumbers)} have the same maximal consecutive frequency (each occurs {maxLength} times). The leftmost of them is {maxNumbers[0]}");
            }
        }
    }

}