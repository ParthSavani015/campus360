using Campus360.Classes;
using Campus360.Models;
using Campus360.Models.Dropdown;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;

namespace Campus360.Controllers
{
  public class DepartmentController : BaseController
  {
    private readonly ClsDepartment _clsDepartment;
    private readonly IConfiguration _config;

    public DepartmentController(IHttpContextAccessor httpContextAccessor, IConfiguration config)
        : base(httpContextAccessor, config)
    {
      _config = config;
      _clsDepartment = new ClsDepartment(config);
    }


    [HttpGet]
    public IActionResult CreateDepartment(int Id = 0)
    {
      if (Id == 0)
        return View(new DepartmentModel());

      var dept = _clsDepartment.GetDepartmentById(Id);

      if (dept == null)
        return NotFound();

      return View(dept);
    }





    [HttpPost]
    public IActionResult CreateDepartment(DepartmentModel model)
    {
      try
      {
        bool isEdit = model.Id > 0;


        string result = isEdit
            ? _clsDepartment.UpdateDepartment(model)
            : _clsDepartment.AddDepartment(model);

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
        return RedirectToAction("DepartmentList", new { page = 1, pageSize = 10 });
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return View(model);
      }
    }

    [HttpGet]
    public IActionResult ViewDepartment(int Id)
    {
      var dept = _clsDepartment.GetDepartmentById(Id);

      if (dept == null)
        return NotFound();

      return View(dept);
    }

    [HttpGet]
    public IActionResult DeleteDepartment(int Id)
    {
      try
      {
        string result = _clsDepartment.DeleteDepartment(Id);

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
        return RedirectToAction("DepartmentList", new { page = 1, pageSize = 10 });
      }
      catch (Exception ex)
      {
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
        return RedirectToAction("DepartmentList", new { page = 1, pageSize = 10 });
      }
    }

    // Example department list
    [HttpGet]
    public IActionResult DepartmentList(int page = 1, int pageSize = 10)
    {
      var paginatedResult = _clsDepartment.GetDepartmentListPaginated(page, pageSize);
      var viewModel = new DepartmentListViewModel
      {
        Departments = paginatedResult.Data,
        CurrentPage = page,
        PageSize = pageSize,
        TotalCount = paginatedResult.TotalCount
      };
      return View(viewModel);
    }
  }
}
