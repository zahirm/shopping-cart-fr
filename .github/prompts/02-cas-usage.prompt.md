---
agent: agent
description: "Étape 2 — Structurer le besoin brut du client (BES), puis en extraire les cas d'usage (CU) et règles de gestion (RG)."
---
# Étape 2 — Du besoin brut aux cas d'usage

Lis attentivement [01-besoin.md](../../docs/01-besoin.md). C'est un courriel de la cliente, écrit **en vrac** :
pas de sections, pas de numéros, des idées mélangées et des détails glissés « en passant ».
Ton travail est d'en extraire une structure claire et traçable, dans un nouveau fichier `docs/02-cas-usage.md`.
C'est une étape **d'analyse** : n'écris **aucun code** et **ne modifie pas** `docs/01-besoin.md`.

## Contenu attendu
1. **Introduction** (3-4 phrases) : à quoi sert ce document et comment il se relie au besoin.
2. **Contexte** : le commerce et le problème actuel, résumés en 2-3 phrases.
3. **Besoins structurés** `BES-01`, `BES-02`, … — un tableau : ID, titre court, description reformulée,
   **citation exacte** de la phrase d'origine dans le courriel.
   - Un besoin = une attente fonctionnelle distincte. Séparer les idées mélangées dans une même phrase.
   - Inclure **toutes** les attentes, même celles évoquées « en passant ».
4. **Contraintes** `CTR-01`, … (langue, appareils, sécurité, exécution locale…), avec citation.
5. **Hors périmètre** : ce que la cliente exclut explicitement, avec citation.
6. **Critères de réussite** `CRS-01`, … : comment la cliente jugera le résultat, avec citation.
7. **Acteurs** : le client, l'équipe de l'Épicerie fine Zava, et tout système externe mentionné.
8. **Cas d'usage** `CU-01`, `CU-02`, … — un par intention du client. Pour chacun :
   - Objectif, acteur, besoins liés (`BES-nn`)
   - Préconditions
   - Scénario nominal (étapes numérotées)
   - Scénarios alternatifs / d'erreur
   - Postconditions
9. **Règles de gestion** `RG-01`, `RG-02`, … dans un tableau : ID, règle (avec la valeur chiffrée exacte),
   `CU` lié, `BES` d'origine. Une règle = une valeur ou un calcul vérifiable par un test
   (ex. : quantité max, pourcentage de rabais, seuil de livraison, taux de taxe, arrondi, ordre de calcul).
10. **Exemple d'acceptation** : l'exemple de calcul que la cliente a fait à la main, remis sous forme de
    tableau ligne par ligne (sous-total, rabais, livraison, taxes, total).
11. **Questions ouvertes** : ambiguïtés ou formulations floues détectées dans le courriel (sans inventer de réponse).

## Règles
- Ne pas inventer d'exigence absente du courriel ; signaler plutôt une question ouverte.
- Chaque élément extrait doit pouvoir être retrouvé mot pour mot dans `docs/01-besoin.md` grâce à sa citation.
- Langage simple, phrases courtes.

## Vérification
Termine par un tableau de contrôle `BES` → `CU` montrant qu'aucun besoin n'est orphelin.