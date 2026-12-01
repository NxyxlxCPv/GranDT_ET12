namespace GranDT_ET12.Modelos
{
    public class ValidezPlantilla
    {
        public int PlantillaId { get; set; }
        public decimal PresupuestoMaximo { get; set; }
        public decimal PresupuestoUsado { get; set; }
        public decimal PresupuestoDisponible { get; set; }
        public bool PresupuestoValido { get; set; }

        public int CantidadJugadores { get; set; }
        public int CantidadMaximaJugadores { get; set; }
        public int CantidadTitulares { get; set; }
        public int CantidadSuplentes { get; set; }

        public ComposicionTitulares Titulares { get; set; } = new ComposicionTitulares();
        public bool FormacionValida { get; set; }
        public bool EsValida { get; set; }
        public List<string> Errores { get; set; } = new List<string>();
    }

    public class ComposicionTitulares
    {
        public int Arqueros { get; set; }
        public int Defensores { get; set; }
        public int Mediocampistas { get; set; }
        public int Delanteros { get; set; }
    }
}
