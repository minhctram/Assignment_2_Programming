namespace StringReverse
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter a string:");
            string input = Console.ReadLine();
            char[] charArray = input.ToCharArray();
            Array.Reverse(charArray);
            string reversed1 = new string(charArray);
            Console.WriteLine("Reversed (using char array): " + reversed1);
            
            Console.Write("Reversed (using for-loop): ");
            for (int i = input.Length - 1; i >= 0; i--)
            {
                Console.Write(input[i]);
            }
            Console.WriteLine();
        }
    }
}