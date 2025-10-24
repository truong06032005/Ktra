using Microsoft.AspNetCore.Mvc;

namespace ktraweb3.Controllers
{
    public class HvtHomeController : Controller
    {
        public IActionResult HvtIndex()
        {
            return View();
        }

        public IActionResult HvtContact()
        {
            return View();
        }
    }
}
