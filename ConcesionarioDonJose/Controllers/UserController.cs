using Microsoft.AspNetCore.Mvc;

namespace ConcesionarioDonJose.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Inicio()
        {
            return View();
        }
        public IActionResult ComprarAutos()
        {
            return View();

        }

        public IActionResult MisPedidos()
        {
            return View();
        }

        public IActionResult MiCuenta()
        {
            return View();
        }
    }
}
