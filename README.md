# Panier de A à Z — Démo GitHub Copilot

Une démo guidée pour montrer à des équipes qui apprennent **GitHub Copilot** comment passer
d'un **document de besoin** à une **matrice d'écart**, une étape à la fois, en passant par les cas d'usage,
les diagrammes Mermaid, le code, les tests et la traçabilité.

L'application finale est un panier d'achat Blazor (.NET 8) simple et visuel, qui s'exécute en local.

## L'idée

Au départ, le dépôt ne contient que :

- le **besoin du client** : [docs/01-besoin.md](docs/01-besoin.md) ;
- les **conventions de travail** : [.github/copilot-instructions.md](.github/copilot-instructions.md) ;
- **un prompt par étape** : [.github/prompts/](.github/prompts/).

Commencez par comparer les conventions et le courriel : les premières expliquent **comment travailler**,
le second décrit **ce que veut la cliente**. Chaque prompt définit la tâche du moment.

## Prérequis

- SDK .NET 8 (`dotnet --list-sdks` affiche un `8.0.x`).
- Visual Studio Code avec **GitHub Copilot Chat** et **C# Dev Kit**.
- Ouvrir le dossier racine du dépôt (`code .`).

## Animer la démo

Pour chaque étape :

1. Ouvrez une **nouvelle session de chat** (bouton **+** dans la vue Chat).
   → Les décisions doivent être consignées dans le dépôt pour être reprises dans la session suivante.
2. Tapez le nom du prompt, par exemple `/01-fondations`, puis **Entrée**.
   → Copilot lit le prompt, les instructions et les fichiers des étapes précédentes.
3. Relisez le résultat avec le client, puis faites un commit.
   → L'historique Git montre ce que chaque prompt a construit.

| Étape | Prompt                 | Ce qu'on montre au client                                   |
|-------|------------------------|-------------------------------------------------------------|
| 1     | `/01-fondations`       | La solution .NET 8 vide, prête à recevoir le code           |
| 2     | `/02-analyse-besoin`   | Les exigences reliées aux phrases du courriel              |
| 3     | `/03-clarification`    | Les questions à poser et les décisions de la cliente       |
| 4     | `/04-cas-usage`        | Les scénarios et les règles vérifiables                    |
| 5     | `/05-diagrammes`       | Les diagrammes Mermaid, construits étape par étape          |
| 6     | `/06-domaine-tests`    | La logique du panier et les tests reliés aux règles          |
| 7     | `/07-interface-blazor` | L'interface du panier, belle et intuitive                    |
| 8     | `/08-tracabilite`      | Le fil de chaque besoin jusqu'à ses tests                    |
| 9     | `/09-matrice-ecart`    | Ce qui est livré, partiel ou manquant par rapport au besoin |

> **À savoir :**
> - À l'étape 2, affichez le courriel et l'analyse côte à côte. À l'étape 3, jouez le rôle de la cliente :
>   répondez aux questions ou reportez une décision. Vérifiez que Copilot a consigné vos réponses avant
>   d'ouvrir la nouvelle session de l'étape 4.
> - À l'étape 6, présentez les deux reports du [périmètre du sprint](.github/prompts/06-domaine-tests.prompt.md#périmètre-du-sprint-1).
>   À l'étape 9, vérifiez qu'ils ressortent dans la matrice sans avoir été retirés de l'analyse.

## Exécuter localement (après l'étape 1)

```powershell
dotnet build
dotnet test
dotnet run --project src/Panier.Web
```

### Interface du sprint 1 (étape 7)

Le catalogue fictif, les quantités, le code promo et les montants sont utilisables sur la même page.
La finalisation reste indisponible : le domaine ne fournit pas encore de commande ni de numéro.
La conservation du panier et le courriel sont reportés, sans être retirés du besoin initial.

1. Lancez l'application avec la commande ci-dessus et ouvrez l'adresse indiquée dans le terminal.
2. Ajoutez les produits, ajustez les quantités et appliquez le code du scénario A.
3. Consultez les [liens CU → interface → tests et les résultats de vérification](docs/04-cas-usage.md#8-interface-du-sprint-1--étape-7).
