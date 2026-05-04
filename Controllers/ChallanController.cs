using BPS_API.Models;
using BPS_API.Repository;
using BPS_API.Services;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BPS_API.Controllers
{
    public class ChallanController : Controller
    {
        private readonly IChallanService _chlService;

        public ChallanController(IChallanService chlService)
        {
            _chlService = chlService;
        }

        [HttpGet("/chlNature")]
        public async Task<IActionResult> GetChallanNature()
        {
            var data = await _chlService.GetChallanNature();

            if (data == null || !data.Any())
                return NotFound(new { message = "No challan data" });

            return Ok(data);
        }


        [HttpGet("{natureId}/chlTypes")]
        public async Task<IActionResult> GetChallanType(int natureId)
        {
            var data = await _chlService.GetChallanType(natureId);

            if (data == null || !data.Any())
                return NotFound(new { message = "No challan data" });

            return Ok(data);
        }
        

        [HttpGet("chlPerson")]
        public async Task<IActionResult> GetChallanPerson()
        {
            var data = await _chlService.GetChallanPerson();

            if (data == null || !data.Any())
                return NotFound(new { message = "No challan data" });

            return Ok(data);
        }


        [HttpGet("chlPrecinct")]
        public async Task<IActionResult> GetChallanPrecinct()
        {
            var data = await _chlService.GetChallanPrecinct();

            if (data == null || !data.Any())
                return NotFound(new { message = "No challan data" });

            return Ok(data);
        }


        [HttpGet("chlblock")]
        public async Task<IActionResult> GetChallanBlock(int percent_id)
        {
            var data = await _chlService.GetChallanBlock(percent_id);

            if (data == null || !data.Any())
                return NotFound(new { message = "No challan data" });

            return Ok(data);
        }


        [HttpPost("insertchallan")]
        public async Task<IActionResult> InsertChallan([FromBody] ChlAddModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var rowsAffected = await _chlService.InsertChallan(model);

            if (rowsAffected == 0)
                return BadRequest(new { message = "Insertion failed" });

            return Ok(new
            {
                message = "Challan inserted successfully",
                rowsAffected = rowsAffected,
                manual_book = model.MANUAL_BOOK
            });
        }


        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {

            try
            {
                if (file == null || file.Length == 0)
                    return null;

                // Create ChallanImages folder if it doesn't exist
                string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "ChallanImages");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Generate unique filename
                string fileName = $"challan_{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileName(file.FileName)}";
                string fullPath = Path.Combine(imagesFolder, fileName);

                // Save the file
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }   

                // Return the relative path
                string relativePath = Path.Combine("ChallanImages", fileName);
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        [HttpGet("{empid}/todayChallan")]
        public async Task<IActionResult> GetTodayChallan(int empid)
        {
            try
            {
                var data = await _chlService.GetTodayChallan(empid);

                if (data == null || !data.Any())
                    return NotFound(new { message = "No challan data" });

                return Ok(new {success = true, message = "Challan fetched successfully!", data = data});
            }
            catch (Exception ex)
            {
                return NotFound(new { success = false, message = "Something went wrong!"});
                throw;
            }
            
        }


        [HttpGet("{regNo}/checkReg")]
        public async Task<IActionResult> CheckRegNo(string regNo)
{
    var count = await _chlService.CheckRegNo(regNo);

    return Ok(new { count = count });
}


    }
}