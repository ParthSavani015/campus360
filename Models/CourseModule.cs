namespace Campus360.Models
{
  public class Course
  {
    public int Id { get; set; }
    public int DepartmentID { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public int? AcademicYearId { get; set; }
    public string CourseCode { get; set; }
    public string CourseName { get; set; }
    public string? AcademicLevel { get; set; }
    public string Duration { get; set; }
    public string SemesterCount { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    public string DepartmentName { get; set; }
  }
}
