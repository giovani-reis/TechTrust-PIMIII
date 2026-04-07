using Microsoft.AspNetCore.Mvc;

namespace TechTrust.Controllers
{
    public class ClienteController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
