using System;

namespace Campus360.Models
{

  public class DepartmentModel
  {
    public int Id { get; set; }
    public string DepartmentCode { get; set; }
    public string DepartmentName { get; set; }
    public string? DepartmentHead { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime DOC { get; set; }
    public DateTime? DOM { get; set; }
  }

  public class DepartmentListViewModel
  {
    public List<DepartmentModel> Departments { get; set; } = new List<DepartmentModel>();
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
  }
}
