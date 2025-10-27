using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CalendarApp.Models;
using CalendarApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CalendarApp.Controllers;

public class OverviewController : Controller
{
    private readonly ILogger<OverviewController> _logger;
    private readonly ApplicationDbContext _context;

    public OverviewController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Overview()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            return RedirectToAction("Login");
        
        var currentUserId = int.Parse(userIdClaim);

        var nextactivity = _context.nextActivity
            .FromSqlRaw("Select title,type,TO_CHAR(startdate, 'FMMonth DD, YYYY') as startdate1 , " +
                        " to_char(startdate,'hh:mi') as starttime,to_char(enddate,'hh:mi AM') as endtime,startdate,description " +
                        " from events where startdate >= NOW() and userid = {0} order by startdate  LIMIT 1" , currentUserId)
            .AsEnumerable()
            .FirstOrDefault();

        var next7days = _context.next7days
            .FromSqlRaw("With fulldate as ( " +
                        "   SELECT TO_CHAR(current_date + i, 'FMDay, DD Month YYYY') AS full_date,  " +
                        "    TO_CHAR(current_date + i, 'YYYYMMDD') AS full_date2  " +
                        "    FROM generate_series(0, 6) AS i  ),  " +
                        "next7day as(  " +
                        "    Select title,type,TO_CHAR(startdate, 'FMDay, DD Month YYYY') as startdate1 ,  " +
                        "   to_char(startdate,'hh:mi:ss') as starttime,  " +
                        "   to_char(enddate,'hh:mi:ss AM') as endtime,startdate,description  " +
                        "   from events where startdate >= NOW()   " +
                        "   and userid = {0} order by startdate LIMIT 7 )  " +
                        "Select t1.*,t2.*  " +
                        "From fulldate t1  " +
                        "left join next7day t2 on t1.full_date = t2.startdate1  " +
                        "order by full_date2,starttime ", currentUserId)
            .ToList();


        var vm = new OverviewViewModel
        {
            nextactivity_s = nextactivity,
            next7Days_s = next7days
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
