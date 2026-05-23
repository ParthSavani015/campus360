using Campus360.Models;
using System.Data;

namespace Campus360.Classes
{
  public class ClsCourse
  {
      private readonly MySQLDB _db;

      public ClsCourse(IConfiguration config)
      {
        _db = new MySQLDB(config);
      }

    public string AddCourse(Course model)
    {
      try
      {
        String addcourse = @"INSERT INTO course_master(CourseCode, CourseName, DepartmentID, AcademicLevel, Duration, SemesterCount, Description, IsActive, CreatedBy, UpdatedBy, AcademicYearId, DOC, DOM)
                           VALUES(?1,?2,?3,?4,?5,?6,?7,?8,?9,?10,?11,NOW(),NOW())";

        var param = _db.Params(model.CourseCode, model.CourseName, model.DepartmentID, model.AcademicLevel, model.Duration, model.SemesterCount, model.Description, model.IsActive ? 1 : 0, model.CreatedBy, model.UpdatedBy, model.AcademicYearId);

        int result = _db.Execute(addcourse, param);
        return result > 0 ? "Course Created successfully." : "Course Created failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error Creating Department. Check logs for details.";
      }
    }


    public Course GetCourseById(int id)
    {
      Course course = new Course();

      try
      {
        string query = @"SELECT * FROM course_master WHERE Id = ?1";
        var param = _db.Params(id);
        DataTable dt = _db.GetData(query, param);

        if (dt.Rows.Count > 0)
        {
          DataRow row = dt.Rows[0];

          course.Id = Convert.ToInt32(row["Id"]);
          course.CourseCode = row["CourseCode"].ToString();
          course.CourseName = row["CourseName"].ToString();
          course.DepartmentID = Convert.ToInt32(row["DepartmentID"]);
          course.AcademicLevel = row["AcademicLevel"]?.ToString();
          course.Duration = row["Duration"].ToString();
          course.SemesterCount = row["SemesterCount"].ToString();
          course.Description = row["Description"]?.ToString();
          course.IsActive = Convert.ToInt32(row["IsActive"]) == 1;
          course.CreatedBy = row["CreatedBy"] != DBNull.Value ? Convert.ToInt32(row["CreatedBy"]) : null;
          course.UpdatedBy = row["UpdatedBy"] != DBNull.Value ? Convert.ToInt32(row["UpdatedBy"]) : null;
          course.AcademicYearId = row["AcademicYearId"] != DBNull.Value ? Convert.ToInt32(row["AcademicYearId"]) : null;
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return course;
    }


    public List<Course> GetCourseList()
    {
      List<Course> list = new List<Course>();

      try
      {
        string query = @"SELECT c.*, d.DepartmentName FROM course_master c  LEFT JOIN department_master d ON c.DepartmentID = d.Id ORDER BY c.Id asc";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new Course
          {
            Id = Convert.ToInt32(row["Id"]),
            CourseCode = row["CourseCode"].ToString(),
            CourseName = row["CourseName"].ToString(),
            DepartmentID = Convert.ToInt32(row["DepartmentID"]),
            DepartmentName = row["DepartmentName"]?.ToString(),
            AcademicLevel = row["AcademicLevel"]?.ToString(),
            Duration = row["Duration"].ToString(),
            SemesterCount = row["SemesterCount"].ToString(),
            Description = row["Description"]?.ToString(),
            IsActive = Convert.ToInt32(row["IsActive"]) == 1,
            AcademicYearId = row["AcademicYearId"] != DBNull.Value ? Convert.ToInt32(row["AcademicYearId"]) : null
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }



    public string UpdateCourse(Course model)
    {
      try
      {
        string query = @"UPDATE course_master SET 
                        CourseCode = ?1,
                        CourseName = ?2,
                        DepartmentID = ?3,
                        AcademicLevel = ?4,
                        Duration = ?5,
                        SemesterCount = ?6,
                        Description = ?7,
                        IsActive = ?8,
                        UpdatedBy = ?9,
                        AcademicYearId = ?10,
                        DOM = NOW()
                        WHERE Id = ?11";

        var param = _db.Params(
            model.CourseCode,
            model.CourseName,
            model.DepartmentID,
            model.AcademicLevel,
            model.Duration,
            model.SemesterCount,
            model.Description,
            model.IsActive ? 1 : 0,
            model.UpdatedBy,
            model.AcademicYearId,
            model.Id
        );

        int result = _db.Execute(query, param);
        return result > 0 ? "Course updated successfully." : "Course update failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error updating course.";
      }
    }

  }
}
