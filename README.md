# Panier « Épicerie fine Zava » — Démo GitHub Copilot de A à Z

Une démo guidée pour montrer à des équipes qui apprennent **GitHub Copilot** comment passer
d'un **document de besoin** à une **matrice d'écart**, une étape à la fois, en passant par les cas d'usage,
les diagrammes Mermaid, le code, les tests et la traçabilité.

L'application finale est un panier d'achat Blazor (.NET 8) simple et visuel, qui s'exécute en local.

## L'idée

Au départ, le dépôt ne contient que :

- le **besoin du client** : [docs/01-besoin.md](docs/01-besoin.md) ;
- les **instructions Copilot** : [.github/copilot-instructions.md](.github/copilot-instructions.md) ;
- **un prompt par étape** : [.github/prompts/](.github/prompts/).

Tout le reste est produit en direct par Copilot, prompt par prompt, devant le client.

## Prérequis

- SDK .NET 8 (`dotnet --list-sdks` affiche un `8.0.x`).
- Visual Studio Code avec **GitHub Copilot Chat** et **C# Dev Kit**.
- Ouvrir le dossier racine du dépôt (`code .`).

## Animer la démo

Pour chaque étape :

1. Ouvrez une **nouvelle session de chat** (bouton **+** dans la vue Chat).
   → Copilot part d'un contexte vierge : il ne connaît que ce qui est écrit dans le dépôt.
2. Tapez le nom du prompt, par exemple `/01-fondations`, puis **Entrée**.
   → Copilot lit le prompt, les instructions et les fichiers des étapes précédentes.
3. Relisez le résultat avec le client, puis faites un commit.
   → L'historique Git montre ce que chaque prompt a construit.

| Étape | Prompt                 | Ce qu'on montre au client                                   |
|-------|------------------------|-------------------------------------------------------------|
| 1     | `/01-fondations`       | La solution .NET 8 vide, prête à recevoir le code           |
| 2     | `/02-cas-usage`        | Les notes en vrac devenues besoins, cas d'usage et règles   |
| 3     | `/03-diagrammes`       | Les diagrammes Mermaid, construits étape par étape          |
| 4     | `/04-domaine-tests`    | La logique du panier et les tests reliés aux règles          |
| 5     | `/05-interface-blazor` | L'interface du panier, belle et intuitive                    |
| 6     | `/06-tracabilite`      | Le fil de chaque besoin jusqu'à ses tests                    |
| 7     | `/07-matrice-ecart`    | Ce qui est livré, partiel ou manquant par rapport au besoin |

> **À savoir :**
> - Le besoin est volontairement un courriel écrit en vrac, sans sections ni numéros, comme un vrai message
>   de cliente. Le prompt `/02-cas-usage` montre comment Copilot en extrait les besoins (`BES`), contraintes,
>   critères de réussite, cas d'usage et règles.
> - Le courriel contient deux demandes (panier conservé, courriel de confirmation) que le sprint 1 ne livre pas
>   volontairement. La matrice d'écart doit les faire ressortir : c'est le moment fort de la démo.

## Exécuter localement (après l'étape 1)

```powershell
dotnet build
dotnet test
dotnet run --project src/Panier.Web
```
