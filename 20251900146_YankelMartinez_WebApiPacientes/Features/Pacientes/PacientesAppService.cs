using _20251900146_YankelMartinez_WebApiPacientes.Entities;

namespace _20251900146_YankelMartinez_WebApiPacientes.Features.Pacientes
{
    public class PacientesAppService
    {
        private List<Paciente> pacientes = new List<Paciente>();
        private PacientesDomainService domain;

        public PacientesAppService()
        {
            Paciente paciente1 = new Paciente();
            paciente1.Id = 1;
            paciente1.NombreCompleto = "Tony Stark";
            paciente1.NumeroIdentidad = "0319198012345";
            paciente1.FechaNacimiento = new DateTime(1980, 05, 29);
            paciente1.Telefono = "96195134";
            paciente1.Activo = true;
            pacientes.Add(paciente1);

            Paciente paciente2 = new Paciente();
            paciente2.Id = 2;
            paciente2.NombreCompleto = "Steve Rogers";
            paciente2.NumeroIdentidad = "0815194056879";
            paciente2.FechaNacimiento = new DateTime(1920, 07, 04);
            paciente2.Telefono = "98634053";
            paciente2.Activo = true;
            pacientes.Add(paciente2);

            Paciente paciente3 = new Paciente();
            paciente3.Id = 3;
            paciente3.NombreCompleto = "Natasha Romanoff";
            paciente3.NumeroIdentidad = "1014191238901";
            paciente3.FechaNacimiento = new DateTime(1984, 11, 22);
            paciente3.Telefono = "75423210";
            paciente3.Activo = true;
            pacientes.Add(paciente3);

            domain = new PacientesDomainService();
        }

        public List<Paciente> ObtenerPacientes()
        {
            return pacientes;
        }

        public Paciente? ObtenerPacientePorId(int id)
        {
            return pacientes.Where(x => x.Id == id).FirstOrDefault();
        }

        public void GuardarPaciente(Paciente paciente)
        {
            if (!domain.GuardarPaciente(paciente))
            {
                return;
            }
            pacientes.Add(paciente);
        }

        public void ActualizarPaciente(Paciente paciente)
        {
            Paciente? pacienteExistente =
                pacientes.Where(x => x.Id == paciente.Id).FirstOrDefault();

            if (pacienteExistente == null)
            {
                return;
            }

            pacienteExistente.NombreCompleto = paciente.NombreCompleto;
            pacienteExistente.NumeroIdentidad = paciente.NumeroIdentidad;
            pacienteExistente.FechaNacimiento = paciente.FechaNacimiento;
            pacienteExistente.Telefono = paciente.Telefono;
            pacienteExistente.Activo = paciente.Activo;
        }

        public void EliminarPaciente(int id)
        {
            pacientes.RemoveAll(x => x.Id == id);
        }
    }
}