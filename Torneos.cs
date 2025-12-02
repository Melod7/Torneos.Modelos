using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Torneos.Modelos
{
    public enum TorneosTipo
    {
        Liga,
        Copa,
        Mixto
    }
    public class Torneo
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public TorneosTipo Type { get; set; }
        public DateTime StartDate { get; set; }

        // Relaciones
        public List<Equipo> Equipos { get; set; } = new();
        public List<Partido> Partidos { get; set; } = new();
    }
}