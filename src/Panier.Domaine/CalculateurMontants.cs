namespace Panier.Domaine;

internal static class CalculateurMontants
{
    internal static Montants Calculer(IReadOnlyCollection<LignePanier> lignes, bool codeActif)
    {
        if (lignes.Count == 0)
            return new Montants(0, 0, 0, 0, 0, 0, 0, 0);

        long sousTotal = 0;
        foreach (LignePanier ligne in lignes)
            sousTotal = checked(sousTotal + ligne.MontantCentimes);

        long rabais = codeActif ? Arrondir(sousTotal * 0.10m) : 0;
        long produits = sousTotal - rabais;
        long livraison = produits >= 7500 ? 0 : 995;
        long baseTaxable = checked(produits + livraison);
        long tps = Arrondir(baseTaxable * 0.05m);
        long tvq = Arrondir(baseTaxable * 0.09975m);
        long total = checked(baseTaxable + tps + tvq);
        return new Montants(sousTotal, rabais, produits, livraison, baseTaxable, tps, tvq, total);
    }

    private static long Arrondir(decimal montant) =>
        checked((long)decimal.Round(montant, 0, MidpointRounding.AwayFromZero));
}
