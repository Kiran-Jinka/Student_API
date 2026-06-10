using Microsoft.AspNetCore.Mvc;
using StudentAPI.Services;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentServices _service;

        public StudentController(StudentServices service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var data = _service.GetStudents();

            if (data == null || data.Count == 0)
            {
                return NotFound("No Data Found");
            }

            return Ok(data);
        }
       
         
    }
}