using System;
using System.Collections.Generic;

namespace DinamicaDeLaParticula.Models.Entities;

public partial class Resultados
{
    public int Id { get; set; }

    public int SimulacionId { get; set; }

    public string Tiempo { get; set; } = null!;

    public string Fuerza { get; set; } = null!;

    public string Aceleracion { get; set; } = null!;

    public string Velocidad { get; set; } = null!;

    public string PosX { get; set; } = null!;

    public string PosY { get; set; } = null!;

    public virtual Simulaciones Simulacion { get; set; } = null!;
}
