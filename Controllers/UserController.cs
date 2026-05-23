using Campus360.Classes;
using Campus360.Models;
using Campus360.Models.Dropdown;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Campus360.Controllers
{
  public class UserController : Controller
  {
    private readonly IConfiguration _config;
    private readonly MySQLDB _db;
    private readonly IWebHostEnvironment _env;
    private readonly ClsUser _userService;


    public UserController(IConfiguration config, IWebHostEnvironment env)
    {
      _config = config;
      _env = env;
      _userService = new ClsUser(_config);
    }


    #region Add User (GET)
    [HttpGet]
    public IActionResult AddUser(int? id)
    {
      var clsDropdown = new ClsDropdown(_config);

      // Load common dropdowns
      ViewBag.Roles = clsDropdown.GetRoles();
      ViewBag.States = clsDropdown.GetStates();

      UserMaster model = new UserMaster();

      if (id.HasValue && id.Value > 0)
      {
        // ✏️ EDIT MODE
        model = _userService.GetUserByID(id.Value);

        if (model == null)
        {
          TempData["ToastType"] = "error";
          TempData["ToastMessage"] = "User not found.";
          return RedirectToAction("UserList");
        }

        // Load cities based on selected state
        ViewBag.Cities = clsDropdown.GetCities(model.StateId.Value);

        //ViewBag.Cities = new List<CityMaster>(); 

      }
      else
      {
        // ➕ ADD MODE
        ViewBag.Cities = new List<CityMaster>();
      }

      return View(model);
    }
    #endregion



    private void LoadDropdowns()
    {
      var clsDropdown = new ClsDropdown(_config);
      ViewBag.Roles = clsDropdown.GetRoles();
      ViewBag.States = clsDropdown.GetStates();
      ViewBag.Cities = new List<CityMaster>();
    }

 


    #region Add / Update User
    [HttpPost]
    public IActionResult AddUser(UserMaster request, IFormFile Image)
    {
      try
      {
        // 🔴 SERVER-SIDE BASIC VALIDATION
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.MoblieNumber))
        {
          TempData["ToastType"] = "error";
          TempData["ToastMessage"] = "Please fill all required fields.";

          LoadDropdowns();
          return View(request);
        }

        if (Image != null && Image.Length > 0)
        {
          string uploadFolder = Path.Combine(_env.WebRootPath, "User");
          if (!Directory.Exists(uploadFolder))
            Directory.CreateDirectory(uploadFolder);

          string fileName = Guid.NewGuid() + Path.GetExtension(Image.FileName);
          string filePath = Path.Combine(uploadFolder, fileName);

          using (var stream = new FileStream(filePath, FileMode.Create))
          {
            Image.CopyTo(stream);
          }

          request.Image = "/User/" + fileName;
        }

        string result;

        if (request.Id > 0)
        {
          result = _userService.UpdateUser(request);
        }
        else
        {
          result = _userService.AddUser(request);
        }

        // ✅ SUCCESS
        TempData["ToastType"] = "success";
        TempData["ToastMessage"] = result;

        return RedirectToAction("UserList");
      }
      catch (Exception ex)
      {
        _db.LogError(ex);

        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Something went wrong.";

        LoadDropdowns();
        return View(request);
      }
    }
    #endregion


    #region Get Cities by selecting State
    [HttpGet]
    public JsonResult GetCitiesByStateId(int stateId)
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);
        var cities = clsDropdown.GetCities(stateId);
        return Json(cities);
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return Json(new { success = false, message = "Error loading cities." });
      }
    }
    #endregion

    #region User List
    public IActionResult UserList()
    {
      var clsUser = new ClsUser(_config);
      var clsDropdown = new ClsDropdown(_config);

      ViewBag.Roles = clsDropdown.GetRoles();
      ViewBag.States = clsDropdown.GetStates();
      ViewBag.Cities = new List<CityMaster>();
      var userList = clsUser.GetUserList();
      return View(userList);
    }
    #endregion

    #region User Details by Id 
    //public IActionResult UserProfile(int id)
    //{
    //  var user = _userService.GetUserByID(id);
    //  return View(user);
    //}

    public IActionResult UserProfile(int id)
    {
      var user = _userService.GetUserByID(id);

      if (user == null)
      {
        return RedirectToAction("UserList"); 
      }

      return View(user);
    }

    #endregion

    #region Delete User
    [HttpPost]
    public IActionResult Delete(int id)
    {
      var result = _userService.DeleteUser(id);

      TempData["ToastType"] = result.Contains("successfully") ? "success" : "error";
      TempData["ToastMessage"] = result;

      return RedirectToAction("UserList"); // 👈 stay on list
    }
    #endregion

  }
}
