namespace _20251900146_YankelMartinez_WebApiPacientes.Entities
{
    public class Paciente
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = null!;
        public string NumeroIdentidad { get; set; } = null!;
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; } = null!;
        public bool Activo { get; set; }
    }
}
