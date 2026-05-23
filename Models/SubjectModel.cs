using System.ComponentModel.DataAnnotations;

namespace Campus360.Models
{
  public class SubjectModel
  {
    public int Id { get; set; }
    public string? SubjectCode { get; set; }
    public string SubjectName { get; set; }
    public int CourseID { get; set; }
    public int SubjectTypeID { get; set; }
    public string SemesterNumber { get; set; }

    public int MaxMarks { get; set; }
    public int MinMarks { get; set; }
    public int SemesterId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime DOC { get; set; }  
    public DateTime? DOM { get; set; }
    public string CourseName { get; set; }
    public string SubjectTypeName { get; set; }

  }


  public class FacultySubjectMappingModel
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Faculty is required")]
    public List<int> FacultyIDs { get; set; }


    [Required(ErrorMessage = "Subject is required")]
    public int SubjectID { get; set; }

    // Auto-bound from subject_master
    public int CourseID { get; set; }

    public int SemesterId { get; set; }

    public bool IsActive { get; set; }

    public DateTime DOC { get; set; }

    public DateTime DOM { get; set; }
  }

  public class FacultySubjectListModel
  {
    public int Id { get; set; }

    public string FacultyName { get; set; }

    public string SubjectCode { get; set; }

    public string SubjectName { get; set; }

    public string CourseName { get; set; }

    public string SemesterName { get; set; }

    public bool IsActive { get; set; }
  }

  public class FacultySubjectAssignViewModel
  {
    public FacultySubjectMappingModel Mapping { get; set; }

    public List<FacultySubjectListModel> FacultySubjectList { get; set; }
  }
}
