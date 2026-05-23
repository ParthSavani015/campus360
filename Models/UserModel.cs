namespace Campus360.Models
{
  public class UserMaster
  {
    public int Id { get; set; }
    public string? Name { get; set; }
    public int RoleId { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string? Address { get; set; }
    public int? CityId { get; set; }
    public int? StateId { get; set; }
    public string? Pincode { get; set; }
    public DateTime? DOC { get; set; }
    public DateTime? DOM { get; set; }
    public bool IsDelete { get; set; }

    public IFormFile? ImageFile { get; set; } // For uploading file from form
    public string? Image { get; set; }        // For saving file path in DB

    public string StateName { get; set; }
    public string MoblieNumber { get; set; }
    public string Email { get; set; }
    public string CityName { get; set; }
    public string RoleName { get; set; }
    public string StatusName { get; set; }

  }
}
