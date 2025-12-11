using System.Text.Json;
using DinamicaDeLaParticula.Models.DTOs;
using DinamicaDeLaParticula.Models.Entities;
using DinamicaDeLaParticula.Repositories;

namespace DinamicaDeLaParticula.Services
{
    public class SimulacionesService
    {
        private readonly Repository<Simulaciones> RepositorySimulaciones;
        private readonly Repository<Resultados> RepositoryResultados;

        public SimulacionesService(
            Repository<Simulaciones> repoSimulaciones,
            Repository<Resultados> repoResultados)
        {
            RepositorySimulaciones = repoSimulaciones;
            RepositoryResultados = repoResultados;
        }

        public IEnumerable<SimulacionDTO> ObtenerTodasSimulaciones()
        {
            return RepositorySimulaciones.GetAll().Select(s => new SimulacionDTO
            {
                Masa = s.Masa,
                Fuerza = s.Fuerza,
                Angulo = s.Angulo,
                Duracion = s.Duracion,
                ConFriccion = s.ConFriccion,
                ConGravedad = s.ConGravedad,
                VelocidadInicial = s.VelocidadInicial
            });
        }
        private Simulaciones? BuscarSimulacion(SimulacionDTO dto)
        {
            return RepositorySimulaciones.GetAll().FirstOrDefault(s =>
                s.Masa == dto.Masa &&
                s.Fuerza == dto.Fuerza &&
                s.Angulo == dto.Angulo &&
                s.Duracion == dto.Duracion &&
                s.ConFriccion == dto.ConFriccion &&
                s.ConGravedad == dto.ConGravedad &&
                s.VelocidadInicial == dto.VelocidadInicial
            );
        }

        public Simulaciones GuardarConfiguracion(SimulacionDTO dto)
        {
            var existente = BuscarSimulacion(dto);

            if (existente != null)
                return existente;

            var nueva = new Simulaciones
            {
                Masa = dto.Masa,
                Fuerza = dto.Fuerza,
                Angulo = dto.Angulo,
                Duracion = dto.Duracion,
                ConFriccion = dto.ConFriccion,
                ConGravedad = dto.ConGravedad,
                VelocidadInicial = dto.VelocidadInicial
            };

            RepositorySimulaciones.Insert(nueva);

            return nueva;
        }

        public ResultadoDTO ObtenerResultados(SimulacionDTO dto)
        {
            var simulacion = BuscarSimulacion(dto);

            if (simulacion != null)
            {
                var resultadosExistentes = RepositoryResultados
                    .GetAll()
                    .FirstOrDefault(r => r.SimulacionId == simulacion.Id);

                if (resultadosExistentes != null)
                {

                    var dt0 = new ResultadoDTO
                    {
                        SimulacionId = resultadosExistentes.SimulacionId,
                        Tiempo = JsonSerializer.Deserialize<string[]>(resultadosExistentes.Tiempo) ?? [],
                        Fuerza = JsonSerializer.Deserialize<string[]>(resultadosExistentes.Fuerza) ?? [],
                        Aceleracion = JsonSerializer.Deserialize<string[]>(resultadosExistentes.Aceleracion) ?? [],
                        Velocidad = JsonSerializer.Deserialize<string[]>(resultadosExistentes.Velocidad) ?? [],
                        PosX = JsonSerializer.Deserialize<string[]>(resultadosExistentes.PosX) ?? [],
                        PosY = JsonSerializer.Deserialize<string[]>(resultadosExistentes.PosY) ?? []
                    };

                    return dt0;
                }
            }

            var nueva = simulacion ?? GuardarConfiguracion(dto);

            var calculo = RealizarCalculos(dto);

            var nuevosResultados = new Resultados
            {
                SimulacionId = nueva.Id,
                Tiempo = JsonSerializer.Serialize(calculo.Tiempo),
                Fuerza = JsonSerializer.Serialize(calculo.Fuerza),
                Aceleracion = JsonSerializer.Serialize(calculo.Aceleracion),
                Velocidad = JsonSerializer.Serialize(calculo.Velocidad),
                PosX = JsonSerializer.Serialize(calculo.PosX),
                PosY = JsonSerializer.Serialize(calculo.PosY)
            };

            RepositoryResultados.Insert(nuevosResultados);

            return calculo;
        }


        private ResultadoDTO RealizarCalculos(SimulacionDTO dto)
        {
            int puntos = 200;
            double dt = dto.Duracion / puntos;
            List<string> tiempo = new();
            List<string> fuerza = new();
            List<string> aceleracion = new();
            List<string> velocidad = new();
            List<string> posX = new();
            List<string> posY = new();

            double angRad = dto.Angulo * Math.PI / 180.0;

            double friccionCinetica = 0.2;
            double friccionEstatica = 0.3;
            double g = 9.81;
            double normal = dto.Masa * g * Math.Cos(angRad);
            double fuerzaFriccionCinetica = friccionCinetica * normal;
            double fuerzaFriccionEstaticaMaxima = friccionEstatica * normal;

            double vx = dto.VelocidadInicial * Math.Cos(angRad);
            double vy = dto.VelocidadInicial * Math.Sin(angRad);
            double x = 0;
            double y = 0;

            for (double t = 0; t <= dto.Duracion; t += dt)
            {
                double fxAplicada = dto.Fuerza * Math.Cos(angRad);
                double fxFriccion = 0;
                double ax = 0;
                double ay = 0;

                if (Math.Abs(vx) > 0.001)
                {
                    fxFriccion = -Math.Sign(vx) * fuerzaFriccionCinetica;

                    ax = (fxAplicada + fxFriccion) / dto.Masa;

                    if (Math.Abs(ax * dt) > Math.Abs(vx) && Math.Sign(ax) != Math.Sign(vx))
                        vx = 0;
                    else
                        vx += ax * dt;
                }
                else
                {
                    if (Math.Abs(fxAplicada) <= fuerzaFriccionEstaticaMaxima)
                    {
                        fxFriccion = -fxAplicada;
                        ax = 0;
                        vx = 0; 
                    }
                    else
                    {
                        fxFriccion = -Math.Sign(fxAplicada) * fuerzaFriccionCinetica;
                        ax = (fxAplicada + fxFriccion) / dto.Masa;
                        vx += ax * dt;
                    }
                }

                double fy = dto.Fuerza * Math.Sin(angRad);

                ay = fy / dto.Masa;

                if (dto.ConGravedad)
                    ay -= g;

                vy += ay * dt;

                x += vx * dt;
                y += vy * dt;

                tiempo.Add(t.ToString("0.00"));
                fuerza.Add(dto.Fuerza.ToString("0.00"));
                aceleracion.Add(Math.Sqrt(ax * ax + ay * ay).ToString("0.00"));
                velocidad.Add(Math.Sqrt(vx * vx + vy * vy).ToString("0.00"));
                posX.Add(x.ToString("0.00"));
                posY.Add(Math.Max(0, y).ToString("0.00"));
            }

            return new ResultadoDTO
            {
                SimulacionId = 0,
                Tiempo = tiempo.ToArray(),
                Fuerza = fuerza.ToArray(),
                Aceleracion = aceleracion.ToArray(),
                Velocidad = velocidad.ToArray(),
                PosX = posX.ToArray(),
                PosY = posY.ToArray()
            };
        }
    }
}
