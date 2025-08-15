namespace MusicSchool.Api.Dtos
{
    public class ProfesorCreateDto
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Identificacion { get; set; }
        public int EscuelaId { get; set; }
    }

    public class ProfesorUpdateDto
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Identificacion { get; set; }
        public int EscuelaId { get; set; }
    }

    public class AsignarAlumnosRequest
    {
        public List<int> AlumnoIds { get; set; } = new();
    }
}
