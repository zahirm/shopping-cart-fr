---
agent: agent
description: "Étape 7 — Construire l'interface Blazor à partir des scénarios et la tester avec bUnit."
---
# Étape 7 — Interface Blazor et tests

Lis [02-analyse-besoin.md](../../docs/02-analyse-besoin.md), [03-clarification.md](../../docs/03-clarification.md)
et [04-cas-usage.md](../../docs/04-cas-usage.md). Inspecte `src/Panier.Domaine` et ses tests.
Reprends le [périmètre du sprint 1](06-domaine-tests.prompt.md#périmètre-du-sprint-1) sans exécuter ce prompt.

1. Associe chaque `CU` retenu aux actions, informations affichées et états de l'interface.
   Déduis les libellés, les formats et les comportements des sources et des décisions confirmées.
   Signale tout écart avec le domaine au lieu de le contourner.
2. Construis dans `src/Panier.Web` une interface simple et intuitive conforme aux
   [normes visuelles et d'accessibilité](../copilot-instructions.md). Adapte la disposition aux appareils
   visés. Rends les actions principales faciles à repérer et les erreurs faciles à corriger.
3. Utilise les données, résultats et validations du domaine. Ne recopie ni calcul, ni seuil, ni valeur
   d'exemple dans les composants. Ne présente pas une action reportée comme disponible.
4. Dans `tests/Panier.Web.Tests`, teste avec bUnit les interactions et leurs effets visibles, y compris
   les limites et les erreurs prévues par les scénarios. Relie chaque test à son `CU` et poursuis
   la numérotation des `TST` du domaine sans doublon.

## Vérification
Exécute `dotnet test`, puis `dotnet run --project src/Panier.Web`. Dans le navigateur, rejoue le scénario
d'acceptation de l'étape 4 et compare chaque montant affiché à la valeur attendue. Vérifie les formats
d'écran demandés et la navigation au clavier. Indique les résultats et les vérifications non réalisées.
