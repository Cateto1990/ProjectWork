using Microsoft.EntityFrameworkCore;
using Pizzeria.Models;
 
namespace Pizzeria.Data;
 
public partial class PizzaDbContext : DbContext
{
    public PizzaDbContext(DbContextOptions<PizzaDbContext> options)
        : base(options)
    {
    }
 
    public virtual DbSet<Tavolo> Tavoli { get; set; }
 
    public virtual DbSet<Prodotto> Prodotti { get; set; }
 
    public virtual DbSet<Ingrediente> Ingredienti { get; set; }
 
    public virtual DbSet<Ordine> Ordini { get; set; }
 
    public virtual DbSet<RigaOrdine> RigheOrdine { get; set; }
 
    public virtual DbSet<RigaOrdineIngrediente> RigheOrdineIngredienti { get; set; }
 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ingrediente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ingredie__3214EC072D8E413A");
 
            entity.ToTable("Ingrediente");
 
            entity.HasIndex(e => e.Nome, "UQ__Ingredie__7D8FE3B2FC32653D").IsUnique();
 
            entity.Property(e => e.Attivo).HasDefaultValue(true);
            entity.Property(e => e.CostoAggiunta).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });
 
        modelBuilder.Entity<Ordine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ordine__3214EC078C6437F0");
 
            entity.ToTable("Ordine");
 
            entity.HasIndex(e => e.TavoloId, "UX_Ordine_TavoloAperto")
                .IsUnique()
                .HasFilter("([Stato]='Aperto')");
 
            entity.Property(e => e.DataOra).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.MetodoPagamento)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Stato)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue(StatoOrdine.Aperto);
            entity.Property(e => e.Totale).HasColumnType("decimal(10, 2)");
 
            entity.HasOne(d => d.Tavolo).WithMany(p => p.Ordini)
                .HasForeignKey(d => d.TavoloId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ordine_Tavolo");
        });
 
        modelBuilder.Entity<Prodotto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Prodotto__3214EC07C6C4FE41");
 
            entity.ToTable("Prodotto");
 
            entity.HasIndex(e => e.Nome, "UQ__Prodotto__7D8FE3B223CA7D36").IsUnique();
 
            entity.Property(e => e.Attivo).HasDefaultValue(true);
            entity.Property(e => e.Descrizione)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Prezzo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Tipo)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsUnicode(false);
        });
 
        modelBuilder.Entity<RigaOrdine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RigaOrdi__3214EC07646EF3C5");
 
            entity.ToTable("RigaOrdine");
 
            entity.Property(e => e.Note)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.PrezzoUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Quantita).HasDefaultValue(1);
            entity.Property(e => e.StatoPreparazione)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue(StatoPreparazione.InAttesa);
 
            entity.HasOne(d => d.Ordine).WithMany(p => p.Righe)
                .HasForeignKey(d => d.OrdineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RigaOrdine_Ordine");
 
            entity.HasOne(d => d.Prodotto).WithMany(p => p.RigheOrdine)
                .HasForeignKey(d => d.ProdottoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RigaOrdine_Prodotto");
        });
 
        modelBuilder.Entity<RigaOrdineIngrediente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RigaOrdi__3214EC07189A0018");
 
            entity.ToTable("RigaOrdineIngrediente");
 
            entity.Property(e => e.PrezzoApplicato).HasColumnType("decimal(10, 2)");
 
            entity.HasOne(d => d.Ingrediente).WithMany(p => p.RigheExtra)
                .HasForeignKey(d => d.IngredienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RigaOrdineIngrediente_Ingrediente");
 
            entity.HasOne(d => d.RigaOrdine).WithMany(p => p.Extra)
                .HasForeignKey(d => d.RigaOrdineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RigaOrdineIngrediente_Riga");
        });
 
        modelBuilder.Entity<Tavolo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tavolo__3214EC0721E8F2A2");
 
            entity.ToTable("Tavolo");
 
            entity.HasIndex(e => e.Numero, "UQ__Tavolo__7E532BC639D67BDB").IsUnique();
        });
 
        OnModelCreatingPartial(modelBuilder);
    }
 
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}