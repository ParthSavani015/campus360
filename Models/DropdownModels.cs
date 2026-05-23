namespace Campus360.Models.Dropdown
{
  public class RoleMaster
  {
    public int Id { get; set; }
    public string RoleName { get; set; }
    public bool IsActive { get; set; }
    public DateTime DOC { get; set; }
    public DateTime? DOM { get; set; }
  }

  public class StateMaster
  {
    public int Id { get; set; }
    public string StateName { get; set; }
    public bool IsActive { get; set; }
    public DateTime DOC { get; set; }
  }

  public class CityMaster
  {
    public int Id { get; set; }
    public string CityName { get; set; }
    public int StateId { get; set; }
    public bool IsActive { get; set; }
    public DateTime DOC { get; set; }
  }

  public class SubjectTypeMaster
  {
    public string Id { get; set; }
    public string TypeName { get; set; }
  }


  public class SemesterMaster
  {
    public string Id { get; set; }
    public string SemesterNumber { get; set; }
    public bool IsActive { get; set; }
  }


  public class CompanyTypeMaster
  {
    public int Id { get; set; }
    public string CompanyTypeName { get; set; }
  }

  public class CourseList
  {
    public int Id { get; set; }
    public string CourseName { get;set; }
  }

  //public class Semesterlist
  //{
  //  public int Id { get; set; }
  //  public string SemesterNumber { get; set; }
  //  public bool IsActive { get; set; }
  //}

  public class SubjectList
  {
    public int Id { get; set; }
    public string SubjectCode { get; set; }
    public string SubjectName { get; set; }
    public int CourseID { get; set; }

    public int SemesterId { get; set; }
  }

  public class RoomList
  {
    public int Id { get; set; }
    public string RoomCode { get; set; }
    public string RoomName { get; set; }
  }

  public class FacultyList
  {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Image { get; set; }
  }

  public class DayList
  {
    public int Id { get; set; }
    public string DayName { get; set; }
  }



}
