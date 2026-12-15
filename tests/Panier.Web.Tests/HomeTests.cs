using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Panier.Domaine;
using Panier.Web.Components.Pages;
using PanierMetier = Panier.Domaine.Panier;

namespace Tests.Web;

/// <summary>Vérifie les interactions visibles du panier du sprint 1.</summary>
public class HomeTests : BunitContext
{
    private readonly PanierMetier panier = new();

    /// <summary>Prépare un panier isolé pour chaque test d'interface.</summary>
    public HomeTests()
    {
        Services.AddLogging();
        Services.AddSingleton(panier);
    }

    [Fact]
    [Trait("Exigence", "CU-01")]
    [Trait("Test", "TST-24")]
    public void Afficher_Catalogue_PresenteLesProduitsEtLesPrixQuebecois()
    {
        var page = Render<Home>();
        Assert.Equal(2, page.FindAll("[data-produit]").Count);
        foreach (Produit produit in CatalogueDemonstration.Produits)
        {
            string carte = page.Find($"[data-produit='{produit.Identifiant}']").TextContent;
            Assert.Contains(produit.Nom, carte);
            Assert.Contains(produit.Description, carte);
        }
        Assert.Contains("18,50 $", Texte(page.Find("[data-produit='sirop']")));
        Assert.Contains("16,00 $", Texte(page.Find("[data-produit='fromage']")));
        Assert.Contains("Catalogue fictif", page.Markup);
    }

    [Fact]
    [Trait("Exigence", "CU-02")]
    [Trait("Test", "TST-25")]
    public void Ajouter_DeuxFoisLeMemeProduit_FusionneEtActualiseLesMontants()
    {
        var page = Render<Home>();
        AjouterSirop(page);
        AjouterSirop(page);
        Assert.Single(page.FindAll("[data-ligne]"));
        Assert.Equal("2", page.Find("[data-quantite]").TextContent);
        Assert.Equal("37,00 $", Texte(page.Find("[data-montant-ligne]")));
        AssertMontant(page, "sous-total", "37,00 $");
        AssertMontant(page, "total", "53,98 $");
    }

    [Theory]
    [InlineData(9, false)]
    [InlineData(10, false)]
    [InlineData(11, false)]
    [InlineData(11, true)]
    [Trait("Exigence", "CU-02")]
    [Trait("Exigence", "CU-03")]
    [Trait("Test", "TST-26")]
    public void Ajouter_AutourDuMaximum_AfficheLaQuantiteOuLeRefus(int tentatives, bool boutonPlus)
    {
        var page = Render<Home>();
        AjouterSirop(page);
        for (int i = 1; i < tentatives; i++)
        {
            if (boutonPlus)
                page.Find("[aria-label^='Augmenter']").Click();
            else
                AjouterSirop(page);
        }
        Assert.Equal(tentatives == 9 ? "9" : "10", page.Find("[data-quantite]").TextContent);
        AssertMontant(page, "sous-total", tentatives == 9 ? "166,50 $" : "185,00 $");
        Assert.Equal(tentatives > 10, page.Find(".retour").TextContent.Contains("Maximum de 10 par produit."));
    }

    [Theory]
    [InlineData(2, "1", "18,50 $", "32,71 $")]
    [InlineData(1, null, "0,00 $", "0,00 $")]
    [Trait("Exigence", "CU-03")]
    [Trait("Test", "TST-27")]
    public void Diminuer_UneOuDeuxUnites_ActualiseOuVideLePanier(
        int quantite, string? reste, string sousTotal, string total)
    {
        var page = Render<Home>();
        for (int i = 0; i < quantite; i++)
            AjouterSirop(page);
        page.Find("[aria-label^='Diminuer']").Click();
        if (reste is null)
        {
            Assert.Empty(page.FindAll("[data-ligne]"));
            Assert.Contains("Votre panier est vide", page.Markup);
        }
        else
            Assert.Equal(reste, page.Find("[data-quantite]").TextContent);
        AssertMontant(page, "sous-total", sousTotal);
        AssertMontant(page, "total", total);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [Trait("Exigence", "CU-03")]
    [Trait("Test", "TST-28")]
    public void Retirer_LigneComplete_VideLePanier(int quantite)
    {
        var page = Render<Home>();
        for (int i = 0; i < quantite; i++)
            AjouterSirop(page);
        page.Find("[aria-label^='Retirer du panier']").Click();
        Assert.Empty(page.FindAll("[data-ligne]"));
        AssertMontant(page, "total", "0,00 $");
    }

    [Fact]
    [Trait("Exigence", "CU-04")]
    [Trait("Test", "TST-29")]
    public void Afficher_ScenarioA_RespecteChaqueMontantAttendu()
    {
        var page = Render<Home>();
        AjouterSirop(page);
        AjouterSirop(page);
        page.Find("[data-produit='fromage'] button").Click();
        Appliquer(page, "ZAVA10");
        Assert.Equal("37,00 $", Texte(page.Find("[data-ligne='sirop'] [data-montant-ligne]")));
        Assert.Equal("16,00 $", Texte(page.Find("[data-ligne='fromage'] [data-montant-ligne]")));
        AssertMontant(page, "sous-total", "53,00 $");
        AssertMontant(page, "rabais", "5,30 $");
        AssertMontant(page, "produits", "47,70 $");
        AssertMontant(page, "livraison", "9,95 $");
        AssertMontant(page, "base", "57,65 $");
        AssertMontant(page, "tps", "2,88 $");
        AssertMontant(page, "tvq", "5,75 $");
        AssertMontant(page, "total", "66,28 $");
        Assert.Contains("Code accepté", page.Find("#retour-code").TextContent);
    }

    [Theory]
    [InlineData(7499, false, "9,95 $", false)]
    [InlineData(7500, false, "0,00 $", true)]
    [InlineData(7501, false, "0,00 $", true)]
    [InlineData(8332, true, "9,95 $", false)]
    [InlineData(8333, true, "0,00 $", true)]
    [InlineData(8334, true, "0,00 $", true)]
    [Trait("Exigence", "CU-04")]
    [Trait("Test", "TST-30")]
    public void Afficher_SeuilDeLivraison_PresenteLeResultatDuDomaine(
        long prix, bool codeActif, string livraison, bool gratuite)
    {
        panier.Ajouter(new Produit("limite", "Produit limite", prix, "Donnée de test."));
        var page = Render<Home>();
        if (codeActif)
            Appliquer(page, "ZAVA10");
        Assert.StartsWith(livraison, Texte(page.Find("[data-montant='livraison']")).Trim());
        Assert.Equal(gratuite, page.FindAll(".gratuite").Count == 1);
        if (prix == 7500)
        {
            AssertMontant(page, "base", "75,00 $");
            AssertMontant(page, "tps", "3,75 $");
            AssertMontant(page, "tvq", "7,48 $");
            AssertMontant(page, "total", "86,23 $");
        }
    }

    [Theory]
    [InlineData("inconnu")]
    [InlineData("zava10")]
    [InlineData(" ZAVA10")]
    [InlineData("ZAVA10 ")]
    [InlineData("")]
    [Trait("Exigence", "CU-05")]
    [Trait("Test", "TST-31")]
    public void Appliquer_CodeInvalide_AfficheUneErreurSansRabais(string code)
    {
        var page = Render<Home>();
        AjouterSirop(page);
        Appliquer(page, code);
        Assert.Contains("Ce code ne fonctionne pas.", page.Find("#retour-code.erreur").TextContent);
        Assert.Equal("true", page.Find("#code-promo").GetAttribute("aria-invalid"));
        Assert.Contains("retour-code", page.Find("#code-promo").GetAttribute("aria-describedby"));
        Assert.Empty(page.FindAll("[data-montant='rabais']"));
        AssertMontant(page, "total", "32,71 $");
    }

    [Fact]
    [Trait("Exigence", "CU-05")]
    [Trait("Test", "TST-32")]
    public void RetirerCode_ApresDeuxApplicationsValides_SupprimeLeRabaisSansCumul()
    {
        var page = Render<Home>();
        AjouterSirop(page);
        Appliquer(page, "ZAVA10");
        Appliquer(page, "ZAVA10");
        AssertMontant(page, "rabais", "1,85 $");
        AssertMontant(page, "total", "30,58 $");
        Assert.Contains("Code accepté", page.Find("#retour-code.succes").TextContent);
        page.Find(".retirer-code").Click();
        Assert.Empty(page.FindAll("[data-montant='rabais']"));
        Assert.Contains("Code retiré", page.Find("#retour-code").TextContent);
        Assert.Equal("", page.Find("#code-promo").GetAttribute("value"));
        AssertMontant(page, "total", "32,71 $");
    }

    [Fact]
    [Trait("Exigence", "CU-05")]
    [Trait("Test", "TST-33")]
    public void Appliquer_CodeInvalideAvecCodeActif_SignaleLeBlocageEtPermetLaCorrection()
    {
        var page = Render<Home>();
        AjouterSirop(page);
        Appliquer(page, "ZAVA10");
        Appliquer(page, "invalide");
        Assert.Contains("reste à préciser", page.Find("#retour-code.erreur").TextContent);
        Assert.Contains("Retirez le code actif", page.Find("#retour-code").TextContent);
        page.Find(".retirer-code").Click();
        Appliquer(page, "ZAVA10");
        Assert.Contains("Code accepté", page.Find("#retour-code.succes").TextContent);
        AssertMontant(page, "rabais", "1,85 $");
    }

    [Fact]
    [Trait("Exigence", "CU-04")]
    [Trait("Exigence", "CU-06")]
    [Trait("Test", "TST-34")]
    public void Afficher_CommandeNonRealisee_LaisseLeBoutonIndisponibleEtExpliqueLesReports()
    {
        var page = Render<Home>();
        Assert.Contains("Votre panier est vide", page.Markup);
        Assert.All(page.FindAll("[data-montant]"), montant => Assert.Equal("0,00 $", Texte(montant)));
        Assert.True(page.Find(".commander").HasAttribute("disabled"));
        AjouterSirop(page);
        Assert.True(page.Find(".commander").HasAttribute("disabled"));
        Assert.Contains("pas encore réalisés", page.Find("#etat-commande").TextContent);
        Assert.Contains("n'est pas conservé", page.Markup);
        Assert.Contains("courriel de confirmation sont reportés", page.Markup);
        Assert.Empty(page.FindAll("input[type='email'], input[type='password']"));
    }

    [Fact]
    [Trait("Exigence", "CU-04")]
    [Trait("Test", "TST-35")]
    public void AllerAuPanier_ActivationDuLien_DemandeLeFocusSurLePanier()
    {
        var page = Render<Home>();
        page.Find(".lien-panier").Click();
        JSInterop.VerifyFocusAsyncInvoke();
    }

    private static void AjouterSirop(IRenderedComponent<Home> page) =>
        page.Find("[data-produit='sirop'] button").Click();

    private static void Appliquer(IRenderedComponent<Home> page, string code)
    {
        page.Find("#code-promo").Change(code);
        page.Find("form").Submit();
    }

    private static string Texte(IElement element) =>
        element.TextContent.Replace('\u00a0', ' ').Replace('\u202f', ' ').Trim();

    private static void AssertMontant(IRenderedComponent<Home> page, string nom, string attendu) =>
        Assert.Equal(attendu, Texte(page.Find($"[data-montant='{nom}']")));
}
