using System.Collections.ObjectModel;

namespace Panier.Domaine;

/// <summary>Panier et règles de gestion de ses produits et montants.</summary>
public sealed class Panier
{
    private readonly List<LignePanier> lignes = [];
    private readonly ReadOnlyCollection<LignePanier> lignesLecture;
    private bool codeActif;

    /// <summary>Crée un panier vide.</summary>
    public Panier() => lignesLecture = lignes.AsReadOnly();

    /// <summary>Lignes du panier, accessibles en lecture seule.</summary>
    public IReadOnlyList<LignePanier> Lignes => lignesLecture;

    /// <summary>Indique si le code promotionnel est actif.</summary>
    public bool CodePromoActif => codeActif;

    /// <summary>Ajoute une unité du produit ou augmente sa ligne.</summary>
    /// <param name="produit">Produit à ajouter.</param>
    /// <exception cref="ArgumentNullException">Le produit est nul.</exception>
    /// <exception cref="ArgumentException">L'identifiant correspond à un produit différent.</exception>
    /// <exception cref="InvalidOperationException">Le maximum de 10 unités est atteint.</exception>
    public void Ajouter(Produit produit)
    {
        ArgumentNullException.ThrowIfNull(produit);
        int index = lignes.FindIndex(ligne => ligne.Produit.Identifiant == produit.Identifiant);
        if (index < 0)
        {
            lignes.Add(new LignePanier(produit, 1));
            return;
        }

        LignePanier ligne = lignes[index];
        if (ligne.Produit != produit)
            throw new ArgumentException("Cet identifiant désigne déjà un autre produit.", nameof(produit));
        if (ligne.Quantite == 10)
            throw new InvalidOperationException("Maximum de 10 par produit.");
        lignes[index] = new LignePanier(ligne.Produit, ligne.Quantite + 1);
    }

    /// <summary>Diminue une ligne ; à une unité, la ligne est retirée.</summary>
    /// <param name="identifiant">Identifiant du produit.</param>
    /// <exception cref="ArgumentException">L'identifiant est vide.</exception>
    /// <exception cref="KeyNotFoundException">Le produit est absent.</exception>
    public void Diminuer(string identifiant)
    {
        int index = TrouverIndex(identifiant);
        LignePanier ligne = lignes[index];
        if (ligne.Quantite == 1)
            lignes.RemoveAt(index);
        else
            lignes[index] = new LignePanier(ligne.Produit, ligne.Quantite - 1);
    }

    /// <summary>Retire toutes les unités d'un produit.</summary>
    /// <param name="identifiant">Identifiant du produit.</param>
    /// <exception cref="ArgumentException">L'identifiant est vide.</exception>
    /// <exception cref="KeyNotFoundException">Le produit est absent.</exception>
    public void Retirer(string identifiant) => lignes.RemoveAt(TrouverIndex(identifiant));

    /// <summary>Applique le code promotionnel exact.</summary>
    /// <param name="code">Code saisi.</param>
    /// <exception cref="ArgumentException">Le code est invalide et aucun code n'est actif.</exception>
    /// <exception cref="InvalidOperationException">Le traitement d'un code invalide avec un code actif reste à préciser.</exception>
    public void AppliquerCode(string? code)
    {
        if (code == "ZAVA10")
        {
            codeActif = true;
            return;
        }

        if (codeActif)
            throw new InvalidOperationException("Code invalide : le traitement avec un code actif reste à préciser.");
        throw new ArgumentException("Ce code ne fonctionne pas.", nameof(code));
    }

    /// <summary>Retire le code promotionnel actif.</summary>
    public void RetirerCode() => codeActif = false;

    /// <summary>Calcule le détail des montants selon les choix provisoires du sprint.</summary>
    /// <returns>Montants en centimes.</returns>
    /// <exception cref="OverflowException">Un montant dépasse la capacité de stockage.</exception>
    public Montants CalculerMontants() => CalculateurMontants.Calculer(lignes, codeActif);

    private int TrouverIndex(string identifiant)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifiant);
        int index = lignes.FindIndex(ligne => ligne.Produit.Identifiant == identifiant.Trim());
        return index >= 0 ? index : throw new KeyNotFoundException("Ce produit n'est pas dans le panier.");
    }
}
