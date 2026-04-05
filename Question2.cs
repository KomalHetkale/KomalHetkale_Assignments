using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question2
{
    internal class Question2
    {
        static void Main(string[] args)
        {
            // Ask user for number of elements
            Console.Write("Enter number of elements: ");
            int n = int.Parse(Console.ReadLine());

            // Declare array of size n
            int[] arr = new int[n];

            // Take array input from user
            Console.WriteLine("Enter the elements:");
            for (int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine()); // Store each value
            }

            // Assume first element is the largest
            int max = arr[0];

            // Loop through array to find largest number
            for (int i = 1; i < n; i++)
            {
                // Compare current element with max
                if (arr[i] > max)
                {
                    max = arr[i]; // Update max if larger element found
                }
            }

            // Display result
            Console.WriteLine("Largest number is: " + max);

            // Wait for user key press before closing console
            Console.ReadKey();
        }
    }
}
