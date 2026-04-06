using System.Diagnostics;
using EXAMEN_OVANDO_MANUEL_COX_DAYANA.Models;
using Microsoft.AspNetCore.Mvc;

namespace EXAMEN_OVANDO_MANUEL_COX_DAYANA.Controllers
{
    public class HomeController : Controller
    {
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
    }
}
