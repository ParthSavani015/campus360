using Campus360.Classes;
using Campus360.Models;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
  public class SubjectController : BaseController
  {
    private readonly ClsSubject _clsSubject;
    private readonly IConfiguration _config;

    public SubjectController(IHttpContextAccessor httpContextAccessor, IConfiguration config)
        : base(httpContextAccessor, config)
    {
      _config = config;
      _clsSubject = new ClsSubject(config);
    }


    [HttpGet]
    public IActionResult AddSubject(int id = 0, int courseId = 0)
    {
      ViewBag.CourseId = courseId;

      ViewBag.SubjectTypes = new ClsDropdown(_config).GetSubjectTypeList();
      ViewBag.SemesterType = new ClsDropdown(_config).GetSemestersList();


      if (id == 0)
      {
        var course = new ClsCourse(_config).GetCourseById(courseId);

        return View(new SubjectModel
        {
          CourseID = courseId,
          CourseName = course?.CourseName
        });
      }

      var subject = _clsSubject.GetSubjectById(id);

      if (subject == null)
        return NotFound();

      return View(subject);
    }



    [HttpPost]
    public IActionResult AddSubject(SubjectModel model)
    {
      ViewBag.SemesterType = new ClsDropdown(_config).GetSemestersList();
      ViewBag.SubjectTypes = new ClsDropdown(_config).GetSubjectTypeList();

      if (model.CourseID == 0)
      {
        model.CourseID = Convert.ToInt32(HttpContext.Request.Query["courseId"]);
      }
      try
      {
        bool isEdit = model.Id > 0;

        string result = isEdit ? _clsSubject.EditSubject(model) : _clsSubject.AddSubject(model);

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
        return RedirectToAction("SubjectList", new { courseId = model.CourseID });
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return View(model);
      }
    }



    [HttpGet]
    public IActionResult SubjectList(int courseId)
    {
      ViewBag.CourseId = courseId;
      var dt = _clsSubject.GetSubjectListByCourse(courseId);
      return View(dt);
    }

    [HttpGet]
    public JsonResult GetSubjectByCourse(int courseId)
    {
      try
      {
        var subjects = _clsSubject.GetSubjectByCourse(courseId);

        var result = subjects.Select(x => new
        {
          id = x.Id,
          subjectName = x.SubjectName
        }).ToList();

        return Json(result);
      }
      catch (Exception)
      {
        return Json(new List<object>());
      }
    }


  }
}
