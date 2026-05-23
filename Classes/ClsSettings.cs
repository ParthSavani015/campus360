using Campus360.Models;
using System.Data;

namespace Campus360.Classes
{
  public class ClsSettings
  {
    private readonly MySQLDB _db;

    public ClsSettings(IConfiguration config)
    {
      _db = new MySQLDB(config);
    }

    public string AddCompany(CompanyBasicModel model)
    {
      if (CompanyExists())
        return "Company already exists.";

      string sql = @"INSERT INTO company_profile
        (CompanyName, CompanyTypeId, Address, CityId, StateId, Email,
         WebsiteUrl, PrincipalName, GSTNo, IsActive, CreatedBy, DOC, DOM)
        VALUES (?1,?2,?3,?4,?5,?6,?7,?8,?9,?10,?11,NOW(),NOW())";

      var param = _db.Params(model.CompanyName, model.CompanyTypeId, model.Address, model.CityId, model.StateId, model.Email, model.WebsiteUrl, model.PrincipalName, model.GSTNo, model.IsActive ? 1 : 0, model.CreatedBy);

      int result = _db.Execute(sql, param);
      return result > 0 ? "Company created successfully." : "Failed";
    }



    public CompanyBasicModel GetCompany()
    {
      string sql = "SELECT * FROM company_profile LIMIT 1";
      DataTable dt = _db.GetDataTable(sql);

      if (dt.Rows.Count == 0)
        return null;

      DataRow r = dt.Rows[0];

      return new CompanyBasicModel
      {
        Id = Convert.ToInt32(r["Id"]),
        CompanyName = r["CompanyName"].ToString(),
        CompanyTypeId = Convert.ToInt32(r["CompanyTypeId"]),
        Address = r["Address"].ToString(),
        CityId = Convert.ToInt32(r["CityId"]),
        StateId = Convert.ToInt32(r["StateId"]),
        Email = r["Email"].ToString(),
        WebsiteUrl = r["WebsiteUrl"].ToString(),
        PrincipalName = r["PrincipalName"].ToString(),
        GSTNo = r["GSTNo"].ToString(),
        CompanyLogo = r["CompanyLogo"] != DBNull.Value ? r["CompanyLogo"].ToString() : "",
        HeaderImage = r["HeaderImage"] != DBNull.Value ? r["HeaderImage"].ToString() : "",
        FooterImage = r["FooterImage"] != DBNull.Value ? r["FooterImage"].ToString() : "",
        IsActive = Convert.ToBoolean(r["IsActive"])
      };
    }

    public bool CompanyExists()
    {
      string sql = "SELECT COUNT(*) FROM company_profile";
      int count = Convert.ToInt32(_db.ExecuteScalar(sql));
      return count > 0;
    }

    public string UpdateCompanyLogo(int companyId, string companyLogo, string headerImage, string footerImage)
    {
      try
      {
        string sql = @"UPDATE company_profile SET CompanyLogo = ?1,HeaderImage = ?2,FooterImage = ?3,DOM = NOW() WHERE Id = ?4";

        var param = _db.Params(string.IsNullOrEmpty(companyLogo) ? DBNull.Value : companyLogo,string.IsNullOrEmpty(headerImage) ? DBNull.Value : headerImage,string.IsNullOrEmpty(footerImage) ? DBNull.Value : footerImage,companyId);

        int result = _db.Execute(sql, param);
        return result > 0 ? "Logo and images updated successfully." : "Update failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error while updating logo and images.";
      }
    }

    public string CreateClassRoom(RoomCreateModel model)
    {
      try
      {

        string checkSql = @"SELECT COUNT(1) FROM room_master WHERE RoomCode = ?1";
        var checkParam = _db.Params(model.RoomCode);

        int exists = Convert.ToInt32(_db.ExecuteScalar(checkSql, checkParam));
        if (exists > 0)
          return "Room already exists.";

        string sql = @"INSERT INTO room_master
        ( RoomCode,RoomName,BuildingName,FloorNo,RoomCategory,SeatingCapacity,HasProjector,HasAC,HasSmartBoard,DepartmentID,CourseID,IsShared,IsActive,CreatedBy,DOC,DOM)
        VALUES
        (?1, ?2, ?3, ?4, ?5, ?6,?7, ?8, ?9, ?10, ?11,?12, ?13, ?14,NOW(), NOW())";

        var param = _db.Params(model.RoomCode,model.RoomName,model.BuildingName,model.FloorNo,model.RoomCategory,model.SeatingCapacity,
          model.HasProjector ? 1 : 0,model.HasAC ? 1 : 0, model.HasSmartBoard ? 1 : 0,model.DepartmentID,model.CourseID,
          model.IsShared ? 1 : 0,model.IsActive ? 1 : 0,model.CreatedBy);

        int result = _db.Execute(sql, param);
        return result > 0 ? "Classroom created successfully." : "Failed to create classroom.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }


    public List<RoomListModel> GetClassRoomList()
    {
      List<RoomListModel> list = new List<RoomListModel>();

      try
      {
        string sql = @"
        SELECT 
            r.Id,
            r.RoomCode,
            r.RoomName,
            r.BuildingName,
            r.FloorNo,
            r.RoomCategory,
            r.SeatingCapacity,
            r.HasProjector,
            r.HasAC,
            r.HasSmartBoard,
            r.DepartmentID,
            d.DepartmentName,
            r.CourseID,
            c.CourseName,
            r.IsShared,
            r.IsActive,
            r.DOC
        FROM room_master r
        INNER JOIN department_master d ON d.Id = r.DepartmentID
        LEFT JOIN course_master c ON c.Id = r.CourseID
        ORDER BY r.Id DESC";

        DataTable dt = _db.GetDataTable(sql);

        foreach (DataRow r in dt.Rows)
        {
          list.Add(new RoomListModel
          {
            Id = Convert.ToInt32(r["Id"]),
            RoomCode = r["RoomCode"].ToString(),
            RoomName = r["RoomName"].ToString(),
            BuildingName = r["BuildingName"].ToString(),
            FloorNo = r["FloorNo"].ToString(),
            RoomCategory = r["RoomCategory"].ToString(),
            SeatingCapacity = Convert.ToInt32(r["SeatingCapacity"]),

            HasProjector = Convert.ToBoolean(r["HasProjector"]),
            HasAC = Convert.ToBoolean(r["HasAC"]),
            HasSmartBoard = Convert.ToBoolean(r["HasSmartBoard"]),

            DepartmentID = Convert.ToInt32(r["DepartmentID"]),
            DepartmentName = r["DepartmentName"].ToString(),

            CourseID = r["CourseID"] != DBNull.Value ? Convert.ToInt32(r["CourseID"]) : null,
            CourseName = r["CourseName"] != DBNull.Value ? r["CourseName"].ToString() : "",

            IsShared = Convert.ToBoolean(r["IsShared"]),
            IsActive = Convert.ToBoolean(r["IsActive"]),

            DOC = Convert.ToDateTime(r["DOC"])
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }



    public string CreateTimeTable(TimeTableMasterModel model)
    {
      try
      {
        // 🔍 ROOM clash check
        string roomCheckSql = @"
        SELECT COUNT(1)
        FROM time_table_master
        WHERE RoomID = ?1
          AND DayId = ?2
          AND StartTime < ?4
          AND EndTime > ?3
          AND IsActive = 1";

        int roomExists = Convert.ToInt32(_db.ExecuteScalar(
            roomCheckSql,
            _db.Params(
                model.RoomID,
                model.DayId,
                model.StartTime,
                model.EndTime
            )
        ));

        if (roomExists > 0)
          return "Time slot already occupied for this room.";

        // 🔍 FACULTY clash check (NEW)
        string facultyCheckSql = @"
        SELECT COUNT(1)
        FROM time_table_master
        WHERE FacultyID = ?1
          AND DayId = ?2
          AND StartTime < ?4
          AND EndTime > ?3
          AND IsActive = 1";

        int facultyExists = Convert.ToInt32(_db.ExecuteScalar(
            facultyCheckSql,
            _db.Params(
                model.FacultyID,
                model.DayId,
                model.StartTime,
                model.EndTime
            )
        ));

        if (facultyExists > 0)
          return "Faculty is already assigned to another class at this time.";

        // 🧾 INSERT
        string sql = @"
        INSERT INTO time_table_master
        (DepartmentID, CourseID, SemesterId, SubjectID, RoomID, FacultyID,
         DayId, StartTime, EndTime, DOC, DOM)
        VALUES
        (?1, ?2, ?3, ?4, ?5, ?6, ?7, ?8, ?9, NOW(), NOW())";

        int result = _db.Execute(sql, _db.Params(
            model.DepartmentID,
            model.CourseID,
            model.SemesterId,
            model.SubjectID,
            model.RoomID,
            model.FacultyID,
            model.DayId,
            model.StartTime,
            model.EndTime
        ));

        return result > 0
            ? "Time table created successfully."
            : "Failed to create time table.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }



    public string UpdateTimeTable(TimeTableMasterModel model)
    {
      try
      {
        // 🔍 ROOM clash check
        string roomCheckSql = @"
        SELECT COUNT(1)
        FROM time_table_master
        WHERE RoomID = ?1
          AND DayId = ?2
          AND StartTime < ?4
          AND EndTime > ?3
          AND Id <> ?5
          AND IsActive = 1";

        int roomExists = Convert.ToInt32(_db.ExecuteScalar(
            roomCheckSql,
            _db.Params(
                model.RoomID,
                model.DayId,
                model.StartTime,
                model.EndTime,
                model.Id
            )
        ));

        if (roomExists > 0)
          return "Time slot already occupied for this room.";

        // 🔍 FACULTY clash check (NEW)
        string facultyCheckSql = @"
        SELECT COUNT(1)
        FROM time_table_master
        WHERE FacultyID = ?1
          AND DayId = ?2
          AND StartTime < ?4
          AND EndTime > ?3
          AND Id <> ?5
          AND IsActive = 1";

        int facultyExists = Convert.ToInt32(_db.ExecuteScalar(
            facultyCheckSql,
            _db.Params(
                model.FacultyID,
                model.DayId,
                model.StartTime,
                model.EndTime,
                model.Id
            )
        ));

        if (facultyExists > 0)
          return "Faculty is already assigned to another class at this time.";

        // 📝 UPDATE
        string sql = @"
        UPDATE time_table_master
        SET DepartmentID = ?1,
            CourseID = ?2,
            SemesterId = ?3,
            SubjectID = ?4,
            RoomID = ?5,
            FacultyID = ?6,
            DayId = ?7,
            StartTime = ?8,
            EndTime = ?9,
            DOM = NOW()
        WHERE Id = ?10";

        int result = _db.Execute(sql, _db.Params(
            model.DepartmentID,
            model.CourseID,
            model.SemesterId,
            model.SubjectID,
            model.RoomID,
            model.FacultyID,
            model.DayId,
            model.StartTime,
            model.EndTime,
            model.Id
        ));

        return result > 0
            ? "Time table updated successfully."
            : "Failed to update time table.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }



    public string AssignHodToDepartment(HodDepartmentMappingModel model)
    {
      try
      {
        // 🔍 1️⃣ Check if department already has an active HOD
        string deptCheckSql = @"SELECT COUNT(1) FROM hod_department_mapping WHERE DepartmentID = ?1 AND IsActive = 1";

        int deptExists = Convert.ToInt32(
            _db.ExecuteScalar(deptCheckSql, _db.Params(model.DepartmentID))
        );

        if (deptExists > 0)
          return "HOD already assigned to this department.";

        string facultyCheckSql = @"SELECT d.DepartmentName
        FROM hod_department_mapping h INNER JOIN department_master d ON d.Id = h.DepartmentID WHERE h.FacultyID = ?1
        AND h.IsActive = 1";

        object deptNameObj = _db.ExecuteScalar(facultyCheckSql,  _db.Params(model.FacultyID));

        if (deptNameObj != null)
        {
          return $"This HOD is already assigned to {deptNameObj} department.";
        }

        // 🧾 3️⃣ Insert HOD mapping
        string insertSql = @"INSERT INTO hod_department_mapping (DepartmentID, FacultyID, IsActive, DOC, DOM) VALUES
                           (?1, ?2, 1, NOW(), NOW())";

        int result = _db.Execute(insertSql,_db.Params(model.DepartmentID, model.FacultyID));

        return result > 0 ? "HOD assigned successfully.": "Failed to assign HOD.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }


    public string ReassignHodToDepartment(HodDepartmentMappingModel model)
    {
      try
      {
        // 🔍 Check same faculty
        string checkSql = @"SELECT COUNT(*) 
                            FROM hod_department_mapping 
                            WHERE DepartmentID = ?1 
                              AND FacultyID = ?2 
                              AND IsActive = 1";

        int exists = Convert.ToInt32(
            _db.Execute(checkSql, _db.Params(model.DepartmentID, model.FacultyID))
        );

        if (exists > 0)
        {
          return "This faculty is already assigned as HOD.";
        }

        // 🔻 Deactivate old HOD
        string deactivateSql = @"UPDATE hod_department_mapping
                                 SET IsActive = 0, DOM = NOW()
                                 WHERE DepartmentID = ?1 AND IsActive = 1";

        _db.Execute(deactivateSql, _db.Params(model.DepartmentID));

        // ➕ Insert new HOD
        string insertSql = @"INSERT INTO hod_department_mapping
                             (DepartmentID, FacultyID, IsActive, DOC, DOM)
                             VALUES (?1, ?2, 1, NOW(), NOW())";

        int result = _db.Execute(insertSql,
            _db.Params(model.DepartmentID, model.FacultyID));

        return result > 0
            ? "HOD reassigned successfully."
            : "Failed to reassign HOD.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }



    #region Get HOD Department List
    public List<HodDepartmentListModel> GetHodDepartmentList()
    {
      var list = new List<HodDepartmentListModel>();

      try
      {
        string query = @"
        SELECT 
            h.Id AS MappingId,
            d.Id AS DepartmentID,
            d.DepartmentName,
            u.Id AS FacultyID,
            u.Name AS FacultyName,
            u.Email,
            u.MoblieNumber,
            h.DOC,
            h.IsActive
        FROM hod_department_mapping h
        INNER JOIN department_master d ON d.Id = h.DepartmentID
        INNER JOIN user_master u ON u.Id = h.FacultyID
        WHERE 
            h.IsActive = 1
            AND d.IsActive = 1
            AND u.IsDelete = 0
            AND u.RoleId = 3
        ORDER BY d.DepartmentName";

        DataTable dt = _db.GetData(query);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new HodDepartmentListModel
          {
            MappingId = Convert.ToInt32(row["MappingId"]),
            DepartmentID = Convert.ToInt32(row["DepartmentID"]),
            DepartmentName = row["DepartmentName"].ToString(),
            FacultyID = Convert.ToInt32(row["FacultyID"]),
            FacultyName = row["FacultyName"].ToString(),
            Email = row["Email"].ToString(),
            MobileNumber = row["MoblieNumber"].ToString(),
            DOC = Convert.ToDateTime(row["DOC"]),
            IsActive = Convert.ToBoolean(row["IsActive"])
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

    public PaginatedResult<HodDepartmentListModel> GetHodDepartmentListPaginated(int page, int pageSize)
    {
      var result = new PaginatedResult<HodDepartmentListModel>
      {
        CurrentPage = page,
        PageSize = pageSize
      };

      try
      {
        // Get total count
        string countQuery = @"
        SELECT COUNT(*)
        FROM hod_department_mapping h
        INNER JOIN department_master d ON d.Id = h.DepartmentID
        INNER JOIN user_master u ON u.Id = h.FacultyID
        WHERE 
            h.IsActive = 1
            AND d.IsActive = 1
            AND u.IsDelete = 0
            AND u.RoleId = 3";

        result.TotalCount = Convert.ToInt32(_db.ExecuteScalar(countQuery));

        // Get paginated data
        string dataQuery = @"
        SELECT 
            h.Id AS MappingId,
            d.Id AS DepartmentID,
            d.DepartmentName,
            u.Id AS FacultyID,
            u.Name AS FacultyName,
            u.Email,
            u.MoblieNumber,
            h.DOC,
            h.IsActive
        FROM hod_department_mapping h
        INNER JOIN department_master d ON d.Id = h.DepartmentID
        INNER JOIN user_master u ON u.Id = h.FacultyID
        WHERE 
            h.IsActive = 1
            AND d.IsActive = 1
            AND u.IsDelete = 0
            AND u.RoleId = 3
        ORDER BY d.DepartmentName
        LIMIT ?1 OFFSET ?2";

        int offset = (page - 1) * pageSize;
        DataTable dt = _db.GetDataTable(dataQuery, _db.Params(pageSize, offset));

        result.Data = new List<HodDepartmentListModel>();
        foreach (DataRow row in dt.Rows)
        {
          result.Data.Add(new HodDepartmentListModel
          {
            MappingId = Convert.ToInt32(row["MappingId"]),
            DepartmentID = Convert.ToInt32(row["DepartmentID"]),
            DepartmentName = row["DepartmentName"].ToString(),
            FacultyID = Convert.ToInt32(row["FacultyID"]),
            FacultyName = row["FacultyName"].ToString(),
            Email = row["Email"].ToString(),
            MobileNumber = row["MoblieNumber"].ToString(),
            DOC = Convert.ToDateTime(row["DOC"]),
            IsActive = Convert.ToBoolean(row["IsActive"])
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        result.Data = new List<HodDepartmentListModel>();
      }

      return result;
    }

    public string UpdateHodToDepartment(HodDepartmentMappingModel model)
    {
      try
      {
        // Check if the mapping exists
        string checkSql = @"SELECT COUNT(1) FROM hod_department_mapping WHERE Id = ?1";
        int exists = Convert.ToInt32(_db.ExecuteScalar(checkSql, _db.Params(model.Id)));
        
        if (exists == 0)
          return "HOD assignment not found.";

        // Check if department already has an active HOD (excluding current mapping)
        string deptCheckSql = @"SELECT COUNT(1) FROM hod_department_mapping WHERE DepartmentID = ?1 AND IsActive = 1 AND Id <> ?2";
        int deptExists = Convert.ToInt32(_db.ExecuteScalar(deptCheckSql, _db.Params(model.DepartmentID, model.Id)));
        
        if (deptExists > 0)
          return "HOD already assigned to this department.";

        // Check if faculty is already assigned to another department (excluding current mapping)
        string facultyCheckSql = @"SELECT COUNT(1) FROM hod_department_mapping WHERE FacultyID = ?1 AND IsActive = 1 AND Id <> ?2";
        int facultyExists = Convert.ToInt32(_db.ExecuteScalar(facultyCheckSql, _db.Params(model.FacultyID, model.Id)));
        
        if (facultyExists > 0)
          return "This faculty is already assigned as HOD to another department.";

        // Update the mapping
        string updateSql = @"UPDATE hod_department_mapping 
                             SET DepartmentID = ?1, FacultyID = ?2, DOM = NOW() 
                             WHERE Id = ?3";
        
        int result = _db.Execute(updateSql, _db.Params(model.DepartmentID, model.FacultyID, model.Id));
        
        return result > 0 ? "HOD assignment updated successfully." : "Failed to update HOD assignment.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }

    public string DeleteHodToDepartment(int id)
    {
      try
      {
        // Check if the mapping exists
        string checkSql = @"SELECT COUNT(1) FROM hod_department_mapping WHERE Id = ?1";
        int exists = Convert.ToInt32(_db.ExecuteScalar(checkSql, _db.Params(id)));
        
        if (exists == 0)
          return "HOD assignment not found.";

        // Deactivate the mapping (soft delete)
        string deleteSql = @"UPDATE hod_department_mapping 
                             SET IsActive = 0, DOM = NOW() 
                             WHERE Id = ?1";
        
        int result = _db.Execute(deleteSql, _db.Params(id));
        
        return result > 0 ? "HOD assignment deleted successfully." : "Failed to delete HOD assignment.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }


    //public string AssignFacultySubject(FacultySubjectMappingModel model)
    //{
    //  try
    //  {
    //    // 🔍 1️⃣ Prevent duplicate active assignment
    //    string checkSql = @"SELECT COUNT(1) 
    //                        FROM faculty_subject_mapping
    //                        WHERE FacultyID = ?1
    //                          AND SubjectID = ?2
    //                          AND IsActive = 1";

    //    int exists = Convert.ToInt32(
    //        _db.ExecuteScalar(checkSql,_db.Params(model.FacultyID, model.SubjectID))
    //    );

    //    if (exists > 0)
    //      return "This subject is already assigned to this faculty.";

    //    // 🔍 2️⃣ Auto-bind CourseID & SemesterId from subject_master
    //    string subjectSql = @"SELECT CourseID, SemesterId
    //                          FROM subject_master
    //                          WHERE Id = ?1 AND IsActive = 1";

    //    var dt = _db.GetData(subjectSql, _db.Params(model.SubjectID));

    //    if (dt.Rows.Count == 0)
    //      return "Invalid subject selected.";

    //    int courseId = Convert.ToInt32(dt.Rows[0]["CourseID"]);
    //    int semesterId = Convert.ToInt32(dt.Rows[0]["SemesterId"]);

    //    // 🧾 3️⃣ Insert mapping
    //    string insertSql = @"INSERT INTO faculty_subject_mapping
    //                        (FacultyID, SubjectID, CourseID, SemesterId, IsActive, DOC, DOM)
    //                        VALUES (?1, ?2, ?3, ?4, 1, NOW(), NOW())";

    //    int result = _db.Execute(insertSql,
    //        _db.Params(model.FacultyID,
    //                   model.SubjectID,
    //                   courseId,
    //                   semesterId));

    //    return result > 0
    //        ? "Subject assigned successfully."
    //        : "Failed to assign subject.";
    //  }
    //  catch (Exception ex)
    //  {
    //    _db.LogError(ex);
    //    return "Error: " + ex.Message;
    //  }
    //}

    public string AssignFacultySubject(FacultySubjectMappingModel model)
    {
      try
      {
        foreach (var facultyId in model.FacultyIDs)
        {
          // 🔍 Check duplicate
          string checkSql = @"SELECT COUNT(1) 
                                FROM faculty_subject_mapping
                                WHERE FacultyID = ?1
                                  AND SubjectID = ?2
                                  AND IsActive = 1";

          int exists = Convert.ToInt32(
              _db.ExecuteScalar(checkSql, _db.Params(facultyId, model.SubjectID))
          );

          if (exists > 0)
            continue; // skip duplicate

          // 🔍 Get Course + Semester
          string subjectSql = @"SELECT CourseID, SemesterId
                                  FROM subject_master
                                  WHERE Id = ?1 AND IsActive = 1";

          var dt = _db.GetData(subjectSql, _db.Params(model.SubjectID));

          if (dt.Rows.Count == 0)
            return "Invalid subject selected.";

          int courseId = Convert.ToInt32(dt.Rows[0]["CourseID"]);
          int semesterId = Convert.ToInt32(dt.Rows[0]["SemesterId"]);

          // 🧾 Insert
          string insertSql = @"INSERT INTO faculty_subject_mapping
                                (FacultyID, SubjectID, CourseID, SemesterId, IsActive, DOC, DOM)
                                VALUES (?1, ?2, ?3, ?4, 1, NOW(), NOW())";

          _db.Execute(insertSql,
              _db.Params(facultyId, model.SubjectID, courseId, semesterId));
        }

        return "Subjects assigned successfully.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }


    public List<FacultySubjectListModel> GetFacultySubjectList()
    {
      List<FacultySubjectListModel> list = new List<FacultySubjectListModel>();

      try
      {
        string sql = @"SELECT fsm.Id,
                              u.Name AS FacultyName,
                              sm.SubjectCode,
                              sm.SubjectName,
                              c.CourseName,
                              sem.SemesterNumber AS SemesterName,
                              fsm.IsActive
                       FROM faculty_subject_mapping fsm
                       INNER JOIN user_master u ON u.Id = fsm.FacultyID
                       INNER JOIN subject_master sm ON sm.Id = fsm.SubjectID
                       INNER JOIN course_master c ON c.Id = fsm.CourseID
                       INNER JOIN semester_master sem ON sem.Id = fsm.SemesterId
                       WHERE fsm.IsActive = 1
                       ORDER BY u.Name, c.CourseName";

        var dt = _db.GetData(sql);

        foreach (DataRow row in dt.Rows)
        {
          list.Add(new FacultySubjectListModel
          {
            Id = Convert.ToInt32(row["Id"]),
            FacultyName = row["FacultyName"].ToString(),
            SubjectCode = row["SubjectCode"].ToString(),
            SubjectName = row["SubjectName"].ToString(),
            CourseName = row["CourseName"].ToString(),
            SemesterName = row["SemesterName"].ToString(),
            IsActive = Convert.ToBoolean(row["IsActive"])
          });
        }
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
      }

      return list;
    }

    public string DeleteFacultySubject(int id)
    {
      try
      {
        string checkSql = @"SELECT COUNT(1) FROM faculty_subject_mapping WHERE Id = ?1";
        int exists = Convert.ToInt32(_db.ExecuteScalar(checkSql, _db.Params(id)));

        if (exists == 0)
          return "Faculty subject assignment not found.";

        string deleteSql = @"UPDATE faculty_subject_mapping 
                             SET IsActive = 0, DOM = NOW() 
                             WHERE Id = ?1";

        int result = _db.Execute(deleteSql, _db.Params(id));

        return result > 0 ? "Faculty subject deleted successfully." : "Failed to delete assignment.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error: " + ex.Message;
      }
    }

  }
}
