using ELeavePass.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ELeavePass.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<GatePass> GatePasses { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // GatePass → Faculty
            modelBuilder.Entity<GatePass>()
                .HasOne(g => g.Faculty)
                .WithMany()
                .HasForeignKey(g => g.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            // GatePass → HOD
            modelBuilder.Entity<GatePass>()
                .HasOne(g => g.Hod)
                .WithMany()
                .HasForeignKey(g => g.HodId)
                .OnDelete(DeleteBehavior.Restrict);

            // GatePass → Student
            modelBuilder.Entity<GatePass>()
                .HasOne(g => g.Student)
                .WithMany(s => s.GatePasses)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // User → Student (one to one)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Student)
                .WithOne(s => s.User)
                .HasForeignKey<Student>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student → Faculty (assigned faculty)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Faculty)
                .WithMany()
                .HasForeignKey(s => s.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==================== SEED DATA ====================

            // Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Computer Science", Code = "CSE" },
                new Department { Id = 2, Name = "Electronics", Code = "ECE" },
                new Department { Id = 3, Name = "Mechanical", Code = "MECH" },
                new Department { Id = 4, Name = "Civil", Code = "CIVIL" }
            );

            // Users
            modelBuilder.Entity<User>().HasData(

                // Admin
                new User
                {
                    Id = 1,
                    Name = "Super Admin",
                    Email = "admin@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin",
                    DepartmentId = 1
                },

                // HODs — one per department
                new User
                {
                    Id = 2,
                    Name = "Dr. R. Prasad",
                    Email = "hod.cse@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Hod@123"),
                    Role = "HOD",
                    DepartmentId = 1
                },
                new User
                {
                    Id = 3,
                    Name = "Dr. S. Meenakshi",
                    Email = "hod.ece@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Hod@123"),
                    Role = "HOD",
                    DepartmentId = 2
                },
                new User
                {
                    Id = 4,
                    Name = "Dr. P. Venkatesh",
                    Email = "hod.mech@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Hod@123"),
                    Role = "HOD",
                    DepartmentId = 3
                },
                new User
                {
                    Id = 5,
                    Name = "Dr. K. Ramesh",
                    Email = "hod.civil@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Hod@123"),
                    Role = "HOD",
                    DepartmentId = 4
                },

                // Faculty — CSE
                new User
                {
                    Id = 6,
                    Name = "Mrs. K. Shirisha",
                    Email = "faculty1@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Faculty@123"),
                    Role = "Faculty",
                    DepartmentId = 1
                },
                new User
                {
                    Id = 7,
                    Name = "Mr. P. Kumar",
                    Email = "faculty2@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Faculty@123"),
                    Role = "Faculty",
                    DepartmentId = 1
                },

                // Faculty — ECE
                new User
                {
                    Id = 8,
                    Name = "Mrs. R. Lakshmi",
                    Email = "faculty3@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Faculty@123"),
                    Role = "Faculty",
                    DepartmentId = 2
                },
                new User
                {
                    Id = 9,
                    Name = "Mr. S. Arun",
                    Email = "faculty4@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Faculty@123"),
                    Role = "Faculty",
                    DepartmentId = 2
                },

                // Students — CSE
                new User
                {
                    Id = 10,
                    Name = "Bachhu Yogishwar",
                    Email = "student1@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                    Role = "Student",
                    DepartmentId = 1
                },
                new User
                {
                    Id = 11,
                    Name = "Boge Shiva Teja",
                    Email = "student2@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                    Role = "Student",
                    DepartmentId = 1
                },
                new User
                {
                    Id = 12,
                    Name = "Avula Adharsh",
                    Email = "student3@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                    Role = "Student",
                    DepartmentId = 1
                },

                // Student — ECE
                new User
                {
                    Id = 13,
                    Name = "Ravi Kumar",
                    Email = "student4@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                    Role = "Student",
                    DepartmentId = 2
                },

                // Student — MECH
                new User
                {
                    Id = 14,
                    Name = "Kiran Reddy",
                    Email = "student5@telangana.edu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                    Role = "Student",
                    DepartmentId = 3
                }
            );

            // Students
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    UserId = 10,
                    RollNumber = "236260903L",
                    Year = 3,
                    DepartmentId = 1,
                    FacultyId = 6,
                    GuardianName = "Yogishwar Sr.",
                    GuardianEmail = "guardian1@gmail.com",
                    GuardianPhone = "9876543210"
                },
                new Student
                {
                    Id = 2,
                    UserId = 11,
                    RollNumber = "236260902L",
                    Year = 3,
                    DepartmentId = 1,
                    FacultyId = 6,
                    GuardianName = "Shiva Sr.",
                    GuardianEmail = "guardian2@gmail.com",
                    GuardianPhone = "9876543211"
                },
                new Student
                {
                    Id = 3,
                    UserId = 12,
                    RollNumber = "236260905L",
                    Year = 3,
                    DepartmentId = 1,
                    FacultyId = 7,
                    GuardianName = "Adharsh Sr.",
                    GuardianEmail = "guardian3@gmail.com",
                    GuardianPhone = "9876543212"
                },
                new Student
                {
                    Id = 4,
                    UserId = 13,
                    RollNumber = "226360101L",
                    Year = 2,
                    DepartmentId = 2,
                    FacultyId = 8,
                    GuardianName = "Kumar Sr.",
                    GuardianEmail = "guardian4@gmail.com",
                    GuardianPhone = "9876543213"
                },
                new Student
                {
                    Id = 5,
                    UserId = 14,
                    RollNumber = "226360201L",
                    Year = 2,
                    DepartmentId = 3,
                    FacultyId = null,
                    GuardianName = "Reddy Sr.",
                    GuardianEmail = "guardian5@gmail.com",
                    GuardianPhone = "9876543214"
                }
            );

            // Attendance
            modelBuilder.Entity<Attendance>().HasData(

                // Student 1 — Bachhu Yogishwar (CSE)
                new Attendance { Id = 1, StudentId = 1, Subject = "Mathematics", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 2, StudentId = 1, Subject = "Mathematics", Date = new DateTime(2026, 4, 2), IsPresent = true },
                new Attendance { Id = 3, StudentId = 1, Subject = "Mathematics", Date = new DateTime(2026, 4, 3), IsPresent = false },
                new Attendance { Id = 4, StudentId = 1, Subject = "Mathematics", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 5, StudentId = 1, Subject = "Mathematics", Date = new DateTime(2026, 4, 8), IsPresent = true },
                new Attendance { Id = 6, StudentId = 1, Subject = "Data Structures", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 7, StudentId = 1, Subject = "Data Structures", Date = new DateTime(2026, 4, 2), IsPresent = true },
                new Attendance { Id = 8, StudentId = 1, Subject = "Data Structures", Date = new DateTime(2026, 4, 3), IsPresent = true },
                new Attendance { Id = 9, StudentId = 1, Subject = "Data Structures", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 10, StudentId = 1, Subject = "Data Structures", Date = new DateTime(2026, 4, 8), IsPresent = false },
                new Attendance { Id = 11, StudentId = 1, Subject = "DBMS", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 12, StudentId = 1, Subject = "DBMS", Date = new DateTime(2026, 4, 2), IsPresent = false },
                new Attendance { Id = 13, StudentId = 1, Subject = "DBMS", Date = new DateTime(2026, 4, 3), IsPresent = true },
                new Attendance { Id = 14, StudentId = 1, Subject = "DBMS", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 15, StudentId = 1, Subject = "DBMS", Date = new DateTime(2026, 4, 8), IsPresent = true },
                new Attendance { Id = 16, StudentId = 1, Subject = "OS", Date = new DateTime(2026, 4, 1), IsPresent = false },
                new Attendance { Id = 17, StudentId = 1, Subject = "OS", Date = new DateTime(2026, 4, 2), IsPresent = false },
                new Attendance { Id = 18, StudentId = 1, Subject = "OS", Date = new DateTime(2026, 4, 3), IsPresent = true },
                new Attendance { Id = 19, StudentId = 1, Subject = "OS", Date = new DateTime(2026, 4, 7), IsPresent = false },
                new Attendance { Id = 20, StudentId = 1, Subject = "OS", Date = new DateTime(2026, 4, 8), IsPresent = true },

                // Student 2 — Boge Shiva Teja (CSE) — low attendance
                new Attendance { Id = 21, StudentId = 2, Subject = "Mathematics", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 22, StudentId = 2, Subject = "Mathematics", Date = new DateTime(2026, 4, 2), IsPresent = false },
                new Attendance { Id = 23, StudentId = 2, Subject = "Mathematics", Date = new DateTime(2026, 4, 3), IsPresent = false },
                new Attendance { Id = 24, StudentId = 2, Subject = "Mathematics", Date = new DateTime(2026, 4, 7), IsPresent = false },
                new Attendance { Id = 25, StudentId = 2, Subject = "Mathematics", Date = new DateTime(2026, 4, 8), IsPresent = true },
                new Attendance { Id = 26, StudentId = 2, Subject = "Data Structures", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 27, StudentId = 2, Subject = "Data Structures", Date = new DateTime(2026, 4, 2), IsPresent = false },
                new Attendance { Id = 28, StudentId = 2, Subject = "Data Structures", Date = new DateTime(2026, 4, 3), IsPresent = false },
                new Attendance { Id = 29, StudentId = 2, Subject = "Data Structures", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 30, StudentId = 2, Subject = "Data Structures", Date = new DateTime(2026, 4, 8), IsPresent = false },
                new Attendance { Id = 31, StudentId = 2, Subject = "DBMS", Date = new DateTime(2026, 4, 1), IsPresent = false },
                new Attendance { Id = 32, StudentId = 2, Subject = "DBMS", Date = new DateTime(2026, 4, 2), IsPresent = false },
                new Attendance { Id = 33, StudentId = 2, Subject = "DBMS", Date = new DateTime(2026, 4, 3), IsPresent = true },
                new Attendance { Id = 34, StudentId = 2, Subject = "DBMS", Date = new DateTime(2026, 4, 7), IsPresent = false },
                new Attendance { Id = 35, StudentId = 2, Subject = "DBMS", Date = new DateTime(2026, 4, 8), IsPresent = false },

                // Student 3 — Avula Adharsh (CSE) — good attendance
                new Attendance { Id = 36, StudentId = 3, Subject = "Mathematics", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 37, StudentId = 3, Subject = "Mathematics", Date = new DateTime(2026, 4, 2), IsPresent = true },
                new Attendance { Id = 38, StudentId = 3, Subject = "Mathematics", Date = new DateTime(2026, 4, 3), IsPresent = true },
                new Attendance { Id = 39, StudentId = 3, Subject = "Mathematics", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 40, StudentId = 3, Subject = "Mathematics", Date = new DateTime(2026, 4, 8), IsPresent = false },
                new Attendance { Id = 41, StudentId = 3, Subject = "Data Structures", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 42, StudentId = 3, Subject = "Data Structures", Date = new DateTime(2026, 4, 2), IsPresent = true },
                new Attendance { Id = 43, StudentId = 3, Subject = "Data Structures", Date = new DateTime(2026, 4, 3), IsPresent = false },
                new Attendance { Id = 44, StudentId = 3, Subject = "Data Structures", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 45, StudentId = 3, Subject = "Data Structures", Date = new DateTime(2026, 4, 8), IsPresent = true },
                new Attendance { Id = 46, StudentId = 3, Subject = "DBMS", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 47, StudentId = 3, Subject = "DBMS", Date = new DateTime(2026, 4, 2), IsPresent = true },
                new Attendance { Id = 48, StudentId = 3, Subject = "DBMS", Date = new DateTime(2026, 4, 3), IsPresent = true },
                new Attendance { Id = 49, StudentId = 3, Subject = "DBMS", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 50, StudentId = 3, Subject = "DBMS", Date = new DateTime(2026, 4, 8), IsPresent = false },

                // Student 4 — Ravi Kumar (ECE)
                new Attendance { Id = 51, StudentId = 4, Subject = "Circuit Theory", Date = new DateTime(2026, 4, 1), IsPresent = true },
                new Attendance { Id = 52, StudentId = 4, Subject = "Circuit Theory", Date = new DateTime(2026, 4, 2), IsPresent = true },
                new Attendance { Id = 53, StudentId = 4, Subject = "Circuit Theory", Date = new DateTime(2026, 4, 3), IsPresent = false },
                new Attendance { Id = 54, StudentId = 4, Subject = "Circuit Theory", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 55, StudentId = 4, Subject = "Circuit Theory", Date = new DateTime(2026, 4, 8), IsPresent = true },
                new Attendance { Id = 56, StudentId = 4, Subject = "Electronics", Date = new DateTime(2026, 4, 1), IsPresent = false },
                new Attendance { Id = 57, StudentId = 4, Subject = "Electronics", Date = new DateTime(2026, 4, 2), IsPresent = false },
                new Attendance { Id = 58, StudentId = 4, Subject = "Electronics", Date = new DateTime(2026, 4, 3), IsPresent = false },
                new Attendance { Id = 59, StudentId = 4, Subject = "Electronics", Date = new DateTime(2026, 4, 7), IsPresent = true },
                new Attendance { Id = 60, StudentId = 4, Subject = "Electronics", Date = new DateTime(2026, 4, 8), IsPresent = false }
            );
        }
    }
}