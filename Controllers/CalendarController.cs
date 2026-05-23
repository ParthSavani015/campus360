using Campus360.Classes;
using Campus360.Models;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
  public class CalendarController : BaseController
  {
    private readonly IConfiguration _config;
    private readonly ClsCalendar _clscalendar;

    public CalendarController(
        IHttpContextAccessor httpContextAccessor,
        IConfiguration config,
        ClsCalendar clscalendar
    ) : base(httpContextAccessor, config)
    {
      _config = config;
      _clscalendar = clscalendar;
    }

    public ActionResult CalendarEvent(string date = null, string viewMode = null, string category = null)
    {
      DateTime currentDate = DateTime.Today;
      if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out DateTime parsedDate))
      {
        currentDate = parsedDate;
      }

      var model = new CalendarViewModel
      {
        CurrentDate = currentDate,
        ViewMode = viewMode ?? "Month",
        SelectedCategory = category ?? "View All",
        Events = _clscalendar.GetEvents()
      };

      return View(model);
    }

    public ActionResult NavigateMonth(string date, string viewMode = "Month", string category = "View All")
    {
      if (DateTime.TryParse(date, out DateTime parsedDate))
      {
        return RedirectToAction("CalendarEvent", new { date = parsedDate.ToString("yyyy-MM-dd"), viewMode, category });
      }
      return RedirectToAction("CalendarEvent");
    }

    public ActionResult ChangeView(string viewMode, string date = null, string category = "View All")
    {
      DateTime currentDate = DateTime.Today;
      if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out DateTime parsedDate))
      {
        currentDate = parsedDate;
      }

      return RedirectToAction("CalendarEvent", new { date = currentDate.ToString("yyyy-MM-dd"), viewMode, category });
    }

    public ActionResult FilterEvents(string category, string date = null, string viewMode = "Month")
    {
      DateTime currentDate = DateTime.Today;
      if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out DateTime parsedDate))
      {
        currentDate = parsedDate;
      }

      return RedirectToAction("CalendarEvent", new { date = currentDate.ToString("yyyy-MM-dd"), viewMode, category });
    }

    [HttpPost]
    public ActionResult AddEvent(CalendarEventModel model)
    {
      // later: save to DB
      return RedirectToAction("CalendarEvent");
    }
  }
}
