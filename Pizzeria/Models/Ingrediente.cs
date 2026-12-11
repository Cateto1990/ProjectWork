namespace Pizzeria.Models;
public class Ingrediente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public decimal CostoAggiunta { get; set; }
    public bool Attivo { get; set; } = true;

    public ICollection<RigaOrdineIngrediente> RigheExtra { get; set; } = new List<RigaOrdineIngrediente>();
}