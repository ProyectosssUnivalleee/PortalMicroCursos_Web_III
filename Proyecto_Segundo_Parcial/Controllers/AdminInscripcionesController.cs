using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;

namespace Proyecto_Segundo_Parcial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminInscripcionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminInscripcionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int cursoId)
        {
            var curso = _context.Cursos.Find(cursoId);

            if (curso == null)
            {
                return NotFound();
            }

            ViewBag.CursoTitulo = curso.Titulo;

            var inscritos = _context.Inscripciones
                .Where(i => i.CursoId == cursoId)
                .OrderByDescending(i => i.FechaInscripcion)
                .Select(i => new InscritoViewModel
                {
                    Email = i.Usuario.Email ?? "",
                    FechaInscripcion = i.FechaInscripcion
                })
                .ToList();

            return View(inscritos);
        }
    }
}