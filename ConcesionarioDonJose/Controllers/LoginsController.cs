using Microsoft.AspNetCore.Mvc;

namespace ConcesionarioDonJose.Controllers
{
    public class LoginsController : Controller
    {
        public IActionResult LoginUser()
        {
            return View();
        }
        public IActionResult RegisterUser()
        {
            return View();
        }
        public IActionResult LoginAdmin()
        {
            return View();
        }
    }
}
