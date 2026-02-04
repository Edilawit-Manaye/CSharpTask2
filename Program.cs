using System;

public class Program
{
    public static void Main(string[] args)
    {
        string input = "Hello, world! Hello again. Hello, hello!";
        var wordFrequency = WordFrequencyCounter.CountWordFrequency(input);
        
        Console.WriteLine("Word Frequency Count:");
        foreach (var entry in wordFrequency)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }
    }
}