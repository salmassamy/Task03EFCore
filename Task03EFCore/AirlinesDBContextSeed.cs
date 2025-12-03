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
            // التحقق من وجود EgyptAir
            if (await dbContext.Airlines.AnyAsync(a => a.Name == "EgyptAir")) return false;

            try
            {
                // 1. إضافة شركة الطيران (EgyptAir)
                var egyptAir = new Airline
                {
                    Name = "EgyptAir",
                    ContactPerson = "Ahmed Ali",
                    Address = "Cairo",
                    // ... (إضافة الهواتف)
                    Phones = new List<Phone>
                    {
                        new Phone { PhoneNumber = "0123456789" },
                        new Phone { PhoneNumber = "0113654789" }
                    }
                };
                dbContext.Airlines.Add(egyptAir);
                await dbContext.SaveChangesAsync(); // حفظ هنا للحصول على egyptAir.Id

                // 2. إضافة الطائرة (Aircraft)
                var newAircraft = new AirCraft
                {
                    Model = "Model01",
                    Capacity = 180,
                    AirlineId = egyptAir.Id
                };
                dbContext.AirCrafts.Add(newAircraft);

                // =========================================================
                // 3. إضافة الموظفين والمؤهلات (التعديل الرئيسي)
                // =========================================================
                var pilot = new Employee
                {
                    Name = "Captain Adel",
                    Position = "Pilot",
                    Salary = (int)75000.00m,
                    AirlineId = egyptAir.Id,
                    Qualifications = new List<Qualification>
                    {
                        new Qualification { QualificationName = "ATPL License" },
                        new Qualification { QualificationName = "A320 Type Rating" }
                    }
                };
                dbContext.Employees.Add(pilot);

                var flightAttendant = new Employee
                {
                    Name = "Sara Hassan",
                    Position = "Flight Attendant",
                    Salary = (int)35000.00m,
                    AirlineId = egyptAir.Id
                };
                dbContext.Employees.Add(flightAttendant);
                // =========================================================

                // 4. إضافة المعاملات (Transaction)
                dbContext.Transactions.Add(new Transaction
                {
                    Date = DateTime.Today.AddYears(-10),
                    Description = "Tickets",
                    Amount = 50000.00m,
                    AirlineId = egyptAir.Id
                });

                // 5. إضافة المسار (Route) - تصحيح أسماء الخصائص
                var newRoute = new Route
                {
                    SourceCity = "Cairo", // تم التصحيح
                    DestinationCity = "Dubai", // تم التصحيح
                    Classification = "International",
                    Distance = 2400
                };
                dbContext.Routes.Add(newRoute);

                await dbContext.SaveChangesAsync(); // حفظ هنا للحصول على IDs

                // 6. إضافة التعيين (AssignedFlight)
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