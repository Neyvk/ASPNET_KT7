using Microsoft.AspNetCore.Mvc;
using ASPNET_KT7.Models;

namespace ASPNET_KT7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static List<Student> students = new()
        {
            new Student
            {
                Id = 1,
                FullName = "Иван Иванов",
                Age = 20,
                Group = "ИС-21"
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAll()
        {
            return Ok(students);
        }

        [HttpPost]
        public ActionResult Create(Student student)
        {
            student.Id = students.Count + 1;
            students.Add(student);

            return Ok(student);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Student updatedStudent)
        {
            var student = students.FirstOrDefault(x => x.Id == id);

            if (student == null)
                return NotFound();

            student.FullName = updatedStudent.FullName;
            student.Age = updatedStudent.Age;
            student.Group = updatedStudent.Group;

            return Ok(student);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(x => x.Id == id);

            if (student == null)
                return NotFound();

            students.Remove(student);

            return NoContent();
        }
    }
}