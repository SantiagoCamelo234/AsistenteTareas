using Microsoft.AspNetCore.Mvc;
using MiAsistenteTareas.Data;
using MiAsistenteTareas.Models;

namespace MiAsistenteTareas.Controllers
{
    public class EdadController : Controller
    {
        private readonly AppDbContext _context;

        public EdadController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Index(int añoNacimiento)
        {
            int edad = DateTime.Now.Year - añoNacimiento;
            bool esMayor = edad >= 18;

            var registro = new EdadRegistro
            {
                AñoNacimiento = añoNacimiento,
                Edad = edad,
                EsMayorDeEdad = esMayor,
                FechaConsulta = DateTime.Now
            };

            _context.EdadRegistros.Add(registro);
            _context.SaveChanges();

            ViewBag.Mensaje = esMayor ? "Eres mayor de edad." : "Eres menor de edad.";
            ViewBag.Edad = edad;
            return View();
        }
    }
}
