using ELeavePass.Infrastructure.Data;
using ELeavePass.Application.DTOs.Student;
using ELeavePass.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELeavePass.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // Admin — get all students
        [HttpGet]
        [Authorize(Roles = "Admin,HOD,Faculty")]
        public async Task<IActionResult> GetAll()
        {
            var students = await _context.Students
                .Include(s => s.User)
                .ThenInclude(u => u.Department)
                .Select(s => new
                {
                    s.Id,
                    s.RollNumber,
                    s.Year,
                    s.GuardianName,
                    s.GuardianEmail,
                    s.GuardianPhone,
                    Name = s.User.Name,
                    Email = s.User.Email,
                    Department = s.User.Department != null ? s.User.Department.Name : ""
                })
                .ToListAsync();

            return Ok(students);
        }

        // Get single student
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .ThenInclude(u => u.Department)
                .Include(s => s.Attendances)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            var attendanceBySubject = student.Attendances
                .GroupBy(a => a.Subject)
                .Select(g => new
                {
                    Subject = g.Key,
                    Total = g.Count(),
                    Present = g.Count(a => a.IsPresent),
                    Percentage = Math.Round((double)g.Count(a => a.IsPresent) / g.Count() * 100, 1)
                });

            return Ok(new
            {
                student.Id,
                student.RollNumber,
                student.Year,
                student.GuardianName,
                student.GuardianEmail,
                student.GuardianPhone,
                Name = student.User.Name,
                Email = student.User.Email,
                Department = student.User.Department?.Name,
                Attendance = attendanceBySubject
            });
        }

        // Admin — create student
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateStudentDto req)
        {
            if (await _context.Users.AnyAsync(u => u.Email == req.Email))
                return BadRequest(new { message = "Email already exists" });
            if (await _context.Students.AnyAsync(s => s.RollNumber == req.RollNumber))
                return BadRequest(new { message = "Roll number already exists" });

            var user = new User
            {
                Name = req.Name,
                Email = req.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                Role = "Student",
                DepartmentId = req.DepartmentId
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var student = new Student
            {
                UserId = user.Id,
                RollNumber = req.RollNumber,
                Year = req.Year,
                DepartmentId = req.DepartmentId,
                FacultyId = req.FacultyId,
                GuardianName = req.GuardianName,
                GuardianEmail = req.GuardianEmail,
                GuardianPhone = req.GuardianPhone
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Student created", studentId = student.Id });
        }

        // Add endpoint to get faculty list for dropdown
        [HttpGet("faculty-list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetFacultyList()
        {
            var faculty = await _context.Users
                .Where(u => u.Role == "Faculty")
                .Select(u => new { u.Id, u.Name, u.Email })
                .ToListAsync();
            return Ok(faculty);
        }

        // Admin — delete student
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            _context.Users.Remove(student.User);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Student deleted successfully" });
        }

        [HttpGet("hod-list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetHodList()
        {
            var hods = await _context.Users
                .Include(u => u.Department)
                .Where(u => u.Role == "HOD")
                .Select(u => new {
                    u.Id,
                    u.Name,
                    u.Email,
                    DepartmentId = u.DepartmentId ?? 0,
                    Department = u.Department != null
                        ? u.Department.Name : ""
                })
                .ToListAsync();
            return Ok(hods);
        }
    }
    
}