namespace Materias_tup.Models
{
    public class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NroLegajo { get; set; }
        public int MateriaId { get; set; }
        public Materia Materia { get; set; }
    }
}