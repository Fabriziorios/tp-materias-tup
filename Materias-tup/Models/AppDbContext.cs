using Microsoft.EntityFrameworkCore;

namespace Materias_tup.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Materia> Materias { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Alumno> Alumnos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Datos iniciales - Profesores
            modelBuilder.Entity<Profesor>().HasData(
                new Profesor { Id = 1, Nombre = "Juan", Apellido = "García" },
                new Profesor { Id = 2, Nombre = "María", Apellido = "López" },
                new Profesor { Id = 3, Nombre = "Carlos", Apellido = "Martínez" }
            );

            // Datos iniciales - Materias
            modelBuilder.Entity<Materia>().HasData(
                new Materia { Id = 1, Nombre = "Programación I", ProfesorId = 1 },
                new Materia { Id = 2, Nombre = "Base de Datos", ProfesorId = 2 },
                new Materia { Id = 3, Nombre = "Desarrollo Web", ProfesorId = 3 }
            );

            // Datos iniciales - Alumnos
            modelBuilder.Entity<Alumno>().HasData(
                new Alumno { Id = 1, Nombre = "Ana", Apellido = "Pérez", NroLegajo = "TUP001", MateriaId = 1 },
                new Alumno { Id = 2, Nombre = "Luis", Apellido = "Rodríguez", NroLegajo = "TUP002", MateriaId = 1 },
                new Alumno { Id = 3, Nombre = "Pedro", Apellido = "Gómez", NroLegajo = "TUP003", MateriaId = 2 },
                new Alumno { Id = 4, Nombre = "Sofía", Apellido = "Torres", NroLegajo = "TUP004", MateriaId = 3 },
                new Alumno { Id = 5, Nombre = "Diego", Apellido = "Flores", NroLegajo = "TUP005", MateriaId = 3 },
                new Alumno { Id = 6, Nombre = "Laura", Apellido = "Díaz", NroLegajo = "TUP006", MateriaId = 3 }
            );
        }
    }
}