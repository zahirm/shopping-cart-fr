namespace Panier.Domaine;

/// <summary>Produits fictifs reproduisant les prix de l'exemple de la cliente.</summary>
public static class CatalogueDemonstration
{
    /// <summary>Produits de l'exemple ; ce catalogue ne représente pas une liste validée.</summary>
    public static IReadOnlyList<Produit> Produits { get; } = Array.AsReadOnly(new[]
    {
        new Produit("sirop", "Sirop d'érable ambré", 1850, "Sirop d'érable de démonstration."),
        new Produit("fromage", "Fromage cendré du terroir", 1600, "Fromage de démonstration.")
    });
}
