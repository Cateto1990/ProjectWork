namespace Pizzeria.Models;
public class Prodotto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descrizione { get; set; }
    public decimal Prezzo { get; set; }
    public TipoProdotto Tipo { get; set; }
    public bool Attivo { get; set; } = true;

    public ICollection<RigaOrdine> RigheOrdine { get; set; } = new List<RigaOrdine>();
}