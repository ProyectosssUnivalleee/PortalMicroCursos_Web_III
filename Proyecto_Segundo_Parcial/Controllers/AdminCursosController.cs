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

        // editar un curso

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var curso = _context.Cursos.Find(id);

            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(
            int id,
            [Bind("Id,Titulo,Descripcion,Nivel,DuracionMinutos")] Curso curso)
        {
            if (id != curso.Id)
            {
                return BadRequest();
            }

            var cursoGuardado = _context.Cursos.Find(id);

            if (cursoGuardado == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(curso);
            }

            cursoGuardado.Titulo = curso.Titulo;
            cursoGuardado.Descripcion = curso.Descripcion;
            cursoGuardado.Nivel = curso.Nivel;
            cursoGuardado.DuracionMinutos = curso.DuracionMinutos;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // publicar un curso
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarPublicacion(int id)
        {
            var curso = _context.Cursos.Find(id);

            if (curso == null)
            {
                return NotFound();
            }

            curso.Publicado = !curso.Publicado;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var curso = _context.Cursos.Find(id);

            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            var curso = _context.Cursos.Find(id);

            if (curso == null)
            {
                return NotFound();
            }

            _context.Cursos.Remove(curso);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ficha del curso
        [HttpGet]
        public IActionResult Detalles(int id)
        {
            var curso = _context.Cursos.Find(id);

            if (curso == null)
            {
                return NotFound();
            }

            ViewBag.TotalLecciones = _context.Lecciones
                .Count(l => l.CursoId == id);

            return View(curso);
        }
    }
}