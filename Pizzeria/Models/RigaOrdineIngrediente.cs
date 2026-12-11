namespace Pizzeria.Models;
public class RigaOrdineIngrediente
{
    public int Id { get; set; }
    public int RigaOrdineId { get; set; }
    public int IngredienteId { get; set; }
    public decimal PrezzoApplicato { get; set; }

    public RigaOrdine RigaOrdine { get; set; } = null!;
    public Ingrediente Ingrediente { get; set; } = null!;
}