using Microsoft.AspNetCore.Mvc;

namespace Fitness.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
