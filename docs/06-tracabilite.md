# Traçabilité jusqu'au besoin d'origine

## 1. Comment lire ce document

Chaque ligne part d'une citation exacte du [courriel original](./01-besoin.md), reprise dans l'[analyse](./02-analyse-besoin.md), puis suit les liens effectivement déclarés vers les clarifications, cas d'usage, règles, fichiers et tests.
« Couvert » signifie qu'au moins une assertion automatisée vérifie une partie du besoin, et non que tout le besoin est réalisé, accepté par la cliente ou vérifié dans un navigateur.
Une référence de test, un bouton désactivé ou une mention de report ne constitue pas une preuve de réalisation : les liens absents, preuves partielles et décisions provisoires sont indiqués séparément.

## 2. Sources et méthode

1. Vérifier les 30 citations BES de l'[analyse](./02-analyse-besoin.md#2-exigences-fonctionnelles-bes-nn) dans le [courriel](./01-besoin.md), sans modifier celui-ci ; seuls les retours à la ligne sont neutralisés pour comparer les extraits.
2. Reprendre les décisions de la [clarification](./03-clarification.md#4-décisions-confirmées) : Q1 confirme le seuil après rabais, inclusif à 75,00 $ ; Q2 impose le courriel ; Q3 confirme le même appareil et navigateur, pendant 7 jours.
3. Distinguer ces décisions des [choix provisoires du sprint](./03-clarification.md#6-choix-provisoires-du-sprint-1) : plafond avec message, arrondis, code exact et retrait, diminution à une unité, montants nuls à vide ; Q4 à Q13 restent ouvertes.
4. Croiser les [CU et RG](./04-cas-usage.md), les attributs `Trait("Exigence", ...)` et `Trait("Test", ...)` des trois fichiers de tests, leurs assertions et les fichiers d'implémentation.
5. Exécuter `dotnet test` à la racine pour distinguer les tests présents des tests effectivement réussis.

Les identifiants BES, CTR et CRS sont définis dans l'analyse ; Q1 à Q13 dans la clarification ; CU-01 à CU-07, RG-01 à RG-17 et TST-01 à TST-35 dans les cas d'usage.
Les repères A01 à A19 sont définis uniquement pour le registre d'anomalies de ce document, sans renuméroter ces identifiants sources.

## 3. Tableau de traçabilité

Les colonnes CU et RG reprennent le [tableau BES → CU → RG existant](./04-cas-usage.md#6-traçabilité-bes--cu--rg), y compris ses incohérences signalées plus bas.
Les TST renvoient au catalogue de la section 4, qui donne leur nom exact, leur trait et le lien vers leur fichier.
Les liens vers le code sont des constats de lecture, pas des annotations de traçabilité ajoutées au code.

| Citation exacte du courriel | BES | Clarification | CU | RG déclarées | Code observé | TST pertinents et portée |
|---|---|---|---|---|---|---|
| « une page web toute simple où le client choisit ses produits, voit son panier se remplir » | BES-01 | — | CU-01 | Absente | [Page unique](../src/Panier.Web/Components/Pages/Home.razor) | TST-24, TST-25 : catalogue et remplissage sur le composant ; couverture partielle. |
| « sait exactement combien il va payer, avec le rabais, la livraison et les taxes, avant de confirmer » | BES-02 | Q1 ; Q6/Q7 provisoires | CU-04 | RG-12 | [Calculs](../src/Panier.Domaine/CalculateurMontants.cs), [affichage](../src/Panier.Web/Components/Pages/Home.razor) | TST-21, TST-22, TST-29, TST-30 : montants des scénarios ; confirmation indisponible. |
| « Il faut que ce soit beau et clair, même pour ma mère qui n'est pas à l'aise avec l'ordi. » | BES-03 | Q13 ouverte | CU-01 | Absente | [Présentation](../src/Panier.Web/Components/Pages/Home.razor.css) | Aucun test de clarté ou d'utilisabilité ; TST-24 ne le prouve pas. |
| « en arrivant sur la page, le monde devrait voir tout de suite nos produits, idéalement en petites cartes » | BES-04 | Q8/Q11 ouvertes | CU-01 | Absente | [Cartes](../src/Panier.Web/Components/Pages/Home.razor), [catalogue fictif](../src/Panier.Domaine/CatalogueDemonstration.cs) | TST-24 : produits présents au rendu initial ; catalogue non validé. |
| « avec le nom, le prix et une petite description » | BES-05 | Q8 ouverte | CU-01 | Absente | [Cartes](../src/Panier.Web/Components/Pages/Home.razor), [produit](../src/Panier.Domaine/Produit.cs) | TST-24 : noms, descriptions et deux prix affichés. |
| « Ce serait cool de pouvoir mettre une étiquette sur certains, genre « Nouveau » ou « Populaire ». » | BES-06 | Q8/Q11 ouvertes | CU-01 | Absente | [Étiquette facultative](../src/Panier.Domaine/Produit.cs), [rendu conditionnel](../src/Panier.Web/Components/Pages/Home.razor) | Aucun : le catalogue ne fournit aucune étiquette produit, donc la branche n'est pas vérifiée. |
| « Il faut un bouton pour ajouter au panier, évidemment. » | BES-07 | — | CU-02 | RG-01 | [Ajouter](../src/Panier.Domaine/Panier.cs), [bouton](../src/Panier.Web/Components/Pages/Home.razor) | TST-25 : ajout par bouton et montants actualisés. |
| « Si la personne clique deux fois sur le même sirop, je ne veux pas avoir deux lignes de sirop, juste la quantité qui monte. » | BES-08 | — | CU-02 | RG-01 | [Ajouter](../src/Panier.Domaine/Panier.cs) | TST-01, TST-25 : fusion ; TST-04 : refus d'un identifiant contradictoire. |
| « pouvoir changer les quantités (plus, moins) » | BES-09 | Diminution à une unité : choix de sprint | CU-03 | RG-02 | [Ajouter et Diminuer](../src/Panier.Domaine/Panier.cs), [contrôles](../src/Panier.Web/Components/Pages/Home.razor) | TST-05, TST-06, TST-26, TST-27 ; TST-08 : erreur sur produit absent. |
| « ou enlever un produit au complet » | BES-10 | — | CU-03 | RG-03 | [Retirer](../src/Panier.Domaine/Panier.cs), [bouton](../src/Panier.Web/Components/Pages/Home.razor) | TST-07, TST-28 : retrait de toute la ligne. |
| « pas plus de 10 du même produit par commande » | BES-11 | Q5 : message provisoire | CU-02, CU-03 | RG-02 | [Plafond](../src/Panier.Domaine/Panier.cs), [retour visible](../src/Panier.Web/Components/Pages/Home.razor) | TST-02, TST-03, TST-26 : 9, 10 et refus à 11. |
| « qu'il soit toujours à côté, qu'on n'ait pas à changer de page pour le voir » | BES-12 | Adaptation mobile à valider | CU-04 | Absente | [Même page](../src/Panier.Web/Components/Pages/Home.razor), [grille et repli sous 800 px](../src/Panier.Web/Components/Pages/Home.razor.css) | Aucun test de position ou de visibilité permanente ; TST-35 ne vérifie que la demande de focus. |
| « le sous-total, le rabais s'il y en a un, la livraison, les taxes et le total » | BES-13 | Montants à vide : choix de sprint | CU-04 | RG-04, RG-08, RG-12 | [Ligne](../src/Panier.Domaine/LignePanier.cs), [calculs](../src/Panier.Domaine/CalculateurMontants.cs), [détail](../src/Panier.Web/Components/Pages/Home.razor) | TST-21, TST-29 : détail complet ; TST-15/TST-34 : vide ; TST-23 : dépassement. |
| « En dollars à la québécoise (12,50 $, pas $12.50). » | BES-14 | — | CU-04 | RG-13 | [Dollars, culture fr-CA](../src/Panier.Web/Components/Pages/Home.razor) | TST-24, TST-29 : exemples affichés ; espaces insécables normalisés par les tests. |
| « tout le site doit être en français » | BES-15 | — | CU-01 | Absente | [Textes de la page](../src/Panier.Web/Components/Pages/Home.razor) | Aucun test global de langue ; quelques messages français sont vérifiés, pas tout le site. |
| « il faut que ça marche sur un téléphone aussi » | BES-16 | Q4 ouverte | CU-01 | Absente | [Adaptation CSS](../src/Panier.Web/Components/Pages/Home.razor.css) | Aucun test automatisé de taille d'écran ; vérifications manuelles antérieures seulement. |
| « le code ZAVA10 qui donne 10 % sur les produits (pas sur la livraison) » | BES-17 | Q7 : code exact et arrondi provisoires | CU-05 | RG-05, RG-08 | [Code](../src/Panier.Domaine/Panier.cs), [rabais](../src/Panier.Domaine/CalculateurMontants.cs) | TST-18, TST-21, TST-29 : rabais et livraison non réduite ; rattachement RG-08 incohérent entre tableaux. |
| « Un seul code à la fois. » | BES-18 | Q7 ouverte ; non-cumul provisoire | CU-05 | RG-06 | [État unique du code](../src/Panier.Domaine/Panier.cs) | TST-09, TST-32 : réapplication sans cumul. |
| « Si quelqu'un tape n'importe quoi, il faut lui dire gentiment que le code ne marche pas. » | BES-19 | Q7 : cas avec code actif bloqué | CU-05 | RG-07 | [Refus](../src/Panier.Domaine/Panier.cs), [message](../src/Panier.Web/Components/Pages/Home.razor) | TST-10, TST-31 : sans code actif ; TST-11, TST-33 : blocage signalé, pas règle métier résolue. |
| « La livraison c'est 9,95 $. » | BES-20 | — | CU-04 | RG-09 | [Livraison](../src/Panier.Domaine/CalculateurMontants.cs) | TST-16, TST-17, TST-21, TST-29, TST-30. |
| « à partir de 75 $ d'achats c'est gratuit » | BES-21 | Q1 confirmée | CU-04 | RG-09 | [Seuil inclusif](../src/Panier.Domaine/CalculateurMontants.cs) | TST-16, TST-17, TST-22, TST-30 : sous, au et au-dessus du seuil. |
| « je pense que ça devrait être calculé après le rabais » | BES-22 | Q1 confirmée | CU-04 | RG-09 | [Ordre des calculs](../src/Panier.Domaine/CalculateurMontants.cs) | TST-17, TST-30 : seuil après rabais. |
| « TPS 5 % et TVQ 9,975 % » | BES-23 | — | CU-04 | RG-11 | [Taxes](../src/Panier.Domaine/CalculateurMontants.cs) | TST-19, TST-20, TST-21, TST-22, TST-29. |
| « ça s'applique sur les produits (après le rabais) et aussi sur la livraison » | BES-24 | — | CU-04 | RG-10 | [Base taxable](../src/Panier.Domaine/CalculateurMontants.cs) | TST-21, TST-22, TST-29 : valeurs de base et taxes ; trait CU-04, pas RG-10. |
| « il veut voir les deux taxes séparément, arrondies au cent » | BES-25 | Q6 : demi-cent supérieur provisoire | CU-04 | RG-11 | [Arrondi](../src/Panier.Domaine/CalculateurMontants.cs), [TPS/TVQ séparées](../src/Panier.Web/Components/Pages/Home.razor) | TST-19, TST-20 : limites d'arrondi ; TST-29 : deux taxes affichées. |
| « il clique sur « Passer la commande » » | BES-26 | Q10 ouverte ; refus à vide provisoire | CU-06 | RG-15 | [Bouton toujours désactivé](../src/Panier.Web/Components/Pages/Home.razor) ; finalisation absente du [domaine](../src/Panier.Domaine/Panier.cs) | Aucun test de commande réussie ; TST-34 prouve l'indisponibilité, pas le besoin. |
| « on lui donne un numéro de commande » | BES-27 | Q9 ouverte | CU-06 | RG-15 | Attribution absente ; [explication visible](../src/Panier.Web/Components/Pages/Home.razor) | Aucun ; TST-34 vérifie seulement l'explication. |
| « le panier se vide » | BES-28 | Finalisation non réalisée | CU-06 | RG-15 | Vidage après commande absent du [domaine](../src/Panier.Domaine/Panier.cs) | Aucun ; TST-06/TST-28 vident par retrait, pas après commande. |
| « pouvoir fermer la page et retrouver leur panier plus tard » | BES-29 | Q3 confirmée ; report de sprint | CU-07 | RG-17 | Conservation absente ; [report affiché](../src/Panier.Web/Components/Pages/Home.razor) | Aucun test de restauration ou d'expiration ; TST-34 vérifie le report. |
| « recevoir un courriel de confirmation avec le résumé de la commande » | BES-30 | Q2 confirmée ; report de sprint | CU-06 | RG-14, RG-15 | Saisie, validation et envoi absents ; [report affiché](../src/Panier.Web/Components/Pages/Home.razor) | Aucun test de validation ou d'envoi ; TST-34 constate notamment l'absence de champ courriel. |

### Contraintes et critères de réussite

Leurs citations exactes sont conservées dans l'[analyse, section 3](./02-analyse-besoin.md#3-contraintes-critères-de-réussite-et-exclusions), vérifiées dans le courriel.
Ils ne sont pas inclus dans le dénominateur des 30 BES.

| Identifiants | Liens existants et preuves disponibles |
|---|---|
| CTR-01 | CU-06, CU-07 dans le document 04 ; TST-34 constate l'absence de champ mot de passe, sans prouver globalement l'absence de tout compte. |
| CTR-02, CTR-03 | CU-06, RG-16 ; pas de test de RG-16. L'absence de commande active n'est pas une preuve complète d'absence de demande ou de conservation de données de paiement. |
| CTR-04 | Aucun CU déclaré ; contrainte de déploiement, Q4 ouverte, pas de test dédié. |
| CRS-01 | Q12 ouverte ; aucune mesure de parcours inférieur à une minute exécutée ici. |
| CRS-02, CRS-04 | CU-04, scénarios A/B ; TST-21, TST-22, TST-29, TST-30 vérifient les exemples, sans démontrer tous les paniers possibles. |
| CRS-03 | Le présent état documente les liens et les lacunes ; aucun test automatisé dédié à ce critère. |

## 4. Catalogue des tests réellement présents

Chaque ligne correspond à une méthode portant les deux attributs requis ; les théories produisent plusieurs cas exécutés.
Les traits sont reproduits tels quels : aucune attribution RG n'est déduite d'un simple trait CU.

| TST | Trait Exigence réel | Nom exact du test et fichier |
|---|---|---|
| TST-01 | RG-01 | [Ajouter_MemeProduit_FusionneLesLignes](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-02 | RG-02 | [Ajouter_QuantiteDansLaLimite_Accepte](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-03 | RG-02 | [Ajouter_OnziemeUnite_RefuseSansModifierLaLigne](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-04 | RG-01 | [Ajouter_IdentifiantAssocieAUnAutreProduit_Refuse](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-05 | CU-03 | [Diminuer_PlusieursUnites_DiminueLaQuantite](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-06 | CU-03 | [Diminuer_UneUnite_RetireLaLigne](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-07 | RG-03 | [Retirer_ProduitPresent_RetireTouteLaLigne](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-08 | CU-03 | [RetirerOuDiminuer_ProduitAbsent_LeveUneErreur](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-09 | RG-06 | [AppliquerCode_CodeValideDeuxFois_UnSeulRabaisEstActif](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-10 | RG-07 | [AppliquerCode_CodeInvalideSansCodeActif_RefuseSansRabais](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-11 | RG-07 | [AppliquerCode_CodeInvalideAvecCodeActif_SignaleLeCasBloque](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-12 | CU-05 | [RetirerCode_CodeActif_SupprimeLeRabais](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-13 | CU-01 | [CreerProduit_PrixNegatif_Refuse](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-14 | CU-01 | [CreerProduit_IdentifiantVide_Refuse](../tests/Panier.Domaine.Tests/PanierTests.cs) |
| TST-15 | CU-04 | [CalculerMontants_PanierVide_TousLesMontantsSontNuls](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-16 | RG-09 | [CalculerMontants_SeuilSansRabais_AppliqueLaLivraison](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-17 | RG-09 | [CalculerMontants_SeuilApresRabais_AppliqueLaLivraison](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-18 | RG-05 | [CalculerMontants_DemiCentDeRabais_ArronditAuCentSuperieur](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-19 | RG-11 | [CalculerMontants_DemiCentDeTps_ArronditAuCentSuperieur](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-20 | RG-11 | [CalculerMontants_DemiCentDeTvq_ArronditAuCentSuperieur](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-21 | CU-04 | [CalculerMontants_ExempleCliente_RespecteChaqueMontant](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-22 | CU-04 | [CalculerMontants_SeuilExact_RespecteLeScenarioB](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-23 | RG-04 | [CalculerMontants_DepassementDeCapacite_LeveUneErreur](../tests/Panier.Domaine.Tests/CalculsTests.cs) |
| TST-24 | CU-01 | [Afficher_Catalogue_PresenteLesProduitsEtLesPrixQuebecois](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-25 | CU-02 | [Ajouter_DeuxFoisLeMemeProduit_FusionneEtActualiseLesMontants](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-26 | CU-02, CU-03 | [Ajouter_AutourDuMaximum_AfficheLaQuantiteOuLeRefus](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-27 | CU-03 | [Diminuer_UneOuDeuxUnites_ActualiseOuVideLePanier](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-28 | CU-03 | [Retirer_LigneComplete_VideLePanier](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-29 | CU-04 | [Afficher_ScenarioA_RespecteChaqueMontantAttendu](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-30 | CU-04 | [Afficher_SeuilDeLivraison_PresenteLeResultatDuDomaine](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-31 | CU-05 | [Appliquer_CodeInvalide_AfficheUneErreurSansRabais](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-32 | CU-05 | [RetirerCode_ApresDeuxApplicationsValides_SupprimeLeRabaisSansCumul](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-33 | CU-05 | [Appliquer_CodeInvalideAvecCodeActif_SignaleLeBlocageEtPermetLaCorrection](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-34 | CU-04, CU-06 | [Afficher_CommandeNonRealisee_LaisseLeBoutonIndisponibleEtExpliqueLesReports](../tests/Panier.Web.Tests/HomeTests.cs) |
| TST-35 | CU-04 | [AllerAuPanier_ActivationDuLien_DemandeLeFocusSurLePanier](../tests/Panier.Web.Tests/HomeTests.cs) |

TST-13 et TST-14 vérifient des validations techniques du produit ; leur rattachement à CU-01 ne suffit pas à couvrir l'ergonomie, les étiquettes, la langue ou le téléphone.
TST-34 est une preuve d'indisponibilité et de transparence sur les reports, pas un test de réussite de CU-06.
TST-35 vérifie une invocation de focus via bUnit, pas le positionnement du panier ni le transfert effectif du focus dans un navigateur.

## 5. Graphe des chaînes

Chaque ligne représente une chaîne de traçabilité, pas un flux d'exécution ; les occurrences des CU et RG sont séparées pour ne pas propager artificiellement la couverture entre besoins.
Les besoins rouges n'ont aucun test du comportement demandé ; les nœuds « RG absente » et « Test absent » sont des constats de rupture, pas des identifiants inventés.
Les TST indiqués sont une sélection probante du tableau, pas une liste exhaustive ; un test relié au CU vérifiant une règle n'acquiert pas pour autant un trait RG.

```mermaid
flowchart LR
    B01["BES-01"] --> C01["CU-01"] --> R01["RG absente"] --> T01["TST-24, TST-25 : partiel"]
    B02["BES-02"] --> C02["CU-04"] --> R02["RG-12"] --> T02["TST-21, TST-29 via CU-04"]
    B03["BES-03"] --> C03["CU-01"] --> R03["RG absente"] --> T03["Test absent"]
    B04["BES-04"] --> C04["CU-01"] --> R04["RG absente"] --> T04["TST-24"]
    B05["BES-05"] --> C05["CU-01"] --> R05["RG absente"] --> T05["TST-24"]
    B06["BES-06"] --> C06["CU-01"] --> R06["RG absente"] --> T06["Test absent"]
    B07["BES-07"] --> C07["CU-02"] --> R07["RG-01"] --> T07["TST-25 via CU-02"]
    B08["BES-08"] --> C08["CU-02"] --> R08["RG-01"] --> T08["TST-01, TST-25"]
    B09["BES-09"] --> C09["CU-03"] --> R09["RG-02"] --> T09["TST-05, TST-26, TST-27 via CU-03"]
    B10["BES-10"] --> C10["CU-03"] --> R10["RG-03"] --> T10["TST-07, TST-28"]
    B11["BES-11"] --> C11["CU-02, CU-03"] --> R11["RG-02"] --> T11["TST-02, TST-03, TST-26"]
    B12["BES-12"] --> C12["CU-04"] --> R12["RG absente"] --> T12["Test absent"]
    B13["BES-13"] --> C13["CU-04"] --> R13["RG-04, RG-08, RG-12"] --> T13["TST-21, TST-29 via CU-04"]
    B14["BES-14"] --> C14["CU-04"] --> R14["RG-13"] --> T14["TST-29 via CU-04"]
    B15["BES-15"] --> C15["CU-01"] --> R15["RG absente"] --> T15["Test global absent"]
    B16["BES-16"] --> C16["CU-01"] --> R16["RG absente"] --> T16["Test automatisé absent"]
    B17["BES-17"] --> C17["CU-05"] --> R17["RG-05 ; RG-08 incohérente"] --> T17["TST-18 ; TST-21, TST-29 via CU-04"]
    B18["BES-18"] --> C18["CU-05"] --> R18["RG-06"] --> T18["TST-09, TST-32"]
    B19["BES-19"] --> C19["CU-05"] --> R19["RG-07"] --> T19["TST-10, TST-31 ; cas actif bloqué"]
    B20["BES-20"] --> C20["CU-04"] --> R20["RG-09"] --> T20["TST-16, TST-29"]
    B21["BES-21"] --> C21["CU-04"] --> R21["RG-09"] --> T21["TST-16, TST-17, TST-30"]
    B22["BES-22"] --> C22["CU-04"] --> R22["RG-09"] --> T22["TST-17, TST-30"]
    B23["BES-23"] --> C23["CU-04"] --> R23["RG-11"] --> T23["TST-19, TST-20, TST-29"]
    B24["BES-24"] --> C24["CU-04"] --> R24["RG-10"] --> T24["TST-21, TST-29 via CU-04"]
    B25["BES-25"] --> C25["CU-04"] --> R25["RG-11"] --> T25["TST-19, TST-20, TST-29"]
    B26["BES-26"] --> C26["CU-06"] --> R26["RG-15"] --> T26["Test de réussite absent"]
    B27["BES-27"] --> C27["CU-06"] --> R27["RG-15"] --> T27["Test absent"]
    B28["BES-28"] --> C28["CU-06"] --> R28["RG-15"] --> T28["Test après commande absent"]
    B29["BES-29"] --> C29["CU-07"] --> R29["RG-17"] --> T29["Test absent"]
    B30["BES-30"] --> C30["CU-06"] --> R30["RG-14, RG-15"] --> T30["Test absent"]
    classDef sansTest fill:#fee2e2,stroke:#991b1b,color:#7f1d1d,stroke-width:3px;
    class B03,B06,B12,B15,B16,B26,B27,B28,B29,B30 sansTest;
```

## 6. Anomalies détectées

Le registre compte une anomalie par ligne, même lorsque plusieurs besoins dépendent de la même règle manquante.
Il distingue une absence de règle, une absence de test du comportement et une absence de trait direct ; ce ne sont pas trois mesures interchangeables.
Une lacune volontaire ou un report reste visible, sans devenir une exclusion du besoin initial.

| Repère | Élément | Constat et conséquence |
|---|---|---|
| A01 | CU-01 | Aucun lien RG dans le catalogue des règles, malgré ses besoins de présentation et ses tests directs CU ; cas d'usage sans règle. |
| A02 | BES-01 | Lien BES → RG absent, explicitement signalé dans le document 04 ; TST-24/TST-25 fournissent une preuve partielle via les CU. |
| A03 | BES-03 | Lien BES → RG absent ; pas de test d'utilisabilité ; validation Q13 ouverte. |
| A04 | BES-04 | Lien BES → RG absent ; affichage testé mais catalogue et priorité des cartes non validés, Q8/Q11 ouvertes. |
| A05 | BES-05 | Lien BES → RG absent ; contenu fictif testé, Q8 ouverte. |
| A06 | BES-06 | Lien BES → RG absent ; branche d'étiquette non testée, Q8/Q11 ouvertes. |
| A07 | BES-12 | Lien BES → RG absent ; pas de test de disposition. Le CSS place le panier sous les produits sur petit écran et n'assure pas sa visibilité permanente au défilement ; adaptation à valider, pas conformité établie. |
| A08 | BES-15 | Lien BES → RG absent ; aucune vérification exhaustive de la langue. |
| A09 | BES-16 | Lien BES → RG absent ; aucun test automatisé de téléphone, Q4 ouverte. Les contrôles manuels antérieurs ne sont pas des TST. |
| A10 | RG-08 | Aucun trait Exigence RG-08 ; comportement vérifié par TST-21/TST-29 via CU-04 et reconnu dans le document 04. Lien direct RG → trait absent, preuve indirecte présente. |
| A11 | RG-10 | Aucun trait Exigence RG-10 ; base taxable vérifiée par TST-21/TST-22/TST-29 via CU-04. Lien direct absent, preuve indirecte présente. |
| A12 | RG-12 | Aucun trait Exigence RG-12 ; total vérifié par TST-21/TST-22/TST-29 via CU-04. Lien direct absent, preuve indirecte présente. |
| A13 | RG-13 | Aucun trait Exigence RG-13 ; format vérifié notamment par TST-29 via CU-04. Lien direct absent, preuve indirecte présente. |
| A14 | RG-14 | Aucun test de courriel obligatoire ou de forme valide ; aucun trait RG-14. BES-30 reporté malgré Q2 confirmée. |
| A15 | RG-15 | Aucun test d'une commande acceptée, d'attribution de numéro, d'envoi ou de vidage après commande ; aucun trait RG-15. BES-26, BES-27, BES-28 et BES-30 non réalisés ; TST-34 ne prouve que le blocage. |
| A16 | RG-16 | Aucun test de non-demande et de non-conservation des données de paiement ; aucun trait RG-16. Absence de preuve, pas constat d'une collecte réelle. |
| A17 | RG-17 | Aucun test de conservation, de restauration ou de délai de 7 jours ; aucun trait RG-17. BES-29 reporté malgré Q3 confirmée. |
| A18 | BES-17 / RG-08 | Le tableau BES → CU → RG de la section 6 du document 04 rattache BES-17 à CU-05/RG-08, mais le catalogue des règles de sa section 4 ne rattache RG-08 qu'à CU-04. Le calcul existe, la chaîne documentaire est incohérente. |
| A19 | RG-07 / Q7 | La règle « aucun rabais » sur code inconnu ne définit pas le traitement d'un code déjà actif. TST-11/TST-33 prouvent le signalement du blocage, pas la résolution métier ; BES-19 reste partiellement couvert. |

### Comptages structurels

- **0 besoin sans CU** : les 30 BES ont au moins un lien déclaré.
- **1 CU sans RG** : CU-01 ; les 6 autres ont au moins une règle.
- **8 BES sans lien RG** : BES-01, BES-03, BES-04, BES-05, BES-06, BES-12, BES-15, BES-16.
- **8 RG sans trait direct** : RG-08, RG-10, RG-12, RG-13, RG-14, RG-15, RG-16, RG-17 ; parmi elles, **4 sans test du comportement** (RG-14 à RG-17) et **4 avec preuve indirecte**.
- **0 test orphelin** : les 37 occurrences de traits Exigence visent des CU ou RG définis ; les 35 identifiants TST sont définis dans le document 04, uniques dans les attributs et tous présents dans le code.
- **10 BES sans test du comportement demandé** : BES-03, BES-06, BES-12, BES-15, BES-16, BES-26, BES-27, BES-28, BES-29, BES-30. Ils ne sont pas recomptés comme dix anomalies supplémentaires : leurs lacunes figurent déjà dans le registre.

Les Q4 à Q13 ouvertes et les choix provisoires sont des réserves de validation, pas des décisions cliente implicites ni des anomalies supplémentaires ajoutées au total.
La section 7 du document 04 décrit l'interface comme non réalisée à ce stade ; sa section 8 précise explicitement l'état ultérieur, ce qui évite de traiter cet historique comme une contradiction actuelle.

## 7. Vérifications exécutées et limites

Exécution du **15 décembre 2026**, commande `dotnet test` à la racine, code de sortie **0** :

| Ensemble | Méthodes TST | Cas réussis | Cas échoués | Cas ignorés |
|---|---:|---:|---:|---:|
| Domaine : TST-01 à TST-23 | 23 | 41 | 0 | 0 |
| Interface bUnit : TST-24 à TST-35 | 12 | 26 | 0 | 0 |
| **Total** | **35** | **67** | **0** | **0** |

- **Exécutés ici** : lecture des sources et assertions, contrôle des citations et des traits, compilation et exécution des deux projets de tests par `dotnet test`.
- **Échoués ici** : aucun cas de test.
- **Non exécutés ici** : parcours navigateur, mesure de la minute, tests sur téléphone physique, revue cliente et audit complet d'accessibilité ; aucune réussite n'est revendiquée pour eux.
- Les [vérifications navigateur antérieures](./04-cas-usage.md#résultats-de-vérification--15-décembre-2026), dont les tailles d'écran, sont des résultats consignés dans le dépôt, pas une nouvelle exécution dans cette étape.
- Aucun code, test ou document source n'est modifié par cette étape ; seul ce document est créé.

**Résumé chiffré : 30 besoins, 20 couverts par au moins un test (éventuellement partiellement), 10 sans test du comportement demandé, 19 anomalies recensées ; 67 cas réussis, 0 échoué, 0 ignoré.**
