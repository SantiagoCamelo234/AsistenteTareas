using Microsoft.AspNetCore.Mvc;
using MiAsistenteTareas.Data;
using MiAsistenteTareas.Models;
using System.Text;

namespace MiAsistenteTareas.Controllers
{
    public class ContarController : Controller
    {
        private readonly AppDbContext _context;

        public ContarController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Index(int numero)
        {
            var sb = new StringBuilder();
            for (int i = 1; i <= numero; i++)
                sb.Append(i + " ");

            var registro = new ContarRegistro
            {
                NumeroLimite = numero,
                Secuencia = sb.ToString(),
                Fecha = DateTime.Now
            };

            _context.ContarRegistros.Add(registro);
            _context.SaveChanges();

            ViewBag.Secuencia = sb.ToString();
            return View();
        }
    }
}
