using System.ComponentModel.DataAnnotations;

namespace Campus360.Models
{
  public class SignatureStampVM
  {
    public int Id { get; set; }  
    public int? RoleId { get; set; }
    public int? UserId { get; set; }
    // Upload files
    public IFormFile? SignatureFile { get; set; }
    public IFormFile? StampFile { get; set; }
    // Existing images (for Edit view)
    public string ExistingSignature { get; set; }
    public string ExistingStamp { get; set; }
    public bool IsActive { get; set; }
  }

  public class SignatureStampViewModel
  {
    public int Id { get; set; }
    public string RoleName { get; set; }
    public string UserName { get; set; }
    public string Signature { get; set; }   
    public string Stamp { get; set; }       
    public bool IsActive { get; set; }
    public DateTime? DOC { get; set; }
  }




}
