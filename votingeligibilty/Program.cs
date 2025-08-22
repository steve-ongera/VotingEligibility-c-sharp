using System;

namespace VotingEligibility
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your age: ");
            string input = Console.ReadLine();
            int age = Convert.ToInt32(input);

            if (age >= 18)
            {
                Console.WriteLine("✅ You are eligible to vote!");
            }
            else
            {
                Console.WriteLine("❌ You are not eligible to vote. You must be at least 18 years old.");
            }

            Console.ReadLine(); // keeps console open
        }
    }
}
