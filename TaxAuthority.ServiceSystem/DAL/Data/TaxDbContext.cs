using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data;

public class TaxDbContext : DbContext
{
    public TaxDbContext(DbContextOptions<TaxDbContext> options) : base(options) { }

    public DbSet<Office> Offices { get; set; }
    public DbSet<ServiceTicket> ServiceTickets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // הגדרת TPH (Table Per Hierarchy) - כל סוגי המשרדים באותה טבלה
        // Discriminator: OfficeType מבחין בין Field ל-Management
        modelBuilder.Entity<Office>()
            .HasDiscriminator<string>("OfficeType")
            .HasValue<FieldOffice>("Field")
            .HasValue<ManagementOffice>("Management");

        // אינדקס ייחודי על קוד משרד
        modelBuilder.Entity<Office>()
            .HasIndex(o => o.OfficeCode)
            .IsUnique();

        // קשר 1:רבים - Office → ServiceTickets
        modelBuilder.Entity<ServiceTicket>()
            .HasOne(t => t.Office)
            .WithMany(o => o.Tickets)
            .HasForeignKey(t => t.OfficeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed Data - נתונים ראשוניים
        modelBuilder.Entity<FieldOffice>().HasData(
            new FieldOffice { Id = 1, OfficeCode = "AKO-001", Name = "משרד חקירות עכו", Phone = "04-9876543", HasPublicReception = true, ReceptionAddress = "בן עמי 1, עכו" }
        );

        modelBuilder.Entity<ManagementOffice>().HasData(
            new ManagementOffice { Id = 2, OfficeCode = "JRS-MGT", Name = "הנהלת רשות המיסים", Phone = "02-1234567", ProfessionalManager = "ישראל ישראלי" }
        );

        modelBuilder.Entity<ServiceTicket>().HasData(
            new ServiceTicket { Id = 1, RequestType = "ציוד", Description = "מבקש מקלדת חדשה", Status = "פתוח", OfficeId = 1 },
            new ServiceTicket { Id = 2, RequestType = "מחשוב", Description = "תיקון מסך מחשב", Status = "פתוח", OfficeId = 1 },
            new ServiceTicket { Id = 3, RequestType = "תחזוקה", Description = "הזמנת ציוד משרדי", Status = "טופל", OfficeId = 2 }
        );

        base.OnModelCreating(modelBuilder);
    }
}