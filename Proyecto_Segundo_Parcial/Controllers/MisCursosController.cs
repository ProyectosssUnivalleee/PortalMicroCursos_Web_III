using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;
using System.Security.Claims;

namespace Proyecto_Segundo_Parcial.Controllers
{
    [Authorize(Roles = "Suscriptor")]
    public class MisCursosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MisCursosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cursos = _context.Inscripciones
                .Where(i => i.UsuarioId == usuarioId && i.Curso.Publicado)
                .OrderByDescending(i => i.FechaInscripcion)
                .Select(i => new CursoInscritoViewModel
                {
                    CursoId = i.CursoId,
                    Titulo = i.Curso.Titulo,
                    Nivel = i.Curso.Nivel,
                    DuracionMinutos = i.Curso.DuracionMinutos,
                    TotalLecciones = i.Curso.Lecciones.Count,
                    FechaInscripcion = i.FechaInscripcion
                })
                .ToList();
            var cursoIds = cursos.Select(c => c.CursoId).ToList();

            var lecciones = _context.Lecciones
                .Where(l => cursoIds.Contains(l.CursoId))
                .OrderBy(l => l.Orden)
                .ThenBy(l => l.Id)
                .Select(l => new { l.Id, l.CursoId })
                .ToList();

            var completadas = _context.LeccionesCompletadas
                .Where(lc => lc.UsuarioId == usuarioId &&
                             cursoIds.Contains(lc.Leccion.CursoId))
                .Select(lc => lc.LeccionId)
                .ToHashSet();

            foreach (var curso in cursos)
            {
                var delCurso = lecciones
                    .Where(l => l.CursoId == curso.CursoId)
                    .ToList();

                curso.LeccionesCompletadas =
                    delCurso.Count(l => completadas.Contains(l.Id));
                var proxima =
                    delCurso.FirstOrDefault(l => !completadas.Contains(l.Id))
                    ?? delCurso.FirstOrDefault();

                curso.ProximaLeccionId = proxima?.Id;
            }
            return View(cursos);
        }
    }
}