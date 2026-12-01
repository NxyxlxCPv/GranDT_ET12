namespace GranDT_ET12.Modelos
{
    public class PuntajePlantillaFecha
    {
        public int PlantillaId { get; set; }
        public string Fecha { get; set; } = string.Empty;
        public decimal PuntajeTotal { get; set; }
        public int CantidadTitulares { get; set; }
        public int TitularesConPuntaje { get; set; }
    }
}
