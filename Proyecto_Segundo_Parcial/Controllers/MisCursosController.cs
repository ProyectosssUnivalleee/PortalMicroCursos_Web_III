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
            return View(cursos);
        }
    }
}