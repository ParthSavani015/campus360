using System.Data;

namespace Campus360.Classes
{
  public class ClsChat
  {
    private readonly MySQLDB _db;

    public ClsChat(IConfiguration config)
    {
      _db = new MySQLDB(config);
    }

    // ✅ SAVE MESSAGE (FIXED) - Returns Message ID
    public int SaveMessage(int senderId, int receiverId, string message)
    {
      try
      {
        string query = @"INSERT INTO messages_chat
        (SenderId, ReceiverId, GroupId, MessageText, MessageType, MessageStatusId, SentAt, SeenAt)
        VALUES
        (?1, ?2, 0, ?3, 'text', 1, NOW(), NULL)";

        var param = _db.Params(senderId, receiverId, message);

        _db.Execute(query, param);
        return _db.GetLastInsertId();
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        throw;   // <-- IMPORTANT: throw so SignalR shows real error
      }
    }

    // ✅ MARK MESSAGES AS SEEN
    public void MarkMessagesAsSeen(int receiverId, int senderId)
    {
      try
      {
        string query = @"UPDATE messages_chat 
                         SET SeenAt = NOW(), MessageStatusId = 2 
                         WHERE ReceiverId = ?1 AND SenderId = ?2 AND SeenAt IS NULL";

        var param = _db.Params(receiverId, senderId);
        _db.Execute(query, param);
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }
    }

    // ✅ GET UNREAD MESSAGE COUNT
    public int GetUnreadCount(int userId)
    {
      try
      {
        string query = @"SELECT COUNT(*) as UnreadCount 
                         FROM messages_chat 
                         WHERE ReceiverId = ?1 AND SeenAt IS NULL";

        var param = _db.Params(userId);
        var dt = _db.GetData(query, param);

        if (dt.Rows.Count > 0)
        {
          return Convert.ToInt32(dt.Rows[0]["UnreadCount"]);
        }
        return 0;
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return 0;
      }
    }

    // ✅ GET LAST MESSAGE FOR EACH CHAT
    public DataTable GetLastMessages(int userId)
    {
      try
      {
        string query = @"SELECT 
                          CASE 
                            WHEN SenderId = ?1 THEN ReceiverId 
                            ELSE SenderId 
                          END as OtherUserId,
                          MessageText,
                          SentAt,
                          SeenAt,
                          MessageStatusId,
                          SenderId
                        FROM messages_chat
                        WHERE Id IN (
                          SELECT MAX(Id) 
                          FROM messages_chat 
                          WHERE SenderId = ?1 OR ReceiverId = ?1
                          GROUP BY 
                            CASE 
                              WHEN SenderId = ?1 THEN ReceiverId 
                              ELSE SenderId 
                            END
                        )
                        ORDER BY SentAt DESC";

        var param = _db.Params(userId, userId, userId);
        return _db.GetData(query, param);
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return new DataTable();
      }
    }

    // ✅ GET UNREAD COUNT FOR SPECIFIC USER
    public int GetUnreadCountForUser(int receiverId, int senderId)
    {
      try
      {
        string query = @"SELECT COUNT(*) as UnreadCount 
                         FROM messages_chat 
                         WHERE ReceiverId = ?1 AND SenderId = ?2 AND SeenAt IS NULL";

        var param = _db.Params(receiverId, senderId);
        var dt = _db.GetData(query, param);

        if (dt.Rows.Count > 0)
        {
          return Convert.ToInt32(dt.Rows[0]["UnreadCount"]);
        }
        return 0;
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return 0;
      }
    }


    // ✅ LOAD CHAT HISTORY
    public DataTable GetChatHistory(int senderId, int receiverId)
    {
      string query = @"SELECT * FROM messages_chat 
                             WHERE (SenderId = ?1 AND ReceiverId = ?2) 
                                OR (SenderId = ?2 AND ReceiverId = ?1)
                             ORDER BY SentAt ASC";

      var param = _db.Params(senderId, receiverId);
      return _db.GetData(query, param);
    }
  }
}
