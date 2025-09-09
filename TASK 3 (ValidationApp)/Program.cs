using System;
using System.Collections.Generic;

namespace ValidationApp
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n===== Validation Menu =====");
                Console.WriteLine("1. Check for duplicate numbers");
                Console.WriteLine("2. Check string for vowels");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CheckDuplicates();
                        break;

                    case "2":
                        CheckStringForVowels();
                        break;

                    case "3":
                        Console.WriteLine("Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        // ===== Duplicate Numbers =====
        static void CheckDuplicates()
        {
            try
            {
                Console.WriteLine("Enter integers separated by spaces:");
                string input = Console.ReadLine();
                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                HashSet<int> numbers = new HashSet<int>();

                foreach (var part in parts)
                {
                    int num = int.Parse(part);

                    if (!numbers.Add(num)) // Add() returns false if duplicate
                    {
                        throw new Exception($"Duplicate number found: {num}");
                    }
                }

                Console.WriteLine("✅ All numbers are unique!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }

        // ===== String Vowels =====
        static void CheckStringForVowels()
        {
            try
            {
                Console.WriteLine("Enter a string:");
                string input = Console.ReadLine();

                string vowels = "aeiouAEIOU";
                bool hasVowel = false;

                foreach (char c in input)
                {
                    if (vowels.Contains(c))
                    {
                        hasVowel = true;
                        break;
                    }
                }

                if (!hasVowel)
                    throw new Exception("String does not contain any vowels.");

                Console.WriteLine("✅ String contains vowels.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }
    }
}