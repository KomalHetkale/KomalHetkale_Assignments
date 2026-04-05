using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question1
{
    internal class Question1
    {
        static void Main(string[] args)
        {
            // Ask user to enter a string
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            string cleaned = "";

            // Remove spaces & special characters, convert everything to lowercase
            foreach (char c in input)
            {
                if (char.IsLetterOrDigit(c))
                {
                    cleaned += char.ToLower(c); // ensures case-insensitive comparison
                }
            }

            string reversed = "";

            // Reverse the cleaned string
            for (int i = cleaned.Length - 1; i >= 0; i--)
            {
                reversed += cleaned[i];
            }

            // Case-insensitive comparison
            if (cleaned.Equals(reversed, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("It is a Palindrome");
            }
            else
            {
                Console.WriteLine("It is NOT a Palindrome");
            }

            // Pause console window
            Console.ReadKey();
        }
    }
}
