using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using WebApplication1.Models;
using Dapper;

namespace WebApplication1.Controllers
{
    public class SaveFileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveFileDocument(List<IFormFile> request)
        {
            if (request == null)
            {
                return BadRequest("File is null");
            }

            var res = await SaveFileInLocal(request);

            if (res is OkObjectResult okresult)
            {
                request.ForEach(async x =>
                    {
                        using (SqlConnection con = new SqlConnection(SplitModel.DefaultConnection))
                        {
                            await con.OpenAsync();
                            var param = new DynamicParameters();
                            param.Add("@FileName", x.FileName);
                            param.Add("@FileExten", Path.GetExtension(x.FileName));
                            var response = await con.QueryFirstOrDefaultAsync<int>("SaveFileProc", param, commandType: System.Data.CommandType.StoredProcedure);
                        }
                    });
            }
            return Ok(true);
        }

        //public async Task<ActionResult> SaveFileInLocal(List<IFormFile> request)
        //{
        //    try
        //    {
        //        var ListFileName = new List<string>();
        //        request.ForEach(async x =>
        //        {

        //            var newFileName = Guid.NewGuid() + Path.GetExtension(x.FileName);
        //            var filePath = Path.Combine(SplitModel.FilePath ?? "", "Uploads\\", newFileName);
        //            if (!Directory.Exists(SplitModel.FilePath + "Uploads"))
        //            {
        //                Directory.CreateDirectory(SplitModel.FilePath + "Uploads");
        //            }
        //            using (var stream = new FileStream(filePath, FileMode.Create))
        //            {
        //                await x.CopyToAsync(stream);
        //                ListFileName.Add(x.FileName);
        //            }
        //        });

        //        return Ok(ListFileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        public async Task<ActionResult> SaveFileInLocal(List<IFormFile> request)
        {
            try
            {
                var listFileName = new List<string>();

                foreach (var x in request)
                {
                    var newFileName = Guid.NewGuid() + Path.GetExtension(x.FileName);
                    var uploadDir = Path.Combine(SplitModel.FilePath ?? "", "Uploads");

                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    var filePath = Path.Combine(uploadDir, newFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await x.CopyToAsync(stream);
                    }

                    listFileName.Add(x.FileName);
                }

                return Ok(listFileName);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
