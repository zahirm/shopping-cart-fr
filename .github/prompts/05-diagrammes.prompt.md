---
agent: agent
description: "Étape 5 — Construire les diagrammes Mermaid étape par étape à partir des cas d'usage."
---
# Étape 5 — Diagrammes Mermaid, étape par étape

À partir de [02-analyse-besoin.md](../../docs/02-analyse-besoin.md),
[03-clarification.md](../../docs/03-clarification.md) et [04-cas-usage.md](../../docs/04-cas-usage.md),
crée `docs/05-diagrammes.md`. N'écris **aucun code applicatif**.

Pour chaque étape : une phrase « **Pourquoi ce diagramme ?** », le bloc ```` ```mermaid ````,
puis 2-3 phrases « **Ce qu'on y lit** » qui citent les `BES`, `CU` ou `RG` concernés.

## Étapes
1. **Contexte** (`flowchart LR`) — le client, le site du panier, l'équipe de l'Épicerie fine Zava.
2. **Cas d'usage** (`flowchart LR`) — l'acteur client relié à chaque `CU`. Les cas d'usage sont
   des **options côte à côte**, pas un flux : relier l'acteur aux `CU` par des traits sans flèche (`---`).
3. **Séquence « ajouter un produit et voir le total »** (`sequenceDiagram`) — construite en **3 versions** :
   - v1 : Client → Interface → Panier (ajout simple)
   - v2 : + application du code promo
   - v3 : + calcul de la livraison et des taxes, retour du récapitulatif
4. **Modèle du domaine** (`classDiagram`) — produit, ligne de panier, panier, code promo, récapitulatif,
   calculateur de taxes. Montants en **centimes entiers**. Ce modèle servira de plan pour l'étape 6.
5. **Cycle de vie du panier** (`stateDiagram-v2`) — vide, en cours, commande confirmée (puis retour à vide).
6. **Ordre de calcul du total** (`flowchart TD`) — sous-total → rabais → livraison → TPS/TVQ → total,
   avec l'exemple d'acceptation de `04-cas-usage.md` (66,28 $) en note.

## Règles
- Flèches uniquement pour de vrais flux. Libellés courts, en français.
- Chaque diagramme doit être **valide** : vérifie la syntaxe Mermaid (aperçu VS Code ou validateur) avant de terminer.

## Vérification
Termine par la liste des diagrammes produits et les identifiants `CU`/`RG` couverts par chacun.
