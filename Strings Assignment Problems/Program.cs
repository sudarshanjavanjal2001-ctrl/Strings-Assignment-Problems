////using Microsoft.VisualBasic;

////Strings Assignment Problems

////Basic String Problems

////Q16. Count the number of characters, digits, spaces, and special characters in a string.
////using System;

////public class Program
////{
////    public static void Main(string[] args)
////    {
////        Console.WriteLine("\n--- Q16. Count Characters, Digits, Spaces, and Special Characters ---");

////        string inputString = "C# Programming 2024 @ Google!";

////        int letters = 0;
////        int digits = 0;
////        int spaces = 0;
////        int specialChars = 0; 

////        Console.WriteLine($"Original String: \"{inputString}\"");


////        foreach (char c in inputString)
////        {
////            if (char.IsLetter(c))
////            {

////                letters++;
////            }
////            else if (char.IsDigit(c))
////            {

////                digits++;
////            }
////            else if (char.IsWhiteSpace(c))
////            {

////                spaces++;
////            }
////            else
////            {

////                specialChars++;
////            }
////        }


////        Console.WriteLine("\n--- Counts ---");
////        Console.WriteLine($"Total Length:     {inputString.Length}");
////        Console.WriteLine($"Letters (A-Z/a-z):{letters}");    
////        Console.WriteLine($"Digits (0-9):     {digits}");     
////        Console.WriteLine($"Spaces ( ):       {spaces}");     
////        Console.WriteLine($"Special Chars (@!): {specialChars}"); 

////    }
////}

////Q17.Count the number of vowels and consonants in a string.
//using System;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q17. Count the Number of Vowels and Consonants in a String ---");

//        string inputString = "Programming is Fun!";

//        int vowelCount = 0;
//        int consonantCount = 0;


//        string normalizedString = inputString.ToLower();

//        Console.WriteLine($"Original String: \"{inputString}\"");

//        string vowels = "aeiou";


//        foreach (char c in normalizedString)
//        {

//            if (char.IsLetter(c))
//            {

//                if (vowels.IndexOf(c) != -1)
//                {
//                    vowelCount++;
//                }
//                else
//                {

//                    consonantCount++;
//                }
//            }

//        }

//        Console.WriteLine("\n--- Counts ---");
//        Console.WriteLine($"Vowels:      {vowelCount}");  
//        Console.WriteLine($"Consonants:  {consonantCount}"); 


//    }
//}

////Q18.Reverse a string without using built-in methods.
//using System;
//using System.Linq;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q18. Reverse a String Without Built-in Methods ---");

//        string originalString = "Csharp Programming";


//        char[] charArray = originalString.ToCharArray();
//        int length = charArray.Length;

//        Console.WriteLine($"Original String: {originalString}");


//        for (int i = 0; i < length / 2; i++)
//        {

//            char temp = charArray[i];


//            charArray[i] = charArray[length - 1 - i];


//            charArray[length - 1 - i] = temp;
//        }


//        string reversedString = new string(charArray);


//        Console.WriteLine($"Reversed String: {reversedString}");


//    }
//}

////Q19.Check if a string is a palindrome (e.g., "madam").
//using System;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q19. Check if a String is a Palindrome ---");

//        string inputString = "Madam"; 



//        char[] charArray = inputString.ToLower().ToCharArray();
//        int length = charArray.Length;
//        bool isPalindrome = true;

//        Console.WriteLine($"Original String: \"{inputString}\"");


//        for (int i = 0; i < length / 2; i++)
//        {

//            if (charArray[i] != charArray[length - 1 - i])
//            {
//                isPalindrome = false;
//                break; 
//            }
//        }


//        if (isPalindrome)
//        {
//            Console.WriteLine($"\nResult: \"{inputString}\" IS a palindrome. ✅");
//        }
//        else
//        {
//            Console.WriteLine($"\nResult: \"{inputString}\" is NOT a palindrome. ❌");
//        }


//    }
//}


////Q20.Convert the case of a string (uppercase lowercase).
//using System;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q20. Convert the Case of a String (Uppercase/Lowercase) ---");

//        string originalString = "Hello World! c# 2024";

//        Console.WriteLine($"Original String: {originalString}");

//        string upperCaseString = originalString.ToUpper();

//      .
//        string lowerCaseString = originalString.ToLower();

//        Console.WriteLine("\n--- Case Conversions ---");
//        Console.WriteLine($"Uppercase: {upperCaseString}");
//        Console.WriteLine($"Lowercase: {lowerCaseString}"); 


//    }
//}

////◆ Intermediate String Problems

////Q21. Count the number of words in a string.
//using System;
//using System.Linq; 

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q21. Count the Number of Words in a String ---");

//        string inputString = "This is a sentence with seven words.";


//        Console.WriteLine($"Original String: \"{inputString}\"");


//        string[] words = inputString.Split(
//            new char[] { ' ', '\t', '\n', '\r' }, 
//            StringSplitOptions.RemoveEmptyEntries
//        );


//        int wordCount = words.Length;


//        Console.WriteLine("\n--- Word Count ---");
//        Console.WriteLine($"The string contains {wordCount} words."); 


//    }
//}


////Q22.Find the frequency of each character in a string.
//using System;
//using System.Collections.Generic;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q22. Find the Frequency of Each Character in a String ---");

//        string inputString = "occurrence";

//        Dictionary<char, int> charFrequencies = new Dictionary<char, int>();

//        Console.WriteLine($"Original String: \"{inputString}\"");


//        foreach (char character in inputString)
//        {

//            char charKey = character; 

//            if (charFrequencies.ContainsKey(charKey))
//            {

//                charFrequencies[charKey]++;
//            }
//            else
//            {

//                charFrequencies.Add(charKey, 1);
//            }
//        }


//        Console.WriteLine("\n--- Character Frequencies ---");
//        foreach (KeyValuePair<char, int> kvp in charFrequencies)
//        {
//            Console.WriteLine($"Character '{kvp.Key}': {kvp.Value} time(s)");
//        }


//    }
//}

////Q23.Remove all white spaces from a string.
//using System;
//using System.Linq; 

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q23. Remove All White Spaces from a String ---");

//        string originalString = "  This string has multiple spaces and a tab.\t";

//        Console.WriteLine($"Original String: \"{originalString}\"");


//        string noStandardSpaces = originalString.Replace(" ", "");

//        Console.WriteLine("\n--- Result (Using Replace(' ')) ---");
//        Console.WriteLine($"No Standard Spaces: \"{noStandardSpaces}\"");

//        string noAllWhitespace = string.Concat(originalString.Where(c => !char.IsWhiteSpace(c)));

//        Console.WriteLine("\n--- Result (Using LINQ to remove ALL whitespace) ---");
//        Console.WriteLine($"No All Whitespace:  \"{noAllWhitespace}\"");



//    }
//}

////Q24.Remove duplicate characters from a string.
//using System;
//using System.Linq; 

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q24. Remove Duplicate Characters from a String ---");

//        string originalString = "programming";

//        Console.WriteLine($"Original String: \"{originalString}\"");


//        IEnumerable<char> uniqueChars = originalString.Distinct();

//        string uniqueString = string.Concat(uniqueChars);

//        Console.WriteLine("\n--- Result ---");
//        Console.WriteLine($"Unique String:   \"{uniqueString}\""); 


//    }
//}

////Q25.Find the longest word in a given string.
//using System;
//using System.Linq;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q25. Find the Longest Word in a Given String ---");

//        string inputString = "The quick brown fox jumps over the lazy dog.";


//        string[] words = inputString.Split(
//            new char[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?' },
//            StringSplitOptions.RemoveEmptyEntries
//        );

//        string longestWord = "";
//        int maxLength = 0;      

//        Console.WriteLine($"Original String: \"{inputString}\"");


//        foreach (string word in words)
//        {

//            int currentLength = word.Length;


//            if (currentLength > maxLength)
//            {

//                maxLength = currentLength;
//                longestWord = word;
//            }
//        }


//        Console.WriteLine("\n--- Result ---");
//        Console.WriteLine($"The longest word is: \"{longestWord}\""); 
//        Console.WriteLine($"Length of the longest word: {maxLength}"); 



//    }
//}

////◆ Advanced String Problems

//Q26.Check if two strings are anagrams(e.g., "listen" & "silent").
//using System;
//using System.Linq; 

//public class Program
//{

//    public static bool AreAnagrams(string str1, string str2)
//    {

//        string s1 = new string(str1.Where(char.IsLetterOrDigit).ToArray()).ToLower();
//        string s2 = new string(str2.Where(char.IsLetterOrDigit).ToArray()).ToLower();


//        if (s1.Length != s2.Length)
//        {
//            return false; 
//        }


//        string sortedS1 = string.Concat(s1.OrderBy(c => c));
//        string sortedS2 = string.Concat(s2.OrderBy(c => c));


//        return sortedS1.Equals(sortedS2);
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q26. Check if Two Strings are Anagrams ---");

//        string stringA = "listen";
//        string stringB = "silent";

//        string stringC = "The Eyes";
//        string stringD = "They See"; 

//        Console.WriteLine($"Comparing \"{stringA}\" and \"{stringB}\"...");
//        if (AreAnagrams(stringA, stringB))
//        {
//            Console.WriteLine($"Result: \"{stringA}\" and \"{stringB}\" ARE anagrams. ✅");
//        }
//        else
//        {
//            Console.WriteLine($"Result: \"{stringA}\" and \"{stringB}\" are NOT anagrams. ❌");
//        }

//        Console.WriteLine($"\nComparing \"{stringC}\" and \"{stringD}\" (Case/Space Ignored)...");
//        if (AreAnagrams(stringC, stringD))
//        {
//            Console.WriteLine($"Result: \"{stringC}\" and \"{stringD}\" ARE anagrams. ✅");
//        }
//        else
//        {
//            Console.WriteLine($"Result: \"{stringC}\" and \"{stringD}\" are NOT anagrams. ❌");
//        }

//    }
//}

////Q27.Find the first non-repeated character in a string.
//using System;
//using System.Collections.Generic;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q27. Find the First Non-Repeated Character in a String ---");

//        string inputString = "swiss";



//        Dictionary<char, int> charFrequencies = new Dictionary<char, int>();

//        Console.WriteLine($"Original String: \"{inputString}\"");

//       .
//        foreach (char character in inputString)
//        {

//            if (charFrequencies.ContainsKey(character))
//            {
//                charFrequencies[character]++;
//            }
//            else
//            {
//                charFrequencies.Add(character, 1);
//            }
//        }


//        char firstNonRepeated = '\0'; 

//        foreach (char character in inputString)
//        {

//            if (charFrequencies[character] == 1)
//            {
//                firstNonRepeated = character;
//                break; 
//            }
//        }


//        if (firstNonRepeated != '\0')
//        {
//            Console.WriteLine($"\nResult: The first non-repeated character is '{firstNonRepeated}'. ✅");
//        }
//        else
//        {
//            Console.WriteLine("\nResult: All characters are repeated or the string is empty. ❌");
//        }

//        Console.WriteLine("\nString assignment completed. Press Enter to exit.");
//        Console.ReadLine();
//    }
//}

////Q28.Find all permutations of a string.
//using System;
//using System.Collections.Generic;

//public class Program
//{

//    private static List<string> permutations = new List<string>();


//    public static void FindPermutations(string prefix, string remaining)
//    {
//        int n = remaining.Length;


//        if (n == 0)
//        {
//            permutations.Add(prefix);
//            return;
//        }


//        for (int i = 0; i < n; i++)
//        {

//            string newPrefix = prefix + remaining[i];


//            string newRemaining = remaining.Substring(0, i) + remaining.Substring(i + 1);


//            FindPermutations(newPrefix, newRemaining);
//        }
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q28. Find All Permutations of a String ---");

//        string input = "ABC";

//        Console.WriteLine($"Original String: \"{input}\"");


//        FindPermutations("", input);

//        Console.WriteLine($"\nTotal Permutations: {permutations.Count} ({input.Length}! = {Factorial(input.Length)})");
//        Console.WriteLine("--- Generated Permutations ---");


//        foreach (string p in permutations)
//        {
//            Console.WriteLine(p);
//        }


//    }


//    public static int Factorial(int n)
//    {
//        if (n <= 1) return 1;
//        return n * Factorial(n - 1);
//    }
//}

////Q29.Count duplicate words in a sentence.
//using System;
//using System.Collections.Generic;
//using System.Linq; 

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q29. Count Duplicate Words in a Sentence ---");

//        string sentence = "The quick brown fox jumps over the lazy fox. The fox is quick.";


//        Dictionary<string, int> wordFrequencies = new Dictionary<string, int>();

//        Console.WriteLine($"Original Sentence: \"{sentence}\"");

//        char[] separators = new char[] { ' ', '.', ',', '!', '?', ':', ';', '\t', '\n', '\r' };

//        string[] words = sentence
//            .ToLower() 
//            .Split(separators, StringSplitOptions.RemoveEmptyEntries); 


//        foreach (string word in words)
//        {
//            if (wordFrequencies.ContainsKey(word))
//            {
//                wordFrequencies[word]++;
//            }
//            else
//            {
//                wordFrequencies.Add(word, 1);
//            }
//        }


//        Console.WriteLine("\n--- Duplicate Words and Their Frequencies ---");
//        bool duplicatesFound = false;

//        foreach (KeyValuePair<string, int> kvp in wordFrequencies)
//        {
//            if (kvp.Value > 1)
//            {
//                Console.WriteLine($"Word '{kvp.Key}' appears {kvp.Value} time(s).");
//                duplicatesFound = true;
//            }
//        }

//        if (!duplicatesFound)
//        {
//            Console.WriteLine("No duplicate words found in the sentence.");
//        }



//    }
//}

////Q30.Reverse the order of words in a sentence.
//using System;
//using System.Linq;

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q30. Reverse the Order of Words in a Sentence ---");

//        string originalSentence = "C# programming assignments are complete";

//        Console.WriteLine($"Original Sentence: \"{originalSentence}\"");

       
//        string[] words = originalSentence.Split(
//            new char[] { ' ' },
//            StringSplitOptions.RemoveEmptyEntries
//        );

       
//        Array.Reverse(words);

//        string reversedSentence = string.Join(" ", words);

        
//        Console.WriteLine("\n--- Result ---");
//        Console.WriteLine($"Reversed Sentence: \"{reversedSentence}\""); 


//    }
//}