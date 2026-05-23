using Campus360.Classes;
using Campus360.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Data;

namespace Campus360.Controllers
{
  public class BaseController : Controller
  {
    protected readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _config;
    private readonly MySQLDB _db;

    public BaseController(IHttpContextAccessor httpContextAccessor, IConfiguration config)
    {
      _httpContextAccessor = httpContextAccessor;
      _config = config;
      _db = new MySQLDB(config);
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
      base.OnActionExecuting(context);

      try
      {
        // ✅ Get UserId from session
        int? userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");

        if (userId != null && userId > 0)
        {
          // ✅ Fetch user from DB
          string query = "SELECT Id, Name, Image FROM user_master WHERE Id = ?1 AND IsDelete = 0";
          var param = _db.Params(userId);
          DataTable dt = _db.GetData(query, param);

          if (dt.Rows.Count > 0)
          {
            var row = dt.Rows[0];

            ViewBag.CurrentUser = new
            {
              Id = Convert.ToInt32(row["Id"]),
              Name = row["Name"].ToString(),
              Image = row["Image"] == DBNull.Value ? "" : row["Image"].ToString()
            };
          }
          else
          {
            ViewBag.CurrentUser = new
            {
              Id = 0,
              Name = "Guest User",
              Image = ""
            };
          }
        }
        else
        {
          // No session found
          ViewBag.CurrentUser = new
          {
            Id = 0,
            Name = "Guest User",
            Image = ""
          };
        }
      }
      catch (Exception)
      {
        // Prevent crash even if DB fails
        ViewBag.CurrentUser = new
        {
          Id = 0,
          Name = "Guest User",
          Image = ""
        };
      }
    }
  }
}
