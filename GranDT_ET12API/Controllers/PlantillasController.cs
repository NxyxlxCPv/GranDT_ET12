using GranDT_ET12.Modelos;
using GranDT_ET12.Service;
using Microsoft.AspNetCore.Mvc;

namespace GranDT_ET12API.Controllers
{
    [ApiController]
    [Route("plantillas")]
    public class PlantillasController : ControllerBase
    {
        private PlantillaService _plantillaService;

        public PlantillasController(PlantillaService plantillaService)
        {
            _plantillaService = plantillaService;
        }

        // GET /plantillas/5
        [HttpGet("{id}")]
        public ActionResult<Plantilla> ObtenerPorId(int id)
        {
            Plantilla? plantilla = _plantillaService.ObtenerPorId(id);
            if (plantilla == null)
            {
                return NotFound(new { error = "La plantilla no existe." });
            }
            return Ok(plantilla);
        }

        // Muchos a muchos: los jugadores de una plantilla

        // GET /plantillas/5/jugadores
        [HttpGet("{plantillaId}/jugadores")]
        public ActionResult<IEnumerable<DetallePlantilla>> ObtenerJugadores(int plantillaId)
        {
            return Ok(_plantillaService.ObtenerDetalle(plantillaId));
        }

        // POST /plantillas/5/jugadores/7?esTitular=true
        [HttpPost("{plantillaId}/jugadores/{futbolistaId}")]
        public ActionResult AgregarJugador(int plantillaId, int futbolistaId, bool esTitular)
        {
            try
            {
                _plantillaService.AgregarJugador(plantillaId, futbolistaId, esTitular);
                return Ok(new { plantillaId, futbolistaId, esTitular, mensaje = "Jugador agregado a la plantilla." });
            }
            catch (ReglaNegocioException ex)
            {
                if (ex.Message.Contains("no existe"))
                {
                    return NotFound(new { error = ex.Message });
                }
                if (ex.Message.Contains("ya se encuentra"))
                {
                    return Conflict(new { error = ex.Message });
                }
                return BadRequest(new { error = ex.Message });
            }
        }

        // DELETE /plantillas/5/jugadores/7
        [HttpDelete("{plantillaId}/jugadores/{futbolistaId}")]
        public ActionResult QuitarJugador(int plantillaId, int futbolistaId)
        {
            bool seElimino = _plantillaService.QuitarJugador(plantillaId, futbolistaId);
            if (!seElimino)
            {
                return NotFound(new { error = "El futbolista no esta en la plantilla." });
            }
            return Ok(new { mensaje = "Jugador quitado de la plantilla." });
        }

        // GET /plantillas/5/validez
        [HttpGet("{plantillaId}/validez")]
        public ActionResult<ValidezPlantilla> ObtenerValidez(int plantillaId)
        {
            ValidezPlantilla? validez = _plantillaService.ObtenerValidez(plantillaId);
            if (validez == null)
            {
                return NotFound(new { error = "La plantilla no existe." });
            }
            return Ok(validez);
        }

        // GET /plantillas/5/puntaje/6
        [HttpGet("{plantillaId}/puntaje/{fecha}")]
        public ActionResult<PuntajePlantillaFecha> ObtenerPuntajePorFecha(int plantillaId, string fecha)
        {
            try
            {
                return Ok(_plantillaService.ObtenerPuntajePorFecha(plantillaId, fecha));
            }
            catch (FormatException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (ReglaNegocioException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}
