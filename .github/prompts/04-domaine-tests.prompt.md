---
agent: agent
description: "Étape 4 — Implémenter le domaine du panier et ses tests xUnit reliés aux règles RG."
---
# Étape 4 — Domaine du panier + tests

Implémente la logique métier dans `src/Panier.Domaine` en suivant :
- les règles de [02-cas-usage.md](../../docs/02-cas-usage.md) (`RG-nn`) ;
- le modèle de classes de [03-diagrammes.md](../../docs/03-diagrammes.md) (étape 4).

## Périmètre (sprint 1)
- **Inclus** : les besoins de catalogue, ajout, modification des quantités, code promo, livraison, taxes,
  récapitulatif et confirmation de commande.
- **Hors sprint** : le panier conservé après fermeture de la page et le courriel de confirmation.
  **Ne pas les implémenter** ; ils seront relevés dans la matrice d'écart.
  Retrouve leurs identifiants `BES` dans [02-cas-usage.md](../../docs/02-cas-usage.md).

## À faire
1. Types du domaine (`record` pour les valeurs), montants en **centimes entiers**.
2. Un catalogue en mémoire de 8 produits cohérents avec l'histoire, incluant *Sirop d'érable ambré* (1 850 ¢)
   et *Fromage cendré du terroir* (1 600 ¢), certains marqués « Nouveau » ou « Populaire ».
3. Le panier : ajouter, augmenter, diminuer, retirer, appliquer / retirer un code promo, calculer le récapitulatif.
4. Erreurs explicites : quantité hors limites, produit inconnu, code promo invalide.
5. Confirmation : produit un numéro de commande lisible (ex. `ZAVA-2026-0001`) et vide le panier.

## Tests (`tests/Panier.Domaine.Tests`)
- Chaque méthode de test porte `[Trait("Exigence", "RG-nn")]` (ou `CU-nn`) **et** `[Trait("Test", "TST-nn")]`.
- Pour chaque règle : cas nominal, limites (`[Theory]`, ex. 1 / 10 / 11 unités, 74,99 $ / 75,00 $) et cas d'échec.
- Un test d'acceptation qui reproduit **exactement** l'exemple d'acceptation de `02-cas-usage.md` : total **66,28 $**.

## Vérification
- `dotnet test` : tous les tests passent.
- Termine par un tableau `TST-nn` → nom du test → `RG`/`CU` couverts.
