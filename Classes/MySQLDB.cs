using MySql.Data.MySqlClient;
using System.Data;
using System.Diagnostics;

namespace Campus360.Classes
{
  public class MySQLDB
  {
    private readonly string _connectionString;

    public MySQLDB(IConfiguration configuration)
    {
      _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    // ✅ Execute with parameters
    public DataTable GetData(string query, MySqlParameter[] parameters)
    {
      using var conn = new MySqlConnection(_connectionString);
      using var cmd = new MySqlCommand(query, conn);
      cmd.Parameters.AddRange(parameters);
      using var adapter = new MySqlDataAdapter(cmd);
      var dt = new DataTable();
      adapter.Fill(dt);
      return dt;
    }

    public int Execute(string query, MySqlParameter[] parameters)
    {
      using var conn = new MySqlConnection(_connectionString);
      conn.Open();
      using var cmd = new MySqlCommand(query, conn);
      cmd.Parameters.AddRange(parameters);
      return cmd.ExecuteNonQuery();
    }

    // ✅ Create parameter array easily
    public MySqlParameter[] Params(params object[] values)
    {
      var parameters = new MySqlParameter[values.Length];
      for (int i = 0; i < values.Length; i++)
      {
        parameters[i] = new MySqlParameter($"?{i + 1}", values[i] ?? DBNull.Value);
      }
      return parameters;
    }

    public void LogError(Exception ex)
    {
      try
      {
        var st = new StackTrace(ex, true);
        var frame = st.GetFrame(st.FrameCount - 1);
        string methodName = frame?.GetMethod()?.Name ?? "UnknownMethod";
        int lineNumber = frame?.GetFileLineNumber() ?? 0;

        string logMessage = $"[{DateTime.Now}] Method: {methodName}, Line: {lineNumber}, Message: {ex.Message}, StackTrace: {ex.StackTrace}";
        System.IO.File.AppendAllText("wwwroot/logs/error_log.txt", logMessage + Environment.NewLine);
      }
      catch
      {
        // Avoid crash if logging fails
      }
    }


    public DataTable GetData(string query)
    {
      using var conn = new MySqlConnection(_connectionString);
      using var cmd = new MySqlCommand(query, conn);
      using var adapter = new MySqlDataAdapter(cmd);
      var dt = new DataTable();
      adapter.Fill(dt);
      return dt;
    }

    public DataTable GetDataTable(string query, MySqlParameter[]? parameters = null)
    {
      using var conn = new MySqlConnection(_connectionString);
      using var cmd = new MySqlCommand(query, conn);
      if (parameters != null)
        cmd.Parameters.AddRange(parameters);

      using var adapter = new MySqlDataAdapter(cmd);
      var dt = new DataTable();
      adapter.Fill(dt);
      return dt;
    }

    public int GetLastInsertId()
    {
      try
      {
        string query = "SELECT LAST_INSERT_ID();";
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();
        using var cmd = new MySqlCommand(query, conn);
        object result = cmd.ExecuteScalar();
        return result != null ? Convert.ToInt32(result) : 0;
      }
      catch
      {
        return 0;
      }
    }

    public object ExecuteScalar(string query, MySqlParameter[]? parameters = null)
    {
      using var conn = new MySqlConnection(_connectionString);
      conn.Open();

      using var cmd = new MySqlCommand(query, conn);
      if (parameters != null)
        cmd.Parameters.AddRange(parameters);

      return cmd.ExecuteScalar();
    }

  }
}
