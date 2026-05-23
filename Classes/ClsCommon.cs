using Campus360.Models;
using System.Data;

namespace Campus360.Classes
{
  public class ClsCommon
  {
    private readonly MySQLDB _db;

    public ClsCommon(IConfiguration config)
    {
      _db = new MySQLDB(config);
    }

    public string AddStampandandSign(SignatureStampVM model)
    {
      try
      {
        string signaturePath = null;
        string stampPath = null;

        string webRootPath = Directory.GetCurrentDirectory() + "/wwwroot";

        string signatureFolder = Path.Combine(webRootPath, "Data", "signatures");
        string stampFolder = Path.Combine(webRootPath, "Data", "stamps");

        if (!Directory.Exists(signatureFolder))
          Directory.CreateDirectory(signatureFolder);

        if (!Directory.Exists(stampFolder))
          Directory.CreateDirectory(stampFolder);

        // OPTIONAL Signature Upload
        if (model.SignatureFile != null && model.SignatureFile.Length > 0)
        {
          string signFileName = Guid.NewGuid() + Path.GetExtension(model.SignatureFile.FileName);
          using (var stream = new FileStream(Path.Combine(signatureFolder, signFileName), FileMode.Create))
          {
            model.SignatureFile.CopyTo(stream);
          }
          signaturePath = "/Data/signatures/" + signFileName;
        }

        // OPTIONAL Stamp Upload
        if (model.StampFile != null && model.StampFile.Length > 0)
        {
          string stampFileName = Guid.NewGuid() + Path.GetExtension(model.StampFile.FileName);
          using (var stream = new FileStream(Path.Combine(stampFolder, stampFileName), FileMode.Create))
          {
            model.StampFile.CopyTo(stream);
          }
          stampPath = "/Data/stamps/" + stampFileName;
        }

        string query = @"
            INSERT INTO signature_stampmaster
            (RoleId, UserId, Signature, Stamp, IsActive, DOC, DOM)
            VALUES
            (?1, ?2, ?3, ?4, ?5, NOW(), NOW())";

        var param = _db.Params(
            model.RoleId,
            model.UserId,
            signaturePath,   // can be NULL
            stampPath,       // can be NULL
            model.IsActive ? 1 : 0
        );

        int result = _db.Execute(query, param);

        return result > 0
            ? "Signature / Stamp added successfully."
            : "Insert failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error while saving Signature / Stamp.";
      }
    }



    public string UpdateStampandandSign(SignatureStampVM model)
    {
      try
      {
        string signaturePath = model.ExistingSignature;
        string stampPath = model.ExistingStamp;

        string webRootPath = Directory.GetCurrentDirectory() + "/wwwroot";

        string signatureFolder = Path.Combine(webRootPath, "Data", "signatures");
        string stampFolder = Path.Combine(webRootPath, "Data", "stamps");

        if (!Directory.Exists(signatureFolder))
          Directory.CreateDirectory(signatureFolder);

        if (!Directory.Exists(stampFolder))
          Directory.CreateDirectory(stampFolder);

        // OPTIONAL replace Signature
        if (model.SignatureFile != null && model.SignatureFile.Length > 0)
        {
          string signFileName = Guid.NewGuid() + Path.GetExtension(model.SignatureFile.FileName);
          using (var stream = new FileStream(Path.Combine(signatureFolder, signFileName), FileMode.Create))
          {
            model.SignatureFile.CopyTo(stream);
          }
          signaturePath = "/Data/signatures/" + signFileName;
        }

        // OPTIONAL replace Stamp
        if (model.StampFile != null && model.StampFile.Length > 0)
        {
          string stampFileName = Guid.NewGuid() + Path.GetExtension(model.StampFile.FileName);
          using (var stream = new FileStream(Path.Combine(stampFolder, stampFileName), FileMode.Create))
          {
            model.StampFile.CopyTo(stream);
          }
          stampPath = "/Data/stamps/" + stampFileName;
        }

        string query = @"
            UPDATE signature_stampmaster 
            SET RoleId=?1,
                UserId=?2,
                Signature=?3,
                Stamp=?4,
                IsActive=?5,
                DOM=NOW()
            WHERE Id=?6";

        var param = _db.Params(
            model.RoleId,
            model.UserId,
            signaturePath,  // remains old if not uploaded
            stampPath,      // remains old if not uploaded
            model.IsActive ? 1 : 0,
            model.Id
        );

        int result = _db.Execute(query, param);

        return result > 0
            ? "Signature / Stamp updated successfully."
            : "Update failed.";
      }
      catch (Exception ex)
      {
        _db.LogError(ex);
        return "Error while updating Signature / Stamp.";
      }
    }


  }
}
