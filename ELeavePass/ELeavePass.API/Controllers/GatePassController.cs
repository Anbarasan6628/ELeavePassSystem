using ELeavePass.Application.DTOs.GatePass;
using ELeavePass.Application.Interfaces;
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
    public class GatePassController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly INotificationService _notification;

        public GatePassController(AppDbContext context, INotificationService notification)
        {
            _context = context;
            _notification = notification;
        }

        // Student — create gate pass request
        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create([FromBody] CreateGatePassDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return NotFound(new { message = "Student not found" });

            var gatePass = new GatePass
            {
                StudentId = student.Id,
                Reason = dto.Reason,
                Destination = dto.Destination,
                LeaveDate = dto.LeaveDate,
                RequestDate = DateTime.UtcNow,
                Status = "Pending"
            };

            _context.GatePasses.Add(gatePass);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Gate pass request submitted", id = gatePass.Id });
        }

        // Student — get own gate passes
        [HttpGet("my")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyPasses()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return NotFound();

            var passes = await _context.GatePasses
                .Include(g => g.Faculty)
                .Include(g => g.Hod)
                .Where(g => g.StudentId == student.Id)
                .OrderByDescending(g => g.RequestDate)
                .Select(g => new GatePassResponseDto
                {
                    Id = g.Id,
                    StudentName = student.User.Name,
                    RollNumber = student.RollNumber,
                    Reason = g.Reason,
                    Destination = g.Destination,
                    RequestDate = g.RequestDate,
                    LeaveDate = g.LeaveDate,
                    Status = g.Status,
                    FacultyName = g.Faculty != null ? g.Faculty.Name : null,
                    FacultyRemark = g.FacultyRemark,
                    FacultyActionDate = g.FacultyActionDate,
                    HodName = g.Hod != null ? g.Hod.Name : null,
                    HodRemark = g.HodRemark,
                    HodActionDate = g.HodActionDate
                })
                .ToListAsync();

            return Ok(passes);
        }

        // Faculty — get all pending requests
        [HttpGet("pending")]
        [Authorize(Roles = "Faculty")]
        public async Task<IActionResult> GetPendingForFaculty()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var passes = await _context.GatePasses
                .Include(g => g.Student).ThenInclude(s => s.User)
                .Include(g => g.Student).ThenInclude(s => s.Attendances)
                .Where(g => g.Status == "Pending" && g.Student.FacultyId == userId)
                .OrderByDescending(g => g.RequestDate)
                .ToListAsync();

            var result = passes.Select(g => new
            {
                g.Id,
                StudentName = g.Student.User.Name,
                g.Student.RollNumber,
                g.Reason,
                g.Destination,
                g.RequestDate,
                g.LeaveDate,
                g.Status,
                AttendancePercentage = g.Student.Attendances.Any()
                    ? Math.Round((double)g.Student.Attendances.Count(a => a.IsPresent)
                        / g.Student.Attendances.Count() * 100, 1) : 0,
                IsHighAlert = g.Student.Attendances.Any() &&
                    ((double)g.Student.Attendances.Count(a => a.IsPresent)
                        / g.Student.Attendances.Count() * 100) < 75,
                AttendanceBySubject = g.Student.Attendances
                    .GroupBy(a => a.Subject)
                    .Select(s => new {
                        Subject = s.Key,
                        Percentage = Math.Round((double)s.Count(a => a.IsPresent) / s.Count() * 100, 1)
                    })
            });

            return Ok(result);
        }

        // Faculty — approve or reject
        [HttpPut("{id}/faculty")]
        [Authorize(Roles = "Faculty")]
        public async Task<IActionResult> FacultyAction(
            int id, [FromBody] UpdateGatePassStatusDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var gatePass = await _context.GatePasses
                .Include(g => g.Student)
                    .ThenInclude(s => s.User)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (gatePass == null)
                return NotFound();

            if (gatePass.Status != "Pending")
                return BadRequest(new { message = "Request already actioned" });

            gatePass.FacultyId = userId;
            gatePass.FacultyRemark = dto.Remark;
            gatePass.FacultyActionDate = DateTime.UtcNow;
            gatePass.Status = dto.Status == "Approved"
                ? "FacultyApproved" : "Rejected";

            await _context.SaveChangesAsync();

            // Send notification
            await _notification.SendGatePassStatusNotificationAsync(
                gatePass.Student.User.Email,
                gatePass.Student.User.Name,
                gatePass.Student.GuardianEmail,
                gatePass.Student.GuardianPhone,
                gatePass.Status,
                dto.Remark ?? ""
            );

            return Ok(new { message = $"Gate pass {gatePass.Status}" });
        }

        // HOD — get faculty approved requests
        [HttpGet("hod-pending")]
        [Authorize(Roles = "HOD")]
        public async Task<IActionResult> GetPendingForHod()
        {
            var passes = await _context.GatePasses
                .Include(g => g.Student)
                    .ThenInclude(s => s.User)
                .Include(g => g.Faculty)
                .Include(g => g.Student)
                    .ThenInclude(s => s.Attendances)
                .Where(g => g.Status == "FacultyApproved")
                .OrderByDescending(g => g.RequestDate)
                .Select(g => new GatePassResponseDto
                {
                    Id = g.Id,
                    StudentName = g.Student.User.Name,
                    RollNumber = g.Student.RollNumber,
                    Reason = g.Reason,
                    Destination = g.Destination,
                    RequestDate = g.RequestDate,
                    LeaveDate = g.LeaveDate,
                    Status = g.Status,
                    FacultyName = g.Faculty != null ? g.Faculty.Name : null,
                    FacultyRemark = g.FacultyRemark,
                    FacultyActionDate = g.FacultyActionDate,
                    AttendancePercentage = g.Student.Attendances.Any()
                        ? Math.Round(
                            (double)g.Student.Attendances.Count(a => a.IsPresent)
                            / g.Student.Attendances.Count() * 100, 1)
                        : 0
                })
                .ToListAsync();

            return Ok(passes);
        }

        // HOD — approve or reject
        [HttpPut("{id}/hod")]
        [Authorize(Roles = "HOD")]
        public async Task<IActionResult> HodAction(
            int id, [FromBody] UpdateGatePassStatusDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var gatePass = await _context.GatePasses
                .Include(g => g.Student)
                    .ThenInclude(s => s.User)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (gatePass == null)
                return NotFound();

            if (gatePass.Status != "FacultyApproved")
                return BadRequest(new { message = "Request not faculty approved yet" });

            gatePass.HodId = userId;
            gatePass.HodRemark = dto.Remark;
            gatePass.HodActionDate = DateTime.UtcNow;
            gatePass.Status = dto.Status == "Approved"
                ? "Approved" : "Rejected";

            await _context.SaveChangesAsync();

            // Send final notification
            await _notification.SendGatePassStatusNotificationAsync(
                gatePass.Student.User.Email,
                gatePass.Student.User.Name,
                gatePass.Student.GuardianEmail,
                gatePass.Student.GuardianPhone,
                gatePass.Status,
                dto.Remark ?? ""
            );

            return Ok(new { message = $"Gate pass {gatePass.Status}" });
        }

        // HOD — get all passes on a specific date (calendar view)
        [HttpGet("by-date")]
        [Authorize(Roles = "HOD,Admin")]
        public async Task<IActionResult> GetByDate([FromQuery] DateTime date)
        {
            var passes = await _context.GatePasses
                .Include(g => g.Student)
                    .ThenInclude(s => s.User)
                .Where(g => g.LeaveDate.Date == date.Date
                    && g.Status == "Approved")
                .Select(g => new GatePassResponseDto
                {
                    Id = g.Id,
                    StudentName = g.Student.User.Name,
                    RollNumber = g.Student.RollNumber,
                    Reason = g.Reason,
                    Destination = g.Destination,
                    RequestDate = g.RequestDate,
                    LeaveDate = g.LeaveDate,
                    Status = g.Status
                })
                .ToListAsync();

            return Ok(passes);
        }

        // HOD — get monthly summary for calendar dots
        [HttpGet("monthly-summary")]
        [Authorize(Roles = "HOD,Admin")]
        public async Task<IActionResult> GetMonthlySummary(
            [FromQuery] int year, [FromQuery] int month)
        {
            var passes = await _context.GatePasses
                .Where(g => g.LeaveDate.Year == year
                    && g.LeaveDate.Month == month
                    && g.Status == "Approved")
                .GroupBy(g => g.LeaveDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(passes);
        }

        // All — get gate pass details by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var gatePass = await _context.GatePasses
                .Include(g => g.Student)
                    .ThenInclude(s => s.User)
                .Include(g => g.Faculty)
                .Include(g => g.Hod)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (gatePass == null)
                return NotFound();

            return Ok(new GatePassResponseDto
            {
                Id = gatePass.Id,
                StudentName = gatePass.Student.User.Name,
                RollNumber = gatePass.Student.RollNumber,
                Reason = gatePass.Reason,
                Destination = gatePass.Destination,
                RequestDate = gatePass.RequestDate,
                LeaveDate = gatePass.LeaveDate,
                Status = gatePass.Status,
                FacultyName = gatePass.Faculty?.Name,
                FacultyRemark = gatePass.FacultyRemark,
                FacultyActionDate = gatePass.FacultyActionDate,
                HodName = gatePass.Hod?.Name,
                HodRemark = gatePass.HodRemark,
                HodActionDate = gatePass.HodActionDate
            });
        }
    }
}