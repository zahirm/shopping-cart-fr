# Instructions Copilot — Démo « Panier de A à Z » (édition .NET 8)

## Contexte du projet
Ce dépôt est une **démo pédagogique** destinée à des clients qui apprennent GitHub Copilot.
Il raconte une courte histoire fictive, du **besoin d'affaires** jusqu'à la **matrice d'écart** :

1. Document de besoin (`docs/01-besoin.md`)
2. Analyse (`docs/02-analyse-besoin.md`), clarification (`docs/03-clarification.md`) et cas d'usage (`docs/04-cas-usage.md`)
3. Diagrammes Mermaid construits étape par étape (`docs/05-diagrammes.md`)
4. Code + tests qui réalisent les cas d'usage (`src/`, `tests/`)
5. Traçabilité jusqu'aux besoins d'origine (`docs/06-tracabilite.md`)
6. Matrice d'écart : ce qui est couvert, partiel ou manquant (`docs/07-matrice-ecart.md`)

L'application est une **interface de panier d'achat** simple, belle et intuitive, qui s'exécute **localement**.
Tout le contenu (code, commentaires, documentation, messages d'interface) est rédigé **en français**.

## Déroulement de la démo
Le document de besoin `docs/01-besoin.md` est la **seule source de vérité de départ**.
Chaque étape est un fichier de prompt sous `.github/prompts/`, exécuté dans **sa propre session de chat** :

| Ordre | Prompt                 | Produit                                          |
|-------|------------------------|--------------------------------------------------|
| 1     | `/01-fondations`       | Solution .NET 8, projets vides                   |
| 2     | `/02-analyse-besoin`   | `docs/02-analyse-besoin.md` (BES, CTR, CRS)      |
| 3     | `/03-clarification`    | `docs/03-clarification.md` (questions et décisions) |
| 4     | `/04-cas-usage`        | `docs/04-cas-usage.md` (CU, RG, acceptation)      |
| 5     | `/05-diagrammes`       | `docs/05-diagrammes.md` (Mermaid)                |
| 6     | `/06-domaine-tests`    | `src/Panier.Domaine` + tests xUnit               |
| 7     | `/07-interface-blazor` | `src/Panier.Web` + tests bUnit                   |
| 8     | `/08-tracabilite`      | `docs/06-tracabilite.md`                         |
| 9     | `/09-matrice-ecart`    | `docs/07-matrice-ecart.md`                       |

Chaque session repart des fichiers produits par les étapes précédentes : ne jamais supposer un contexte
qui n'est pas écrit dans le dépôt. Si une source nécessaire manque, indique l'étape à exécuter et arrête-toi.
Respecte les décisions confirmées à l'étape 3. Si une question ouverte bloque la réalisation,
demande une clarification avant de coder la règle concernée.

## Histoire fictive (référence commune)
« **Épicerie fine Zava** » est un petit commerce québécois qui veut permettre à ses clients
de composer un panier en ligne avant de passer en caisse. Toute la documentation et les données de
démonstration (produits, prix, codes promo) doivent rester cohérentes avec cette histoire.
Tous les noms sont **fictifs** : ne jamais utiliser le nom d'une vraie entreprise, d'une vraie marque,
d'un vrai produit de marque ou d'une vraie personne. Préférer des noms génériques
(ex. : « Sirop d'érable ambré », « Fromage cendré du terroir »).

## Identifiants de traçabilité (obligatoires)
| Préfixe   | Signification           | Exemple   | Où                                 |
|-----------|-------------------------|-----------|------------------------------------|
| `BES-nn`  | Besoin d'affaires       | `BES-03`  | `docs/02-analyse-besoin.md`        |
| `CTR-nn`  | Contrainte              | `CTR-02`  | `docs/02-analyse-besoin.md`        |
| `CRS-nn`  | Critère de réussite     | `CRS-01`  | `docs/02-analyse-besoin.md`        |
| `CU-nn`   | Cas d'usage             | `CU-02`   | `docs/04-cas-usage.md`             |
| `RG-nn`   | Règle de gestion        | `RG-05`   | `docs/04-cas-usage.md`             |
| `TST-nn`  | Test automatisé         | `TST-07`  | `tests/` (attribut `[Trait]`)      |

- `docs/01-besoin.md` reste **brut** (courriel de la cliente, sans sections ni identifiants) : ne jamais le restructurer.
  Les `BES` sont attribués à l'étape 2, chacun avec une citation exacte du besoin brut.
- Chaque `CU` référence au moins un `BES`. Chaque `RG` référence un `CU`.
- Chaque test porte `[Trait("Exigence", "RG-nn")]` (ou `CU-nn`) et `[Trait("Test", "TST-nn")]`.
- Ne jamais inventer un identifiant sans l'ajouter au document source correspondant.
- Les écarts volontaires (fonctionnalité non livrée) doivent apparaître dans la matrice d'écart, jamais être cachés.

## Architecture
- `src/Panier.Domaine/` — logique métier pure (aucune dépendance UI) : produits, panier, taxes, promotions.
- `src/Panier.Web/` — application **Blazor Web App** (rendu interactif côté serveur) qui consomme le domaine.
- `tests/Panier.Domaine.Tests/` — tests unitaires xUnit du domaine.
- `tests/Panier.Web.Tests/` — tests de composants avec **bUnit**.
- `docs/` — la story, les diagrammes et la traçabilité (Markdown + Mermaid).

## Normes de codage (C#)
- Cibler **.NET 8**, types référence nullables activés, espaces de noms à portée de fichier.
- Préférer les `record` pour les objets valeur ; lever des exceptions spécifiques plutôt que des valeurs sentinelles.
- **La monnaie est toujours en centimes entiers (`int`/`long`)**, jamais `double`/`float`.
- Arrondir les taxes au centime le plus proche (`MidpointRounding.AwayFromZero`), une seule fois par taxe.
- Chaque type et méthode publics ont un commentaire XML `///` (paramètres, retour, exceptions).
- Journaliser avec `Microsoft.Extensions.Logging`, jamais `Console.WriteLine`.
- Méthodes courtes (≤ 30 lignes) ; noms métier en français (`Panier`, `AjouterArticle`, `SousTotal`).

## Normes d'interface (Blazor)
- Interface simple, aérée, intuitive : une page catalogue + un panneau panier toujours visible.
- Palette : dégradé **indigo → cyan**, fond gris-bleu pâle, police **Segoe UI**, cartes arrondies avec ombre douce,
  étiquettes « pilule » colorées (ex. : *Nouveau*, *Promo*).
- CSS isolé par composant (`*.razor.css`) ; aucune bibliothèque UI externe ni CDN (tout fonctionne hors ligne).
- Accessibilité : contraste suffisant, `aria-label` sur les boutons-icônes, navigation au clavier.
- Les montants s'affichent au format canadien-français (`fr-CA`) : `12,50 $`.

## Normes de test
- xUnit sous `tests/`, fichiers nommés `<Type>Tests.cs`.
- Chaque fichier couvre : le cas nominal, au moins deux valeurs limites et un cas d'échec.
- Paramétrer les limites avec `[Theory]` / `[InlineData]` plutôt que dupliquer les cas.
- Nommage : `Methode_Scenario_ResultatAttendu`.
- Ne jamais tester une méthode privée.

## Documentation et Mermaid
- Les diagrammes sont en **Mermaid** dans les fichiers Markdown (rendus nativement par GitHub et VS Code).
- Construire les diagrammes **étape par étape** : chaque étape ajoute un seul élément et explique pourquoi.
- Utiliser des flèches uniquement pour de vrais flux ; présenter les options côte à côte, sans flèche.
- Langage simple : expliquer l'idée d'abord, puis des étapes numérotées. Éviter les inventaires denses.

## Sécurité
- Valider et normaliser toutes les entrées (quantités, codes promo) à la frontière du domaine.
- Aucune donnée de paiement réelle : la caisse est simulée. Ne jamais journaliser de données sensibles.
- Aucun secret dans le dépôt.

## Exécution locale
```powershell
dotnet build
dotnet test
dotnet run --project src/Panier.Web
```

## Normes de revue
En revue, ne commenter que la justesse, la sécurité, la traçabilité (identifiants manquants ou orphelins)
et la clarté de l'API publique. Le formatage est géré par `dotnet format`.
