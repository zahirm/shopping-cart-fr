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
1. **Contexte** (`flowchart LR`) — représente le système et les acteurs identifiés dans l'analyse et les cas d'usage.
2. **Cas d'usage** (`flowchart LR`) — relie chaque acteur à ses `CU` par des traits sans flèche (`---`).
3. **Séquence** (`sequenceDiagram`) — pars du scénario d'acceptation. Montre au moins trois versions
   cumulatives, en ajoutant une interaction à la fois jusqu'au résultat attendu.
4. **Modèle du domaine** (`classDiagram`) — déduis les objets, responsabilités et relations des `CU` et `RG`.
   Distingue les propositions de conception des exigences. Ce modèle guidera l'étape 6.
5. **Cycle de vie** (`stateDiagram-v2`) — déduis les états et transitions des préconditions et résultats des `CU`.
6. **Calcul** (`flowchart TD`) — illustre l'ordre établi par les règles et reprends les montants du scénario
   d'acceptation. Signale les décisions manquantes sans inventer de transition ni de formule.

## Règles
- Flèches uniquement pour de vrais flux. Libellés courts, en français.
- Chaque diagramme doit être **valide** : vérifie la syntaxe Mermaid (aperçu VS Code ou validateur) avant de terminer.

## Vérification
Termine par la liste des diagrammes produits et les identifiants `CU`/`RG` couverts par chacun.
