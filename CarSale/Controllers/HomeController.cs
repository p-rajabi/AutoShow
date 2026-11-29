using CarSale.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CarSale.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            var ServiceJob = new ServiceJob();
            ServiceJob.JobStatus = Status.NotStarted;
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
