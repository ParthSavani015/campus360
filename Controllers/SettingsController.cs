using Campus360.Classes;
using Campus360.Models;
using Campus360.Models.Dropdown;
using Microsoft.AspNetCore.Mvc;


namespace Campus360.Controllers
{
  public class SettingsController : BaseController
  {
    private readonly MySQLDB _db;
    private readonly ClsSettings _settings;
    private readonly IConfiguration _config;
    private readonly ClsDropdown _dropdown;
    private readonly ClsCommon _clsCommon;

    public SettingsController(IHttpContextAccessor httpContextAccessor, IConfiguration config): base(httpContextAccessor, config)
    {
      _config = config;
      _settings = new ClsSettings(config);
      _clsCommon = new ClsCommon(config);
    }
    private void LoadDropdowns()
    {
      var clsDropdown = new ClsDropdown(_config);
      ViewBag.CompanyTypes = clsDropdown.GetCompanyTypes();
      ViewBag.States = clsDropdown.GetStates();
      ViewBag.Cities = new List<CityMaster>();

    }


    [HttpGet]
    public IActionResult CreateCompany()
    {
      if (_settings.CompanyExists())
        return RedirectToAction("CompanyProfile");

      LoadDropdowns();
      return View();
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateCompany(CompanyBasicModel model)
    {
      try
      {
        if (_settings.CompanyExists())
        {
          TempData["ToastType"] = "warning";
          TempData["ToastMessage"] = "Company already exists.";
          return RedirectToAction("CompanyProfile");
        }

        LoadDropdowns();

        model.CreatedBy = Convert.ToInt32(
            HttpContext.User.FindFirst("UserId")?.Value ?? "0"
        );
        model.IsActive = true;

        string result = _settings.AddCompany(model);
        TempData["ToastType"] = "success";
        TempData["ToastMessage"] = result;
        return RedirectToAction("CompanyProfile");
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        LoadDropdowns();
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Something went wrong.";
        return View(model);
      }
    }


    public IActionResult CompanyProfile()
    {
      var company = _settings.GetCompany();

      if (company == null)
      {
        ViewBag.CompanyExists = false;
        return View();
      }

      // Load Principal Stamp data (RoleId = 1 for Principal)
      var db = new MySQLDB(_config);
      string stampQuery = "SELECT * FROM signature_stampmaster WHERE RoleId = 1 AND IsActive = 1 ORDER BY DOM DESC LIMIT 1";
      var stampDt = db.GetDataTable(stampQuery);
      ViewBag.PrincipalStamp = stampDt;

      ViewBag.CompanyExists = true;
      return View(company);
    }



    [HttpPost]
    public IActionResult SavePrincipalStamp(SignatureStampVM model)
    {
      try
      {
        model.RoleId = 1;  
        model.UserId = null; 
        model.IsActive = true;
        
        string result;
        if (model.Id > 0)
        {
          // Update existing
          result = _clsCommon.UpdateStampandandSign(model);
        }
        else
        {
          // Insert new
          result = _clsCommon.AddStampandandSign(model);
        }

        // Determine toast type based on result
        if (result.ToLower().Contains("success") || result.ToLower().Contains("successfully"))
        {
          TempData["ToastType"] = "success";
        }
        else if (result.ToLower().Contains("error") || result.ToLower().Contains("failed"))
        {
          TempData["ToastType"] = "error";
        }
        else
        {
          TempData["ToastType"] = "info";
        }

        TempData["ToastMessage"] = result;
        return RedirectToAction("CompanyProfile");
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error while saving Principal Stamp: " + ex.Message;
        return RedirectToAction("CompanyProfile");
      }
    }

    [HttpPost]
    public IActionResult SaveCompanyLogo(IFormFile CompanyLogoFile, IFormFile HeaderImageFile, IFormFile FooterImageFile)
    {
      try
      {
        var company = _settings.GetCompany();
        if (company == null)
        {
          TempData["ToastType"] = "error";
          TempData["ToastMessage"] = "Company not found.";
          return RedirectToAction("CompanyProfile");
        }

        string webRootPath = Directory.GetCurrentDirectory() + "/wwwroot";
        string logoFolder = Path.Combine(webRootPath, "Data", "company");

        if (!Directory.Exists(logoFolder))
          Directory.CreateDirectory(logoFolder);

        string companyLogo = company.CompanyLogo;
        string headerImage = company.HeaderImage;
        string footerImage = company.FooterImage;

        // Upload Company Logo
        if (CompanyLogoFile != null && CompanyLogoFile.Length > 0)
        {
          string logoFileName = Guid.NewGuid() + Path.GetExtension(CompanyLogoFile.FileName);
          using (var stream = new FileStream(Path.Combine(logoFolder, logoFileName), FileMode.Create))
          {
            CompanyLogoFile.CopyTo(stream);
          }
          companyLogo = "/Data/company/" + logoFileName;
        }

        // Upload Header Image
        if (HeaderImageFile != null && HeaderImageFile.Length > 0)
        {
          string headerFileName = Guid.NewGuid() + Path.GetExtension(HeaderImageFile.FileName);
          using (var stream = new FileStream(Path.Combine(logoFolder, headerFileName), FileMode.Create))
          {
            HeaderImageFile.CopyTo(stream);
          }
          headerImage = "/Data/company/" + headerFileName;
        }

        // Upload Footer Image
        if (FooterImageFile != null && FooterImageFile.Length > 0)
        {
          string footerFileName = Guid.NewGuid() + Path.GetExtension(FooterImageFile.FileName);
          using (var stream = new FileStream(Path.Combine(logoFolder, footerFileName), FileMode.Create))
          {
            FooterImageFile.CopyTo(stream);
          }
          footerImage = "/Data/company/" + footerFileName;
        }

        string result = _settings.UpdateCompanyLogo(company.Id, companyLogo, headerImage, footerImage);
        
        // Determine toast type based on result
        if (result.ToLower().Contains("success") || result.ToLower().Contains("successfully"))
        {
          TempData["ToastType"] = "success";
        }
        else if (result.ToLower().Contains("error") || result.ToLower().Contains("failed"))
        {
          TempData["ToastType"] = "error";
        }
        else
        {
          TempData["ToastType"] = "info";
        }

        TempData["ToastMessage"] = result;
        return RedirectToAction("CompanyProfile");
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error while saving logo and images: " + ex.Message;
        return RedirectToAction("CompanyProfile");
      }
    }


    [HttpGet]
    public IActionResult CreateClassRoom()
    {
      var clsDropdown = new ClsDropdown(_config);
     
      ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
      ViewBag.CourseList = clsDropdown.courselist();
      return View();
    }


    [HttpPost]
    public IActionResult CreateClassRoom(RoomCreateModel model)
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);

        // 🔹 ALWAYS reload dropdowns
        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.CourseList = clsDropdown.courselist();

        model.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));

        string result = _settings.CreateClassRoom(model);

        // Determine toast type based on result
        if (result.ToLower().Contains("success") || result.ToLower().Contains("successfully"))
        {
          TempData["ToastType"] = "success";
        }
        else if (result.ToLower().Contains("exists") || result.ToLower().Contains("already"))
        {
          TempData["ToastType"] = "warning";
        }
        else if (result.ToLower().Contains("error") || result.ToLower().Contains("failed"))
        {
          TempData["ToastType"] = "error";
        }
        else
        {
          TempData["ToastType"] = "info";
        }

        TempData["ToastMessage"] = result;

        if (result.ToLower().Contains("success") || result.ToLower().Contains("successfully"))
        {
          return RedirectToAction("ClassroomList");
        }

        return View(model); // 🔹 Now ViewBag has data
      }
      catch (Exception ex)
      {
        var clsDropdown = new ClsDropdown(_config);
        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.CourseList = clsDropdown.courselist();
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return View(model);
      }
    }


    [HttpGet]
    public IActionResult ClassroomList()
    {
      var clsDropdown = new ClsDropdown(_config);

      ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
      ViewBag.CourseList = clsDropdown.courselist();

      // ✅ GET CLASSROOM LIST
      var model = _settings.GetClassRoomList();

      // Safety: never send null
      if (model == null)
        model = new List<RoomListModel>();

      return View(model); // ✅ PASS MODEL
    }

    [HttpGet]
    public IActionResult CreateTimeTable()
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);

        // 🔹 Load all dropdowns
        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.CourseList = clsDropdown.courselist();
        ViewBag.SemesterList = clsDropdown.GetSemestersList();
        ViewBag.SubjectList = clsDropdown.GetSubjectList();
        ViewBag.RoomList = clsDropdown.GetRoomList();
        ViewBag.FacultyList = clsDropdown.GetFacultyList();
        ViewBag.DayList = clsDropdown.GetDayList();

        return View(new TimeTableMasterModel());
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return View();
      }
    }



    [HttpPost]
    public IActionResult CreateTimeTable(TimeTableMasterModel model)
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);

        // 🔹 ALWAYS reload dropdowns
        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.CourseList = clsDropdown.courselist();
        ViewBag.SemesterList = clsDropdown.GetSemestersList();
        ViewBag.SubjectList = clsDropdown.GetSubjectList();
        ViewBag.RoomList = clsDropdown.GetRoomList();
        ViewBag.FacultyList = clsDropdown.GetFacultyList();
        ViewBag.DayList = clsDropdown.GetDayList();

        model.DOC = DateTime.Now;

        string result = _settings.CreateTimeTable(model);

        // 🔹 Toast logic (same as your pattern)
        if (result.ToLower().Contains("success"))
        {
          TempData["ToastType"] = "success";
        }
        else if (result.ToLower().Contains("already") || result.ToLower().Contains("occupied"))
        {
          TempData["ToastType"] = "warning";
        }
        else if (result.ToLower().Contains("error") || result.ToLower().Contains("failed"))
        {
          TempData["ToastType"] = "error";
        }
        else
        {
          TempData["ToastType"] = "info";
        }

        TempData["ToastMessage"] = result;

        if (result.ToLower().Contains("success"))
        {
          return RedirectToAction("TimeTableList");
        }

        return View(model);
      }
      catch (Exception ex)
      {
        var clsDropdown = new ClsDropdown(_config);

        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.CourseList = clsDropdown.courselist();
        ViewBag.SemesterList = clsDropdown.GetSemestersList();
        ViewBag.SubjectList = clsDropdown.GetSubjectList();
        ViewBag.RoomList = clsDropdown.GetRoomList();
        ViewBag.FacultyList = clsDropdown.GetFacultyList();
        ViewBag.DayList = clsDropdown.GetDayList();

        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;

        return View(model);
      }
    }


    [HttpGet]
    public IActionResult AssignHodToDepartment(int page = 1, int pageSize = 10)
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);

        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.FacultyList = clsDropdown.GetHODList();

        var vm = new AssignHodViewModel
        {
          Mapping = new HodDepartmentMappingModel(),
          CurrentPage = page,
          PageSize = pageSize
        };

        // Get paginated data
        var paginatedResult = _settings.GetHodDepartmentListPaginated(page, pageSize);
        vm.HodDepartmentList = paginatedResult.Data;
        vm.TotalCount = paginatedResult.TotalCount;

        return View(vm);
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;

        return View(new AssignHodViewModel
        {
          Mapping = new HodDepartmentMappingModel(),
          HodDepartmentList = new List<HodDepartmentListModel>(),
          CurrentPage = page,
          PageSize = pageSize
        });
      }
    }



    [HttpPost]
    public IActionResult AssignHodToDepartment(AssignHodViewModel vm)
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);

        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.FacultyList = clsDropdown.GetHODList();

        vm.Mapping.DOC = DateTime.Now;

        string result = _settings.AssignHodToDepartment(vm.Mapping);

        TempData["ToastMessage"] = result;
        TempData["ToastType"] =
            result.ToLower().Contains("success") ? "success" :
            result.ToLower().Contains("already") ? "warning" :
            result.ToLower().Contains("error") || result.ToLower().Contains("failed") ? "error" :
            "info";

        if (result.ToLower().Contains("success"))
        {
          return RedirectToAction("AssignHodToDepartment", new { page = 1, pageSize = 10 });
        }

        // 🔹 Reload list again if validation fails
        vm.HodDepartmentList = _settings.GetHodDepartmentList();

        return View(vm);
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;

        vm.HodDepartmentList = _settings.GetHodDepartmentList();
        return View(vm);
      }
    }

    [HttpPost]
    public IActionResult EditHodToDepartment(AssignHodViewModel vm)
    {
      try
      {
        string result = _settings.UpdateHodToDepartment(vm.Mapping);

        TempData["ToastMessage"] = result;
        TempData["ToastType"] =
            result.ToLower().Contains("success") ? "success" :
            result.ToLower().Contains("already") ? "warning" :
            result.ToLower().Contains("error") || result.ToLower().Contains("failed") ? "error" :
            "info";

        return RedirectToAction("AssignHodToDepartment", new { page = 1, pageSize = 10 });
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return RedirectToAction("AssignHodToDepartment", new { page = 1, pageSize = 10 });
      }
    }

    [HttpPost]
    public IActionResult DeleteHodToDepartment(int id)
    {
      try
      {
        string result = _settings.DeleteHodToDepartment(id);

        TempData["ToastMessage"] = result;
        TempData["ToastType"] =
            result.ToLower().Contains("success") ? "success" :
            result.ToLower().Contains("error") || result.ToLower().Contains("failed") ? "error" :"info";
        
        return RedirectToAction("AssignHodToDepartment", new { page = 1, pageSize = 10 });
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return RedirectToAction("AssignHodToDepartment", new { page = 1, pageSize = 10 });
      }
    }


    // GET
    [HttpGet]
    public IActionResult FacultySubjectAssign()
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);

        ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
        ViewBag.CourseList = clsDropdown.courselist();
        ViewBag.SubjectList = clsDropdown.GetSubjectList();
        ViewBag.FacultyList = clsDropdown.GetFacultyList();

        var vm = new FacultySubjectAssignViewModel
        {
          Mapping = new FacultySubjectMappingModel(),
          FacultySubjectList = _settings.GetFacultySubjectList()
        };

        return View(vm);
      }
      catch (Exception)
      {
        TempData["Error"] = "Something went wrong while loading data";

        return View(new FacultySubjectAssignViewModel
        {
          Mapping = new FacultySubjectMappingModel(),
          FacultySubjectList = new List<FacultySubjectListModel>()
        });
      }
    }


    // POST
    [HttpPost]
    public IActionResult FacultySubjectAssign(FacultySubjectAssignViewModel vm)
    {
      try
      {
        string result = _settings.AssignFacultySubject(vm.Mapping);

        TempData["ToastMessage"] = result;
        TempData["ToastType"] = result.Contains("success") ? "success" : "warning";

        return RedirectToAction("FacultySubjectAssign");
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = ex.Message;

        return RedirectToAction("FacultySubjectAssign");
      }
    }


    [HttpPost]
    public IActionResult DeleteFacultySubject(int id)
    {
      try
      {
        string result = _settings.DeleteFacultySubject(id);

        TempData["ToastMessage"] = result;
        TempData["ToastType"] =
            result.ToLower().Contains("success") ? "success" :
            result.ToLower().Contains("error") || result.ToLower().Contains("failed") ? "error" : "info";

        return RedirectToAction("FacultySubjectAssign");
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return RedirectToAction("FacultySubjectAssign");
      }
    }


  }
}
