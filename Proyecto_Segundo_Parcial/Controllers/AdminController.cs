using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;

namespace Proyecto_Segundo_Parcial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var panel = new PanelAdminViewModel
            {
                TotalCursos = _context.Cursos.Count(),
                CursosPublicados = _context.Cursos.Count(c => c.Publicado),
                TotalInscripciones = _context.Inscripciones.Count()
            };

            panel.CursosNoPublicados =
                panel.TotalCursos - panel.CursosPublicados;

            return View(panel);
        }

        [HttpGet]
        public IActionResult SeleccionarCurso(string tipo, string? buscar)
        {
            if (tipo != "lecciones" && tipo != "inscritos")
            {
                return BadRequest();
            }

            var cursos = _context.Cursos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                cursos = cursos.Where(c => c.Titulo.Contains(buscar));
            }

            ViewBag.Tipo = tipo;
            ViewBag.Buscar = buscar;

            if (tipo == "lecciones")
            {
                ViewBag.Destino = "AdminLecciones";
                ViewBag.Titulo = "Lecciones por curso";
            }
            else
            {
                ViewBag.Destino = "AdminInscripciones";
                ViewBag.Titulo = "Inscritos por curso";
            }

            return View(cursos.OrderBy(c => c.Titulo).ToList());
        }
    }
}