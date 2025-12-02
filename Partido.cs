using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Torneos.Modelos
{
    public class Partido
    {
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; }

        // Equipos
        public Guid EquipoLocalId { get; set; }
        public Guid EquipoVisitanteId { get; set; }

        // Resultados
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }

        public bool Jugado { get; set; }
    }
}