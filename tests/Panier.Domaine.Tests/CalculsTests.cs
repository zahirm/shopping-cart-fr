using Panier.Domaine;

namespace Tests.Domaine;

public class CalculsTests
{
    private static Panier.Domaine.Panier PanierAvecProduit(long prix)
    {
        var panier = new Panier.Domaine.Panier();
        panier.Ajouter(new Produit("p", "Produit", prix, "Description"));
        return panier;
    }

    [Fact]
    [Trait("Exigence", "CU-04")]
    [Trait("Test", "TST-15")]
    public void CalculerMontants_PanierVide_TousLesMontantsSontNuls()
    {
        var panier = new Panier.Domaine.Panier();
        panier.AppliquerCode("ZAVA10");
        Assert.Equal(new Montants(0, 0, 0, 0, 0, 0, 0, 0), panier.CalculerMontants());
    }

    [Theory]
    [InlineData(7499, 995)]
    [InlineData(7500, 0)]
    [InlineData(7501, 0)]
    [Trait("Exigence", "RG-09")]
    [Trait("Test", "TST-16")]
    public void CalculerMontants_SeuilSansRabais_AppliqueLaLivraison(long prix, long livraison)
    {
        var montants = PanierAvecProduit(prix).CalculerMontants();
        Assert.Equal(livraison, montants.LivraisonCentimes);
    }

    [Theory]
    [InlineData(8332, 7499, 995)]
    [InlineData(8333, 7500, 0)]
    [InlineData(8334, 7501, 0)]
    [Trait("Exigence", "RG-09")]
    [Trait("Test", "TST-17")]
    public void CalculerMontants_SeuilApresRabais_AppliqueLaLivraison(long prix, long produits, long livraison)
    {
        var panier = PanierAvecProduit(prix);
        panier.AppliquerCode("ZAVA10");
        var montants = panier.CalculerMontants();
        Assert.Equal(produits, montants.ProduitsApresRabaisCentimes);
        Assert.Equal(livraison, montants.LivraisonCentimes);
    }

    [Theory]
    [InlineData(4, 0)]
    [InlineData(5, 1)]
    [InlineData(6, 1)]
    [Trait("Exigence", "RG-05")]
    [Trait("Test", "TST-18")]
    public void CalculerMontants_DemiCentDeRabais_ArronditAuCentSuperieur(long prix, long rabais)
    {
        var panier = PanierAvecProduit(prix);
        panier.AppliquerCode("ZAVA10");
        var montants = panier.CalculerMontants();
        Assert.Equal(rabais, montants.RabaisCentimes);
        Assert.Equal(995, montants.LivraisonCentimes);
    }

    [Theory]
    [InlineData(14, 50)]
    [InlineData(15, 51)]
    [InlineData(16, 51)]
    [Trait("Exigence", "RG-11")]
    [Trait("Test", "TST-19")]
    public void CalculerMontants_DemiCentDeTps_ArronditAuCentSuperieur(long prix, long tps)
    {
        Assert.Equal(tps, PanierAvecProduit(prix).CalculerMontants().TpsCentimes);
    }

    [Theory]
    [InlineData(1004, 199)]
    [InlineData(1005, 200)]
    [InlineData(1006, 200)]
    [Trait("Exigence", "RG-11")]
    [Trait("Test", "TST-20")]
    public void CalculerMontants_DemiCentDeTvq_ArronditAuCentSuperieur(long prix, long tvq)
    {
        Assert.Equal(tvq, PanierAvecProduit(prix).CalculerMontants().TvqCentimes);
    }

    [Fact]
    [Trait("Exigence", "CU-04")]
    [Trait("Test", "TST-21")]
    public void CalculerMontants_ExempleCliente_RespecteChaqueMontant()
    {
        var panier = new Panier.Domaine.Panier();
        Produit sirop = CatalogueDemonstration.Produits[0];
        Produit fromage = CatalogueDemonstration.Produits[1];
        panier.Ajouter(sirop);
        panier.Ajouter(sirop);
        panier.Ajouter(fromage);
        panier.AppliquerCode("ZAVA10");
        Assert.Equal(3700, panier.Lignes.Single(ligne => ligne.Produit == sirop).MontantCentimes);
        Assert.Equal(1600, panier.Lignes.Single(ligne => ligne.Produit == fromage).MontantCentimes);
        Assert.Equal(new Montants(5300, 530, 4770, 995, 5765, 288, 575, 6628), panier.CalculerMontants());
    }

    [Fact]
    [Trait("Exigence", "CU-04")]
    [Trait("Test", "TST-22")]
    public void CalculerMontants_SeuilExact_RespecteLeScenarioB()
    {
        Assert.Equal(new Montants(7500, 0, 7500, 0, 7500, 375, 748, 8623),
            PanierAvecProduit(7500).CalculerMontants());
    }

    [Fact]
    [Trait("Exigence", "RG-04")]
    [Trait("Test", "TST-23")]
    public void CalculerMontants_DepassementDeCapacite_LeveUneErreur()
    {
        var panier = PanierAvecProduit(long.MaxValue);
        panier.Ajouter(new Produit("p", "Produit", long.MaxValue, "Description"));
        Assert.Throws<OverflowException>(() => panier.CalculerMontants());
    }
}
