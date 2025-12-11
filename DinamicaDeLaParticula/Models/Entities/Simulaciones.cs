using System;
using System.Collections.Generic;

namespace DinamicaDeLaParticula.Models.Entities;

public partial class Simulaciones
{
    public int Id { get; set; }

    public double Masa { get; set; }

    public double Fuerza { get; set; }

    public double Angulo { get; set; }

    public double Duracion { get; set; }

    public double VelocidadInicial { get; set; }

    public bool ConFriccion { get; set; }

    public bool ConGravedad { get; set; }

    public virtual ICollection<Resultados> Resultados { get; set; } = new List<Resultados>();
}
