using Microsoft.AspNetCore.Mvc;

namespace RoutingPractice.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Content("Home");
        }

        [Route("{action}/{start}/{end?}/{message?}")]

        public IActionResult Countdown(int start = 0, int? end = null, string? message = "")
        {
            int finalEnd = end ?? 0;
            string contentString = "Counting down: \n";

            for (int i = start; i >= finalEnd; i--)
            {
                contentString += i + "\n";
            }
            contentString += message;
            return Content(contentString);

        }



        public IActionResult Privacy()
        {
            return Content("Privacy");
        }

        public IActionResult Display(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Content("No ID supplied.");
            }
            else {
                return Content("ID: " + id);
            }
        }
    }
}