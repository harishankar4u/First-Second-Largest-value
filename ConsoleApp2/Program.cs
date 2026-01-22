// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.WriteLine(check(new int[] {1,2,3,44,43,56,62,99,42,98 }));
    }
    public static int[] check(int[] nums)
    {
        int FirstLargest = int.MinValue;
        int secondlargest = int.MinValue;
        int[] result = new int[2];
       // int currentCount = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i]> FirstLargest)
            {
                secondlargest=FirstLargest;
                FirstLargest = nums[i];
            }
            else if(nums[i]< FirstLargest && nums[i] != FirstLargest)
            {
                secondlargest = nums[i];
            }
        }
        return result;
    }
}