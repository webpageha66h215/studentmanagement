using Microsoft.AspNetCore.Mvc;
using studentmanagement.Models;

namespace studentmanagement.Controllers
{
    public class StudentController : Controller
    {
        public static List<student> StudentList = new List<student>
        {
new student { Id = 1, Name = "Ahmed", Address = "Cairo", Image = "https://randomuser.me/api/portraits/men/32.jpg" },
new student { Id = 2, Name = "Mona", Address = "Alex", Image = "https://randomuser.me/api/portraits/women/44.jpg" },
new student { Id = 3, Name = "Omar", Address = "Giza", Image = "https://randomuser.me/api/portraits/men/56.jpg" },
new student { Id = 4, Name = "Sara", Address = "damitta", Image = "https://randomuser.me/api/portraits/women/68.jpg" },
new student { Id = 5, Name = "Ali", Address = "Tanta", Image = "https://randomuser.me/api/portraits/men/71.jpg" },};

        public IActionResult Index()
        {
            return View(StudentList);
        }

        public IActionResult Details(int id)
        {
            var student = StudentList.FirstOrDefault(s => s.Id == id);

            return View(student);
        }
    }
}