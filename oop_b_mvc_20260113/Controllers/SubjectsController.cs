using Microsoft.AspNetCore.Mvc;

namespace oop_b_mvc_20260113.Controllers
{
    public class SubjectsController : Controller
    {
        public IActionResult Index()
        {
            var subjects = new List<string>
    {
        "Mathematics",
        "Science",
        "History",
        "Geography",
        "English Literature"
    };
            return View(subjects);
        }
    }
}
