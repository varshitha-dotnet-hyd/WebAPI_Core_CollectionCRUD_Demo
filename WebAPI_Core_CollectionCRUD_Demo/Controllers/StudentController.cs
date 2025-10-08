using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI_Core_CollectionCRUD_Demo.Models;
using WebAPI_Core_CollectionCRUD_Demo.Repository;

namespace WebAPI_Core_CollectionCRUD_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private IStudentRepository _repo;

        public StudentController(IStudentRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAllStudents());
        }

        [HttpGet("getbyquery")]
        public IActionResult GetStudentById([FromQuery] int StudentId)
        {
            Student student = _repo.GetStudentById(StudentId);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            _repo.AddStudent(student);
            return Ok();
        }

        [HttpPut("{studentId}")]
        public IActionResult Update(int studentId, Student student)
        {
            if (studentId != student.StudentId)
                return BadRequest("Student Id Mismatch");
            if (_repo.GetStudentById(studentId) == null)
                return NotFound($"No student with Id:{studentId}");
            _repo.UpdateStudent(student);
            return NoContent();
        }

        [HttpPatch("{studentId}")]
        public IActionResult UpdateCourse(int studentId,[FromBody]Student student)
        {
            if (_repo.GetStudentById(studentId) == null)
                return NotFound($"No student with Id:{studentId}");
            _repo.UpdateCourse(studentId, student.Course);
            return Ok(_repo.GetStudentById(studentId));
        }

        [HttpDelete("{studentId}")]
        public IActionResult DeleteStudent(int studentId)
        {
            if(_repo.GetStudentById(studentId) == null)
                return NotFound();
            _repo.DeleteStudent(studentId);
            return NoContent();
        }
    }
}
