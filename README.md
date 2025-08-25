# Console Array Example

This is a simple C# console application that demonstrates basic array operations, including declaration, initialization, element access, modification, and iteration.

## Features

- Declares and initializes an integer array.
- Prints all elements with their indices.
- Accesses and displays a single element.
- Modifies an element in the array.
- Iterates through the array using both `for` and `foreach` loops.

## Code Example

```csharp
using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30, 40, 50 };

        Console.WriteLine("Array elements:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"Element at index {i} = {numbers[i]}");
        }

        Console.WriteLine("\nAccessing a single element:");
        Console.WriteLine("The element at index 2 is: " + numbers[2]);

        numbers[2] = 100;
        Console.WriteLine("\nAfter modifying index 2:");
        Console.WriteLine("The element at index 2 is now: " + numbers[2]);

        Console.WriteLine("\nArray elements using foreach loop:");
        foreach (int num in numbers)
        {
            Console.WriteLine(num);
        }
    }
}
```

## How to Run

1. Open the solution file `console_array.sln` in Visual Studio or VS Code.
2. Build the project.
3. Run the application. The output will display the array operations in the console.

## Output Example

```
Array elements:
Element at index 0 = 10
Element at index 1 = 20
Element at index 2 = 30
Element at index 3 = 40
Element at index 4 = 50

Accessing a single element:
The element at index 2 is: 30

After modifying index 2:
The element at index 2 is now: 100

Array elements using foreach loop:
10
20
100
40
50
```

## License

This project