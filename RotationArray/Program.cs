namespace RotationArray
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter array elements (space separated):");
            string[] input = Console.ReadLine().Split(' ');
            int n = input.Length;
            int[] array = new int[n];
            for (int index = 0; index < n; index++)
            {
                array[index] = int.Parse(input[index]);
            }
            Console.WriteLine("Enter number of rotations (k):");
            int k = int.Parse(Console.ReadLine());

            int[] sum = new int[n];
            for (int rotation = 1; rotation <= k; rotation++)
            {
                for (int position = 0; position < n; position++)
                {
                    int rotatedIndex = (position + rotation) % n;
                    sum[rotatedIndex] += array[position];
                }
            }
            Console.WriteLine("Sum array after rotations:");
            Console.WriteLine(string.Join(" ", sum));
        }
    }

}