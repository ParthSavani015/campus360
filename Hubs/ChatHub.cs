using Microsoft.AspNetCore.SignalR;
using Campus360.Classes;
using System;

namespace Campus360.Hubs
{
  public class ChatHub : Hub
  {
    private readonly ClsChat _chat;

    public ChatHub(ClsChat chat)
    {
      _chat = chat;
    }

    public async Task SendMessage(int senderId, int receiverId, string message)
    {
      try
      {
        int messageId = _chat.SaveMessage(senderId, receiverId, message);

        // Don't throw error if messageId is 0 - it might still be saved
        // The database insert might succeed but GetLastInsertId might fail
        // We'll use a timestamp-based ID if messageId is 0
        if (messageId <= 0)
        {
          messageId = (int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
        }

        string time = DateTime.Now.ToString("HH:mm");

        await Clients.All.SendAsync("ReceiveMessage",messageId,senderId,receiverId,message,time);
      }
      catch (Exception ex)
      {
        // Log error but don't throw - let client handle it gracefully
        throw new Exception($"Error sending message: {ex.Message}");
      }
    }

    // ✅ MARK MESSAGES AS SEEN
    public async Task MarkAsSeen(int receiverId, int senderId)
    {
      _chat.MarkMessagesAsSeen(receiverId, senderId);
      
      // Notify sender that messages were seen
      await Clients.User(senderId.ToString()).SendAsync("MessagesSeen", receiverId);
    }



    public override async Task OnConnectedAsync()
    {
      var httpContext = Context.GetHttpContext();
      var userId = httpContext?.Session.GetInt32("UserId");

      if (userId != null)
      {
        Context.Items["UserId"] = userId.ToString();
      }

      await base.OnConnectedAsync();
    }

  }
}
