namespace TAREA4.Models;

public class Raza
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Peso { get; set; }
    public string? Tamaño { get; set; }
    public string? EsperanzaVida { get; set; }
    public string? Origen { get; set; }
    public string? Caracteristicas { get; set; }
    public string? Imagen { get; set; } // Nombre del archivo de imagen
}

public class ListaRazas
{
    public List<Raza> Razas { get; set; }
    public int PaginaActual { get; set; }
    public int TotalPaginas { get; set; }
    public int TotalRazas { get; set; }

    public ListaRazas()
    {
        Razas = new List<Raza>();
    }
}