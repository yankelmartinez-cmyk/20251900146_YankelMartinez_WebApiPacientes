using _20251900146_YankelMartinez_WebApiPacientes.Entities;
using _20251900146_YankelMartinez_WebApiPacientes.Features.Pacientes;
using Microsoft.AspNetCore.Mvc;

namespace _20251900146_YankelMartinez_WebApiPacientes.Controllers
{
    [Route("api/PacientesController")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacientesAppService pacientesAppService;

        public PacientesController(PacientesAppService pacientesAppService)
        {
            this.pacientesAppService = pacientesAppService;
        }


        // endpoint para listar todos los pacientes
        [HttpGet("ListarPacientes")]
        public IActionResult ObtenerPacientes()
        {
            List<Paciente> pacientes = pacientesAppService.ObtenerPacientes();
            return Ok(pacientes);
        }


        // endpoint para obtener un paciente por su id
        [HttpGet]
        [Route("ObtenerPacientePorId/{id}")]
        public IActionResult ObtenerPacientePorId([FromRoute] int id)
        {
            return Ok(pacientesAppService.ObtenerPacientePorId(id));
        }


        // endpoint para agregar un nuevo paciente
        [HttpPost]
        [Route("AgregarPaciente")]
        public IActionResult GuardarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.GuardarPaciente(paciente);
            return Ok("Paciente agregado exitosamente.");
        }


        // endpoint para actualizar un paciente existente
        [HttpPut]
        [Route("ActualizarPaciente")]
        public IActionResult ActualizarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.ActualizarPaciente(paciente);
            return Ok("Paciente actualizado exitosamente.");
        }


        // endpoint para eliminar un paciente por su id
        [HttpDelete]
        [Route("EliminarPaciente/{id}")]
        public IActionResult EliminarPaciente([FromRoute] int id)
        {
            pacientesAppService.EliminarPaciente(id);
            return Ok("Paciente eliminado exitosamente.");
        }
    }
}