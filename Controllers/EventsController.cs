using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CalendarApp.Data;
using CalendarApp.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace CalendarApp.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

   
        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Type,StartDate,EndDate,Description")] Event ev)
        {

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                if (userId == null)
                {
                    return Json(new { success = false, errors = new[] { "User ID not found." } });
                }

                ev.UserId = userId;
            }
            

            if (ModelState.IsValid)
            {
                _context.events.Add(ev);
                await _context.SaveChangesAsync();
                return Json(new { success = true, data = ev });
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
            return Json(new { success = false, errors });
        }


        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {   
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var events = await _context.events
            .Where(ev => ev.UserId == userId)
            .Select(e => new
            {
                id = e.Id,
                title = e.Title,
                start = e.StartDate.ToString("o"),
                end = e.EndDate.ToString("o"),
                backgroundColor = e.Type == "Leave"
                            ? (e.Status == "Pending" ? "#bfbfbf" : "#b723d1ff")
                            : (e.Type == "Meeting" ? "#93f8abff" : "#62aeffff"),
                borderColor = "#f5f5f5ff",
                extendedProps = new { type = e.Type, description = e.Description ,status = e.Status }
            }).ToListAsync();

            Console.WriteLine("Events sent to FullCalendar: " + System.Text.Json.JsonSerializer.Serialize(events));
            return Json(events);
        }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Type,StartDate,EndDate,Description")] Event ev)
    {
        if (id != ev.Id) return NotFound();

        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out int currentUserId)) return Unauthorized();

        if (ModelState.IsValid)
        {

            var existingEvent = await _context.events.FindAsync(id);

            if (existingEvent == null) return NotFound();

            if (existingEvent.UserId != currentUserId)
            {
                return Forbid(); 
            }
            
            try
            {
                existingEvent.Title = ev.Title;
                existingEvent.Type = ev.Type;
                existingEvent.StartDate = ev.StartDate;
                existingEvent.EndDate = ev.EndDate;
                existingEvent.Description = ev.Description;
            
                _context.Update(existingEvent); 
                await _context.SaveChangesAsync();
                return Json(new { success = true, data = existingEvent });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.events.Any(e => e.Id == ev.Id)) return NotFound();
                throw;
            }
        }

        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
        return Json(new { success = false, errors });
    }

        [HttpPost]
        [ValidateAntiForgeryToken]  
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.events.FindAsync(id);
            if (ev != null)
            {
                _context.events.Remove(ev);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = new[] { "Event not found" } });
        }
    }
}
