namespace LongestSequence
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter array elements (space separated):");
            string[] input = Console.ReadLine().Split(' ');
            int n = input.Length;
            int[] array = new int[n];
            for (int i = 0; i < n; i++)
            {
                array[i] = int.Parse(input[i]);
            }
            int maxLength = 1;
            int currentLength = 1;
            int maxValue = array[0];

            for (int i = 1; i < n; i++)
            {
                if (array[i] == array[i - 1])
                {
                    currentLength++;
                    if (currentLength > maxLength)
                    {
                        maxLength = currentLength;
                        maxValue = array[i];
                    }
                }
                else
                {
                    currentLength = 1;
                }
            }
            Console.WriteLine("Longest sequence of equal elements:");
            for (int i = 0; i < maxLength; i++)
            {
                Console.Write(maxValue + " ");
            }
            Console.WriteLine();
        }
    }
}