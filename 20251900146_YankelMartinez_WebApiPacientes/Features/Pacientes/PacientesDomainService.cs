using _20251900146_YankelMartinez_WebApiPacientes.Entities;

namespace _20251900146_YankelMartinez_WebApiPacientes.Features.Pacientes
{
    public class PacientesDomainService
    {
        public bool GuardarPaciente(Paciente paciente)
        {
            if (string.IsNullOrEmpty(paciente.NombreCompleto))
            {
                return false;
            }

            if (string.IsNullOrEmpty(paciente.NumeroIdentidad) ||
                paciente.NumeroIdentidad.Length != 13)
            {
                return false;
            }

            if (string.IsNullOrEmpty(paciente.Telefono) ||
                paciente.Telefono.Length < 8)
            {
                return false;
            }

            if (paciente.FechaNacimiento > DateTime.Now)
            {
                return false;
            }

            return true;
        }
    }
}