using ELeavePass.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ELeavePass.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "HOD")]
    public class HodController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HodController(AppDbContext context)
        {
            _context = context;
        }

        // HOD dashboard summary
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var hodUser = await _context.Users
                .Include(u => u.Department)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (hodUser == null) return NotFound();

            var deptId = hodUser.DepartmentId;

            // All faculty in HOD's department
            var faculty = await _context.Users
                .Where(u => u.Role == "Faculty"
                    && u.DepartmentId == deptId)
                .Select(u => new { u.Id, u.Name, u.Email })
                .ToListAsync();

            var facultyIds = faculty.Select(f => f.Id).ToList();

            // All students under those faculty
            var students = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Attendances)
                .Where(s => s.FacultyId.HasValue
                    && facultyIds.Contains(s.FacultyId.Value))
                .ToListAsync();

            // Gate pass stats
            var pendingHod = await _context.GatePasses
                .CountAsync(g => g.Status == "FacultyApproved");

            var approvedMonth = await _context.GatePasses
                .CountAsync(g => g.Status == "Approved"
                    && g.HodActionDate.HasValue
                    && g.HodActionDate.Value.Month == DateTime.Now.Month
                    && g.HodActionDate.Value.Year == DateTime.Now.Year);

            var rejectedMonth = await _context.GatePasses
                .CountAsync(g => g.Status == "Rejected"
                    && g.HodActionDate.HasValue
                    && g.HodActionDate.Value.Month == DateTime.Now.Month
                    && g.HodActionDate.Value.Year == DateTime.Now.Year);

            // Students below 75%
            var belowThreshold = students
                .Where(s => s.Attendances.Any())
                .Select(s => new
                {
                    s.Id,
                    Name = s.User.Name,
                    s.RollNumber,
                    Percentage = Math.Round(
                        (double)s.Attendances.Count(a => a.IsPresent)
                        / s.Attendances.Count() * 100, 1)
                })
                .Where(s => s.Percentage < 75)
                .OrderBy(s => s.Percentage)
                .ToList();

            return Ok(new
            {
                Department = hodUser.Department?.Name,
                TotalFaculty = faculty.Count,
                TotalStudents = students.Count,
                PendingRequests = pendingHod,
                ApprovedThisMonth = approvedMonth,
                RejectedThisMonth = rejectedMonth,
                Faculty = faculty,
                BelowThreshold = belowThreshold
            });
        }

        // HOD pending gate passes (faculty approved)
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var passes = await _context.GatePasses
                .Include(g => g.Student).ThenInclude(s => s.User)
                .Include(g => g.Student).ThenInclude(s => s.Attendances)
                .Include(g => g.Faculty)
                .Where(g => g.Status == "FacultyApproved")
                .OrderByDescending(g => g.RequestDate)
                .Select(g => new
                {
                    g.Id,
                    StudentName = g.Student.User.Name,
                    g.Student.RollNumber,
                    g.Reason,
                    g.Destination,
                    g.RequestDate,
                    g.LeaveDate,
                    g.Status,
                    FacultyName = g.Faculty != null
                        ? g.Faculty.Name : null,
                    g.FacultyRemark,
                    AttendancePercentage = g.Student.Attendances.Any()
                        ? Math.Round(
                            (double)g.Student.Attendances
                                .Count(a => a.IsPresent)
                            / g.Student.Attendances.Count() * 100, 1)
                        : 0
                })
                .ToListAsync();

            return Ok(passes);
        }

        // HOD action on gate pass
        [HttpPut("{id}/action")]
        public async Task<IActionResult> TakeAction(
            int id, [FromBody] HodActionDto dto)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var gatePass = await _context.GatePasses
                .Include(g => g.Student).ThenInclude(s => s.User)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (gatePass == null) return NotFound();

            if (gatePass.Status != "FacultyApproved")
                return BadRequest(new
                {
                    message = "Not yet approved by faculty"
                });

            gatePass.HodId = userId;
            gatePass.HodRemark = dto.Remark;
            gatePass.HodActionDate = DateTime.UtcNow;
            gatePass.Status = dto.Status == "Approved"
                ? "Approved" : "Rejected";

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Gate pass {gatePass.Status}" });
        }

        // HOD calendar — passes by date
        [HttpGet("calendar/by-date")]
        public async Task<IActionResult> GetByDate(
            [FromQuery] DateTime date)
        {
            var passes = await _context.GatePasses
                .Include(g => g.Student).ThenInclude(s => s.User)
                .Where(g => g.LeaveDate.Date == date.Date
                    && g.Status == "Approved")
                .Select(g => new
                {
                    g.Id,
                    StudentName = g.Student.User.Name,
                    g.Student.RollNumber,
                    g.Reason,
                    g.Destination,
                    g.LeaveDate
                })
                .ToListAsync();

            return Ok(passes);
        }

        // HOD calendar — monthly summary (dot colors)
        [HttpGet("calendar/monthly")]
        public async Task<IActionResult> GetMonthly(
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

        // HOD faculty leave requests
        [HttpGet("faculty-leaves")]
        public async Task<IActionResult> GetFacultyLeaves()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var hodUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            var leaves = await _context.GatePasses
                .Include(g => g.Student).ThenInclude(s => s.User)
                .Where(g => g.Status == "Pending"
                    && g.Student.User.Role == "Faculty"
                    && g.Student.User.DepartmentId == hodUser!.DepartmentId)
                .Select(g => new
                {
                    g.Id,
                    FacultyName = g.Student.User.Name,
                    g.Reason,
                    g.Destination,
                    g.RequestDate,
                    g.LeaveDate,
                    g.Status
                })
                .ToListAsync();

            return Ok(leaves);
        }

        // HOD dept attendance overview
        [HttpGet("attendance/overview")]
        public async Task<IActionResult> GetAttendanceOverview()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var hodUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            var faculty = await _context.Users
                .Where(u => u.Role == "Faculty"
                    && u.DepartmentId == hodUser!.DepartmentId)
                .Select(u => u.Id)
                .ToListAsync();

            var students = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Attendances)
                .Where(s => s.FacultyId.HasValue
                    && faculty.Contains(s.FacultyId.Value))
                .ToListAsync();

            var result = students.Select(s => new
            {
                s.Id,
                Name = s.User.Name,
                s.RollNumber,
                OverallPercentage = s.Attendances.Any()
                    ? Math.Round(
                        (double)s.Attendances.Count(a => a.IsPresent)
                        / s.Attendances.Count() * 100, 1)
                    : 0,
                BySubject = s.Attendances
                    .GroupBy(a => a.Subject)
                    .Select(g => new
                    {
                        Subject = g.Key,
                        Percentage = Math.Round(
                            (double)g.Count(a => a.IsPresent)
                            / g.Count() * 100, 1)
                    })
            });

            return Ok(result);
        }
    }

    public class HodActionDto
    {
        public string Status { get; set; } = string.Empty;
        public string? Remark { get; set; }
    }
}