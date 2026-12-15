---
agent: agent
description: "Étape 4 — Décrire les cas d'usage et les règles à partir des besoins et des décisions."
---
# Étape 4 — Cas d'usage et règles de gestion

Lis [02-analyse-besoin.md](../../docs/02-analyse-besoin.md) et [03-clarification.md](../../docs/03-clarification.md).
Vérifie les citations dans [01-besoin.md](../../docs/01-besoin.md). Crée uniquement `docs/04-cas-usage.md`.

1. Identifie les acteurs. Pour chaque intention, rédige un `CU-nn` : objectif, acteur, `BES` liés,
   préconditions, scénario nominal numéroté, variantes, erreurs et résultat attendu.
2. Présente les règles vérifiables dans un tableau : `RG-nn`, règle précise, `CU`, `BES` et source
   (citation ou décision confirmée). Explique l'ordre des calculs et les limites connues.
3. Transforme le calcul de la cliente en scénario d'acceptation « Étant donné / Quand / Alors »,
   avec les montants intermédiaires et le total attendu.
4. Termine par un tableau `BES` → `CU` → `RG`. Inclus les demandes même si leur livraison est reportée.
   Signale les liens manquants au lieu de les inventer.

Réutilise les identifiants de l'analyse sans les renuméroter. Pour chaque question ouverte,
indique le scénario ou la règle en attente sans présenter une hypothèse comme une décision.
