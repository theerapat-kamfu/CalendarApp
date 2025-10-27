using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CalendarApp.Models;
using CalendarApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace CalendarApp.Controllers;

[Authorize]
public class ApprovalController : Controller
{
    private readonly ILogger<ApprovalController> _logger;
    private readonly ApplicationDbContext _context;

    public ApprovalController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Approval2()
    {
        return View();
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Approval()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            return RedirectToAction("Login");

        var role = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(userIdClaim);

        if (role == "Admin")
        {
            var sqlQuery = @"
                Select t1.id, t2.user_id, t2.username, t2.role, t1.title, t1.type, t1.description,
                    t1.startdate, t1.enddate, t1.status
                from events t1 
                left join users t2 on t1.userid = t2.user_id
                where t1.userid <> @p0 and t1.type = 'Leave' and t1.Status = 'Pending' order by t1.id desc ";

            var approvals = await _context.approval.FromSqlRaw(sqlQuery, userId).ToListAsync();

            ViewBag.UserRole = role;
            return View(approvals);
        }
        else
        {
            var sqlQuery = @"
                Select t1.id, t2.user_id, t2.username, t2.role, t1.title, t1.type, t1.description,
                    t1.startdate, t1.enddate, t1.status
                from events t1 
                left join users t2 on t1.userid = t2.user_id
                where t1.userid = @p0 and t1.type = 'Leave' and t1.Status = 'Pending' order by t1.id desc ";

            var approvals = await _context.approval.FromSqlRaw(sqlQuery, userId).ToListAsync();

            ViewBag.UserRole = role;
            return View(approvals);
        }
    }



        [HttpPost]
    public async Task<IActionResult> UpdateApprovalStatus([FromBody] UpdateStatusRequest request)
    {
        if (request == null || request.event_id == 0 || string.IsNullOrEmpty(request.new_status))
        {
            return Json(new { success = false, message = "Invalid request data." });
        }

        try
        {
            var eventData = await _context.events.FirstOrDefaultAsync(e => e.Id == request.event_id);
            if (eventData == null)
            {
                return Json(new { success = false, message = "Event not found." });
            }

            eventData.Status = request.new_status;
            eventData.LastUpdate = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine(dbEx.InnerException?.Message);
                throw;
            }

            return Json(new { success = true, message = "Status updated successfully." });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating status: {ex.Message}");
            return Json(new { success = false, message = "Server error occurred." });
        }
    }

    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
