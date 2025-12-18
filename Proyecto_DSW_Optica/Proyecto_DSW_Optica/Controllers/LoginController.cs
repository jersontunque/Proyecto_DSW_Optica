//Pagina de inicio donde se cargará la aplicación.
using Microsoft.AspNetCore.Mvc;

namespace Proyecto_DSW_Optica.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public IActionResult Index()
        {
            return View();
        }

        // POST: Login/ValidarLogin
        [HttpPost]
        public IActionResult ValidarLogin(string usuario, string clave)
        {
            // Por ahora, solo validación básica
            // Más adelante lo conectaremos a la base de datos

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                ViewBag.Error = "Usuario y contraseña son obligatorios";
                return View("Index");
            }

            // Validación temporal (luego conectaremos a BD)
            if (usuario == "admin" && clave == "123456")
            {
                // Crear sesión/cookie
                HttpContext.Session.SetString("UsuarioNombre", "Admin");
                HttpContext.Session.SetString("UsuarioPerfil", "Administrativo");

                return RedirectToAction("Index", "Catalogo");
            }
            else if (usuario == "vendedor" && clave == "123456")
            {
                HttpContext.Session.SetString("UsuarioNombre", "Vendedor");
                HttpContext.Session.SetString("UsuarioPerfil", "Vendedor");

                return RedirectToAction("Index", "Catalogo");
            }
            else
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View("Index");
            }
        }

        // GET: Login/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}

