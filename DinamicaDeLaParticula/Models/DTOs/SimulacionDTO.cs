namespace DinamicaDeLaParticula.Models.DTOs
{
    public class ListaSimulacionesDTO
    {
        public IEnumerable<SimulacionDTO> Simulaciones { get; set; } = null!;
    }
    public class SimulacionDTO
    {
        public double Masa { get; set; }

        public double Fuerza { get; set; }

        public double Angulo { get; set; }

        public double Duracion { get; set; }
        public double VelocidadInicial { get; set; }

        public bool ConFriccion { get; set; }

        public bool ConGravedad { get; set; }
    }
}
