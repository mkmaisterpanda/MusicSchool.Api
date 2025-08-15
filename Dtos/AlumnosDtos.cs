namespace MusicSchool.Api.Dtos
{
    public class AlumnoCreateDto
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Identificacion { get; set; }
        public int? EscuelaId { get; set; }
    }

    public class AlumnoUpdateDto
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Identificacion { get; set; }
        public int? EscuelaId { get; set; }
    }

    public class AlumnoWithEscuelaDto
    {
        public int AlumnoId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Identificacion { get; set; }
        public int? EscuelaId { get; set; }
        public string? EscuelaNombre { get; set; }
    }
}
