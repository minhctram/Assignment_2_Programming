namespace ReverseWords
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();
            char[] separators = { '.', ',', ':', ';', '=', '(', ')', '&', '[', ']', '"', '\'', '\\', '/', '!', '?', ' ' };

            List<string> words = new List<string>();
            List<string> delimiters = new List<string>();

            int lastIndex = 0;

            for (int i = 0; i < sentence.Length; i++)
            {
                if (Array.IndexOf(separators, sentence[i]) >= 0)
                {
                    if (lastIndex < i)
                    {
                        words.Add(sentence.Substring(lastIndex, i - lastIndex));
                    }
                    
                    int j = i;

                    while (j < sentence.Length && Array.IndexOf(separators, sentence[j]) >= 0)
                    {
                        j++;
                    }

                    delimiters.Add(sentence.Substring(i, j - i));
                    i = j - 1;
                    lastIndex = j;
                }
            }

            if (lastIndex < sentence.Length)
            {
                words.Add(sentence.Substring(lastIndex));
            }
            
            words.Reverse();

            string result = "";
            int wordIndex = 0;
            int delimIndex = 0;

            while (wordIndex < words.Count || delimIndex < delimiters.Count)
            {
                if (wordIndex < words.Count)
                {
                    result += words[wordIndex++];
                }
                if (delimIndex < delimiters.Count)
                {
                    result += delimiters[delimIndex++];
                }
            }
            Console.WriteLine("\nReversed sentence:");
            Console.WriteLine(result);
        }
    }
}
