using System.Globalization;
using GranDT_ET12.Configuracion;
using GranDT_ET12.Modelos;
using GranDT_ET12.Repositorios.interfaces;

namespace GranDT_ET12.Service
{
    public class PlantillaService
    {
        private readonly IPlantillaRepositorio _plantillaRepositorio;
        private readonly IDetallePlantillaRepositorio _detalleRepositorio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IFutbolistaRepositorio _futbolistaRepositorio;
        private readonly IPuntuacionRepositorio? _puntuacionRepositorio;

        public PlantillaService(
            IPlantillaRepositorio plantillaRepositorio,
            IDetallePlantillaRepositorio detalleRepositorio,
            IUsuarioRepositorio usuarioRepositorio,
            IFutbolistaRepositorio futbolistaRepositorio)
            : this(plantillaRepositorio, detalleRepositorio, usuarioRepositorio, futbolistaRepositorio, null)
        {
        }

        public PlantillaService(
            IPlantillaRepositorio plantillaRepositorio,
            IDetallePlantillaRepositorio detalleRepositorio,
            IUsuarioRepositorio usuarioRepositorio,
            IFutbolistaRepositorio futbolistaRepositorio,
            IPuntuacionRepositorio? puntuacionRepositorio)
        {
            _plantillaRepositorio = plantillaRepositorio;
            _detalleRepositorio = detalleRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
            _futbolistaRepositorio = futbolistaRepositorio;
            _puntuacionRepositorio = puntuacionRepositorio;
        }

        // Crea una plantilla vacia para el usuario. Devuelve el Id nuevo.
        public virtual int Crear(int usuarioId)
        {
            if (_usuarioRepositorio.ObtenerPorId(usuarioId) == null)
            {
                throw new ReglaNegocioException("El usuario indicado no existe.");
            }

            Plantilla plantilla = new Plantilla();
            plantilla.UsuarioId = usuarioId;
            plantilla.PresupuestoMaximo = Constantes.PresupuestoMaximoPlantilla;
            plantilla.CantidadMaximaJugadores = Constantes.MaxJugadoresPlantilla;
            return _plantillaRepositorio.CrearPlantilla(plantilla);
        }

        public Plantilla? ObtenerPorId(int id)
        {
            return _plantillaRepositorio.ObtenerPorId(id);
        }

        public virtual IEnumerable<Plantilla> ObtenerPorUsuario(int usuarioId)
        {
            if (_usuarioRepositorio.ObtenerPorId(usuarioId) == null)
            {
                throw new ReglaNegocioException("El usuario indicado no existe.");
            }

            return _plantillaRepositorio.ObtenerPorUsuarioId(usuarioId);
        }

        // Muchos a muchos: agrega un futbolista a la plantilla validando reglas de negocio
        public void AgregarJugador(int plantillaId, int futbolistaId, bool esTitular)
        {
            Plantilla? plantilla = _plantillaRepositorio.ObtenerPorId(plantillaId);
            if (plantilla == null)
            {
                throw new ReglaNegocioException("La plantilla indicada no existe.");
            }

            Futbolista? futbolista = _futbolistaRepositorio.ObtenerPorId(futbolistaId);
            if (futbolista == null)
            {
                throw new ReglaNegocioException("El futbolista indicado no existe.");
            }

            var detalles = _detalleRepositorio.ObtenerPorPlantillaId(plantillaId)?.ToList() ?? new List<DetallePlantilla>();

            if (detalles.Any(d => d.FutbolistaId == futbolistaId))
            {
                throw new ReglaNegocioException("El futbolista ya se encuentra en la plantilla.");
            }

            int limiteJugadores = plantilla.CantidadMaximaJugadores > 0 ? plantilla.CantidadMaximaJugadores : Constantes.MaxJugadoresPlantilla;
            if (detalles.Count >= limiteJugadores)
            {
                throw new ReglaNegocioException("La plantilla ya tiene el maximo de " + limiteJugadores + " jugadores.");
            }

            decimal presupuestoMaximo = plantilla.PresupuestoMaximo > 0 ? plantilla.PresupuestoMaximo : Constantes.PresupuestoMaximoPlantilla;
            decimal gastoActual = 0m;
            foreach (var d in detalles)
            {
                var f = _futbolistaRepositorio.ObtenerPorId(d.FutbolistaId);
                if (f != null)
                {
                    gastoActual += f.Cotizacion;
                }
            }

            if (gastoActual + futbolista.Cotizacion > presupuestoMaximo)
            {
                throw new ReglaNegocioException("El presupuesto maximo de la plantilla ha sido superado.");
            }

            DetallePlantilla nuevo = new DetallePlantilla
            {
                PlantillaId = plantillaId,
                FutbolistaId = futbolistaId,
                EsTitular = esTitular
            };
            _detalleRepositorio.AgregarJugador(nuevo);
        }

        public bool QuitarJugador(int plantillaId, int futbolistaId)
        {
            return _detalleRepositorio.EliminarJugador(plantillaId, futbolistaId);
        }

        public IEnumerable<DetallePlantilla> ObtenerDetalle(int plantillaId)
        {
            return _detalleRepositorio.ObtenerPorPlantillaId(plantillaId);
        }

        // Calcula presupuesto, composicion de titulares (1-4-4-2) y validez de la plantilla
        public virtual ValidezPlantilla? ObtenerValidez(int plantillaId)
        {
            Plantilla? plantilla = _plantillaRepositorio.ObtenerPorId(plantillaId);
            if (plantilla == null)
            {
                return null;
            }

            var detalles = _detalleRepositorio.ObtenerPorPlantillaId(plantillaId)?.ToList() ?? new List<DetallePlantilla>();
            decimal presupuestoMaximo = plantilla.PresupuestoMaximo > 0 ? plantilla.PresupuestoMaximo : Constantes.PresupuestoMaximoPlantilla;
            int maxJugadores = plantilla.CantidadMaximaJugadores > 0 ? plantilla.CantidadMaximaJugadores : Constantes.MaxJugadoresPlantilla;

            decimal gasto = 0m;
            var titulares = new ComposicionTitulares();
            int cantTitulares = 0;
            int cantSuplentes = 0;

            foreach (var d in detalles)
            {
                var futbolista = _futbolistaRepositorio.ObtenerPorId(d.FutbolistaId);
                if (futbolista != null)
                {
                    gasto += futbolista.Cotizacion;
                    if (d.EsTitular)
                    {
                        cantTitulares++;
                        switch (futbolista.Tipo)
                        {
                            case TipoFutbolista.Arquero: titulares.Arqueros++; break;
                            case TipoFutbolista.Defensor: titulares.Defensores++; break;
                            case TipoFutbolista.Mediocampista: titulares.Mediocampistas++; break;
                            case TipoFutbolista.Delantero: titulares.Delanteros++; break;
                        }
                    }
                    else
                    {
                        cantSuplentes++;
                    }
                }
            }

            bool presupuestoValido = gasto <= presupuestoMaximo;
            bool cantidadValida = detalles.Count <= maxJugadores;
            bool formacionValida =
                titulares.Arqueros == Constantes.TitularesArquero &&
                titulares.Defensores == Constantes.TitularesDefensor &&
                titulares.Mediocampistas == Constantes.TitularesMediocampista &&
                titulares.Delanteros == Constantes.TitularesDelantero;

            var errores = new List<string>();
            if (!presupuestoValido) errores.Add("Supera el presupuesto maximo.");
            if (!cantidadValida) errores.Add("Supera el maximo de jugadores.");
            if (!formacionValida) errores.Add("Los titulares deben respetar la formacion 1-4-4-2 (1 arquero, 4 defensores, 4 mediocampistas, 2 delanteros).");

            return new ValidezPlantilla
            {
                PlantillaId = plantillaId,
                PresupuestoMaximo = presupuestoMaximo,
                PresupuestoUsado = gasto,
                PresupuestoDisponible = presupuestoMaximo - gasto,
                PresupuestoValido = presupuestoValido,
                CantidadJugadores = detalles.Count,
                CantidadMaximaJugadores = maxJugadores,
                CantidadTitulares = cantTitulares,
                CantidadSuplentes = cantSuplentes,
                Titulares = titulares,
                FormacionValida = formacionValida,
                EsValida = presupuestoValido && cantidadValida && formacionValida,
                Errores = errores
            };
        }

        // Suma el puntaje de los titulares en la fecha indicada (numero de fecha 1..49 o yyyy-MM-dd)
        public virtual PuntajePlantillaFecha ObtenerPuntajePorFecha(int plantillaId, string fecha)
        {
            bool esNumero = int.TryParse(fecha, out int numeroFecha);
            bool esFechaCalendario = DateOnly.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

            if (esNumero)
            {
                if (numeroFecha < Constantes.FechaMinima || numeroFecha > Constantes.FechaMaxima)
                {
                    throw new FormatException($"La fecha debe estar entre {Constantes.FechaMinima} y {Constantes.FechaMaxima}.");
                }
            }
            else if (!esFechaCalendario)
            {
                throw new FormatException("Formato de fecha invalido. Use un numero de fecha (1 a 49) o YYYY-MM-DD.");
            }

            if (_plantillaRepositorio.ObtenerPorId(plantillaId) == null)
            {
                throw new ReglaNegocioException("La plantilla indicada no existe.");
            }

            var titulares = (_detalleRepositorio.ObtenerPorPlantillaId(plantillaId) ?? Enumerable.Empty<DetallePlantilla>())
                .Where(d => d.EsTitular)
                .ToList();

            decimal puntajeTotal = 0m;
            int titularesConPuntaje = 0;

            if (esNumero && _puntuacionRepositorio != null)
            {
                var puntuacionesFecha = _puntuacionRepositorio.ObtenerPuntuacionesPorFecha(numeroFecha)
                    .ToDictionary(p => p.FutbolistaId, p => p.Puntaje);

                foreach (var t in titulares)
                {
                    if (puntuacionesFecha.TryGetValue(t.FutbolistaId, out decimal puntaje))
                    {
                        puntajeTotal += puntaje;
                        titularesConPuntaje++;
                    }
                }
            }

            return new PuntajePlantillaFecha
            {
                PlantillaId = plantillaId,
                Fecha = fecha,
                PuntajeTotal = puntajeTotal,
                CantidadTitulares = titulares.Count,
                TitularesConPuntaje = titularesConPuntaje
            };
        }
    }
}
