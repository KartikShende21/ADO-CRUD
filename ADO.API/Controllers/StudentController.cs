using ADO.BussenessLayer.Interface;
using ADO.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ADO.API.Controllers
{
   
    public class StudentController : BaseApiController
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("GetMaasage")]
        public IActionResult GetMaasage()
        {
            return Ok("Hello");
        }
        [HttpGet("list")]
        public IActionResult list()
        {
            var studentList = _studentService.list();
            if (studentList.Count > 0)
            {
                return Ok(studentList);
            }
            return BadRequest("No Data Found");

        }
        [HttpPost("NewStudent")]
        public IActionResult NewStudent(StudentDTO student)
        {
            _studentService.Create(student);
            return Ok("New Student Data Added");
        }
        [HttpGet("GetById/{Id}")]
        public IActionResult GetById(int Id)
        {
            var student = _studentService.GetById(Id);
            if (student == null)
                return NotFound("Student not found");
            return Ok(student);
        }
        [HttpPut("Update/{Id}")]
        public IActionResult Update(StudentDTO student)
        {
            var exists = _studentService.Update(student);
            if (exists == null)
            {
                return BadRequest("Student Not Found");
            }
            else
            {
                return Ok("Student Updated Successfily");
            }
            //return Ok("Student Updated Successfily");
        }
        [HttpDelete("Delete/{Id}")]
        public IActionResult Delete(int Id)
        {
            var student = _studentService.Delete(Id);
            if (student == null)
            {
                return Ok("Student Delete");
            }
            else
            {
                return NotFound("Student Not Found");
            }

        }
        [HttpGet("Count")]
        public IActionResult Count()
        {
            var total = _studentService.list().Count;
            return Ok(total);
        }

    }
}
