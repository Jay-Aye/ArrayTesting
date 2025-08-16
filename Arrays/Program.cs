using System;
using System.Collections.Generic;

namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            while (true)
            {
                int[] inputArray = GetArrayFromUser();
                
                if (inputArray == null)
                {
                    Console.WriteLine("No input provided. Exiting...");
                    break;
                }
                
                Console.WriteLine($"Input Array: [{string.Join(", ", inputArray)}]");
                
                int[] result = ArrayAlgorithms.FindNextGreaterElements(inputArray);
                
                Console.WriteLine($"Result: [{string.Join(", ", result)}]");
                
                Console.Write("Would you like to try another array? (y/n): ");
                string continueChoice = Console.ReadLine()?.Trim().ToLower();
                
                if (continueChoice != "y" && continueChoice != "yes")
                {
                    break;
                }
                
                Console.WriteLine();
            }
            
            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
        
        static int[] GetArrayFromUser()
        {            
            string input = Console.ReadLine()?.Trim();
            
            if (string.IsNullOrEmpty(input))
                return null;
            
            string[] parts = input.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            
            List<int> numbers = new List<int>();
            
            foreach (string part in parts)
            {
                if (int.TryParse(part.Trim(), out int number))
                {
                    numbers.Add(number);
                }
                else
                {
                    Console.WriteLine("Invalid input");
                    return null;
                }
            }
            
            if (numbers.Count == 0)
            {
                Console.WriteLine("Invalid input");
                return null;
            }
            
            return numbers.ToArray();
        }
        

    }
}
