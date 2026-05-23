namespace Campus360.Models
{

  public class CompanyBasicModel
  {
    public int Id { get; set; }

    public string CompanyName { get; set; }
    public int CompanyTypeId { get; set; }

    public string Address { get; set; }
    public int CityId { get; set; }
    public int StateId { get; set; }

    public string Email { get; set; }
    public string WebsiteUrl { get; set; }

    public string PrincipalName { get; set; }
    public string GSTNo { get; set; }

    public string CompanyLogo { get; set; }
    public string HeaderImage { get; set; }
    public string FooterImage { get; set; }

    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
  }


  public class RoomCreateModel
  {
    public string RoomCode { get; set; }
    public string RoomName { get; set; }
    public string? BuildingName { get; set; }
    public string FloorNo { get; set; }
    public string? RoomCategory { get; set; }
    public int SeatingCapacity { get; set; }
    public bool HasProjector { get; set; }
    public bool HasAC { get; set; }
    public bool HasSmartBoard { get; set; }
    public int? DepartmentID { get; set; }
    public int? CourseID { get; set; }
    public bool IsShared { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
  }


  public class RoomUpdateModel
  {
    public int Id { get; set; }
    public string RoomCode { get; set; }
    public string RoomName { get; set; }
    public string? BuildingName { get; set; }
    public string FloorNo { get; set; }
    public string? RoomCategory { get; set; }
    public int SeatingCapacity { get; set; }

    public bool HasProjector { get; set; }
    public bool HasAC { get; set; }
    public bool HasSmartBoard { get; set; }

    public int DepartmentID { get; set; }
    public int CourseID { get; set; }

    public bool IsShared { get; set; }
    public bool IsActive { get; set; }

    public int UpdatedBy { get; set; }
  }


 
  public class RoomListModel
  {
    public int Id { get; set; }
    public string? RoomCode { get; set; }
    public string? RoomName { get; set; }
    public string BuildingName { get; set; }
    public string FloorNo { get; set; }
    public string? RoomCategory { get; set; }
    public int SeatingCapacity { get; set; }
    public bool HasProjector { get; set; }
    public bool HasAC { get; set; }
    public bool HasSmartBoard { get; set; }
    public string? DepartmentName { get; set; }
    public int? DepartmentID { get; set; }
    public string? CourseName { get; set; }
    public int? CourseID { get; set; }
    public bool IsShared { get; set; }
    public bool IsActive { get; set; }
    public DateTime DOC { get; set; }
    public DateTime? DOM { get; set; }
  }


  public class TimeTableMasterModel
  {
    public int Id { get; set; }
    public int DepartmentID { get; set; }
    public int CourseID { get; set; }
    public int SemesterId { get; set; }
    public int SubjectID { get; set; }
    public int RoomID { get; set; }
    public int FacultyID { get; set; }
    public int DayId { get; set; }        // 1=Monday ... 7=Sunday
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public DateTime DOC { get; set; }
    public DateTime? DOM { get; set; }
  }

  public class HodDepartmentMappingModel
  {
    public int Id { get; set; }
    public int DepartmentID { get; set; }
    public int FacultyID { get; set; }

    public bool IsActive { get; set; }
    public DateTime DOC { get; set; }
    public DateTime DOM { get; set; }
  }


  public class HodDepartmentListModel
  {
    public int MappingId { get; set; }
    public int DepartmentID { get; set; }
    public string DepartmentName { get; set; }
    public int FacultyID { get; set; }
    public string FacultyName { get; set; }
    public string Email { get; set; }
    public string MobileNumber { get; set; }
    public DateTime DOC { get; set; }
    public bool IsActive { get; set; }
  }

  public class AssignHodViewModel
  {
    public HodDepartmentMappingModel Mapping { get; set; }
    public List<HodDepartmentListModel> HodDepartmentList { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
  }

  public class PaginatedResult<T>
  {
    public List<T> Data { get; set; }
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
  }

}
