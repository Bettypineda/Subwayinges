using Microsoft.AspNetCore.Mvc;
using SubwayInges.Models;

namespace SubwayInges.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var losInges = new List<Ingeniero>
            {
                new Ingeniero { NombreBase = "David Cruz", Rol = "Soporte", Imagen = "david_cruz.png", Habilidad = "Escudo Firewall" },
                new Ingeniero { NombreBase = "David Sarmientos", Rol = "Cloud", Imagen = "david_sarmientos.png", Habilidad = "Baja Latencia" },
                new Ingeniero { NombreBase = "Nestor", Rol = "DevOps", Imagen = "nestor.png", Habilidad = "Despliegue Rápido" },
                new Ingeniero { NombreBase = "Alfredo", Rol = "Soporte", Imagen = "alfredo.png", Habilidad = "Escudo Firewall" },
                new Ingeniero { NombreBase = "Cristhian", Rol = "Seguridad", Imagen = "cristhian.png", Habilidad = "Imán de Tokens" },
                new Ingeniero { NombreBase = "Augusto", Rol = "Seguridad", Imagen = "augusto.png", Habilidad = "Imán de Tokens" },
                new Ingeniero { NombreBase = "Gerber", Rol = "Soporte", Imagen = "gerber.png", Habilidad = "Escudo Firewall" },
                new Ingeniero { NombreBase = "Fernando Fajardo", Rol = "DevOps", Imagen = "fajardo.png", Habilidad = "Despliegue Rápido" },
                new Ingeniero { NombreBase = "Verenisse", Rol = "DevOps", Imagen = "verenisse.png", Habilidad = "Despliegue Rápido" },
                new Ingeniero { NombreBase = "Sources", Rol = "Seguridad", Imagen = "sources.png", Habilidad = "Imán de Tokens" },
                new Ingeniero { NombreBase = "Edgar", Rol = "Cloud", Imagen = "edgar.png", Habilidad = "Baja Latencia" },
                new Ingeniero { NombreBase = "Fernando Ortiz", Rol = "Cloud", Imagen = "ortiz.png", Habilidad = "Baja Latencia" }
            };

            return View(losInges);
        }
    }
}

