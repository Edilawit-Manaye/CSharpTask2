using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class WordFrequencyCounter
{
    public static Dictionary<string, int> CountWordFrequency(string input)
    {
        var wordFrequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Use regex to match words and ignore punctuation
        string[] words = Regex.Split(input.ToLower(), @"\W+");

        foreach (var word in words)
        {
            if (!string.IsNullOrEmpty(word))
            {
                if (wordFrequency.ContainsKey(word))
                {
                    wordFrequency[word]++;
                }
                else
                {
                    wordFrequency[word] = 1;
                }
            }
        }

        return wordFrequency;
    }
}