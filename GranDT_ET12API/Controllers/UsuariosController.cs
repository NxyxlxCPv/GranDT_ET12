using GranDT_ET12.Configuracion;
using GranDT_ET12.Modelos;
using GranDT_ET12.Service;
using Microsoft.AspNetCore.Mvc;

namespace GranDT_ET12API.Controllers
{
    [ApiController]
    [Route("usuarios")]
    public class UsuariosController : ControllerBase
    {
        private UsuarioService _usuarioService;
        private PlantillaService _plantillaService;

        public UsuariosController(UsuarioService usuarioService, PlantillaService plantillaService)
        {
            _usuarioService = usuarioService;
            _plantillaService = plantillaService;
        }

        // POST /usuarios  (registro: siempre crea un usuario comun, nunca un administrador)
        [HttpPost]
        public ActionResult Registrar(UsuarioRegistro peticion)
        {
            Usuario usuario = new Usuario();
            usuario.Nombre = peticion.Nombre;
            usuario.Apellido = peticion.Apellido;
            usuario.Email = peticion.Email;
            usuario.FechaNacimiento = peticion.FechaNacimiento;
            usuario.EsAdministrador = false;

            try
            {
                int id = _usuarioService.Registrar(usuario, peticion.Password);
                usuario.Id = id;
                return CreatedAtAction(nameof(ObtenerPorId), new { id }, usuario);
            }
            catch (ReglaNegocioException ex)
            {
                if (ex.Message.Contains("Ya existe") || ex.Message.Contains("ya esta"))
                {
                    return Conflict(new { error = ex.Message });
                }
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET /usuarios
        [HttpGet]
        public ActionResult<IEnumerable<Usuario>> ObtenerTodos()
        {
            return Ok(_usuarioService.ObtenerTodos());
        }

        // GET /usuarios/5
        [HttpGet("{id}")]
        public ActionResult<Usuario> ObtenerPorId(int id)
        {
            Usuario? usuario = _usuarioService.ObtenerPorId(id);
            if (usuario == null)
            {
                return NotFound(new { error = "El usuario no existe." });
            }
            return Ok(usuario);
        }

        // Un usuario puede tener varias plantillas

        // POST /usuarios/5/plantillas
        [HttpPost("{usuarioId}/plantillas")]
        public ActionResult CrearPlantilla(int usuarioId)
        {
            try
            {
                int id = _plantillaService.Crear(usuarioId);
                Plantilla plantilla = new Plantilla
                {
                    Id = id,
                    UsuarioId = usuarioId,
                    PresupuestoMaximo = Constantes.PresupuestoMaximoPlantilla,
                    CantidadMaximaJugadores = Constantes.MaxJugadoresPlantilla
                };
                return CreatedAtAction(nameof(PlantillasController.ObtenerPorId), "Plantillas", new { id }, plantilla);
            }
            catch (ReglaNegocioException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        // GET /usuarios/5/plantillas
        [HttpGet("{usuarioId}/plantillas")]
        public ActionResult<IEnumerable<Plantilla>> ObtenerPlantillas(int usuarioId)
        {
            try
            {
                return Ok(_plantillaService.ObtenerPorUsuario(usuarioId));
            }
            catch (ReglaNegocioException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}
