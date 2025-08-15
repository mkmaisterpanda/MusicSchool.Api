namespace MusicSchool.Api.Dtos
{
    public class EscuelaCreateDto
    {
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string Codigo { get; set; }
    }

    public class EscuelaUpdateDto
    {
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string Codigo { get; set; }
    }
}
