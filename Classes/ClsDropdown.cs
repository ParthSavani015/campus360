using System.Data;
using MySql.Data.MySqlClient;
using Campus360.Models;
using Microsoft.Extensions.Configuration;
using Campus360.Models.Dropdown;


namespace Campus360.Classes
{
  public class ClsDropdown
  {
    private readonly MySQLDB _db;

    public ClsDropdown(IConfiguration configuration)
    {
      _db = new MySQLDB(configuration);
    }

    #region Role Dropdown
    public List<RoleMaster> GetRoles()
    {
      var list = new List<RoleMaster>();
      try
      {
        string query = "SELECT Id, RoleName FROM role_master WHERE IsActive = 1 ORDER BY RoleName";
        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new RoleMaster
          {
            Id = Convert.ToInt32(row["Id"]),
            RoleName = row["RoleName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion

    #region State Dropdown
    public List<StateMaster> GetStates()
    {
      var list = new List<StateMaster>();
      try
      {
        string query = "SELECT Id, StateName FROM state_master WHERE IsActive = 1 ORDER BY StateName";
        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new StateMaster
          {
            Id = Convert.ToInt32(row["Id"]),
            StateName = row["StateName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion

    #region City Dropdown (based on StateId)
    public List<CityMaster> GetCities(int stateId)
    {
      var list = new List<CityMaster>();
      try
      {
        string query = "SELECT Id, CityName FROM city_master WHERE StateId = ?1 AND IsActive = 1 ORDER BY CityName";
        var param = _db.Params(stateId);
        DataTable dt = _db.GetData(query, param);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new CityMaster
          {
            Id = Convert.ToInt32(row["Id"]),
            CityName = row["CityName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion


    #region Department Dropdown
    public List<DepartmentModel> GetDepartmentList()
    {
      var list = new List<DepartmentModel>();

      try
      {
        string query = "SELECT Id, DepartmentName FROM department_master WHERE IsActive = 1 ORDER BY DepartmentName";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new DepartmentModel
          {
            Id = Convert.ToInt32(row["Id"]),
            DepartmentName = row["DepartmentName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion

    #region Subject Type Dropdown
    public List<SubjectTypeMaster> GetSubjectTypeList()
    {
      var list = new List<SubjectTypeMaster>();

      try
      {
        string query = "SELECT Id, TypeName FROM subject_type_master ORDER BY TypeName";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new SubjectTypeMaster
          {
            Id = row["Id"].ToString(),
            TypeName = row["TypeName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion



    public List<SemesterMaster> GetSemestersList()
    {
      var list = new List<SemesterMaster>();
      try
      {
        string query = "SELECT Id, SemesterNumber FROM semester_master WHERE IsActive = 1 ORDER BY Id";

        DataTable dt = _db.GetData(query);

        foreach(DataRow row in dt.Rows)
        {
          list.Add(new SemesterMaster
          {
            Id = row["Id"].ToString(),
            SemesterNumber = row["SemesterNumber"].ToString(),
            IsActive = true
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex) ;
      }
      return list;
    }


    #region Company Type Dropdown
    public List<CompanyTypeMaster> GetCompanyTypes()
    {
      var list = new List<CompanyTypeMaster>();

      try
      {
        string query = @"SELECT Id, CompanyTypeName FROM company_type_master WHERE IsActive = 1 ORDER BY CompanyTypeName";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new CompanyTypeMaster
          {
            Id = Convert.ToInt32(row["Id"]),
            CompanyTypeName = row["CompanyTypeName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion


    public List<CourseList> courselist()
    {  
      var list = new List<CourseList>();

      try
      {
        string sql = "SELECT Id, CourseName FROM course_master WHERE IsActive = 1 ORDER BY CourseName";
        DataTable dt = _db.GetData(sql);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new CourseList
          {
            Id = Convert.ToInt32(row["Id"]),
            CourseName = row["CourseName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }
      return list;
    }


    #region Subject Dropdown
    public List<SubjectList> GetSubjectList()
    {
      var list = new List<SubjectList>();

      try
      {
        string query = "SELECT Id, SubjectCode, SubjectName FROM subject_master WHERE IsActive = 1 ORDER BY SubjectName";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new SubjectList
          {
            Id = Convert.ToInt32(row["Id"]),
            SubjectCode = row["SubjectCode"].ToString(),
            SubjectName = row["SubjectName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion

    #region Room Dropdown
    public List<RoomList> GetRoomList()
    {
      var list = new List<RoomList>();

      try
      {
        string query = @"
        SELECT Id, RoomCode, RoomName
        FROM room_master
        WHERE IsActive = 1
        ORDER BY RoomName";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new RoomList
          {
            Id = Convert.ToInt32(row["Id"]),
            RoomCode = row["RoomCode"].ToString(),
            RoomName = row["RoomName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion


    #region Faculty Dropdown
    public List<FacultyList> GetFacultyList()
    {
      var list = new List<FacultyList>();

      try
      {
        string query = @"SELECT Id, Name, Email, Image FROM user_master WHERE IsDelete = 0 AND RoleId = 4 ORDER BY Name";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new FacultyList
          {
            Id = Convert.ToInt32(row["Id"]),
            Name = row["Name"].ToString(),
            Email = row["Email"]?.ToString(),
            Image = row["Image"]?.ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion


    #region Day Dropdown
    public List<DayList> GetDayList()
    {
      var list = new List<DayList>();

      try
      {
        string query = @"SELECT Id, DayName FROM days_master WHERE IsActive = 1 ORDER BY Id";
        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new DayList
          {
            Id = Convert.ToInt32(row["Id"]),
            DayName = row["DayName"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion


    #region HOD Dropdown
    public List<UserMaster> GetHODList()
    {
      var list = new List<UserMaster>();
      try
      {
        string query = @"SELECT Id, Name 
                         FROM user_master 
                         WHERE IsDelete = 0 AND RoleId = 3
                         ORDER BY Name";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new UserMaster
          {
            Id = Convert.ToInt32(row["Id"]),
            Name = row["Name"].ToString()
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }
    #endregion

  }
}
