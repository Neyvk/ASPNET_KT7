using ASPNET_KT7.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPNET_KT7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static List<TaskItem> tasks = new();

        [HttpPost]
        public ActionResult Create(TaskItem task)
        {
            task.Id = tasks.Count + 1;
            tasks.Add(task);

            return Ok(task);
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetAll(
            [FromQuery] string? status)
        {
            var result = tasks.AsEnumerable();

            if (!string.IsNullOrEmpty(status))
            {
                result = result.Where(t =>
                    t.Status.Equals(status,
                    StringComparison.OrdinalIgnoreCase));
            }

            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public ActionResult UpdateStatus(
            int id,
            [FromBody] string status)
        {
            var task = tasks.FirstOrDefault(x => x.Id == id);

            if (task == null)
                return NotFound();

            task.Status = status;

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var task = tasks.FirstOrDefault(x => x.Id == id);

            if (task == null)
                return NotFound();

            tasks.Remove(task);

            return NoContent();
        }
    }
}