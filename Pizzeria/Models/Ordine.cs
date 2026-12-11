namespace Pizzeria.Models;
public class Ordine
{
    public int Id { get; set; }
    public int TavoloId { get; set; }
    public DateTime DataOra { get; set; }
    public StatoOrdine Stato { get; set; }
    public decimal Totale { get; set; }
    public MetodoPagamento? MetodoPagamento { get; set; }
    public DateTime? DataPagamento { get; set; }

    public Tavolo Tavolo { get; set; } = null!;
    public ICollection<RigaOrdine> Righe { get; set; } = new List<RigaOrdine>();
}