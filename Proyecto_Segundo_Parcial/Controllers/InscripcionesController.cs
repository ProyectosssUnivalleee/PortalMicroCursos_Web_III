using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;
using System.Security.Claims;

namespace Proyecto_Segundo_Parcial.Controllers
{
    [Authorize(Roles = "Suscriptor")]
    public class InscripcionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscripcionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Inscribirse(int cursoId)
        {var curso = _context.Cursos
                .FirstOrDefault(c => c.Id == cursoId && c.Publicado);

            if (curso == null)
            {
                return NotFound();
            }

            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioId))
            {
                return Challenge();
            }

            bool yaInscrito = _context.Inscripciones
                .Any(i => i.UsuarioId == usuarioId && i.CursoId == cursoId);

            if (yaInscrito)
            {
                TempData["Mensaje"] = "Ya estabas inscrito en este curso.";
                return RedirectToAction("Detalle", "Cursos", new { id = cursoId });
            }
            _context.Inscripciones.Add(new Inscripcion
            {
                UsuarioId = usuarioId,
                CursoId = cursoId,
                FechaInscripcion = DateTime.UtcNow
            });
            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["Mensaje"] = "Ya estabas inscrito en este curso.";
                return RedirectToAction("Detalle", "Cursos", new { id = cursoId });
            }
            TempData["Mensaje"] = "¡Te inscribiste correctamente!";
            return RedirectToAction("Detalle", "Cursos", new { id = cursoId });
        }
    }
}