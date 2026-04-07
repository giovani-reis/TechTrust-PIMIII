using Microsoft.AspNetCore.Mvc;

namespace TechTrust.Controllers
{
    public class AuthController : Controller
    {
        // LOGIN TÉCNICO
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            // validação fake
            if (email == "teste@teste.com")
                return RedirectToAction("Dashboard", "Cliente");

            return View();
        }

        // LOGIN CLIENTE
        [HttpGet]
        public IActionResult LoginCliente()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginCliente(string email, string senha)
        {
            return RedirectToAction("Dashboard", "Cliente");
        }

        // CADASTRO TÉCNICO
        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(string nome, string email, string senha)
        {
            return RedirectToAction("Login");
        }

        // CADASTRO CLIENTE
        [HttpGet]
        public IActionResult CadastroCliente()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CadastroCliente(string nome, string email, string senha)
        {
            return RedirectToAction("LoginCliente");
        }
    }
}
