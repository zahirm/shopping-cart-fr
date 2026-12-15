namespace Panier.Domaine;

/// <summary>Ligne immuable d'un panier.</summary>
public sealed record LignePanier
{
    internal LignePanier(Produit produit, int quantite)
    {
        Produit = produit;
        Quantite = quantite;
    }

    /// <summary>Produit de la ligne.</summary>
    public Produit Produit { get; }
    /// <summary>Nombre d'unités.</summary>
    public int Quantite { get; }
    /// <summary>Montant de la ligne en centimes.</summary>
    /// <exception cref="OverflowException">Le montant dépasse la capacité de stockage.</exception>
    public long MontantCentimes => checked(Produit.PrixCentimes * Quantite);
}
