using System;

class Program
{
    static void Main()
    {
        // Declare and initialize an array with 5 integers
        int[] numbers = { 10, 20, 30, 40, 50 };

        // Print all elements in the array
        Console.WriteLine("Array elements:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"Element at index {i} = {numbers[i]}");
        }

        // Access a single element
        Console.WriteLine("\nAccessing a single element:");
        Console.WriteLine("The element at index 2 is: " + numbers[2]);

        // Modify an element
        numbers[2] = 100;
        Console.WriteLine("\nAfter modifying index 2:");
        Console.WriteLine("The element at index 2 is now: " + numbers[2]);

        // Display array using foreach loop
        Console.WriteLine("\nArray elements using foreach loop:");
        foreach (int num in numbers)
        {
            Console.WriteLine(num);
        }
    }
}
