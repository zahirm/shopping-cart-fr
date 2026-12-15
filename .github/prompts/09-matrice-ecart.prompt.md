---
agent: agent
description: "Étape 9 — Produire la matrice d'écart entre le besoin d'origine et ce qui est livré."
---
# Étape 9 — Matrice d'écart

Crée `docs/07-matrice-ecart.md` qui répond à la question du client :
**« Est-ce que ce qu'on a livré correspond à ce qu'on avait demandé ? »**

Sources : [01-besoin.md](../../docs/01-besoin.md), [02-analyse-besoin.md](../../docs/02-analyse-besoin.md),
[03-clarification.md](../../docs/03-clarification.md), [04-cas-usage.md](../../docs/04-cas-usage.md),
[06-tracabilite.md](../../docs/06-tracabilite.md), le code sous `src/` et les tests sous `tests/`.

## Contenu attendu
1. **Résumé pour le client** (5 lignes max, sans jargon).
2. **Matrice** — une ligne par besoin `BES` défini dans `docs/02-analyse-besoin.md` :
   | Besoin | Statut | Preuve (CU / RG / TST) | Écart constaté | Action recommandée |
   Statuts : ✅ Couvert · 🟡 Partiel · ❌ Non livré.
3. **Contraintes** (`CTR`) **et critères de réussite** (`CRS`) de `02-analyse-besoin.md` évalués de la même façon.
   Signale les questions encore ouvertes et distingue les exclusions de la cliente des demandes non livrées.
4. **Graphique Mermaid** (`pie`) de la répartition des statuts.
5. **Prochaines étapes** : liste priorisée des écarts à combler (ex. sprint 2).

## Règles
- Un besoin est ✅ seulement s'il est implémenté **et** vérifié par au moins un test qui passe.
- Être honnête : un écart n'est pas un échec, c'est une information pour le client.
- Exécute `dotnet test` avant de conclure et cite le résultat.

## Vérification
Termine en listant les besoins ❌ et 🟡 avec une phrase d'explication chacun.
