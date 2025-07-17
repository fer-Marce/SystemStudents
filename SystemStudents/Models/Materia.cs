namespace SystemStudents.Models
{
    public class Materia
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public ICollection<Inscripcion> Inscripciones { get; set; }
    }
}
