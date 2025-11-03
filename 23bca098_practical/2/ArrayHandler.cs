using System;

public class ArrayHandler
{
    public static void AccessArrayElement()
    {
        int[] numbers = { 10, 20, 30, 40, 50 };
        
        try
        {
            Console.Write("Enter index (0-4): ");
            int index = int.Parse(Console.ReadLine());
            Console.WriteLine($"Element at index {index}: {numbers[index]}");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Error: Index is out of range!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid integer!");
        }
    }
}