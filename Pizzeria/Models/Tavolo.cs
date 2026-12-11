namespace Pizzeria.Models;
public class Tavolo
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public int Posti { get; set; }
    public ICollection<Ordine> Ordini { get; set; } = new List<Ordine>();
}