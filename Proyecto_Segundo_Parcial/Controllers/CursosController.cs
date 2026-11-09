using Microsoft.AspNetCore.Mvc;
using Proyecto_Segundo_Parcial.Data;
using Proyecto_Segundo_Parcial.Models;
using System.Security.Claims;

namespace Proyecto_Segundo_Parcial.Controllers
{
    public class CursosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CursosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? buscar, string? nivel)
        {
            var consulta = _context.Cursos
                .Where(c => c.Publicado);

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();
                consulta = consulta.Where(c => c.Titulo.Contains(buscar));
            }

            if (!string.IsNullOrWhiteSpace(nivel))
            {
                consulta = consulta.Where(c => c.Nivel == nivel);
            }

            var cursos = consulta
                .OrderBy(c => c.Titulo)
                .Select(c => new CursoTarjetaViewModel
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Descripcion = c.Descripcion,
                    Nivel = c.Nivel,
                    DuracionMinutos = c.DuracionMinutos,
                    TotalLecciones = c.Lecciones.Count
                })
                .ToList();

            ViewBag.Buscar = buscar;
            ViewBag.Nivel = nivel;

            return View(cursos);
        }
        public IActionResult Detalle(int id)
        {
            var curso = _context.Cursos
                .Where(c => c.Id == id && c.Publicado)
                .Select(c => new CursoDetalleViewModel
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Descripcion = c.Descripcion,
                    Nivel = c.Nivel,
                    DuracionMinutos = c.DuracionMinutos
                })
                .FirstOrDefault();

            if (curso == null)
            {
                return NotFound();
            }

            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(usuarioId))
            {
                curso.Inscrito = _context.Inscripciones
                    .Any(i => i.UsuarioId == usuarioId && i.CursoId == id);
            }

            curso.Lecciones = _context.Lecciones
                .Where(l => l.CursoId == id)
                .OrderBy(l => l.Orden)
                .ThenBy(l => l.Id)
                .Select(l => new LeccionIndiceViewModel
                {
                    Id = l.Id,
                    Titulo = l.Titulo
                })
                .ToList();

            return View(curso);
        }
    }
}