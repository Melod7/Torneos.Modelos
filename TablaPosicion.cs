namespace Torneos.Modelos;

public class TablaPosicion
{
    public Guid EquipoId { get; set; }
    public int PartidosJugados { get; set; }
    public int Puntos { get; set; }
    public int GolesFavor { get; set; }
    public int GolesContra { get; set; }

    public int Diferencia => GolesFavor - GolesContra;
}