using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP_Final_Programacion6.Models;

namespace TP_Final_Programacion6.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Privacy() // Metodo de prueba
        {
            // Verificacion de URL (en caso de que se ingrese por url, sin pasar por index)
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
                return View("~/Views/Home/Index.cshtml");
            return PartialView();
        }
       
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
