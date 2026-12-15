---
agent: agent
description: "Étape 2 — Structurer le besoin brut du client (BES), puis en extraire les cas d'usage (CU) et règles de gestion (RG)."
---
# Étape 2 — Du besoin brut aux cas d'usage

Lis attentivement [01-besoin.md](../../docs/01-besoin.md). La section 3 est écrite **telle que la cliente l'a dite** :
des notes en vrac, sans numéros. Ton travail est de la transformer en une structure claire et traçable,
dans un nouveau fichier `docs/02-cas-usage.md`.
C'est une étape **d'analyse** : n'écris **aucun code** et **ne modifie pas** `docs/01-besoin.md`.

## Contenu attendu
1. **Introduction** (3-4 phrases) : à quoi sert ce document et comment il se relie au besoin.
2. **Besoins structurés** `BES-01`, `BES-02`, … — un tableau : ID, titre court, description reformulée,
   **citation exacte** de la phrase d'origine dans les notes de la cliente.
   - Un besoin = une attente distincte. Séparer les idées mélangées dans une même phrase.
   - Inclure **toutes** les attentes, même celles évoquées « en passant ».
3. **Acteurs** : le client, l'équipe de l'Épicerie fine Zava, et tout système externe mentionné.
4. **Cas d'usage** `CU-01`, `CU-02`, … — un par intention du client. Pour chacun :
   - Objectif, acteur, besoins liés (`BES-nn`)
   - Préconditions
   - Scénario nominal (étapes numérotées)
   - Scénarios alternatifs / d'erreur
   - Postconditions
5. **Règles de gestion** `RG-01`, `RG-02`, … dans un tableau : ID, règle (avec la valeur chiffrée exacte),
   `CU` lié, `BES` d'origine. Une règle = une valeur ou un calcul vérifiable par un test
   (ex. : quantité max, pourcentage de rabais, seuil de livraison, taux de taxe, arrondi, ordre de calcul).
6. **Exemple d'acceptation** : reprendre l'exemple de l'annexe du besoin comme scénario de référence.
7. **Questions ouvertes** : ambiguïtés ou formulations floues détectées dans les notes (sans inventer de réponse).

## Règles
- Ne pas inventer de besoin absent des notes ; signaler plutôt une question ouverte.
- Chaque `BES` doit pouvoir être retrouvé mot pour mot dans `docs/01-besoin.md` grâce à sa citation.
- Langage simple, phrases courtes.

## Vérification
Termine par un tableau de contrôle `BES` → `CU` montrant qu'aucun besoin n'est orphelin.
