namespace PrimeNumbers
{
    class Program
    {
        static int[] FindPrimesInRange(int startNumber, int endNumber)
        {
            List<int> primes = new List<int>();

            for (int num = startNumber; num <= endNumber; num++)
            {
                if (num < 2) continue;

                bool isPrime = true;
                for (int i = 2; i < num; i++)
                {
                    if (num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime) primes.Add(num);
            }

            return primes.ToArray();
        }

        static void Main(string[] args)
        {
            int[] primes = FindPrimesInRange(1, 100);

            Console.WriteLine("Primes between 1 and 100:");
            Console.WriteLine(string.Join(" ", primes));
        }
    }
}