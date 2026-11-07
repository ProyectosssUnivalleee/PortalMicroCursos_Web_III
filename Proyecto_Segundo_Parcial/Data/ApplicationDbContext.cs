using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Proyecto_Segundo_Parcial.Models;

namespace Proyecto_Segundo_Parcial.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext(options)
    {
        public DbSet<Curso> Cursos { get; set; }

        public DbSet<Leccion> Lecciones { get; set; }

        public DbSet<Inscripcion> Inscripciones { get; set; }

        public DbSet<LeccionCompletada> LeccionesCompletadas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Al eliminar un curso, eliminar sus lecciones.
            builder.Entity<Leccion>()
                .HasOne(l => l.Curso)
                .WithMany(c => c.Lecciones)
                .HasForeignKey(l => l.CursoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Al eliminar un curso, eliminar sus inscripciones.
            builder.Entity<Inscripcion>()
                .HasOne(i => i.Curso)
                .WithMany(c => c.Inscripciones)
                .HasForeignKey(i => i.CursoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Al eliminar una lección, eliminar sus completados.
            builder.Entity<LeccionCompletada>()
                .HasOne(lc => lc.Leccion)
                .WithMany(l => l.LeccionesCompletadas)
                .HasForeignKey(lc => lc.LeccionId)
                .OnDelete(DeleteBehavior.Cascade);

            // No eliminar automáticamente inscripciones al borrar un usuario.
            builder.Entity<Inscripcion>()
                .HasOne(i => i.Usuario)
                .WithMany()
                .HasForeignKey(i => i.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            // No eliminar automáticamente completados al borrar un usuario.
            builder.Entity<LeccionCompletada>()
                .HasOne(lc => lc.Usuario)
                .WithMany()
                .HasForeignKey(lc => lc.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            // Un usuario solo puede inscribirse una vez en cada curso.
            builder.Entity<Inscripcion>()
                .HasIndex(i => new { i.UsuarioId, i.CursoId })
                .IsUnique();

            // Un usuario solo puede completar una vez cada lección.
            builder.Entity<LeccionCompletada>()
                .HasIndex(lc => new { lc.UsuarioId, lc.LeccionId })
                .IsUnique();
        }
    }
}