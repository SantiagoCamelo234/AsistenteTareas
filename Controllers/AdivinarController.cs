using Microsoft.AspNetCore.Mvc;
using MiAsistenteTareas.Data;
using MiAsistenteTareas.Models;

namespace MiAsistenteTareas.Controllers
{
    public class AdivinarController : Controller
    {
        private readonly AppDbContext _context;
        private static int NumeroSecreto = 7; // fijo según enunciado
        private static int Intentos = 0;

        public AdivinarController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Mensaje = "Intenta adivinar el número (entre 1 y 10)";
            return View();
        }

        [HttpPost]
        public IActionResult Index(int numero)
        {
            Intentos++;
            string mensaje;

            if (numero < NumeroSecreto)
                mensaje = "Demasiado bajo. Intenta de nuevo.";
            else if (numero > NumeroSecreto)
                mensaje = "Demasiado alto. Intenta de nuevo.";
            else
            {
                mensaje = "¡Felicidades! Adivinaste el número.";
                _context.JuegoAdivinar.Add(new JuegoAdivinar
                {
                    NumeroSecreto = NumeroSecreto,
                    Intentos = Intentos,
                    Ganado = true,
                    Fecha = DateTime.Now
                });
                _context.SaveChanges();
                Intentos = 0; // reiniciar
            }

            ViewBag.Mensaje = mensaje;
            return View();
        }
    }
}
