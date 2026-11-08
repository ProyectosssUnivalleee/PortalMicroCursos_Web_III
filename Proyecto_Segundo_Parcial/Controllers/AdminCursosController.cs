using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;

namespace Proyecto_Segundo_Parcial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminCursosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminCursosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cursos = _context.Cursos
                .OrderBy(c => c.Titulo)
                .ToList();

            return View(cursos);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(
            [Bind("Titulo,Descripcion,Nivel,DuracionMinutos")] Curso curso)
        {
            if (!ModelState.IsValid)
            {
                return View(curso);
            }

            curso.Publicado = false;

            _context.Cursos.Add(curso);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}