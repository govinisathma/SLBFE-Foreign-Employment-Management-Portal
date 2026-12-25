using Microsoft.EntityFrameworkCore;
using SLBFE_API.Models;


namespace SLBFE_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        //Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // 🔹 Unique National ID (nullable allowed)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.NationalId)
                .IsUnique();

            // 🔹 Store Role as string instead of int (more readable DB)
            modelBuilder.Entity<User>()
                .Property(u => u.Role);
                

            // 🔹 Optional fields configuration
            modelBuilder.Entity<User>()
                .Property(u => u.NationalId)
                .IsRequired(false);

            modelBuilder.Entity<User>()
                .Property(u => u.Affiliation)
                .IsRequired(false);

         

            // 🔹 Default values
            modelBuilder.Entity<User>()
                .Property(u => u.IsActive)
                .HasDefaultValue(true);

            // =========================
            // RELATIONSHIPS
            // =========================

            modelBuilder.Entity<Qualification>()
                .HasOne(q => q.User)
                .WithMany(u => u.Qualifications)
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.User)
                .WithMany(u => u.Documents)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // User → Complaints (1 to many)
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.User)
                .WithMany(u => u.Complaints)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // User → EmergencyContacts (1 to many)
            modelBuilder.Entity<EmergencyContact>()
                .HasOne(ec => ec.User)
                .WithMany(u => u.EmergencyContacts)
                .HasForeignKey(ec => ec.UserId)
                .OnDelete(DeleteBehavior.NoAction);

           

            // =========================
            //  ENUM STORAGE AS STRING
            // =========================

            modelBuilder.Entity<Document>()
                .Property(d => d.DocumentType)
                .HasConversion<string>();

            modelBuilder.Entity<Document>()
                .Property(d => d.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Qualification>()
                .Property(d => d.Category)
                .HasConversion<string>();

            modelBuilder.Entity<Complaint>()
               .Property(d => d.ComplaintType)
               .HasConversion<string>();

          
        }
    }
}