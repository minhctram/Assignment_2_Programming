
namespace CopyingArray
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int[] originalArray = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            int[] copyToArray = new int[originalArray.Length];
            originalArray.CopyTo(copyToArray, 0);
            //Console.WriteLine(string.Join(",", copyToArray));
            
            int[] cloneArray = (int[])originalArray.Clone();
            //Console.WriteLine(string.Join(",", cloneArray));
            
            
            int[] secondArray = new int[originalArray.Length];
            for (int index = 0; index < originalArray.Length; index++)
            {
                secondArray[index] = originalArray[index];
            }
            Console.WriteLine("Original Array:");
            Console.WriteLine(string.Join(",", originalArray));
            Console.WriteLine("Second Array:");
            Console.WriteLine(string.Join(",", secondArray));
        }
    }
}
