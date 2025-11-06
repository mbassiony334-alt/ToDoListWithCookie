using Microsoft.AspNetCore.Mvc;
using ToDoListCookie.Models;
using Newtonsoft.Json;
using RestSharp;

namespace ToDoListCookie.Controllers
{
    public class TaskController : Controller
    {
        public IActionResult Index()
        {

            var tasks = GetTasksFromCookie();
            return View(tasks);
        }
        [HttpPost]
        public IActionResult AddTask(string name, string priority)
        {
            var tasks = GetTasksFromCookie();

            
            tasks.Add(new TaskModel { TaskName = name, Priority = priority });

          //convert to json
            string json = JsonConvert.SerializeObject(tasks);

           
            //var cookieOptions = new Microsoft.AspNetCore.Http.CookieOptions
            //{
            //    Expires = DateTime.Now.AddDays(1),
            //    HttpOnly = false,
            //    Secure = false
            //};

           
            Response.Cookies.Append("TodoList", json, new CookieOptions
            {
                Expires = DateTime.Now.AddDays(1),
               
            });

            return RedirectToAction("Index");
        }

        private List<TaskModel> GetTasksFromCookie()
        {
            if (Request.Cookies.ContainsKey("TodoList"))
            {
                string json = Request.Cookies["TodoList"];
                //conert from json to List
                return JsonConvert.DeserializeObject<List<TaskModel>>(json) ?? new List<TaskModel>();
            }

            return new List<TaskModel>();
        }


        [HttpPost]
        public IActionResult ClearTasks()
        {
            Response.Cookies.Delete("TodoList");
            return RedirectToAction("Index");
        }
    }

}
