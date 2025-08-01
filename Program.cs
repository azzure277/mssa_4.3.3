using System;
using System.Collections.Generic;

namespace mssa_4._3._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input the number of elements to be stored in the array :");
            int n = int.Parse(Console.ReadLine() ?? "0");
            int[] arr = new int[n];

            Console.WriteLine($"Input {n} elements in the array :");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"element - {i} : ");
                arr[i] = int.Parse(Console.ReadLine() ?? "0");
            }

            var freq = new Dictionary<int, int>();
            foreach (var num in arr)
            {
                if (freq.ContainsKey(num))
                    freq[num]++;
                else
                    freq[num] = 1;
            }

            Console.WriteLine("The unique elements found in the array are :");
            foreach (var kvp in freq)
            {
                if (kvp.Value == 1)
                    Console.WriteLine(kvp.Key);
            }
        }
    }
}
