using System;
using System.Collections.Generic;
using System.Text;

namespace StringToolsLibrary
{
    public static class StringTools
    {
        public static int CountVowels(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return 0;
            }
            char[] vowels = { 'a', 'ą', 'e', 'ę', 'i', 'o', 'u', 'ó', 'y', 'A', 'Ą', 'E', 'Ę', 'I', 'O', 'U', 'Ó', 'Y' };
            int count = 0;
            foreach (char c in input)
            {
                if (vowels.Contains(c))
                {
                    count++;
                }
            }
            return count;
        }

        public static string DeleteDuplicates(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            for (int i = 0; i < input.Length - 1; i++)
            {
                if (input[i] == input[i + 1])
                {
                    input = input.Remove(i + 1, 1);
                    i--;
                }
            }
            return input;
        }
    }
}
