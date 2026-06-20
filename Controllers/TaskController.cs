using Microsoft.AspNetCore.Mvc;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    public class TaskController : Controller
    {
        private static List<TaskItem> tasks = new List<TaskItem>()
        {
            new TaskItem
            {
                Id = 1,
                TaskName = "Prepare Report",
                AssignedTo = "John",
                Status = "Pending",
                DueDate = DateTime.Today.AddDays(5)
            }
        };

       public IActionResult Index()
       {
            if (HttpContext.Session.GetString("User") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(tasks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            task.Id = tasks.Count + 1;

            tasks.Add(task);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = tasks.FirstOrDefault(x => x.Id == id);

            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TaskItem task)
        {
            var existingTask =
                tasks.FirstOrDefault(x => x.Id == task.Id);

            if (existingTask != null)
            {
                existingTask.Status = task.Status;
            }

            return RedirectToAction("Index");
        }
    }
}