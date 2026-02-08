using BT_Buoi4.Models;
using Microsoft.AspNetCore.Mvc;

namespace BT_Buoi4.Controllers
{
    public class TodoController : Controller
    {
        static List<Todo> todos = new List<Todo>
        {
            new Todo { Id = 1, Name = "Đi chợ", IsCompleted = true },
            new Todo { Id = 2, Name = "Chơi thể thao", IsCompleted = false },
            new Todo { Id = 3, Name = "Chơi game", IsCompleted = false },
            new Todo { Id = 4, Name = "Học bài", IsCompleted = true }
        };

        // DANH SÁCH
        public IActionResult Index()
        {
            return View(todos);
        }

        // THÊM
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Todo todo)
        {
            todo.Id = todos.Max(t => t.Id) + 1;
            todos.Add(todo);
            return RedirectToAction("Index");
        }

        // SỬA
        public IActionResult Edit(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(Todo todo)
        {
            var t = todos.First(x => x.Id == todo.Id);
            t.Name = todo.Name;
            t.IsCompleted = todo.IsCompleted;
            return RedirectToAction("Index");
        }

        // CHI TIẾT
        public IActionResult Details(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            return View(todo);
        }

        // XÓA
        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
                todos.Remove(todo);

            return RedirectToAction("Index");
        }
    }
}
