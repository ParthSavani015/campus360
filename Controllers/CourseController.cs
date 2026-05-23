using Campus360.Classes;
using Campus360.Models;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
  public class CourseController : BaseController
  {
    private readonly ClsCourse _clsCourse;
    private readonly IConfiguration _config;

    public CourseController(IHttpContextAccessor httpContextAccessor, IConfiguration config)
        : base(httpContextAccessor, config)
    {
      _config = config;
      _clsCourse = new ClsCourse(config);
    }


    [HttpGet]
    public IActionResult CreateCourse(int? id)
    {
      var clsDropdown = new ClsDropdown(_config);
      // 🔹 Load dropdown data
      ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
      //ViewBag.YearList = _clsAcademicYear.GetAllYears();

      // 🔹 If id is null → open empty form (Create)
      if (id == null || id == 0)
        return View(new Course());

      if (id > 0)
      {
        // EDIT MODE
        var course = _clsCourse.GetCourseById(id.Value);
        return View(course);
      }
      else
      {
        return View(new Course());
      }
    }


    [HttpPost]
    public IActionResult CreateCourse(Course model)
    {
      try
      {
        // Load dropdown again
        ViewBag.DepartmentList = new ClsDropdown(_config).GetDepartmentList();

        string result;

        if (model.Id > 0)
        {
          // EDIT MODE
          result = _clsCourse.UpdateCourse(model);
        }
        else
        {
          // CREATE MODE
          result = _clsCourse.AddCourse(model);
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
        else if (result.ToLower().Contains("warning") || result.ToLower().Contains("exists"))
        {
          TempData["ToastType"] = "warning";
        }
        else
        {
          TempData["ToastType"] = "info";
        }

        TempData["ToastMessage"] = result;
        return RedirectToAction("CourseList");
      }
      catch (Exception ex)
      {
        ViewBag.DepartmentList = new ClsDropdown(_config).GetDepartmentList();
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "An error occurred: " + ex.Message;
        return View(model);
      }
    }



    [HttpGet]
    public IActionResult CourseList()
    {

      var clsDropdown = new ClsDropdown(_config);
      ViewBag.DepartmentList = clsDropdown.GetDepartmentList();
      var courseList = _clsCourse.GetCourseList();
      return View(courseList);
    }


  }
}
