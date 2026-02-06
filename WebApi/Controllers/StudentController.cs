using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentDbContext db;
        public StudentController(StudentDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult GetAllStudent()
        {
            var stu = db.Students.ToList();
            return Ok(stu);
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetStudentbyId(int id)
        {
            var stu = db.Students.FirstOrDefault(i => i.Id == id);
            if (stu is null)
            {
                return NotFound();
            }
            return Ok(stu);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            db.Students.Add(student);
            db.SaveChanges();
            return Ok(student);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            db.Students.Update(student);
            db.SaveChanges();
            return Ok(student);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = db.Students.FirstOrDefault(a => a.Id == id);
            if(student is null)
            {
                return NotFound();
            }
            db.Students.Remove(student);
            db.SaveChanges();
            return Ok("Student Delete successs");
        }
    }
}
