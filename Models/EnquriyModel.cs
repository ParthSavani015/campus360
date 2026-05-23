namespace Campus360.Models
{
  public class EnquiryMasterModel
  {
    public int Id { get; set; }
    public string StudentName { get; set; }
    public string StudentMobileNo { get; set; }
    public string Email { get; set; }
    public string DOB { get; set; }
    public int GenderId { get; set; }
    public int StateId { get; set; }
    public int CityId { get; set; }
    public string Address { get; set; }
    public int AcademicYearId { get; set; }
    public int DepartmentId { get; set; }
    public string PreviousEducation { get; set; }
    public string PassingYear { get; set; }
    public string EnquiryDate { get; set; }
    public int EnquirySourceId { get; set; }
    public string ReferanceName { get; set; }
    public int EnquiryStatusId { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public int ModifyBy { get; set; }
  }


  public class EnquiryDetailsModel
  {
    public int Id { get; set; }
    public int EnquiryId { get; set; }
    public string FatherName { get; set; }
    public string FatherWork { get; set; }
    public string FatherMobile { get; set; }
    public string FatherEmail { get; set; }
    public string MotherName { get; set; }
    public string MotherWork { get; set; }
    public string MotherEmail { get; set; }
    public string Remarks { get; set; }
  }

}
