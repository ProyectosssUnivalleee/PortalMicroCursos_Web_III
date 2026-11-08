using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;

namespace Proyecto_Segundo_Parcial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminLeccionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminLeccionesController(ApplicationDbContext context)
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

            ViewBag.CursoId = curso.Id;
            ViewBag.CursoTitulo = curso.Titulo;

            var lecciones = _context.Lecciones
                .Where(l => l.CursoId == cursoId)
                .OrderBy(l => l.Orden)
                .ThenBy(l => l.Id)
                .ToList();

            return View(lecciones);
        }

        [HttpGet]
        public IActionResult Crear(int cursoId)
        {
            if (!_context.Cursos.Any(c => c.Id == cursoId))
            {
                return NotFound();
            }

            var formulario = new LeccionFormularioViewModel
            {
                CursoId = cursoId
            };

            return View(formulario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(LeccionFormularioViewModel formulario)
        {
            if (!_context.Cursos.Any(c => c.Id == formulario.CursoId))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(formulario);
            }

            var ultimoOrden = _context.Lecciones
                .Where(l => l.CursoId == formulario.CursoId)
                .Select(l => (int?)l.Orden)
                .Max() ?? 0;

            var leccion = new Leccion
            {
                CursoId = formulario.CursoId,
                Titulo = formulario.Titulo,
                Contenido = formulario.Contenido,
                Orden = ultimoOrden + 1
            };

            _context.Lecciones.Add(leccion);
            _context.SaveChanges();

            return RedirectToAction("Index",
                new { cursoId = leccion.CursoId });
        }

        //editar leccion

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var leccion = _context.Lecciones.Find(id);

            if (leccion == null)
            {
                return NotFound();
            }

            var formulario = new LeccionFormularioViewModel
            {
                Id = leccion.Id,
                CursoId = leccion.CursoId,
                Titulo = leccion.Titulo,
                Contenido = leccion.Contenido
            };

            return View(formulario);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(
            int id, LeccionFormularioViewModel formulario)
        {
            if (id != formulario.Id)
            {
                return BadRequest();
            }

            var leccion = _context.Lecciones.Find(id);

            if (leccion == null)
            {
                return NotFound();
            }

            // Conservar el curso real de la lección.
            formulario.CursoId = leccion.CursoId;

            if (!ModelState.IsValid)
            {
                return View(formulario);
            }

            leccion.Titulo = formulario.Titulo;
            leccion.Contenido = formulario.Contenido;

            _context.SaveChanges();

            return RedirectToAction("Index",
                new { cursoId = leccion.CursoId });
        }

        //eliminar leccion 

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var leccion = _context.Lecciones.Find(id);

            if (leccion == null)
            {
                return NotFound();
            }

            return View(leccion);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            var leccion = _context.Lecciones.Find(id);

            if (leccion == null)
            {
                return NotFound();
            }

            int cursoId = leccion.CursoId;

            _context.Lecciones.Remove(leccion);
            _context.SaveChanges();

            return RedirectToAction("Index", new { cursoId = cursoId });
        }

        // mover de posicion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GuardarOrden(int cursoId, int[] ids)
        {
            if (!_context.Cursos.Any(c => c.Id == cursoId))
            {
                return NotFound();
            }

            var lecciones = _context.Lecciones
                .Where(l => l.CursoId == cursoId)
                .ToList();

            // Deben enviarse todas las lecciones, sin repetir ninguna.
            if (ids == null ||
                ids.Length != lecciones.Count ||
                ids.Distinct().Count() != ids.Length)
            {
                return BadRequest();
            }

            // No aceptar lecciones de otros cursos.
            foreach (int id in ids)
            {
                if (!lecciones.Any(l => l.Id == id))
                {
                    return BadRequest();
                }
            }

            for (int i = 0; i < ids.Length; i++)
            {
                var leccion = lecciones.First(l => l.Id == ids[i]);
                leccion.Orden = i + 1;
            }

            _context.SaveChanges();

            return RedirectToAction("Index", new { cursoId = cursoId });
        }
    }
}