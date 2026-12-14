---
agent: agent
description: "Étape 6 — Documenter la traçabilité BES → CU → RG → TST jusqu'au besoin d'origine."
---
# Étape 6 — Traçabilité jusqu'au besoin d'origine

Crée `docs/04-tracabilite.md` en te basant **sur ce qui existe réellement** dans le dépôt :
- les besoins de [01-besoin.md](../../docs/01-besoin.md) ;
- les cas d'usage et règles de [02-cas-usage.md](../../docs/02-cas-usage.md) ;
- les tests sous `tests/` (recherche les attributs `[Trait("Exigence", …)]` et `[Trait("Test", …)]`).

N'écris **aucun code** et ne modifie pas les tests.

## Contenu attendu
1. **Comment lire ce document** (3 phrases).
2. **Tableau de traçabilité** : `BES` → `CU` → `RG` → `TST` (nom du test + lien vers le fichier).
3. **Graphe Mermaid** (`flowchart LR`) montrant la chaîne pour chaque besoin.
   Mettre en évidence (style différent) les besoins sans aucun test.
4. **Anomalies détectées** :
   - besoins sans cas d'usage, cas d'usage sans règle, règles sans test ;
   - tests orphelins (trait vers un identifiant inexistant).

## Règles
- Ne rien supposer : si un lien n'existe pas dans le code ou les documents, il est **absent**.
- Exécute `dotnet test` et indique le nombre de tests réussis / échoués.

## Vérification
Termine par un résumé chiffré : nb de besoins, nb couverts par au moins un test, nb d'anomalies.
