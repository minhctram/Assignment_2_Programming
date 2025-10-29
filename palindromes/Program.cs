using System;
using System.Text.RegularExpressions;

namespace palindromes
{
        class Program
        {
            static void Main()
            {
                Console.WriteLine("Enter a text:");
                string text = Console.ReadLine();

                string[] words = Regex.Split(text, @"[^A-Za-z0-9]+");

                List<string> palindromes = new List<string>();

                foreach (string word in words)
                {
                    if (!string.IsNullOrEmpty(word) && IsPalindrome(word))
                    {
                        if (!palindromes.Contains(word))
                        {
                            palindromes.Add(word);
                        }
                    }
                }
                palindromes.Sort();
                Console.WriteLine(string.Join(", ", palindromes));
            }

            static bool IsPalindrome(string word)
            {
                int left = 0;
                int right = word.Length - 1;

                while (left < right)
                {
                    if (char.ToLower(word[left]) != char.ToLower(word[right]))
                    {
                        return false;
                    }
                    left++;
                    right--;
                }
                return true;
            }
        }
}


