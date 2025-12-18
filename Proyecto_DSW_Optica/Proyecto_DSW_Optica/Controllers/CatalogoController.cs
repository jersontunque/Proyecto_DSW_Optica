using Microsoft.AspNetCore.Mvc;
using Proyecto_DSW_Optica.Models;
using System.Collections.Generic;

namespace Proyecto_DSW_Optica.Controllers
{
    public class CatalogoController : Controller
    {
        // GET: Catalogo
        public IActionResult Index()
        {
            // Verificar si el usuario está logueado
            var usuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            if (string.IsNullOrEmpty(usuarioNombre))
            {
                return RedirectToAction("Index", "Login");
            }

            // Crear lista de lentes de prueba
            List<Lente> lentes = ObtenerLentes();

            return View(lentes);
        }

        // Método para obtener lista de lentes (simulado)
        private List<Lente> ObtenerLentes()
        {
            return new List<Lente>
            {
                new Lente
                {
                    IdLente = 1,
                    Nombre = "Lentes Ray-Ban Wayfarer",
                    Descripcion = "Clásicos lentes de sol con protección UV",
                    Marca = "Ray-Ban",
                    Precio = 150.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Ray-Ban+Wayfarer",
                    Stock = 15
                },
                new Lente
                {
                    IdLente = 2,
                    Nombre = "Lentes Oakley Holbrook",
                    Descripcion = "Lentes deportivos de alto rendimiento",
                    Marca = "Oakley",
                    Precio = 180.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Oakley+Holbrook",
                    Stock = 12
                },
                new Lente
                {
                    IdLente = 3,
                    Nombre = "Lentes Aviator Metal",
                    Descripcion = "Lentes de piloto con marco metálico",
                    Marca = "Generic",
                    Precio = 95.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Aviator+Metal",
                    Stock = 20
                },
                new Lente
                {
                    IdLente = 4,
                    Nombre = "Lentes Cat Eye Vintage",
                    Descripcion = "Estilo vintage femenino",
                    Marca = "Generic",
                    Precio = 80.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Cat+Eye+Vintage",
                    Stock = 18
                },
                new Lente
                {
                    IdLente = 5,
                    Nombre = "Lentes Polarizados UV400",
                    Descripcion = "Protección total contra rayos UV",
                    Marca = "Premium Vision",
                    Precio = 120.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Polarizados+UV400",
                    Stock = 25
                },
                new Lente
                {
                    IdLente = 6,
                    Nombre = "Lentes Deportivos Ciclismo",
                    Descripcion = "Diseñados para actividades deportivas",
                    Marca = "SportVision",
                    Precio = 140.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Ciclismo",
                    Stock = 10
                },
                new Lente
                {
                    IdLente = 7,
                    Nombre = "Lentes Graduados Marco Plástico",
                    Descripcion = "Marcos cómodos para uso diario",
                    Marca = "VisionCare",
                    Precio = 75.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Graduados+Plastico",
                    Stock = 30
                },
                new Lente
                {
                    IdLente = 8,
                    Nombre = "Lentes Azules Anti-Luz",
                    Descripcion = "Protección contra luz azul de pantallas",
                    Marca = "TechVision",
                    Precio = 110.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Luz+Azul",
                    Stock = 22
                },
                new Lente
                {
                    IdLente = 9,
                    Nombre = "Lentes de Lectura Premium",
                    Descripcion = "Comodidad para lectura prolongada",
                    Marca = "ReadEasy",
                    Precio = 65.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Lectura",
                    Stock = 35
                },
                new Lente
                {
                    IdLente = 10,
                    Nombre = "Lentes Fotocromáticos",
                    Descripcion = "Se oscurecen con la luz solar",
                    Marca = "AutoTint",
                    Precio = 160.00m,
                    Imagen = "https://via.placeholder.com/300x200?text=Fotocromatic",
                    Stock = 8
                }
            };
        }
    }
}

