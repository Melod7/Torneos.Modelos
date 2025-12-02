using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Torneos.Modelos
{
    public class Jugador
    {
        public Guid Id { get; set; }
        public required string Nombre { get; set; }

        // Estadísticas
        public int Goles { get; set; }
        public int TarjetasAmarillas { get; set; }
        public int TarjetasRojas { get; set; }

        // Relación
        public Guid EquipoId { get; set; }
    }
}