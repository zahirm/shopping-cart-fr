---
agent: agent
description: "Étape 5 — Construire l'interface Blazor du panier (simple, belle, intuitive) et ses tests bUnit."
---
# Étape 5 — Interface du panier (Blazor)

Construis l'interface dans `src/Panier.Web` en utilisant **uniquement** le domaine de `src/Panier.Domaine`
(aucun calcul de prix ou de taxe dans les composants). Respecte les normes d'interface de
[copilot-instructions.md](../copilot-instructions.md).

## Écran attendu (une seule page)
- **En-tête** : nom « Les Délices Boréals », slogan court, bandeau en dégradé indigo → cyan.
- **Catalogue** (`BES-01`) : grille de cartes arrondies — nom, description, prix, étiquette pilule
  « Nouveau » / « Populaire », bouton « Ajouter » (`BES-02`).
- **Panneau panier** toujours visible (à droite sur grand écran, en bas sur téléphone) :
  - lignes avec boutons − / + et « Retirer » (`BES-03`), bouton + désactivé à 10 unités ;
  - champ code promo avec message de succès ou d'erreur clair (`BES-04`) ;
  - récapitulatif : sous-total, rabais, livraison (« Gratuite » si applicable), TPS, TVQ, **total** (`BES-05` à `BES-07`) ;
  - indice « Plus que X $ pour la livraison gratuite » ;
  - bouton « Passer la commande » → message de confirmation avec le numéro de commande (`BES-08`).
- État vide accueillant (« Votre panier est vide ») quand il n'y a rien.

## Contraintes
- Culture `fr-CA` pour l'affichage des montants (`12,50 $`).
- CSS isolé (`*.razor.css`), aucune bibliothèque UI externe ni CDN.
- Accessible : `aria-label` sur les boutons-icônes, focus visible, contraste suffisant.
- `BES-09` et `BES-10` restent **hors sprint** : ne pas les implémenter.

## Tests (`tests/Panier.Web.Tests`, bUnit)
- Traits `[Trait("Exigence", "CU-nn")]` et `[Trait("Test", "TST-nn")]` (continuer la numérotation de l'étape 4).
- Couvrir : rendu du catalogue, ajout au panier, limite de quantité, code promo invalide, confirmation de commande.

## Vérification
- `dotnet test` : tous les tests passent.
- `dotnet run --project src/Panier.Web`, ouvre la page et rejoue l'exemple de l'annexe : le total affiché doit être **66,28 $**.
