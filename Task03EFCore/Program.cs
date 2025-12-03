using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;
using Task03EFCore.Models; 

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

                // Sections D, E, F, G, H 

                Console.WriteLine("\n--- 2. Select Operations (Read) ---");
                await PerformSelectOperationsBasic(dbContext); // (d, e, f)

                Console.WriteLine("\n--- 3. Update Operation ---");
                await PerformUpdateOperation(dbContext); // (g)

                Console.WriteLine("\n--- 4. Delete Operation ---");
                await PerformDeleteOperation(dbContext); // (h)

                // Sections A & B 
                await PerformSelectOperationsAdvanced(dbContext);

                // Section C 
                await PerformInheritanceOperations(dbContext);
            }
        }

    
        public static async Task PerformSelectOperationsBasic(AirlinesDbContext dbContext)
        {
            // d. Select all employees who work in "EgyptAir".
            var employees = await dbContext.Employees
                .Where(e => e.Airline!.Name == "EgyptAir")
                .ToListAsync();
            Console.WriteLine($"\n- EgyptAir Employees Count (d): {employees.Count}");

            // e. Show all transactions (id, description, amount) recorded by "EgyptAir".
            var transactions = await dbContext.Transactions
                .Where(t => t.Airline!.Name == "EgyptAir")
                .Select(t => new { t.Id, t.Description, t.Amount })
                .ToListAsync();
            Console.WriteLine($"- EgyptAir Transactions Count (e): {transactions.Count}");
            if (transactions.Count > 0)
            {
                Console.WriteLine($"  Example Transaction: ID {transactions.First().Id}, Desc: {transactions.First().Description}, Amount: {transactions.First().Amount}");
            }

            // f. Get the total number of employees working in each airline.
            var totals = await dbContext.Airlines
                .Select(a => new { AirlineName = a.Name, TotalEmployees = a.Employees!.Count() })
                .OrderByDescending(t => t.TotalEmployees)
                .ToListAsync();

            Console.WriteLine("- Total Employees for each recorded airline (f):");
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

        // Sections A & B 
        private static async Task PerformSelectOperationsAdvanced(AirlinesDbContext dbContext)
        {
            Console.WriteLine("\n\n--- SECTION A: Basic LINQ Queries (A1, A2, A3) ---");

            // A1. Select all Airlines
            var allAirlines = await dbContext.Airlines.ToListAsync();
            Console.WriteLine($"\nA1. All Airlines ({allAirlines.Count} records):");
            // عرض أول 3 سجلات فقط
            allAirlines.Take(3).ToList().ForEach(a => Console.WriteLine($"- ID: {a.Id}, Name: {a.Name}, Country: {a.Address}"));

            // A2. Select Employees earning more than 50000
            var richEmployees = await dbContext.Employees
                .Where(e => e.Salary > 50000)
                .Select(e => new { e.Name, e.Salary })
                .ToListAsync();
            Console.WriteLine($"\nA2. Employees earning > 50000 ({richEmployees.Count} records):");
            richEmployees.Take(3).ToList().ForEach(e => Console.WriteLine($"- Name: {e.Name}, Salary: {e.Salary}"));

            // A3. Group Routes by Source City
            var routesBySource = await dbContext.Routes
                .GroupBy(r => r.SourceCity)
                .Select(g => new { City = g.Key, Count = g.Count() })
                .ToListAsync();
            Console.WriteLine("\nA3. Routes grouped by Source City:");
            routesBySource.ForEach(r => Console.WriteLine($"- City: {r.City}, Routes Count: {r.Count}"));


            Console.WriteLine("\n\n--- SECTION B: Relationship and Join Queries (B1, B2, B3) ---");

            // B1. Employees with their Qualifications (One-to-Many Join)
            var employeesWithQualifications = await dbContext.Employees
                .Include(e => e.Qualifications)
                .Where(e => e.Qualifications.Any())
                .Select(e => new
                {
                    EmployeeName = e.Name,
                    Qualifications = e.Qualifications.Select(q => q.QualificationName)
                })
                .Take(3)
                .ToListAsync();

            Console.WriteLine($"\nB1. Employees and their Qualifications (Top 3):");
            employeesWithQualifications.ForEach(e =>
                Console.WriteLine($"- {e.EmployeeName}: {string.Join(", ", e.Qualifications)}")
            );

            // B2. AirCraft and its Crew (One-to-One Join)
            var airCraftsWithCrew = await dbContext.AirCrafts
                .Include(ac => ac.Crew)
                .Select(ac => new
                {
                    Model = ac.Model,
                    CrewName = ac.Crew != null ? ac.Crew.Name : "N/A"
                })
                .Take(3)
                .ToListAsync();

            Console.WriteLine($"\nB2. AirCrafts and their Crew (Top 3):");
            airCraftsWithCrew.ForEach(ac =>
                Console.WriteLine($"- AirCraft Model: {ac.Model}, Crew Head: {ac.CrewName}")
            );
            // B3. Assigned Flights Details (Many-to-Many Join)
            var assignedDetails = await dbContext.AssignedFlights
                .Include(a => a.AirCraft)
                .Include(a => a.Route)
                .Select(a => new
                {
                    a.Departure,
                    AirCraftModel = a.AirCraft!.Model,
                   
                    RouteDetails = $"{a.Route!.SourceCity} -> {a.Route!.DestinationCity}"
                })
                .OrderByDescending(a => a.Departure)
                .Take(3)
                .ToListAsync();

            Console.WriteLine($"\nB3. Assigned Flight Details (Top 3 Recent):");
            assignedDetails.ForEach(d =>
              assignedDetails.ForEach(d =>
          Console.WriteLine($"- {d.Departure:d}: {d.RouteDetails} using {d.AirCraftModel}")
           ) ); 
        }
        // Section C 
        private static async Task PerformInheritanceOperations(AirlinesDbContext dbContext)
        {
            Console.WriteLine("\n\n--- SECTION C: Inheritance Mapping (TPH, TPT, TPC) ---");

            // 1. TPH (Table Per Hierarchy) 
            dbContext.Vehicles.Add(new Car { Model = "Sedan", Speed = 180, NumberOfDoors = 4 });
            dbContext.Vehicles.Add(new Bus { Model = "CityBus", Speed = 100, Capacity = 50 });

            // 2. TPT (Table Per Type) 
            dbContext.Payments.Add(new CreditCardPayment { Amount = 50.50m, CardNumber = "XXXX-XXXX-1234" });
            dbContext.Payments.Add(new CashPayment { Amount = 10.00m, Currency = "USD" });

            // 3. TPC (Table Per Concrete Class) 
            dbContext.Products.Add(new Book { Name = "EF Core Guide", Author = "MS Docs" });
            dbContext.Products.Add(new Electronics { Name = "Laptop X", Brand = "TechCorp" });

            await dbContext.SaveChangesAsync();
            Console.WriteLine("- Added 6 records across TPH, TPT, and TPC tables.");

            // TPH  (Vehicles)
            var allVehicles = await dbContext.Vehicles.ToListAsync();
            Console.WriteLine($"- TPH Check: Total Vehicles in DB: {allVehicles.Count}");

            // TPT (Payments)
            var allPayments = await dbContext.Payments.ToListAsync();
            Console.WriteLine($"- TPT Check: Total Payments in DB: {allPayments.Count}");

            // TPC -  (Products)
            var allProducts = await dbContext.Products.ToListAsync();
            Console.WriteLine($"- TPC Check: Total Products in DB: {allProducts.Count}");
        }

    }
}