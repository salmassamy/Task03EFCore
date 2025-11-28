using Task03EFCore.Models;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore;

namespace Task03EFCore
{
    public static class AirlinesDBContextSeed
    {
        public static async Task<bool> DataSeeding(AirlinesDbContext dbContext)
        {
            if (await dbContext.Airlines.AnyAsync(a => a.Name == "EgyptAir")) return false;

            try
            {
                var egyptAir = new Airline 
                {
                    Name = "EgyptAir",
                    ContactPerson = "Ahmed Ali",
                    Address = "Cairo",
                    Phones = new List<Phone>
                    {
                        new Phone { PhoneNumber = "0123456789" },
                        new Phone { PhoneNumber = "0113654789" }
                    }
                };
                dbContext.Airlines.Add(egyptAir);
                await dbContext.SaveChangesAsync();

                var newAircraft = new AirCraft 
                {
                    
                    Model = "Model01",
                    Capacity = 180,
                    AirlineId = egyptAir.Id 
                };
                dbContext.AirCrafts.Add(newAircraft);

                dbContext.Transactions.Add(new Transaction 
                {
                    Date = DateTime.Today.AddYears(-10),
                    Description = "Tickets",
                    Amount = 50000.00m,
                    AirlineId = egyptAir.Id
                });

                var newRoute = new Route 
                {
                    Origin = "Cairo",
                    Destination = "Dubai",
                    Classification = "International",
                    Distance = 2400
                };
                dbContext.Routes.Add(newRoute);
               
                await dbContext.SaveChangesAsync();

                var departureTime = DateTime.Today.AddDays(1);
                var assignment = new Assigned
                {
                    AirCraftId = newAircraft.Id, 
                    RouteId = newRoute.Id,     
                    Departure = departureTime,
                    Arrival = departureTime.AddHours(4),
                    NumOfPassengers = 0,
                    Price = 3000.00m
                };
                dbContext.AssignedFlights.Add(assignment);

                return await dbContext.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: An error occurred while saving the entity changes. Inner Exception: {ex.InnerException?.Message}");
                return false;
            }
        }
    }
}