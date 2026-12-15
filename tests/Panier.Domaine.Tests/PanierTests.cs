using Panier.Domaine;

namespace Tests.Domaine;

public class PanierTests
{
    private static Produit Produit(long prix = 100) => new("p1", "Produit", prix, "Description");

    [Fact]
    [Trait("Exigence", "RG-01")]
    [Trait("Test", "TST-01")]
    public void Ajouter_MemeProduit_FusionneLesLignes()
    {
        var panier = new Panier.Domaine.Panier();
        panier.Ajouter(Produit());
        panier.Ajouter(Produit());

        LignePanier ligne = Assert.Single(panier.Lignes);
        Assert.Equal(2, ligne.Quantite);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(10)]
    [Trait("Exigence", "RG-02")]
    [Trait("Test", "TST-02")]
    public void Ajouter_QuantiteDansLaLimite_Accepte(int quantite)
    {
        var panier = new Panier.Domaine.Panier();
        for (int i = 0; i < quantite; i++)
            panier.Ajouter(Produit());

        Assert.Equal(quantite, Assert.Single(panier.Lignes).Quantite);
    }

    [Fact]
    [Trait("Exigence", "RG-02")]
    [Trait("Test", "TST-03")]
    public void Ajouter_OnziemeUnite_RefuseSansModifierLaLigne()
    {
        var panier = new Panier.Domaine.Panier();
        for (int i = 0; i < 10; i++)
            panier.Ajouter(Produit());

        var erreur = Assert.Throws<InvalidOperationException>(() => panier.Ajouter(Produit()));
        Assert.Equal("Maximum de 10 par produit.", erreur.Message);
        Assert.Equal(10, Assert.Single(panier.Lignes).Quantite);
    }

    [Fact]
    [Trait("Exigence", "RG-01")]
    [Trait("Test", "TST-04")]
    public void Ajouter_IdentifiantAssocieAUnAutreProduit_Refuse()
    {
        var panier = new Panier.Domaine.Panier();
        panier.Ajouter(Produit());
        Assert.Throws<ArgumentException>(() => panier.Ajouter(Produit(200)));
        Assert.Equal(100, Assert.Single(panier.Lignes).Produit.PrixCentimes);
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(10, 9)]
    [Trait("Exigence", "CU-03")]
    [Trait("Test", "TST-05")]
    public void Diminuer_PlusieursUnites_DiminueLaQuantite(int depart, int attendu)
    {
        var panier = new Panier.Domaine.Panier();
        for (int i = 0; i < depart; i++)
            panier.Ajouter(Produit());
        panier.Diminuer("p1");
        Assert.Equal(attendu, Assert.Single(panier.Lignes).Quantite);
    }

    [Fact]
    [Trait("Exigence", "CU-03")]
    [Trait("Test", "TST-06")]
    public void Diminuer_UneUnite_RetireLaLigne()
    {
        var panier = new Panier.Domaine.Panier();
        panier.Ajouter(Produit());
        panier.Diminuer("p1");
        Assert.Empty(panier.Lignes);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [Trait("Exigence", "RG-03")]
    [Trait("Test", "TST-07")]
    public void Retirer_ProduitPresent_RetireTouteLaLigne(int quantite)
    {
        var panier = new Panier.Domaine.Panier();
        for (int i = 0; i < quantite; i++)
            panier.Ajouter(Produit());
        panier.Retirer("p1");
        Assert.Empty(panier.Lignes);
    }

    [Fact]
    [Trait("Exigence", "CU-03")]
    [Trait("Test", "TST-08")]
    public void RetirerOuDiminuer_ProduitAbsent_LeveUneErreur()
    {
        var panier = new Panier.Domaine.Panier();
        Assert.Throws<KeyNotFoundException>(() => panier.Retirer("absent"));
        Assert.Throws<KeyNotFoundException>(() => panier.Diminuer("absent"));
    }

    [Fact]
    [Trait("Exigence", "RG-06")]
    [Trait("Test", "TST-09")]
    public void AppliquerCode_CodeValideDeuxFois_UnSeulRabaisEstActif()
    {
        var panier = new Panier.Domaine.Panier();
        panier.Ajouter(Produit(1000));
        panier.AppliquerCode("ZAVA10");
        panier.AppliquerCode("ZAVA10");
        Assert.True(panier.CodePromoActif);
        Assert.Equal(100, panier.CalculerMontants().RabaisCentimes);
    }

    [Theory]
    [InlineData("zava10")]
    [InlineData(" ZAVA10")]
    [InlineData("ZAVA10 ")]
    [InlineData("")]
    [InlineData(null)]
    [Trait("Exigence", "RG-07")]
    [Trait("Test", "TST-10")]
    public void AppliquerCode_CodeInvalideSansCodeActif_RefuseSansRabais(string? code)
    {
        var panier = new Panier.Domaine.Panier();
        panier.Ajouter(Produit());
        var erreur = Assert.Throws<ArgumentException>(() => panier.AppliquerCode(code));
        Assert.Contains("Ce code ne fonctionne pas.", erreur.Message);
        Assert.False(panier.CodePromoActif);
        Assert.Equal(0, panier.CalculerMontants().RabaisCentimes);
    }

    [Fact]
    [Trait("Exigence", "RG-07")]
    [Trait("Test", "TST-11")]
    public void AppliquerCode_CodeInvalideAvecCodeActif_SignaleLeCasBloque()
    {
        var panier = new Panier.Domaine.Panier();
        panier.AppliquerCode("ZAVA10");
        var erreur = Assert.Throws<InvalidOperationException>(() => panier.AppliquerCode("invalide"));
        Assert.Contains("reste à préciser", erreur.Message);
    }

    [Fact]
    [Trait("Exigence", "CU-05")]
    [Trait("Test", "TST-12")]
    public void RetirerCode_CodeActif_SupprimeLeRabais()
    {
        var panier = new Panier.Domaine.Panier();
        panier.Ajouter(Produit(1000));
        panier.AppliquerCode("ZAVA10");
        panier.RetirerCode();
        Assert.False(panier.CodePromoActif);
        Assert.Equal(0, panier.CalculerMontants().RabaisCentimes);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(long.MinValue)]
    [Trait("Exigence", "CU-01")]
    [Trait("Test", "TST-13")]
    public void CreerProduit_PrixNegatif_Refuse(long prix)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Produit(prix));
    }

    [Fact]
    [Trait("Exigence", "CU-01")]
    [Trait("Test", "TST-14")]
    public void CreerProduit_IdentifiantVide_Refuse()
    {
        Assert.Throws<ArgumentException>(() => new Produit(" ", "Produit", 0, "Description"));
    }
}
