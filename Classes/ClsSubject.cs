using Campus360.Models;
using Campus360.Models.Dropdown;
using System.Data;

namespace Campus360.Classes
{
  public class ClsSubject
  {
    private readonly MySQLDB _db;

    public ClsSubject(IConfiguration config)
    {
      _db = new MySQLDB(config);
    }


    public string AddSubject(SubjectModel model)
    {
      try
      {
        string addsubject = @"INSERT INTO subject_master (SubjectCode, SubjectName, CourseID, SubjectTypeID, MaxMarks, MinMarks, SemesterId, Description, IsActive, CreatedBy, UpdatedBy, DOC, DOM)
                            VALUES(?1,?2,?3,?4,?5,?6,?7,?8,?9,?10,?11,NOW(),NOW())";
        var subParam = _db.Params(model.SubjectCode, model.SubjectName, model.CourseID, model.SubjectTypeID, model.MaxMarks, model.MinMarks, model.SemesterId, model.Description, model.IsActive ? 1 : 0, model.CreatedBy, model.UpdatedBy);

        int result = _db.Execute(addsubject, subParam);

        return result > 0 ? "Subect Created successfully." : "Subject Created failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error Creating Subject. Check logs for details.";
      }
    }

    
    public string EditSubject(SubjectModel model)
    {
      try
      {
        string updateQuery = @"UPDATE subject_master  SET  SubjectCode = ?1,SubjectName = ?2,CourseID = ?3,SubjectTypeID = ?4, MaxMarks = ?5,
                               MinMarks = ?6, SemesterId = ?7,Description = ?8,IsActive = ?9,UpdatedBy = ?10,DOM = NOW() WHERE Id = ?11";

        var subParam = _db.Params(model.SubjectCode, model.SubjectName, model.CourseID, model.SubjectTypeID, model.MaxMarks, model.MinMarks, model.SemesterId, model.Description, model.IsActive ? 1 : 0, model.UpdatedBy, model.Id);

        int result = _db.Execute(updateQuery, subParam);

        return result > 0 ? "Subject updated successfully." : "Subject update failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error updating subject. Check logs for details.";
      }
    }


    public SubjectModel GetSubjectById(int id)
    {
      try
      {
        string query = @"
            SELECT s.Id, s.SubjectCode, s.SubjectName, s.CourseID,c.CourseName,s.SubjectTypeID, s.MaxMarks, s.MinMarks, s.SemesterId, 
                   s.Description, s.IsActive, s.CreatedBy, s.UpdatedBy, s.DOC, s.DOM FROM subject_master s LEFT JOIN course_master c ON s.CourseID = c.Id WHERE s.Id = ?1";

        var param = _db.Params(id);

        var dt = _db.GetDataTable(query, param);

        if (dt.Rows.Count == 0)
          return null;

        var row = dt.Rows[0];

        return new SubjectModel
        {
          Id = Convert.ToInt32(row["Id"]),
          SubjectCode = row["SubjectCode"].ToString(),
          SubjectName = row["SubjectName"].ToString(),
          CourseID = Convert.ToInt32(row["CourseID"]),
          CourseName = row["CourseName"].ToString(),         
          SubjectTypeID = Convert.ToInt32(row["SubjectTypeID"]),
          MaxMarks = Convert.ToInt32(row["MaxMarks"]),
          MinMarks = Convert.ToInt32(row["MinMarks"]),
          SemesterId = Convert.ToInt32(row["SemesterId"]),
          Description = row["Description"].ToString(),
          IsActive = Convert.ToInt32(row["IsActive"]) == 1,
          CreatedBy = Convert.ToInt32(row["CreatedBy"]),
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



    public List<SubjectModel> GetSubjectListByCourse(int courseId)
    {
      try
      {
        string query = @"
          SELECT 
    s.Id, s.SubjectCode, s.SubjectName, s.CourseID, s.SubjectTypeID,
    s.MaxMarks, s.MinMarks, s.SemesterId, s.Description, s.IsActive,
    s.CreatedBy, s.UpdatedBy, s.DOC, s.DOM,
    sm.SemesterNumber,
    c.CourseName,
    st.TypeName AS SubjectTypeName
FROM subject_master s
LEFT JOIN course_master c ON s.CourseID = c.Id
LEFT JOIN subject_type_master st ON s.SubjectTypeID = st.Id
LEFT JOIN semester_master sm ON s.SemesterId = sm.Id
WHERE s.CourseID = ?1
ORDER BY s.Id ASC";


        var param = _db.Params(courseId);
        var dt = _db.GetDataTable(query, param);

        var list = new List<SubjectModel>();

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new SubjectModel
          {
            Id = row["Id"] == DBNull.Value ? 0 : Convert.ToInt32(row["Id"]),
            SubjectCode = row["SubjectCode"]?.ToString() ?? "",
            SubjectName = row["SubjectName"]?.ToString() ?? "",
            CourseID = row["CourseID"] == DBNull.Value ? 0 : Convert.ToInt32(row["CourseID"]),
            SubjectTypeID = row["SubjectTypeID"] == DBNull.Value ? 0 : Convert.ToInt32(row["SubjectTypeID"]),
            MaxMarks = row["MaxMarks"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaxMarks"]),
            MinMarks = row["MinMarks"] == DBNull.Value ? 0 : Convert.ToInt32(row["MinMarks"]),
            SemesterId = row["SemesterId"] == DBNull.Value ? 0 : Convert.ToInt32(row["SemesterId"]),
            SemesterNumber = row["SemesterNumber"] == DBNull.Value ? "": row["SemesterNumber"].ToString(),
            Description = row["Description"]?.ToString(),
            IsActive = row["IsActive"] != DBNull.Value && Convert.ToInt32(row["IsActive"]) == 1,
            CreatedBy = row["CreatedBy"] == DBNull.Value ? 0 : Convert.ToInt32(row["CreatedBy"]),
            UpdatedBy = row["UpdatedBy"] == DBNull.Value ? null : Convert.ToInt32(row["UpdatedBy"]),
            DOC = row["DOC"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["DOC"]),
            DOM = row["DOM"] == DBNull.Value ? null : Convert.ToDateTime(row["DOM"]),

            CourseName = row["CourseName"]?.ToString() ?? "",
            SubjectTypeName = row["SubjectTypeName"]?.ToString() ?? ""
          });
        }

        return list;
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return new List<SubjectModel>();
      }
    }


    public List<SubjectList> GetSubjectByCourse(int courseId)
    {
      List<SubjectList> list = new List<SubjectList>();

      string sql = @"SELECT Id, SubjectName, SubjectCode, CourseID, SemesterId
                   FROM subject_master
                   WHERE CourseID = ?1 AND IsActive = 1";

      var dt = _db.GetData(sql, _db.Params(courseId));

      foreach (DataRow row in dt.Rows)
      {
        list.Add(new SubjectList
        {
          Id = Convert.ToInt32(row["Id"]),
          SubjectName = row["SubjectName"].ToString(),
          SubjectCode = row["SubjectCode"].ToString(),
          CourseID = Convert.ToInt32(row["CourseID"]),
          SemesterId = Convert.ToInt32(row["SemesterId"])
        });
      }

      return list;
    }


  }
}

