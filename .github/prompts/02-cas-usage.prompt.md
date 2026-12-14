---
agent: agent
description: "Étape 2 — Extraire les cas d'usage (CU) et règles de gestion (RG) du document de besoin."
---
# Étape 2 — Du besoin aux cas d'usage

Lis attentivement [01-besoin.md](../../docs/01-besoin.md) et crée `docs/02-cas-usage.md`.
C'est une étape **d'analyse** : n'écris **aucun code**.

## Contenu attendu
1. **Introduction** (3-4 phrases) : à quoi sert ce document et comment il se relie au besoin.
2. **Acteurs** : le client, l'équipe de l'Épicerie fine Zava, et tout système externe mentionné.
3. **Cas d'usage** `CU-01`, `CU-02`, … — un par intention du client. Pour chacun :
   - Objectif, acteur, besoins liés (`BES-nn`)
   - Préconditions
   - Scénario nominal (étapes numérotées)
   - Scénarios alternatifs / d'erreur
   - Postconditions
4. **Règles de gestion** `RG-01`, `RG-02`, … dans un tableau : ID, règle (avec la valeur chiffrée exacte),
   `CU` lié, `BES` d'origine. Une règle = une valeur ou un calcul vérifiable par un test
   (ex. : quantité max 10, rabais 10 %, seuil 75 $, TPS 5 %, TVQ 9,975 %, arrondi au cent, ordre de calcul).
5. **Exemple d'acceptation** : reprendre l'exemple de l'annexe du besoin comme scénario de référence.
6. **Questions ouvertes** : ambiguïtés détectées dans le besoin (sans inventer de réponse).

## Règles
- Couvrir **tous** les besoins `BES-01` à `BES-10`, même ceux qui pourraient ne pas être livrés.
- Ne pas inventer de besoin absent du document ; signaler plutôt une question ouverte.
- Langage simple, phrases courtes.

## Vérification
Termine par un tableau de contrôle `BES` → `CU` montrant qu'aucun besoin n'est orphelin.
