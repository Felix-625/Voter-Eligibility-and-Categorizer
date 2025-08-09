using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voter_eligibility_categorizer
{
    class Program
    {
        static void Main(string[] args)
        {
            const int totalCitizens = 10;
            string[] names = new string[totalCitizens];
            int[] ages = new int[totalCitizens];

            Console.WriteLine("=== Voter Eligibility Check ===");

            for (int i = 0; i < totalCitizens; i++)
            {
                Console.WriteLine($"\nCitizen {i + 1}:");

                // Input name
                Console.Write("Enter name: ");
                names[i] = Console.ReadLine();

                // Input and validate age
                int age;
                while (true)
                {
                    Console.Write("Enter age: ");
                    bool isValidInt = int.TryParse(Console.ReadLine(), out age);

                    if (!isValidInt || age < 0 || age > 120)
                    {
                        Console.WriteLine("Invalid age. Please enter a valid age between 0 and 120.");
                    }
                    else
                    {
                        break;
                    }
                }

                ages[i] = age;
            }

            Console.WriteLine("\n=== Voter Eligibility Results ===");

            for (int i = 0; i < totalCitizens; i++)
            {
                string name = names[i];
                int age = ages[i];
                string category;

                if (age < 18)
                {
                    category = "Not Eligible to Vote";
                }
                else if (age >= 18 && age <= 30)
                {
                    category = "Young Voter";
                }
                else if (age >= 31 && age <= 59)
                {
                    category = "Mid-age Voter";
                }
                else // age >= 60
                {
                    category = "Senior Voter";
                }

                Console.WriteLine($"Name: {name}, Age: {age}, Category: {category}");
            }
        }


        }
}
