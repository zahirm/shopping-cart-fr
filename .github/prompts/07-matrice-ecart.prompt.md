---
agent: agent
description: "Étape 7 — Produire la matrice d'écart entre le besoin d'origine et ce qui est livré."
---
# Étape 7 — Matrice d'écart

Crée `docs/05-matrice-ecart.md` qui répond à la question du client :
**« Est-ce que ce qu'on a livré correspond à ce qu'on avait demandé ? »**

Sources : [01-besoin.md](../../docs/01-besoin.md), [02-cas-usage.md](../../docs/02-cas-usage.md),
[04-tracabilite.md](../../docs/04-tracabilite.md), le code sous `src/` et les tests sous `tests/`.

## Contenu attendu
1. **Résumé pour le client** (5 lignes max, sans jargon).
2. **Matrice** — une ligne par besoin `BES` défini dans `docs/02-cas-usage.md` :
   | Besoin | Statut | Preuve (CU / RG / TST) | Écart constaté | Action recommandée |
   Statuts : ✅ Couvert · 🟡 Partiel · ❌ Non livré.
3. **Contraintes** (`CTR`) **et critères de réussite** (`CRS`) de `02-cas-usage.md` évalués de la même façon.
4. **Graphique Mermaid** (`pie`) de la répartition des statuts.
5. **Prochaines étapes** : liste priorisée des écarts à combler (ex. sprint 2).

## Règles
- Un besoin est ✅ seulement s'il est implémenté **et** vérifié par au moins un test qui passe.
- Être honnête : un écart n'est pas un échec, c'est une information pour le client.
- Exécute `dotnet test` avant de conclure et cite le résultat.

## Vérification
Termine en listant les besoins ❌ et 🟡 avec une phrase d'explication chacun.
