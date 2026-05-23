using System;
using System.Collections.Generic;
using System.Linq;

namespace Campus360.Models
{
  public class EventModel
  {
    public int EventId { get; set; }
    public string Title { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; }   // ✅ needed for filtering

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }

    public bool IsAllDay { get; set; }
    public string CategoryColor { get; set; }
  }

  public class EventCategoryModel
  {
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string ColorCode { get; set; }
  }

  public class CalendarViewModel
  {
    public DateTime CurrentDate { get; set; } = DateTime.Today;
    public string ViewMode { get; set; } = "Month";
    public string SelectedCategory { get; set; } = "View All";

    public List<EventModel> Events { get; set; } = new();

    // ✅ Used in sidebar filters
    public List<string> EventCategories { get; set; } = new()
        {
            "View All",
            "Personal",
            "Business",
            "Family",
            "Holiday",
            "ETC"
        };

    // ✅ Calendar grid generation
    public List<DateTime> GetDaysInMonth()
    {
      var days = new List<DateTime>();

      var firstDay = new DateTime(CurrentDate.Year, CurrentDate.Month, 1);
      int startDayOfWeek = (int)firstDay.DayOfWeek;
      var prevMonth = firstDay.AddMonths(-1);
      int daysInPrevMonth = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
      int daysInCurrentMonth = DateTime.DaysInMonth(CurrentDate.Year, CurrentDate.Month);
      var nextMonth = firstDay.AddMonths(1);

      // Previous month days
      int prevMonthStartDay = daysInPrevMonth - startDayOfWeek + 1;
      for (int i = 0; i < startDayOfWeek; i++)
      {
        int day = prevMonthStartDay + i;
        days.Add(new DateTime(prevMonth.Year, prevMonth.Month, day));
      }

      // Current month days
      for (int day = 1; day <= daysInCurrentMonth; day++)
      {
        days.Add(new DateTime(CurrentDate.Year, CurrentDate.Month, day));
      }

      // Next month days to fill the grid (42 cells = 6 weeks x 7 days)
      int totalCells = 42;
      int cellsUsed = startDayOfWeek + daysInCurrentMonth;
      int remainingCells = totalCells - cellsUsed;
      for (int day = 1; day <= remainingCells; day++)
      {
        days.Add(new DateTime(nextMonth.Year, nextMonth.Month, day));
      }

      return days;
    }

    // ✅ Used by calendar to show events per day
    public List<CalendarEventDisplay> GetFilteredEvents()
    {
      var list = Events;

      if (!string.IsNullOrEmpty(SelectedCategory) &&
          SelectedCategory != "View All")
      {
        list = Events
            .Where(e => e.CategoryName == SelectedCategory)
            .ToList();
      }

      var result = new List<CalendarEventDisplay>();
      
      foreach (var e in list)
      {
        // Handle multi-day events
        var currentDate = e.StartDate.Date;
        var endDate = e.EndDate.Date;
        
        while (currentDate <= endDate)
        {
          result.Add(new CalendarEventDisplay
          {
            Date = currentDate,
            Title = e.Title,
            Time = e.StartTime.HasValue && currentDate == e.StartDate.Date
                      ? FormatTimeCompact(e.StartTime.Value)
                      : "",
            Color = e.CategoryColor
          });
          currentDate = currentDate.AddDays(1);
        }
      }

      return result;
    }
    
    private static string FormatTimeCompact(TimeSpan time)
    {
      int hours = time.Hours;
      int minutes = time.Minutes;
      string period = hours >= 12 ? "p" : "a";
      
      if (hours > 12) hours -= 12;
      if (hours == 0) hours = 12;
      
      if (minutes == 0)
      {
        return $"{hours}{period}";
      }
      else
      {
        return $"{hours}:{minutes:D2}{period}";
      }
    }
  }

  // ✅ Helper class (USED BY VIEW) – still in SAME FILE
  public class CalendarEventDisplay
  {
    public DateTime Date { get; set; }
    public string Time { get; set; }
    public string Title { get; set; }
    public string Color { get; set; }
  }

  public class CalendarEventModel
  {
    public string Title { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int CategoryId { get; set; }
  }
}
