using Campus360.Models;
using System.Data;

namespace Campus360.Classes
{
  public class ClsCalendar
  {
    private readonly MySQLDB _db;

    public ClsCalendar(IConfiguration config)
    {
      _db = new MySQLDB(config);
    }

    public List<EventModel> GetEvents()
    {
      // Event data matching the image
      return new List<EventModel>
        {
            new EventModel {
                EventId = 1,
                Title = "Dinner",
                StartDate = new DateTime(2026,1,18),
                EndDate = new DateTime(2026,1,18),
                StartTime = new TimeSpan(12,0,0),
                CategoryName = "Family",
                CategoryColor = "#FF6B6B", // Orange
                IsAllDay = false
            },
            new EventModel {
                EventId = 2,
                Title = "Dart Game?",
                StartDate = new DateTime(2026,1,18),
                EndDate = new DateTime(2026,1,18),
                StartTime = new TimeSpan(14,0,0),
                CategoryName = "Personal",
                CategoryColor = "#4ECDC4", // Light Blue
                IsAllDay = false
            },
            new EventModel {
                EventId = 9,
                Title = "Team Meeting",
                StartDate = new DateTime(2026,1,18),
                EndDate = new DateTime(2026,1,18),
                StartTime = new TimeSpan(16,0,0),
                CategoryName = "Business",
                CategoryColor = "#696CFF",
                IsAllDay = false
            },
            new EventModel {
                EventId = 10,
                Title = "Gym Session",
                StartDate = new DateTime(2026,1,18),
                EndDate = new DateTime(2026,1,18),
                StartTime = new TimeSpan(18,0,0),
                CategoryName = "Personal",
                CategoryColor = "#FF3E1D",
                IsAllDay = false
            },
            new EventModel {
                EventId = 11,
                Title = "Movie Night",
                StartDate = new DateTime(2026,1,18),
                EndDate = new DateTime(2026,1,18),
                StartTime = new TimeSpan(20,0,0),
                CategoryName = "Family",
                CategoryColor = "#71DD37",
                IsAllDay = false
            },
            new EventModel {
                EventId = 3,
                Title = "Doctor's Appoint",
                StartDate = new DateTime(2026,1,20),
                EndDate = new DateTime(2026,1,20),
                StartTime = new TimeSpan(12,0,0),
                CategoryName = "Personal",
                CategoryColor = "#FF3E1D", // Red
                IsAllDay = false
            },
            new EventModel {
                EventId = 4,
                Title = "Meeting With Client",
                StartDate = new DateTime(2026,1,20),
                EndDate = new DateTime(2026,1,20),
                StartTime = new TimeSpan(15,0,0),
                CategoryName = "Business",
                CategoryColor = "#696CFF", // Purple
                IsAllDay = false
            },
            new EventModel {
                EventId = 5,
                Title = "Family Trip",
                StartDate = new DateTime(2026,1,22),
                EndDate = new DateTime(2026,1,23),
                CategoryName = "Family",
                CategoryColor = "#71DD37", // Light Green
                IsAllDay = true
            },
            new EventModel {
                EventId = 6,
                Title = "Design Review",
                StartDate = new DateTime(2026,1,24),
                EndDate = new DateTime(2026,1,24),
                StartTime = new TimeSpan(17,11,0), // 5:11 PM
                CategoryName = "Business",
                CategoryColor = "#696CFF", // Purple
                IsAllDay = false
            },
            new EventModel {
                EventId = 7,
                Title = "Doctor's Appoint",
                StartDate = new DateTime(2026,1,20),
                EndDate = new DateTime(2026,1,20),
                StartTime = new TimeSpan(12,0,0),
                CategoryName = "Personal",
                CategoryColor = "#FF3E1D", // Red
                IsAllDay = false
            },
            new EventModel {
                EventId = 8,
                Title = "Meeting With Client",
                StartDate = new DateTime(2026,1,20),
                EndDate = new DateTime(2026,1,20),
                StartTime = new TimeSpan(15,0,0),
                CategoryName = "Business",
                CategoryColor = "#696CFF", // Purple
                IsAllDay = false
            }
        };
    }

  }
}
