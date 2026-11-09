using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;
using System.Security.Claims;

namespace Proyecto_Segundo_Parcial.Controllers
{
    [Authorize(Roles = "Suscriptor,Administrador")]
    public class LeccionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeccionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Ver(int id)
        {
            var leccion = CargarLeccionConAcceso(id, out var rechazo);

            if (leccion == null)
            {
                return rechazo!;
            }

            var modelo = new LeccionVistaViewModel
            {
                Id = leccion.Id,
                CursoId = leccion.CursoId,
                CursoTitulo = leccion.Curso.Titulo,
                Titulo = leccion.Titulo,
                Contenido = leccion.Contenido,
                Indice = _context.Lecciones
                    .Where(l => l.CursoId == leccion.CursoId)
                    .OrderBy(l => l.Orden)
                    .ThenBy(l => l.Id)
                    .Select(l => new LeccionIndiceViewModel
                    {
                        Id = l.Id,
                        Titulo = l.Titulo
                    })
                    .ToList()
            };
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var completadas = _context.LeccionesCompletadas
                .Where(lc => lc.UsuarioId == usuarioId &&
                             lc.Leccion.CursoId == leccion.CursoId)
                .Select(lc => lc.LeccionId)
                .ToList();

            foreach (var item in modelo.Indice)
            {
                item.Completada = completadas.Contains(item.Id);
            }

            modelo.Completada = completadas.Contains(leccion.Id);
            int indice = modelo.Indice.FindIndex(l => l.Id == leccion.Id);

            modelo.Posicion = indice + 1;

            if (indice > 0)
            {
                modelo.AnteriorId = modelo.Indice[indice - 1].Id;
            }

            if (indice < modelo.Indice.Count - 1)
            {
                modelo.SiguienteId = modelo.Indice[indice + 1].Id;
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Suscriptor")]
        public IActionResult Completar(int id)
        {
            var leccion = CargarLeccionConAcceso(id, out var rechazo);

            if (leccion == null)
            {
                return rechazo!;
            }

            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool yaCompletada = _context.LeccionesCompletadas.Any(lc =>
                lc.UsuarioId == usuarioId && lc.LeccionId == id);

            if (!yaCompletada)
            {
                _context.LeccionesCompletadas.Add(new LeccionCompletada
                {
                    UsuarioId = usuarioId!,
                    LeccionId = id,
                    FechaCompletada = DateTime.UtcNow
                });

                try
                {
                    _context.SaveChanges();
                }
                catch (DbUpdateException)
                {
                }
            }

            TempData["Mensaje"] = "Lección marcada como completada.";

            return RedirectToAction("Ver", new { id = id });
        }
        private Leccion? CargarLeccionConAcceso(
            int id, out IActionResult? rechazo)
        {
            rechazo = null;

            var leccion = _context.Lecciones
                .Include(l => l.Curso)
                .FirstOrDefault(l => l.Id == id);

            bool esAdmin = User.IsInRole("Administrador");
            if (leccion == null || (!leccion.Curso.Publicado && !esAdmin))
            {
                rechazo = NotFound();
                return null;
            }
            if (esAdmin)
            {
                return leccion;
            }
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool inscrito = _context.Inscripciones.Any(i =>
                i.UsuarioId == usuarioId && i.CursoId == leccion.CursoId);

            if (!inscrito)
            {
                TempData["Aviso"] =
                    "Debes inscribirte en el curso para ver sus lecciones.";

                rechazo = RedirectToAction("Detalle", "Cursos",
                    new { id = leccion.CursoId });

                return null;
            }
            return leccion;
        }
    }
}