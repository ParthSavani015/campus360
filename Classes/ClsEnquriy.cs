using Campus360.Models;
using System.Data;
using System.Diagnostics.Metrics;

namespace Campus360.Classes
{
  public class ClsEnquriy
  {
    private readonly MySQLDB _db;

    public ClsEnquriy(IConfiguration config)
    {
      _db = new MySQLDB(config);
    }

    public string AddEnquiry(EnquiryMasterModel master, EnquiryDetailsModel details)
    {

      try
      {
        string queryMaster = @"INSERT INTO enquiry_master
            (StudentName, StudentMobileNo, Email, DOB, GenderId, StateId, CityId, Address, 
             AcademicYearId, DepartmentId, PreviousEducation, PassingYear, EnquiryDate, 
             EnquirySourceId, ReferanceName, EnquiryStatusId, IsActive, CreatedBy, ModifyBy, DOC, DOM) 
            VALUES (?1,?2,?3,?4,?5,?6,?7,?8,?9,?10,?11,?12,?13,?14,?15,?16,?17,?18,?19,NOW(),NOW());";

        var paramMaster = _db.Params(master.StudentName, master.StudentMobileNo, master.Email, master.DOB,master.GenderId, master.StateId, master.CityId, master.Address,master.AcademicYearId, master.DepartmentId, master.PreviousEducation,master.PassingYear, master.EnquiryDate, master.EnquirySourceId,master.ReferanceName, master.EnquiryStatusId, master.IsActive, master.CreatedBy, master.ModifyBy );

        int resultMaster = _db.Execute(queryMaster, paramMaster);

        if (resultMaster <= 0)
          return "Enquiry Master Insert Failed.";


        int enquiryId = _db.GetLastInsertId();

        string queryDetails = @"INSERT INTO enquiry_details (EnquiryId, FatherName, FatherWork, FatherMobile, FatherEmail,MotherName, MotherWork, MotherEmail, Remarks, DOC, DOM)
                              VALUES (?1,?2,?3,?4,?5,?6,?7,?8,?9,NOW(),NOW());";

        var paramDetails = _db.Params(enquiryId, details.FatherName, details.FatherWork, details.FatherMobile,details.FatherEmail, details.MotherName, details.MotherWork,details.MotherEmail, details.Remarks);

        int resultDetails = _db.Execute(queryDetails, paramDetails);

        return resultDetails > 0 ? "Enquiry Created Successfully.": "Enquiry  Added but  Paresents Details Insert Failed.";

      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error Creating Enquiry. Check logs.";

      }
    }

  }
}
