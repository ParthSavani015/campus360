using Campus360.Models;
using System.Data;

namespace Campus360.Classes
{
  public class ClsDepartment
  {
    private readonly MySQLDB _db;

    public ClsDepartment(IConfiguration config)
    {
      _db = new MySQLDB(config);
    }


    public string AddDepartment(DepartmentModel model)
    {
      try
      {
        string adddept = "INSERT INTO department_master(DepartmentCode, DepartmentName, DepartmentHead, Description, IsActive, CreatedBy, UpdatedBy, DOC, DOM) " +
          "VALUES (?1,?2,?3,?4,?5,?6,?7,NOW(), NOW()) ";

        var Param = _db.Params(model.DepartmentCode,model.DepartmentName,model.DepartmentHead,model.Description,model.IsActive ? 1 : 0, model.CreatedBy,model.UpdatedBy);

        int result = _db.Execute(adddept, Param);
        return result > 0 ? "Department Created successfully." : "Department Created failed.";
      }
      catch(Exception ex)
      {
        _db.LogError(ex);
        return "Error Creating Department. Check logs for details.";
      }

    }

    #region Get Department List
    public DataTable GetDepartmentList()
    {
      try
      {
        string query = @" SELECT d.Id,d.DepartmentCode, d.DepartmentName, d.Description,d.IsActive, DATE_FORMAT(d.DOC, '%d-%m-%Y') AS DOC, DATE_FORMAT(d.DOM, '%d-%m-%Y')
                        AS DOM FROM department_master d ORDER BY d.Id ASC;";

        return _db.GetDataTable(query);
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return new DataTable();
      }
    }
    #endregion

    public PaginatedResult<DepartmentModel> GetDepartmentListPaginated(int page, int pageSize)
    {
      var result = new PaginatedResult<DepartmentModel>
      {
        CurrentPage = page,
        PageSize = pageSize
      };

      try
      {
        // Get total count
        string countQuery = @"SELECT COUNT(*) FROM department_master";
        result.TotalCount = Convert.ToInt32(_db.ExecuteScalar(countQuery));

        // Get paginated data
        string dataQuery = @"SELECT Id, DepartmentCode, DepartmentName, DepartmentHead,
                             Description, IsActive, CreatedBy, UpdatedBy, DOC, DOM
                             FROM department_master
                             ORDER BY Id ASC
                             LIMIT ?1 OFFSET ?2";

        int offset = (page - 1) * pageSize;
        DataTable dt = _db.GetDataTable(dataQuery, _db.Params(pageSize, offset));

        result.Data = new List<DepartmentModel>();
        foreach (DataRow row in dt.Rows)
        {
          result.Data.Add(new DepartmentModel
          {
            Id = Convert.ToInt32(row["Id"]),
            DepartmentCode = row["DepartmentCode"]?.ToString() ?? "",
            DepartmentName = row["DepartmentName"]?.ToString() ?? "",
            DepartmentHead = row["DepartmentHead"]?.ToString(),
            Description = row["Description"]?.ToString(),
            IsActive = Convert.ToBoolean(row["IsActive"]),
            CreatedBy = row["CreatedBy"] == DBNull.Value ? null : Convert.ToInt32(row["CreatedBy"]),
            UpdatedBy = row["UpdatedBy"] == DBNull.Value ? null : Convert.ToInt32(row["UpdatedBy"]),
            DOC = Convert.ToDateTime(row["DOC"]),
            DOM = row["DOM"] == DBNull.Value ? null : Convert.ToDateTime(row["DOM"])
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        result.Data = new List<DepartmentModel>();
      }

      return result;
    }

    public string UpdateDepartment(DepartmentModel model)
    {
      try
      {
        string updatedept = @"UPDATE department_master SET DepartmentCode = ?1,DepartmentName = ?2,DepartmentHead = ?3,Description = ?4,IsActive = ?5,UpdatedBy = ?6,DOM = NOW() WHERE Id = ?7";


        var Param = _db.Params(model.DepartmentCode, model.DepartmentName, model.DepartmentHead,model.Description, model.IsActive ? 1 : 0, model.UpdatedBy, model.Id);

        int result = _db.Execute(updatedept, Param);

        return result > 0 ? "Department Updated successfully." : "Department Update failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error Updating Department. Check logs for details.";
      }
    }

    public DepartmentModel GetDepartmentById(int Id)
    {
      try
      {
        string query = @"SELECT Id, DepartmentCode, DepartmentName, DepartmentHead,
                         Description, IsActive, CreatedBy, UpdatedBy, DOC, DOM
                         FROM department_master
                         WHERE Id = ?1";

        var param = _db.Params(Id);
        DataTable dt = _db.GetDataTable(query, param);

        if (dt.Rows.Count == 0)
          return null;

        DataRow row = dt.Rows[0];

        return new DepartmentModel
        {
          Id = Convert.ToInt32(row["Id"]),
          DepartmentCode = row["DepartmentCode"]?.ToString() ?? "",
          DepartmentName = row["DepartmentName"]?.ToString() ?? "",
          DepartmentHead = row["DepartmentHead"]?.ToString(),
          Description = row["Description"]?.ToString(),
          IsActive = Convert.ToBoolean(row["IsActive"]),
          CreatedBy = row["CreatedBy"] == DBNull.Value ? null : Convert.ToInt32(row["CreatedBy"]),
          UpdatedBy = row["UpdatedBy"] == DBNull.Value ? null : Convert.ToInt32(row["UpdatedBy"]),
          DOC = Convert.ToDateTime(row["DOC"]),
          DOM = row["DOM"] == DBNull.Value ? null : Convert.ToDateTime(row["DOM"])
        };
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return null;
      }
    }

    public string DeleteDepartment(int Id)
    {
      try
      {
        string deleteQuery = @"DELETE FROM department_master WHERE Id = ?1";
        var param = _db.Params(Id);
        
        int result = _db.Execute(deleteQuery, param);
        return result > 0 ? "Department deleted successfully." : "Failed to delete department.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error deleting department: " + ex.Message;
      }
    }


  }
}
