---
agent: agent
description: "Étape 1 — Créer la solution .NET 8 vide (domaine, web Blazor, tests) prête pour la démo."
---
# Étape 1 — Fondations de la solution

Tu prépares le squelette technique du projet décrit dans [01-besoin.md](../../docs/01-besoin.md).
Respecte les conventions de [copilot-instructions.md](../copilot-instructions.md). N'écris **aucune logique métier** à cette étape.

## À faire
1. Créer `global.json` qui épingle le SDK .NET 8 (`8.0.400`, `rollForward: latestFeature`).
2. Créer un `.gitignore` .NET (`dotnet new gitignore`).
3. Créer la solution `Panier.sln` et les projets (tous en `net8.0`, nullables activés) :
   - `src/Panier.Domaine` — bibliothèque de classes.
   - `src/Panier.Web` — Blazor Web App, interactivité **Server**, sans pages d'exemple superflues.
   - `tests/Panier.Domaine.Tests` — xUnit, référence `Panier.Domaine`.
   - `tests/Panier.Web.Tests` — xUnit + paquet `bunit`, référence `Panier.Web`.
4. Ajouter `Panier.Web` → `Panier.Domaine` comme référence de projet.
5. Supprimer les fichiers d'exemple générés (`Class1.cs`, `UnitTest1.cs`, pages *Counter* / *Weather*).
6. Créer `.vscode/extensions.json` recommandant `github.copilot-chat` et `ms-dotnettools.csdevkit`.

## Vérification
- `dotnet build` réussit sans avertissement.
- `dotnet test` s'exécute (0 test, c'est normal).
- `dotnet run --project src/Panier.Web` démarre et affiche une page d'accueil.

Termine par un court résumé : arborescence créée et commandes de vérification exécutées.
