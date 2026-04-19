using ELeavePass.Application.DTOs.Attendance;
using ELeavePass.Domain.Entities;
using ELeavePass.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ELeavePass.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        // Get attendance for a student
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            var records = await _context.Attendances
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.Date)
                .Select(a => new AttendanceResponseDto
                {
                    Id = a.Id,
                    Subject = a.Subject,
                    Date = a.Date,
                    IsPresent = a.IsPresent
                })
                .ToListAsync();

            var summary = records
                .GroupBy(a => a.Subject)
                .Select(g => new
                {
                    Subject = g.Key,
                    Total = g.Count(),
                    Present = g.Count(a => a.IsPresent),
                    Percentage = Math.Round(
                        (double)g.Count(a => a.IsPresent) / g.Count() * 100, 1)
                });

            return Ok(new { records, summary });
        }

        // Faculty/Admin — mark attendance
        [HttpPost]
        [Authorize(Roles = "Faculty,Admin")]
        public async Task<IActionResult> Mark([FromBody] List<MarkAttendanceDto> dto)
        {
            foreach (var item in dto)
            {
                var existing = await _context.Attendances
                    .FirstOrDefaultAsync(a =>
                        a.StudentId == item.StudentId &&
                        a.Subject == item.Subject &&
                        a.Date.Date == item.Date.Date);

                if (existing != null)
                {
                    existing.IsPresent = item.IsPresent;
                }
                else
                {
                    _context.Attendances.Add(new Attendance
                    {
                        StudentId = item.StudentId,
                        Subject = item.Subject,
                        Date = item.Date,
                        IsPresent = item.IsPresent
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Attendance marked successfully" });
        }

        // HOD — students below 75%
        [HttpGet("below-threshold")]
        [Authorize(Roles = "HOD,Admin")]
        public async Task<IActionResult> GetBelowThreshold([FromQuery] double threshold = 75)
        {
            var students = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Attendances)
                .Where(s => s.Attendances.Any())
                .ToListAsync();

            var result = students
                .Select(s => new
                {
                    s.Id,
                    Name = s.User.Name,
                    s.RollNumber,
                    s.Year,
                    Percentage = Math.Round(
                        (double)s.Attendances.Count(a => a.IsPresent)
                        / s.Attendances.Count() * 100, 1)
                })
                .Where(s => s.Percentage < threshold)
                .OrderBy(s => s.Percentage)
                .ToList();

            return Ok(result);
        }
    }

    public class MarkAttendanceDto
    {
        public int StudentId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
}