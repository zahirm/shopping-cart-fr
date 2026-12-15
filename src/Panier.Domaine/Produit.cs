namespace Panier.Domaine;

/// <summary>Produit du catalogue, identifié indépendamment de son nom.</summary>
public sealed record Produit
{
    /// <summary>Crée un produit de démonstration ou de catalogue.</summary>
    /// <param name="identifiant">Identifiant unique du produit.</param>
    /// <param name="nom">Nom du produit.</param>
    /// <param name="prixCentimes">Prix unitaire en centimes.</param>
    /// <param name="description">Description du produit.</param>
    /// <param name="etiquette">Étiquette facultative.</param>
    /// <exception cref="ArgumentException">Un champ obligatoire est vide.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Le prix est négatif.</exception>
    public Produit(string identifiant, string nom, long prixCentimes, string description, string? etiquette = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifiant);
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentOutOfRangeException.ThrowIfNegative(prixCentimes);
        Identifiant = identifiant.Trim();
        Nom = nom.Trim();
        PrixCentimes = prixCentimes;
        Description = description.Trim();
        Etiquette = string.IsNullOrWhiteSpace(etiquette) ? null : etiquette.Trim();
    }

    /// <summary>Identifiant unique.</summary>
    public string Identifiant { get; }
    /// <summary>Nom affiché.</summary>
    public string Nom { get; }
    /// <summary>Prix unitaire en centimes.</summary>
    public long PrixCentimes { get; }
    /// <summary>Description affichée.</summary>
    public string Description { get; }
    /// <summary>Étiquette facultative.</summary>
    public string? Etiquette { get; }
}
