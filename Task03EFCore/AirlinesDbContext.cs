using Microsoft.EntityFrameworkCore;
using Task03EFCore.Models;

namespace Task03EFCore
{
    public class AirlinesDbContext : DbContext
    {
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }
        public DbSet<AirCraft> AirCrafts { get; set; }
        public DbSet<Crew> Crews { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Assigned> AssignedFlights { get; set; }
        // ----------------------------------------------------------
        // ------------ Additional Entities for Task 04 ------------
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Product> Products { get; set; }
        //-------------------------------------------------------

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-IDCGHCE\\SQLEXPRESS;Database=AirlinesDB;Trusted_Connection=true;TrustServerCertificate=true");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Phone>()
                .HasKey(p => new { p.AirlineId, p.PhoneNumber });

            modelBuilder.Entity<Qualification>()
                .HasKey(q => new { q.EmployeeId, q.QualificationName });

            modelBuilder.Entity<Assigned>()
                .HasKey(a => new { a.AirCraftId, a.RouteId, a.Departure });


            modelBuilder.Entity<Crew>()
                .HasOne(c => c.AirCraft)
                .WithOne(ac => ac.Crew)
                .HasForeignKey<Crew>(c => c.AirCraftId)
                .IsRequired();

            modelBuilder.Entity<Assigned>()
                .HasOne(a => a.AirCraft).WithMany(ac => ac.Assignments).HasForeignKey(a => a.AirCraftId);

            modelBuilder.Entity<Assigned>()
                .HasOne(a => a.Route).WithMany(r => r.Assignments).HasForeignKey(a => a.RouteId);

            modelBuilder.Entity<Airline>().HasIndex(a => a.Name).IsUnique();
            modelBuilder.Entity<AirCraft>().HasIndex(ac => ac.Model).IsUnique();
            // ========================
            // Section C - Inheritance Mapping
            // ========================

            // 1. Table Per Hierarchy (TPH) for Vehicle
            // سيتم إنشاء جدول واحد (Vehicles_TPH) يحتوي على كل أعمدة Vehicle, Car, Bus
            modelBuilder.Entity<Vehicle>().ToTable("Vehicles_TPH");

            // 2. Table Per Type (TPT) for Payment
            // سيتم إنشاء جدول منفصل لكل نوع (Payment, CreditCardPayment, CashPayment)
            modelBuilder.Entity<Payment>().ToTable("Payments_TPT");
            modelBuilder.Entity<CreditCardPayment>().ToTable("CreditCardPayments_TPT");
            modelBuilder.Entity<CashPayment>().ToTable("CashPayments_TPT");

            // 3. Table Per Concrete Class (TPC) for Product
            // سيتم إنشاء جدولين فقط (Books_TPC و Electronics_TPC)، بدون جدول للفئة الأساسية Product.
            modelBuilder.Entity<Product>().UseTpcMappingStrategy();
            modelBuilder.Entity<Book>().ToTable("Books_TPC");
            modelBuilder.Entity<Electronics>().ToTable("Electronics_TPC");

            base.OnModelCreating(modelBuilder);
        
    }
    }
}