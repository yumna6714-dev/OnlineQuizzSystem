using Microsoft.AspNetCore.Mvc;

namespace OnlineQuizSystem.Controllers
{
    public class QuizController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Start(int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Submit()
        {
            return RedirectToAction("Result");
        }

        public IActionResult Result()
        {
            return View();
        }
    }
}