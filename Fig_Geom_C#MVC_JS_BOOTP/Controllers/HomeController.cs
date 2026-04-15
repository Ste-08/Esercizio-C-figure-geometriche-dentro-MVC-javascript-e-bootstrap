using System.Diagnostics;
using Fig_Geom_C_MVC_JS_BOOTP.Models;
using Microsoft.AspNetCore.Mvc;

namespace Fig_Geom_C_MVC_JS_BOOTP.Controllers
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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        private static List<IFiguraPiana> Figure = new List<IFiguraPiana> {
            new Quadrato(10),
            new Rettangolo(10, 20),
            new Cerchio(10),
            new Pentagono(10)
        };


        private static int i = 0;
        public IActionResult BottoneClick()
        {
            switch (i)
            {
                case 0:
                    ViewBag.Figura = Figure[0];
                    i++;
                    return View("Index");

                case 1:
                    
                    i++;
                    ViewBag.Figura = Figure[1];
                    return View("Index");

                case 2:
                    ViewBag.Figura = Figure[2];
                    i++;
                    return View("Index");

                case 3:
                    ViewBag.Figura = Figure[3];
                    i = 0;
                    return View("Index");

                default:
                    return View("Index");
            }
        }
    }
}


