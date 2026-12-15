---
agent: agent
description: "Étape 6 — Implémenter le domaine et vérifier les règles avec xUnit."
---
# Étape 6 — Domaine et tests

Lis [02-analyse-besoin.md](../../docs/02-analyse-besoin.md), [03-clarification.md](../../docs/03-clarification.md),
[04-cas-usage.md](../../docs/04-cas-usage.md) et [05-diagrammes.md](../../docs/05-diagrammes.md).
Vérifie que les projets de l'étape 1 existent.

## Périmètre du sprint 1
Le report de la conservation du panier après fermeture et du courriel de confirmation est un choix
de livraison, pas une exclusion de la cliente. Repère les `BES` correspondants dans l'analyse.
Ne réalise pas ces deux demandes. Si un `CU` les regroupe avec d'autres actions, reporte uniquement
les parties concernées. Préserve les exigences d'origine pour la matrice d'écart.

## Réalisation
1. Pour chaque `CU` retenu, relève les `RG` applicables et vérifie les décisions confirmées.
   Si une limite, une formule ou un arrondi nécessaire reste ambigu, retourne à la clarification.
2. Dans `tests/Panier.Domaine.Tests`, écris les tests xUnit des comportements publics.
   Déduis les résultats attendus des sources, jamais de l'implémentation. Pour chaque seuil,
   teste les valeurs juste en dessous, au seuil et juste au-dessus, ainsi que les erreurs pertinentes.
3. Dans `src/Panier.Domaine`, implémente ces comportements en t'appuyant sur le modèle de classes.
   Centralise les calculs et validations dans le domaine. Prépare des données fictives en mémoire
   qui permettent de rejouer à l'identique l'exemple de la cliente.
4. Ajoute un test d'acceptation qui compare chaque montant intermédiaire et le total au scénario de l'étape 4.

## Vérification
Exécute `dotnet test` et présente les résultats avec les liens `TST` → `RG` ou `CU`.
Indique séparément les demandes reportées et les règles encore bloquées.
