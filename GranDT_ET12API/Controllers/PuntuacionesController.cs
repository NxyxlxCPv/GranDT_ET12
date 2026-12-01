using GranDT_ET12.Modelos;
using GranDT_ET12.Service;
using Microsoft.AspNetCore.Mvc;

namespace GranDT_ET12API.Controllers
{
    [ApiController]
    [Route("puntuaciones")]
    public class PuntuacionesController : ControllerBase
    {
        private PuntuacionService _puntuacionService;

        public PuntuacionesController(PuntuacionService puntuacionService)
        {
            _puntuacionService = puntuacionService;
        }

        // POST /puntuaciones
        [HttpPost]
        public ActionResult Cargar(PuntuacionFecha puntuacion)
        {
            try
            {
                int id = _puntuacionService.Cargar(puntuacion);
                puntuacion.Id = id;
                return CreatedAtAction(nameof(ObtenerPorFutbolista), new { futbolistaId = puntuacion.FutbolistaId }, puntuacion);
            }
            catch (ReglaNegocioException ex)
            {
                if (ex.Message.Contains("no existe"))
                {
                    return NotFound(new { error = ex.Message });
                }
                if (ex.Message.Contains("ya tiene"))
                {
                    return Conflict(new { error = ex.Message });
                }
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET /puntuaciones/fecha/4
        [HttpGet("fecha/{numeroFecha}")]
        public ActionResult<IEnumerable<PuntuacionFecha>> ObtenerPorFecha(int numeroFecha)
        {
            return Ok(_puntuacionService.ObtenerPorFecha(numeroFecha));
        }

        // GET /puntuaciones/futbolista/7
        [HttpGet("futbolista/{futbolistaId}")]
        public ActionResult<IEnumerable<PuntuacionFecha>> ObtenerPorFutbolista(int futbolistaId)
        {
            return Ok(_puntuacionService.ObtenerPorFutbolista(futbolistaId));
        }
    }
}
