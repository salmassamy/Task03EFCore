using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Task03EFCore
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using (var dbContext = new AirlinesDbContext())
            {
                Console.WriteLine("--- 1. Data Seeding (Initial Insert Operations) ---");

                bool seeded = await AirlinesDBContextSeed.DataSeeding(dbContext);

                if (seeded)
                {
                    Console.WriteLine("Initial data (EgyptAir, Model01, Route, Transaction, Assignment) has been inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Data already exists in the database. Skipping Seeding.");
                }

                Console.WriteLine("\n--- 2. Select Operations (Read) ---");
                await PerformSelectOperations(dbContext); // (d, e, f)

                Console.WriteLine("\n--- 3. Update Operation ---");
                await PerformUpdateOperation(dbContext); // (g)

                Console.WriteLine("\n--- 4. Delete Operation ---");
                await PerformDeleteOperation(dbContext); // (h)
            }
        }

        public static async Task PerformSelectOperations(AirlinesDbContext dbContext)
        {
            // d. Select all employees who work in "EgyptAir".
            var employees = await dbContext.Employees
                .Where(e => e.Airline.Name == "EgyptAir")
                .ToListAsync();
            Console.WriteLine($"- EgyptAir Employees Count: {employees.Count}");

            // e. Show all transactions (id, description, amount) recorded by "EgyptAir".
            var transactions = await dbContext.Transactions
                .Where(t => t.Airline.Name == "EgyptAir")
                .Select(t => new { t.Id, t.Description, t.Amount })
                .ToListAsync();
            Console.WriteLine($"- EgyptAir Transactions Count: {transactions.Count}");
            if (transactions.Count > 0)
            {
                Console.WriteLine($"  Example Transaction: ID {transactions.First().Id}, Desc: {transactions.First().Description}, Amount: {transactions.First().Amount}");
            }

            // f. Get the total number of employees working in each airline.
            var totals = await dbContext.Airlines
                .Select(a => new { AirlineName = a.Name, TotalEmployees = a.Employees.Count() })
                .OrderByDescending(t => t.TotalEmployees)
                .ToListAsync();

            Console.WriteLine("- Total Employees for each recorded airline:");
            foreach (var t in totals)
            {
                Console.WriteLine($"  {t.AirlineName}: {t.TotalEmployees}");
            }
        }

        public static async Task PerformUpdateOperation(AirlinesDbContext dbContext)
        {
            // g. Change the capacity of the “Model01” aircraft to 200.
            var aircraftToUpdate = await dbContext.AirCrafts
                .FirstOrDefaultAsync(ac => ac.Model == "Model01");

            if (aircraftToUpdate != null)
            {
                aircraftToUpdate.Capacity = 200;
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"Aircraft {aircraftToUpdate.Model} capacity successfully updated to 200.");
            }
            else
            {
                Console.WriteLine($"Aircraft Model01 was not found.");
            }
        }


        public static async Task PerformDeleteOperation(AirlinesDbContext dbContext)
        {
            // h. Delete all transactions older than 2020.
            var rowsAffected = await dbContext.Transactions
                .Where(t => t.Date.Year < 2020)
                .ExecuteDeleteAsync();

            Console.WriteLine($"- {rowsAffected} transactions older than 2020 were deleted.");
        }
    }
}