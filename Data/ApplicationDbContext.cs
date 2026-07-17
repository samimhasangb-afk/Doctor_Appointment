using Microsoft.EntityFrameworkCore;
using HosceDoctor_Appointment.Models.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace HosceDoctor_Appointment.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Email = "admin@hosce.com",
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = Constants.Roles.Admin,
                    FullName = "System Administrator",
                    PhoneNumber = "+8801234567890",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );

            // Seed Doctor User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 2,
                    Email = "doctor@hosce.com",
                    Username = "doctor1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor@123"),
                    Role = Constants.Roles.Doctor,
                    FullName = "Dr. John Smith",
                    PhoneNumber = "+8801234567891",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );

            // Seed Patient User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 3,
                    Email = "patient@hosce.com",
                    Username = "patient1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Patient@123"),
                    Role = Constants.Roles.Patient,
                    FullName = "Jane Doe",
                    PhoneNumber = "+8801234567892",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );

            // Seed Doctor Profile
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor
                {
                    Id = 1,
                    UserId = 2,
                    Specialization = "Cardiology",
                    Qualifications = "MD, FACC",
                    Experience = "15 years",
                    ClinicAddress = "123 Medical Center, Dhaka",
                    ConsultationFee = "1000",
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed Patient Profile
            modelBuilder.Entity<Patient>().HasData(
                new Patient
                {
                    Id = 1,
                    UserId = 3,
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Gender = "Female",
                    Address = "456 Patient Lane, Dhaka",
                    BloodGroup = "A+",
                    MedicalHistory = "No significant history",
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}