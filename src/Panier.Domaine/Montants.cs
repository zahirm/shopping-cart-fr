namespace Panier.Domaine;

/// <summary>Détail des montants du panier, exprimés en centimes.</summary>
/// <param name="SousTotalCentimes">Somme des lignes.</param>
/// <param name="RabaisCentimes">Rabais sur les produits.</param>
/// <param name="ProduitsApresRabaisCentimes">Produits après rabais.</param>
/// <param name="LivraisonCentimes">Frais de livraison.</param>
/// <param name="BaseTaxableCentimes">Produits après rabais et livraison.</param>
/// <param name="TpsCentimes">TPS arrondie.</param>
/// <param name="TvqCentimes">TVQ arrondie.</param>
/// <param name="TotalCentimes">Total toutes taxes comprises.</param>
public sealed record Montants(
    long SousTotalCentimes,
    long RabaisCentimes,
    long ProduitsApresRabaisCentimes,
    long LivraisonCentimes,
    long BaseTaxableCentimes,
    long TpsCentimes,
    long TvqCentimes,
    long TotalCentimes);
