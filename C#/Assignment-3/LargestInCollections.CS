using System;
using System.Collections.Generic;
using System.Linq;

namespace LargestInCollections
{
    class Program
    {
        static void Main()
        {
            // A group of integer collections
            var numberGroups = new List<List<int>>
            {
                new List<int> { 12, 45, 7, 89, 23 },
                new List<int> { -5, -12, -2, -30 },
                new List<int> { 100, 250, 175 }
            };

            List<int> largestNumbers = FindLargestInEach(numberGroups);

            Console.WriteLine("Largest number from each collection:");
            for (int i = 0; i < largestNumbers.Count; i++)
            {
                Console.WriteLine($"Collection {i + 1}: {largestNumbers[i]}");
            }
        }

        public static List<int> FindLargestInEach(IEnumerable<IEnumerable<int>> collections)
        {
            var results = new List<int>();

            foreach (var collection in collections)
            {
                if (collection != null && collection.Any())
                {
                    results.Add(collection.Max());
                }
            }

            return results;
        }
    }
}

