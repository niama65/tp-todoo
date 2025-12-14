using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using tp_todoo.Models;
using tp_todoo.Services;
using tp_todoo.ViewModels;
using tp_todoo.Mappers;
using tp_todoo.Models;
using tp_todoo.Filters;
using tp_todoo.ViewModels;


namespace tp_todoo.Controllers
{
    [ServiceFilter(typeof(AuthFilter))]
    public class TodosController : Controller
    {
        ISessionMangerService session;
        public TodosController(ISessionMangerService session)
        {
            this.session = session;
        }


        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
            else
            {
                list = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("todos"));
            }
            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            list.Add(todo);


            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int index)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();
            if (index < 0 || index >= list.Count) return NotFound();

            Todo todo = list[index];

            TodoAddVM vm = new TodoAddVM
            {
                Libelle = todo.Libelle,
                Description = todo.Description,
                DateLimite = todo.DateLimite,
                Statut = todo.Statut
            };

            ViewBag.Index = index;
            return View(vm);
        }

        // EDIT : POST
        [HttpPost]
        public IActionResult Edit(int index, TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Index = index;
                return View(vm);
            }

            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();
            if (index < 0 || index >= list.Count) return NotFound();

            Todo todo = list[index];
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.DateLimite = vm.DateLimite;
            todo.Statut = vm.Statut;

            session.Add("todos", list, HttpContext);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int index)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();
            if (index >= 0 && index < list.Count)
            {
                list.RemoveAt(index);
                session.Add("todos", list, HttpContext);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
