using Campus360.Classes;
using Campus360.Models;
using Campus360.Models.Dropdown;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
  public class EnquriyController : BaseController
  {
    private readonly ClsEnquriy _clsEnquriy;
    private readonly IConfiguration _config;

    public EnquriyController(IHttpContextAccessor httpContextAccessor, IConfiguration config)
        : base(httpContextAccessor, config)
    {
      _config = config;
      _clsEnquriy = new ClsEnquriy(config);
    }

    // ============================
    //  GET : Create Enquiry Page
    // ============================
    [HttpGet]
    public IActionResult CreateEnquiry()
    {
      var clsDropdown = new ClsDropdown(_config);
      ViewBag.States = clsDropdown.GetStates();
      ViewBag.Cities = new List<CityMaster>();
      return View();
    }

    [HttpPost]
    public IActionResult CreateEnquiry(EnquiryMasterModel master, EnquiryDetailsModel details)
    {
      try
      {
        var clsDropdown = new ClsDropdown(_config);
        ViewBag.States = clsDropdown.GetStates();
        ViewBag.Cities = new List<CityMaster>();

        string result = _clsEnquriy.AddEnquiry(master, details); 

        if (result.Contains("Successfully") || result.Contains("success"))
        {
          TempData["ToastType"] = "success";
          TempData["ToastMessage"] = result.Contains("Successfully") ? result : "Enquiry added successfully!";
          return RedirectToAction("CreateEnquiry");
        }
        else
        {
          TempData["ToastType"] = "error";
          TempData["ToastMessage"] = string.IsNullOrEmpty(result) ? "Failed to add enquiry." : result;
        }
      }
      catch (Exception ex)
      {
        var clsDropdown = new ClsDropdown(_config);
        ViewBag.States = clsDropdown.GetStates();
        ViewBag.Cities = new List<CityMaster>();
        TempData["ToastType"] = "error";
        TempData["ToastMessage"] = "Error: " + ex.Message;
      }

      return View();
    }

  }
}
