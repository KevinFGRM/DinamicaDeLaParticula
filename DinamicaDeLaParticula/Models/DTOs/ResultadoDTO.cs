namespace DinamicaDeLaParticula.Models.DTOs
{
    public class ResultadoDTO
    {
        public int SimulacionId { get; set; }


        public string[] Tiempo { get; set; } = [];
        public string[] Fuerza { get; set; } = [];
        public string[] Aceleracion { get; set; } = [];
        public string[] Velocidad { get; set; } = [];
        public string[] PosX { get; set; } = [];
        public string[] PosY { get; set; } = [];

    }
}
