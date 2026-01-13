using Microsoft.AspNetCore.Mvc;

namespace oop_b_mvc_20260113.Controllers
{
    public class DorsetController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
