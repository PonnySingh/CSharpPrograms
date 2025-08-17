/// <summary>
/// This program finds the first and second highest elements from an integer array.
/// Time Complexity: O(n)
/// Space Complexity: O(1)
/// </summary>
using System;
namespace allArray {
    public class SecondLargestFinder
    {
        public static void Main()
        {
            Console.WriteLine("Second Largets Number in an array");
            int[] numArray = { 91,23, 33, 4, 5, 6, 44, 3, 5, 33, 4, 56, 76, 89, 90, 87, 65, 56, 32, 12, 101 };
            // Edge case: array must have at least 2 elements
            if (numArray.Length < 2)
            {
                Console.WriteLine("Array must contain at least two elements.");
                return;
            }

            Console.WriteLine("Print all members of arrau");
            int firstLargest, secondLargest;
            firstLargest = secondLargest = int.MinValue;
            for (int i = 0; i < numArray.Length; i++)
            {
                
                if (numArray[i] > firstLargest)
                {
                    secondLargest = firstLargest;
                    firstLargest = numArray[i];
                }
                else if (numArray[i] > secondLargest && numArray[i] != firstLargest)
                {
                    secondLargest = numArray[i];
                }
            }
            Console.WriteLine($"FirstLargest = {firstLargest} and SecondLargest = {secondLargest}");
        }

    }



}