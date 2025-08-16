using System;
using System.Collections.Generic;

namespace Arrays
{
    public static class ArrayAlgorithms
    {
        public static int[] FindNextGreaterElements(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                return Array.Empty<int>();

            // Create result array to store answers, same size as input
            int[] result = new int[nums.Length];

            // Initialize all elements to -1 (indicating no greater element found)
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = -1;
            }

            // Create a stack to store elements in descending order
            Stack<int> stack = new Stack<int>();

            // Process elements from right to left  
            for (int i = nums.Length - 1; i >= 0; i--)
            {
                // Remove elements from stack that are smaller than or equal to current element
                while (stack.Count > 0 && stack.Peek() <= nums[i])
                {
                    // Remove the element from the stack
                    stack.Pop();
                }

                // If stack is not empty, the top element is the next greater element to the right
                if (stack.Count > 0)
                {
                    result[i] = stack.Peek();
                }

                // Push current element onto stack for future comparisons
                stack.Push(nums[i]);
            }

            return result;
        }
    }
}
