namespace Pizzeria.Models;

public class RigaOrdine
{
    public int Id { get; set; }
    public int OrdineId { get; set; }
    public int ProdottoId { get; set; }
    public int Quantita { get; set; } = 1;
    public decimal PrezzoUnitario { get; set; }
    public StatoPreparazione StatoPreparazione { get; set; }
    public string? Note { get; set; }

    public Ordine Ordine { get; set; } = null!;
    public Prodotto Prodotto { get; set; } = null!;
    public ICollection<RigaOrdineIngrediente> Extra { get; set; } = new List<RigaOrdineIngrediente>();
}