using System.Data;
using MySql.Data.MySqlClient;
using Campus360.Models;
using Microsoft.Extensions.Configuration;

namespace Campus360.Classes
{
  public class ClsAuth
  {
    private readonly MySQLDB _db;

    public ClsAuth(IConfiguration configuration)
    {
      _db = new MySQLDB(configuration);
    }

    public UserMaster? ValidateUser(string username, string password)
    {
      try
      {
        string Lgquery = @"SELECT Id, Name, RoleId, Username, Address, CityId, StateId, Pincode, Image 
                           FROM user_master 
                           WHERE Username = ?1 AND Password = ?2 AND IsDelete = 0";
        var param = _db.Params(username, password);
        DataTable dt = _db.GetData(Lgquery, param);

        if (dt.Rows.Count == 0) return null;

        DataRow row = dt.Rows[0];
        var request = new UserMaster
        {
          Id = Convert.ToInt32(row["Id"]),
          Name = row["Name"].ToString(),
          RoleId = row["RoleId"] == DBNull.Value ? 0 : Convert.ToInt32(row["RoleId"]),
          Username = row["Username"].ToString(),
          Address = row["Address"] == DBNull.Value ? "" : row["Address"].ToString(),
          CityId = row["CityId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["CityId"]),
          StateId = row["StateId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["StateId"]),
          Pincode = row["Pincode"] == DBNull.Value ? "" : row["Pincode"].ToString(),
          Image = row["Image"] == DBNull.Value ? "" : row["Image"].ToString()
        };

        return request;
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return null;
      }
    }


  }
}
