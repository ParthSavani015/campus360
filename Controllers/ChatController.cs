using Campus360.Classes;
using Microsoft.AspNetCore.Mvc;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Campus360.Controllers
{
  public class ChatController : BaseController
  {

    //private readonly ClsCourse _clsCourse;
    private readonly IConfiguration _config;
    private readonly ClsChat _clsChat;

    public ChatController(IHttpContextAccessor httpContextAccessor, IConfiguration config, ClsChat clsChat)
        : base(httpContextAccessor, config)
    {
      _config = config;
      _clsChat = clsChat;
      //_clsCourse = new ClsCourse(config);
    }
    //public IActionResult ChatUser()
    //{
    //  ClsUser _user = new ClsUser(_config);
    //  var userlist = _user.GetUserList();
    //  return View(userlist);
    //}

    public IActionResult ChatUser()
    {
      int? userId = HttpContext.Session.GetInt32("UserId");

      ClsUser _user = new ClsUser(_config);
      var userlist = _user.GetUserList();

      // ✅ Remove self from chat list
      var filtered = userlist.Where(u => u.Id != userId).ToList();

      return View(filtered);
    }

    // ✅ GET CHAT HISTORY API
    [HttpGet]
    public JsonResult GetChatHistory(int receiverId)
    {
      try
      {
        int? senderId = HttpContext.Session.GetInt32("UserId");

        if (senderId == null || senderId <= 0)
        {
          return Json(new { success = false, message = "User not logged in" });
        }

        var history = _clsChat.GetChatHistory(senderId.Value, receiverId);

        var messages = new List<object>();
        foreach (System.Data.DataRow row in history.Rows)
        {
          bool isSeen = row["SeenAt"] != DBNull.Value;
          messages.Add(new
          {
            messageId = Convert.ToInt32(row["Id"]),
            senderId = Convert.ToInt32(row["SenderId"]),
            receiverId = Convert.ToInt32(row["ReceiverId"]),
            message = row["MessageText"].ToString(),
            time = Convert.ToDateTime(row["SentAt"]).ToString("HH:mm"),
            sentAt = Convert.ToDateTime(row["SentAt"]).ToString("yyyy-MM-dd HH:mm:ss"),
            isSeen = isSeen,
            seenAt = isSeen ? Convert.ToDateTime(row["SeenAt"]).ToString("HH:mm") : null
          });
        }

        // Mark messages as seen when loading chat
        _clsChat.MarkMessagesAsSeen(senderId.Value, receiverId);

        return Json(new { success = true, messages = messages });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, message = ex.Message });
      }
    }

    // ✅ GET UNREAD COUNT
    [HttpGet]
    public JsonResult GetUnreadCount()
    {
      try
      {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null || userId <= 0)
        {
          return Json(new { success = false, count = 0 });
        }

        int count = _clsChat.GetUnreadCount(userId.Value);
        return Json(new { success = true, count = count });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, count = 0 });
      }
    }

    // ✅ GET LAST MESSAGES FOR CHAT LIST WITH UNREAD COUNT
    [HttpGet]
    public JsonResult GetLastMessages()
    {
      try
      {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null || userId <= 0)
        {
          return Json(new { success = false, messages = new List<object>() });
        }

        var lastMessages = _clsChat.GetLastMessages(userId.Value);
        var messages = new List<object>();

        foreach (System.Data.DataRow row in lastMessages.Rows)
        {
          int otherUserId = Convert.ToInt32(row["OtherUserId"]);

          // Get unread count for this user
          int unreadCount = _clsChat.GetUnreadCountForUser(userId.Value, otherUserId);

          messages.Add(new
          {
            userId = otherUserId,
            lastMessage = row["MessageText"].ToString(),
            sentAt = Convert.ToDateTime(row["SentAt"]).ToString("HH:mm"),
            isSeen = row["SeenAt"] != DBNull.Value,
            senderId = Convert.ToInt32(row["SenderId"]),
            unreadCount = unreadCount
          });
        }

        return Json(new { success = true, messages = messages });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, messages = new List<object>() });
      }
    }

  }
}
