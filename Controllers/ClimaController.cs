using Microsoft.AspNetCore.Mvc;
using MiAsistenteTareas.Data;
using MiAsistenteTareas.Models;

namespace MiAsistenteTareas.Controllers
{
    public class ClimaController : Controller
    {
        private readonly AppDbContext _context;

        public ClimaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(double temperatura)
        {
            string mensaje;

            if (temperatura < 10)
                mensaje = "Hace mucho frío. ¡Abrígate bien!";
            else if (temperatura <= 25)
                mensaje = "Clima agradable. Disfruta el día.";
            else
                mensaje = "Hace calor. ¡Hidrátate!";

            _context.ClimaRegistros.Add(new ClimaRegistro
            {
                Fecha = DateTime.Now,
                Temperatura = temperatura,
                Mensaje = mensaje
            });
            _context.SaveChanges();

            ViewBag.Resultado = mensaje;
            return View();
        }
    }
}
