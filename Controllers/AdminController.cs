using Microsoft.AspNetCore.Mvc;

namespace OnlineQuizSystem.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ManageQuizzes()
        {
            return View();
        }

        public IActionResult ManageQuestions()
        {
            return View();
        }

        public IActionResult ManageCategories()
        {
            return View();
        }

        public IActionResult ViewResults()
        {
            return View();
        }
    }
}