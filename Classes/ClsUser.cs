using Campus360.Models;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Campus360.Classes
{
  public class ClsUser
  {

    private readonly MySQLDB _db;

    public ClsUser(IConfiguration configuration)
    {
      _db = new MySQLDB(configuration);
    }

    #region Add User Method
    public string AddUser(UserMaster request)
    {
      try
      {
        string addUserQuery = @"
      INSERT INTO user_master
      (Name, RoleId, Username, Password, Address, CityId, StateId, Pincode,
       DOC, DOM, IsDelete, Image, MoblieNumber, Email)
      VALUES
      (?1, ?2, ?3, ?4, ?5, ?6, ?7, ?8,
       NOW(), NOW(), ?9, ?10, ?11, ?12);";

        var Param = _db.Params(
          request.Name,
          request.RoleId,
          request.Username,
          request.Password,
          request.Address,
          request.CityId,
          request.StateId,
          request.Pincode,
          request.IsDelete ? 1 : 0,
          request.Image,
          request.MoblieNumber,
          request.Email
        );

        int result = _db.Execute(addUserQuery, Param);
        return result > 0 ? "User Created successfully." : "User Created failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error Creating user. Check logs for details.";
      }
    }
    #endregion

    //#region Update User Method
    //public string UpdateUser(UserMaster request)
    //{
    //  try
    //  {
    //    string UpdtUserQuery = @"
    //  UPDATE user_master 
    //  SET Name = ?1,
    //      RoleId = ?2,
    //      Username = ?3,
    //      Password = ?4,
    //      Address = ?5,
    //      CityId = ?6,
    //      StateId = ?7,
    //      Pincode = ?8,
    //      Image = ?9,
    //      MoblieNumber = ?10,
    //      Email = ?11,
    //      DOM = NOW() WHERE Id = ?12 AND IsDelete = 0;";

    //    var Param = _db.Params(
    //      request.Name,
    //      request.RoleId,
    //      request.Username,
    //      request.Password,
    //      request.Address,
    //      request.CityId,
    //      request.StateId,
    //      request.Pincode,
    //      request.Image,
    //      request.MoblieNumber,
    //      request.Email,
    //      request.Id
    //    );

    //    int result = _db.Execute(UpdtUserQuery, Param);
    //    return result > 0 ? "User updated successfully." : "User update failed or user not found.";
    //  }
    //  catch (Exception ex)
    //  {
    //    _db.LogError(ex);
    //    return "Error updating user. Check logs for details.";
    //  }
    //}
    //#endregion


    #region Update User Method
    public string UpdateUser(UserMaster request)
    {
      try
      {
        string updateUserQuery = @"
        UPDATE user_master
        SET Name = ?1,
            RoleId = ?2,
            Username = ?3,
            Password = ?4,
            Address = ?5,
            CityId = ?6,
            StateId = ?7,
            Pincode = ?8,
            Image = ?9,
            MoblieNumber = ?10,
            Email = ?11,
            DOM = NOW()
        WHERE Id = ?12 AND IsDelete = 0;";

        var Param = _db.Params(
            request.Name,
            request.RoleId,
            request.Username,
            request.Password,
            request.Address,
            request.CityId,
            request.StateId,
            request.Pincode,
            request.Image,
            request.MoblieNumber,
            request.Email,
            request.Id
        );

        int result = _db.Execute(updateUserQuery, Param);

        return result > 0
            ? "User updated successfully."
            : "User update failed or user not found.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error updating user. Check logs for details.";
      }
    }
    #endregion


    #region Delete User

    public string DeleteUser(int userid)
    {
      try
      {
        string deleteUserQuery = "UPDATE user_master SET IsDelete = 1,DOM = NOW() WHERE Id = ?1;";
        var Param = _db.Params(userid);
        int result = _db.Execute(deleteUserQuery, Param);

        return result > 0 ? "User deleted successfully." : "User not found or already deleted.";

      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error deleting user. Check logs for details.";
      }
    }

    #endregion


    #region Get User List
    public List<UserMaster> GetUserList()
    {
      try
      {
        string query = @"SELECT u.Id,u.Name,u.Username,u.RoleId,u.Address,u.CityId,u.StateId,u.Pincode,u.DOC,u.IsDelete,u.Image,u.MoblieNumber,u.Email,r.RoleName,s.StateName,c.CityName FROM user_master u LEFT JOIN role_master r ON u.RoleId = r.Id LEFT JOIN state_master s ON u.StateId = s.Id LEFT JOIN city_master c ON u.CityId = c.Id ORDER BY u.Id ASC";

        var dt = _db.GetDataTable(query);
        List<UserMaster> list = new List<UserMaster>();

        foreach (DataRow row in dt.Rows)
        {
          bool isDeleted = row["IsDelete"] != DBNull.Value && Convert.ToInt32(row["IsDelete"]) == 1;

          list.Add(new UserMaster
          {
            Id = Convert.ToInt32(row["Id"]),
            Name = row["Name"]?.ToString(),
            Username = row["Username"]?.ToString(),
            RoleId = row["RoleId"] != DBNull.Value ? Convert.ToInt32(row["RoleId"]) : 0,
            RoleName = row["RoleName"]?.ToString(),
            Address = row["Address"]?.ToString(),
            CityId = row["CityId"] != DBNull.Value ? Convert.ToInt32(row["CityId"]) : 0,
            CityName = row["CityName"]?.ToString(),
            StateId = row["StateId"] != DBNull.Value ? Convert.ToInt32(row["StateId"]) : 0,
            StateName = row["StateName"]?.ToString(),
            Pincode = row["Pincode"]?.ToString(),
            MoblieNumber = row["MoblieNumber"]?.ToString(),
            Email = row["Email"]?.ToString(),
            Image = row["Image"]?.ToString(),
            IsDelete = isDeleted,
            StatusName = isDeleted ? "Inactive" : "Active",
            DOC = row["DOC"] != DBNull.Value ? Convert.ToDateTime(row["DOC"]) : DateTime.MinValue
          });

        }

        return list;
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return new List<UserMaster>();
      }
    }
    #endregion


    #region Get User By Id
    public UserMaster GetUserByID(int id)
    {
      try
      {
        string query = @"SELECT * FROM user_master WHERE Id = ?1 AND IsDelete = 0";
        var param = _db.Params(id);
        var dt = _db.GetDataTable(query, param);

        if (dt.Rows.Count == 0) return null;
        var row = dt.Rows[0];

        return new UserMaster
        {
          Id = Convert.ToInt32(row["Id"]),
          Name = row["Name"]?.ToString(),
          RoleId = Convert.ToInt32(row["RoleId"]),
          Username = row["Username"]?.ToString(),
          Password = row["Password"]?.ToString(),
          Address = row["Address"]?.ToString(),
          CityId = Convert.ToInt32(row["CityId"]),
          StateId = Convert.ToInt32(row["StateId"]),
          Pincode = row["Pincode"]?.ToString(),
          MoblieNumber = row["MoblieNumber"]?.ToString(),
          Email = row["Email"]?.ToString(),
          Image = row["Image"]?.ToString(),
          IsDelete = Convert.ToInt32(row["IsDelete"]) == 1,

          // 🔥 Extra (safe additions)
          DOC = row.Table.Columns.Contains("DOC") ? Convert.ToDateTime(row["DOC"]) : null,
          DOM = row.Table.Columns.Contains("DOM") ? Convert.ToDateTime(row["DOM"]) : null
        };
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return null;
      }
    }
    #endregion



  }
}

