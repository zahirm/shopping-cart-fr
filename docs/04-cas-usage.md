# Cas d'usage et règles de gestion — panier en ligne

Sources : [01-besoin.md](./01-besoin.md), [02-analyse-besoin.md](./02-analyse-besoin.md) et
[03-clarification.md](./03-clarification.md). Les identifiants `BES`, `CTR`, `CRS` et `Q` sont repris sans renumérotation.
Les citations de `BES`/`CTR` sont vérifiées dans le courriel original ; elles figurent dans le document 02.

## 1. Idée en bref

Le client parcourt les produits, remplit son panier, voit le détail exact des montants, applique au besoin un code
promo, puis passe sa commande avec son courriel. Aucun paiement n'a lieu sur le site.

## 2. Acteurs

| Acteur | Rôle |
|---|---|
| Client | Personne qui visite la page, sans compte (CTR-01). Acteur principal de tous les cas d'usage. |
| Système de courriel | Acteur secondaire : envoie la confirmation (CU-06). |
| Propriétaire | Rappelle le client pour le paiement (CTR-02). Hors du site : aucun cas d'usage dans cette version. |

## 3. Cas d'usage

### CU-01 — Consulter les produits

- **Objectif** : voir tout de suite les produits proposés.
- **Acteur** : Client. **BES** : BES-01, BES-03, BES-04, BES-05, BES-06, BES-15, BES-16.
- **Préconditions** : aucune.
- **Scénario nominal**
  1. Le client ouvre la page.
  2. Le système affiche les produits en cartes (nom, prix, description, étiquette éventuelle), en français.
  3. Le panier est affiché à côté des cartes (voir CU-04).
- **Variantes** : sur téléphone, la page s'adapte à l'écran (BES-16).
- **Erreurs** : aucune prévue.
- **Résultat attendu** : le client voit les produits sans changer de page.
- **En attente** : liste des produits (Q8) ; cartes et étiquettes obligatoires ou facultatives (Q11).

### CU-02 — Ajouter un produit au panier

- **Objectif** : mettre un produit dans le panier.
- **Acteur** : Client. **BES** : BES-07, BES-08, BES-11.
- **Préconditions** : le produit est affiché.
- **Scénario nominal**
  1. Le client clique sur « Ajouter au panier » d'une carte.
  2. Le système crée une ligne de quantité 1.
  3. Le système recalcule et affiche les montants (CU-04).
- **Variantes** : le produit est déjà dans le panier → la quantité de la ligne augmente de 1, sans seconde ligne (RG-01).
- **Erreurs** : la ligne contient déjà 10 unités → l'ajout est refusé (RG-02) ; le message est en attente (Q5).
- **Résultat attendu** : une seule ligne par produit, quantité de 1 à 10.

### CU-03 — Modifier les quantités ou retirer un produit

- **Objectif** : corriger le contenu du panier.
- **Acteur** : Client. **BES** : BES-09, BES-10, BES-11.
- **Préconditions** : le panier contient au moins une ligne.
- **Scénario nominal**
  1. Le client clique sur « plus » ou « moins » d'une ligne.
  2. Le système ajuste la quantité dans les limites de RG-02.
  3. Le système recalcule les montants.
- **Variantes** : le client clique sur « Retirer » → la ligne disparaît au complet (RG-03).
- **Erreurs** : « plus » à 10 unités → refus (RG-02, message : Q5).
- **Résultat attendu** : panier et montants à jour.
- **Limite connue** : le courriel ne dit pas ce que fait « moins » à 1 unité (retrait ou blocage) ; à clarifier, aucune hypothèse retenue.

### CU-04 — Consulter le panier et les montants

- **Objectif** : connaître le total exact avant de confirmer.
- **Acteur** : Client. **BES** : BES-02, BES-12, BES-13, BES-14, BES-20, BES-21, BES-22, BES-23, BES-24, BES-25.
- **Préconditions** : aucune (un panier vide affiche des montants à 0,00 $ — hypothèse d'affichage, à confirmer avec Q10).
- **Scénario nominal**
  1. Le système affiche en permanence le panier à côté des produits.
  2. Il affiche, dans l'ordre : sous-total, rabais éventuel, livraison, TPS, TVQ, total (RG-04 à RG-12).
  3. Tous les montants sont au format « 12,50 $ » (RG-13).
- **Variantes** : sous-total après rabais ≥ 75,00 $ → livraison affichée gratuite (RG-09).
- **Erreurs** : aucune.
- **Résultat attendu** : les montants correspondent au calcul à la main (CRS-02, CRS-04).
- **En attente** : arrondi d'une demi-valeur (Q6).

### CU-05 — Appliquer un code promo

- **Objectif** : obtenir le rabais de lancement.
- **Acteur** : Client. **BES** : BES-17, BES-18, BES-19.
- **Préconditions** : le panier contient au moins un produit (hypothèse : sans produit, le rabais vaut 0,00 $).
- **Scénario nominal**
  1. Le client saisit « ZAVA10 » et valide.
  2. Le système accepte le code et applique 10 % aux produits (RG-05).
  3. Le système recalcule les montants et affiche le rabais.
- **Variantes** : un code déjà appliqué existe → un seul code actif à la fois (RG-06) ; remplacement ou refus : Q7.
- **Erreurs** : code inconnu → message courtois « Ce code ne fonctionne pas. » ; aucun rabais (RG-07).
- **Résultat attendu** : rabais sur les produits seulement, jamais sur la livraison.
- **En attente** : insensibilité à la casse et aux espaces (« zava10 »), retrait du code, arrondi du rabais (Q7).

### CU-06 — Passer la commande

- **Objectif** : confirmer la commande sans payer en ligne.
- **Acteur** : Client ; Système de courriel. **BES** : BES-26, BES-27, BES-28, BES-30 ; **CTR** : CTR-01, CTR-02, CTR-03.
- **Préconditions** : le panier n'est pas vide (Q10 : comportement du bouton à confirmer).
- **Scénario nominal**
  1. Le client saisit son courriel.
  2. Le client clique sur « Passer la commande ».
  3. Le système valide le courriel (RG-14).
  4. Le système attribue un numéro de commande et l'affiche (RG-15).
  5. Le système envoie le courriel de confirmation avec le résumé de la commande.
  6. Le système vide le panier (RG-15).
- **Variantes** : aucune.
- **Erreurs** : courriel absent ou invalide → la commande est refusée avec un message, le panier reste intact (RG-14). Échec d'envoi du courriel : comportement non précisé, à clarifier.
- **Résultat attendu** : numéro de commande affiché, panier vide, aucune donnée de paiement demandée ni conservée (RG-16).
- **En attente** : format du numéro (Q9).

### CU-07 — Retrouver son panier

- **Objectif** : reprendre un panier après avoir fermé la page.
- **Acteur** : Client. **BES** : BES-29.
- **Préconditions** : un panier a été enregistré sur le même appareil et le même navigateur, il y a moins de 7 jours.
- **Scénario nominal**
  1. Le client rouvre la page.
  2. Le système restaure les lignes du panier et recalcule les montants.
- **Variantes** : plus de 7 jours, autre appareil ou autre navigateur → panier vide (RG-17).
- **Erreurs** : données enregistrées illisibles → panier vide, sans message technique.
- **Résultat attendu** : le client reprend là où il s'était arrêté.

## 4. Règles de gestion

| RG | Règle précise | CU | BES | Source |
|---|---|---|---|---|
| RG-01 | Un produit occupe une seule ligne du panier ; ajouter un produit déjà présent augmente sa quantité de 1. | CU-02 | BES-08 | « juste la quantité qui monte » |
| RG-02 | La quantité d'un produit est comprise entre 1 et 10 ; tout ajout au-delà de 10 est refusé. | CU-02, CU-03 | BES-11 | « pas plus de 10 du même produit par commande » |
| RG-03 | « Retirer » supprime la ligne complète quelle que soit sa quantité. | CU-03 | BES-10 | « enlever un produit au complet » |
| RG-04 | Sous-total = somme des (prix unitaire × quantité) de toutes les lignes. | CU-04 | BES-13 | « le sous-total » ; calcul de l'exemple |
| RG-05 | Le code ZAVA10 donne un rabais de 10 % du sous-total des produits ; la livraison n'est jamais rabaissée. | CU-05 | BES-17 | « 10 % sur les produits (pas sur la livraison) » |
| RG-06 | Un seul code est actif à la fois. | CU-05 | BES-18 | « Un seul code à la fois. » |
| RG-07 | Un code inconnu est refusé avec un message courtois ; aucun rabais n'est appliqué. | CU-05 | BES-19 | « lui dire gentiment que le code ne marche pas » |
| RG-08 | Produits après rabais = sous-total − rabais. | CU-04 | BES-13, BES-17 | Exemple : 53 $ − 5,30 $ = 47,70 $ |
| RG-09 | Livraison = 9,95 $, sauf si « produits après rabais » ≥ 75,00 $ : alors 0,00 $. | CU-04 | BES-20, BES-21, BES-22 | Décision confirmée Q1 (après rabais ; 75,00 $ exact gratuit) |
| RG-10 | Base taxable = produits après rabais + livraison. | CU-04 | BES-24 | « sur les produits (après le rabais) et aussi sur la livraison » |
| RG-11 | TPS = 5 % et TVQ = 9,975 % de la base taxable, chacune arrondie au cent et affichée séparément. | CU-04 | BES-23, BES-25 | « arrondies au cent » ; demi-valeur : Q6 |
| RG-12 | Total = base taxable + TPS + TVQ. | CU-04 | BES-02, BES-13 | Exemple : 57,65 + 2,88 + 5,75 = 66,28 $ |
| RG-13 | Tous les montants s'affichent au format « 12,50 $ » (virgule décimale, symbole après le montant). | CU-04 | BES-14 | « 12,50 $, pas $12.50 » |
| RG-14 | Le courriel est obligatoire et de forme valide pour passer la commande. | CU-06 | BES-30 | Décision confirmée Q2 |
| RG-15 | Une commande acceptée reçoit un numéro, déclenche la confirmation par courriel et vide le panier. | CU-06 | BES-26, BES-27, BES-28, BES-30 | « on lui donne un numéro de commande et le panier se vide » |
| RG-16 | Le site ne demande ni ne conserve aucune donnée de paiement. | CU-06 | — (CTR-02, CTR-03) | « aucun numéro de carte de crédit sur le site » |
| RG-17 | Le panier est enregistré sur l'appareil et le navigateur du client et conservé 7 jours. | CU-07 | BES-29 | Décision confirmée Q3 |

**Ordre des calculs** : sous-total (RG-04) → rabais (RG-05) → produits après rabais (RG-08) → livraison (RG-09) →
base taxable (RG-10) → TPS et TVQ (RG-11) → total (RG-12). Les montants sont manipulés en centimes entiers (choix
technique, non une exigence de la cliente).

**Limites connues (non tranchées)** : arrondi d'une demi-valeur (Q6) ; arrondi du rabais, casse du code, remplacement
d'un code et retrait (Q7) ; message au 11ᵉ ajout (Q5) ; bouton avec panier vide (Q10) ; format du numéro (Q9).

## 5. Scénarios d'acceptation

### Scénario A — Exemple de la cliente (CRS-02, CRS-04)

- **Étant donné** un panier de 2 sirops d'érable ambré à 18,50 $ et 1 fromage cendré du terroir à 16,00 $
- **Quand** le client applique le code ZAVA10
- **Alors** le système affiche :

| Ligne | Montant | Règle |
|---|---|---|
| Sirops (2 × 18,50 $) | 37,00 $ | RG-04 |
| Fromage (1 × 16,00 $) | 16,00 $ | RG-04 |
| Sous-total | 53,00 $ | RG-04 |
| Rabais ZAVA10 (10 %) | 5,30 $ | RG-05 |
| Produits après rabais | 47,70 $ | RG-08 |
| Livraison (47,70 $ < 75,00 $) | 9,95 $ | RG-09 |
| Base taxable | 57,65 $ | RG-10 |
| TPS (2,8825) | 2,88 $ | RG-11 |
| TVQ (5,75059…) | 5,75 $ | RG-11 |
| **Total** | **66,28 $** | RG-12 |

### Scénario B — Seuil exact de livraison gratuite (décision Q1)

- **Étant donné** un panier dont les produits après rabais valent exactement 75,00 $, sans code
- **Quand** le système calcule les montants
- **Alors** la livraison est 0,00 $, la base taxable est 75,00 $, la TPS est 3,75 $, la TVQ est 7,48 $
  (7,48125 arrondi) et le total est 86,23 $.

## 6. Traçabilité BES → CU → RG

| BES | CU | RG |
|---|---|---|
| BES-01 | CU-01 | **aucun lien** (exigence de présentation, pas de règle chiffrée) |
| BES-02 | CU-04 | RG-12 |
| BES-03 | CU-01 | **aucun lien** (critère subjectif, revue visuelle : Q13) |
| BES-04 | CU-01 | **aucun lien** (affichage ; liste des produits : Q8, Q11) |
| BES-05 | CU-01 | **aucun lien** (affichage ; Q8) |
| BES-06 | CU-01 | **aucun lien** (souhait, facultatif ? Q11) |
| BES-07 | CU-02 | RG-01 |
| BES-08 | CU-02 | RG-01 |
| BES-09 | CU-03 | RG-02 |
| BES-10 | CU-03 | RG-03 |
| BES-11 | CU-02, CU-03 | RG-02 |
| BES-12 | CU-04 | **aucun lien** (exigence de mise en page) |
| BES-13 | CU-04 | RG-04, RG-08, RG-12 |
| BES-14 | CU-04 | RG-13 |
| BES-15 | CU-01 | **aucun lien** (exigence transversale) |
| BES-16 | CU-01 | **aucun lien** (exigence transversale) |
| BES-17 | CU-05 | RG-05, RG-08 |
| BES-18 | CU-05 | RG-06 |
| BES-19 | CU-05 | RG-07 |
| BES-20 | CU-04 | RG-09 |
| BES-21 | CU-04 | RG-09 |
| BES-22 | CU-04 | RG-09 |
| BES-23 | CU-04 | RG-11 |
| BES-24 | CU-04 | RG-10 |
| BES-25 | CU-04 | RG-11 |
| BES-26 | CU-06 | RG-15 |
| BES-27 | CU-06 | RG-15 |
| BES-28 | CU-06 | RG-15 |
| BES-29 | CU-07 | RG-17 |
| BES-30 | CU-06 | RG-14, RG-15 |

**Contraintes** : CTR-01 → CU-06, CU-07 (aucun compte) ; CTR-02, CTR-03 → CU-06, RG-16 ; CTR-04 → aucun CU
(contrainte de déploiement, périmètre : Q4). **Exclusions** EXC-01 à EXC-03 : aucun CU, volontairement.

**Liens manquants à signaler** : BES-01, 03, 04, 05, 06, 12, 15 et 16 n'ont pas de `RG` ; ce sont des exigences
d'interface vérifiées par revue ou test d'écran, non par une règle de calcul. La livraison des demandes reportées
(BES-06, étiquettes ; BES-30 et BES-29 sans priorité indiquée) reste à confirmer.

## 7. Tests du domaine et périmètre du sprint 1

Les choix de calcul et d'interaction propres au sprint sont consignés dans la
[clarification, section 6](./03-clarification.md#6-choix-provisoires-du-sprint-1) ; ils ne sont pas
confirmés par la cliente. Les identifiants ci-dessous désignent des tests automatisés, et non une preuve
que l'interface ou le parcours complet sont réalisés.

| Tests | Exigence liée | Comportement vérifié |
|---|---|---|
| TST-01, TST-04 | RG-01 | Fusion d'un produit et refus d'un identifiant contradictoire. |
| TST-02, TST-03 | RG-02 | Quantités 9, 10 et refus de la 11ᵉ unité. |
| TST-05, TST-06, TST-08 | CU-03 | Diminution, retrait à une unité et produit absent. |
| TST-07 | RG-03 | Retrait complet de 1 ou 10 unités. |
| TST-09 | RG-06 | Une nouvelle saisie valide ne cumule pas les rabais. |
| TST-10 | RG-07 | Refus d'un code invalide sans code actif. |
| TST-11 | RG-07 | Signalement explicite du cas bloqué lorsqu'un code est déjà actif ; ne valide pas son comportement métier. |
| TST-12 | CU-05 | Retrait du code et du rabais. |
| TST-13, TST-14 | CU-01 | Refus d'un prix négatif ou d'un identifiant vide. |
| TST-15 | CU-04 | Montants nuls d'un panier vide. |
| TST-16, TST-17 | RG-09 | Livraison juste sous, au et juste au-dessus du seuil, avec ou sans rabais. |
| TST-18 | RG-05 | Arrondi du rabais autour d'un demi-cent. |
| TST-19, TST-20 | RG-11 | Arrondi de chaque taxe autour d'un demi-cent. |
| TST-21 | CU-04 | Exemple A : lignes et tous les montants intermédiaires et total. |
| TST-22 | CU-04 | Exemple B : montants au seuil exact. |
| TST-23 | RG-04 | Signalement d'un dépassement de capacité. |

Les tests sont dans [PanierTests.cs](../tests/Panier.Domaine.Tests/PanierTests.cs) et
[CalculsTests.cs](../tests/Panier.Domaine.Tests/CalculsTests.cs). Les montants des scénarios A et B
vérifient ensemble RG-04, RG-05, RG-08 à RG-12 ; les arrondis aux demi-centimes reposent sur les
choix provisoires, pas sur une décision confirmée.

**Reportés pour la livraison du sprint** : BES-29 et RG-17 (conservation du panier), ainsi que BES-30,
RG-14 et la partie courriel de RG-15. Ces besoins restent dans le périmètre d'origine de la cliente.

**Encore bloqués ou non réalisés** : la saisie d'un code invalide lorsqu'un code est déjà actif (RG-07) ;
le numéro et la finalisation de commande, dont le vidage après commande (RG-15, Q9) ; l'interface,
notamment les indicateurs de code, le format des montants (RG-13) et le refus d'une commande vide.
RG-16 et les contraintes de présentation ou d'absence de paiement ne sont pas prouvées par ces tests de domaine.
Le catalogue utilisé est fictif et ne répond pas à la demande de validation de la liste de produits (Q8).

## 8. Interface du sprint 1 — étape 7

L'interface utilise le catalogue, les lignes, les validations et les montants du domaine, sans recopier
les calculs ni les seuils. Les choix provisoires de la section 6 de la clarification restent provisoires.
La mention de l'interface non réalisée à la section 7 décrit l'état avant cette étape.

1. Consulter les cartes et leurs prix, puis ajouter les produits.
2. Corriger les quantités ou retirer une ligne ; lire les montants recalculés.
3. Saisir un code ; lire son résultat positif ou négatif et retirer le code au besoin.

| CU retenu | Actions et informations | États de l'interface |
|---|---|---|
| CU-01 | Cartes du catalogue du domaine : nom, description, prix, étiquette si fournie. | Catalogue fictif explicitement signalé ; grille adaptée au téléphone. Aucune étiquette produit inventée. |
| CU-02 | « Ajouter au panier ». | Ligne unique, quantité augmentée ; refus du domaine affiché au-delà du plafond. |
| CU-03 | Boutons plus, moins et « Retirer », nommés pour les lecteurs d'écran. | Montants actualisés ; moins à une unité retire la ligne (choix provisoire). |
| CU-04 | Panier sur la même page ; sous-total, rabais éventuel, produits après rabais, livraison, base taxable, TPS, TVQ, total. | Montants fr-CA ; panier vide à zéro ; mention « Gratuite » d'après le résultat du domaine. |
| CU-05 | Champ étiqueté, application par bouton ou Entrée, retrait du code actif. | Retour textuel positif/négatif annoncé ; erreur reliée au champ ; aucun cumul de rabais. |
| CU-06 (partiel, bloqué) | « Passer la commande » désactivé et explication visible. | Aucun numéro ni vidage simulés, même avec un panier rempli ; aucune donnée de paiement ou de courriel demandée. |

**Écarts et reports conservés** : CU-07/BES-29/RG-17 et le courriel de CU-06/BES-30/RG-14/partie
courriel de RG-15 sont reportés, pas exclus du besoin. Le reste de CU-06/RG-15 ne peut pas être raccordé :
le domaine ne fournit aucune finalisation et Q9 reste ouverte. Le bouton désactivé évite de présenter
une action non réalisée comme disponible ; il ne prouve pas une validation métier de commande vide.
Un code invalide avec un code actif provoque le signalement explicite du blocage du domaine,
sans définir de règle de remplacement ou d'annulation ; le retrait manuel permet de corriger la saisie.
Q4, Q8, Q11 à Q13 restent ouvertes. Sur téléphone, le panier est sous les cartes plutôt qu'à côté :
adaptation de présentation à valider avec la cliente, avec un lien direct « Aller au panier ».

### Tests d'interaction définis avant leur implémentation

Tous ces tests sont reliés à leur CU et poursuivent la numérotation sans modifier TST-01 à TST-23.

| Test | CU | Preuve attendue |
|---|---|---|
| TST-24 | CU-01 | Catalogue du domaine visible avec nom, description et prix québécois. |
| TST-25 | CU-02 | Deux ajouts fusionnent et actualisent le montant de ligne et le sous-total. |
| TST-26 | CU-02, CU-03 | Quantités 9 et 10 acceptées ; 11 refusée depuis la carte ou le bouton plus, avec message et montants inchangés. |
| TST-27 | CU-03 | Diminution de 2 à 1 ou de 1 à 0, avec montants et état vide actualisés. |
| TST-28 | CU-03 | Retrait complet de lignes de 1 ou 10 unités. |
| TST-29 | CU-04 | Exemple A : montants de ligne et chaque montant intermédiaire, total 66,28 $. |
| TST-30 | CU-04 | Sous, au et au-dessus du seuil après rabais : résultat de livraison visible issu du domaine. |
| TST-31 | CU-05 | Codes erronés, casse et espaces refusés, sans rabais, avec indication d'erreur accessible. |
| TST-32 | CU-05 | Réapplication valide sans cumul, retrait du code et actualisation des montants. |
| TST-33 | CU-05 | Code invalide avec code actif : blocage signalé et correction possible par retrait. Pas de preuve d'une règle encore indécise. |
| TST-34 | CU-04, CU-06 | Panier vide à zéro, commande indisponible à vide comme rempli, reports visibles. |
| TST-35 | CU-04 | Le lien direct demande le focus sur le panier ; transfert réel vérifié dans le navigateur. |

### Résultats de vérification — 15 décembre 2026

1. `dotnet test` : **67 cas réussis, 0 échec, 0 ignoré** — 41 cas du domaine et 26 cas bUnit
   (TST-24 à TST-35, plusieurs cas par théorie), dans
   [HomeTests.cs](../tests/Panier.Web.Tests/HomeTests.cs). La compilation Razor est incluse.
2. `dotnet run --project src\Panier.Web --no-build` : application et styles isolés accessibles
   avec le profil local fourni (réponses HTTP 200). Le processus de vérification est arrêté ensuite.
3. Navigateur intégré : scénario A rejoué, y compris entièrement au clavier. Comparaison exacte :

   | Montant | Attendu | Affiché |
   |---|---|---|
   | Ligne sirops | 37,00 $ | 37,00 $ |
   | Ligne fromage | 16,00 $ | 16,00 $ |
   | Sous-total | 53,00 $ | 53,00 $ |
   | Rabais | 5,30 $ | 5,30 $ |
   | Produits après rabais | 47,70 $ | 47,70 $ |
   | Livraison | 9,95 $ | 9,95 $ |
   | Base taxable | 57,65 $ | 57,65 $ |
   | TPS | 2,88 $ | 2,88 $ |
   | TVQ | 5,75 $ | 5,75 $ |
   | Total | 66,28 $ | 66,28 $ |

4. Écrans vérifiés en pixels CSS : **1440 × 1000**, **768 × 1024**, **390 × 844** et
   **320 × 740**. Aucun débordement horizontal ni bouton/champ hors largeur ; panier à côté sur
   ordinateur et sous les produits aux trois autres formats. Revue visuelle sur ordinateur et petit écran.
5. Clavier : Tab, Entrée et Espace pour ajouter, augmenter, diminuer et retirer ; application,
   erreur et correction d'un code ; retrait du code actif ; lien direct transférant le focus au panier,
   puis Tab atteignant ses contrôles. Focus visible vérifié. Les retours ont un texte, pas seulement une couleur.

**Échecs rencontrés et corrigés** : collision de nom à la compilation Razor ; lien direct faisant défiler
sans déplacer le focus (correction couverte par TST-35 et vérifiée dans le navigateur).
Un premier lancement sans profil, en environnement Production non publié, ne servait pas le CSS isolé :
la vérification a été reprise avec le profil local du dépôt. Aucun échec restant dans les contrôles ci-dessus.

**Non exécutés / non prouvés** : appareils physiques, autres navigateurs, lecteur d'écran, audit complet
d'accessibilité et de contraste, validation cliente (Q8, Q11, Q13), mesure représentative de la minute
(CRS-01/Q12). Le scénario B et ses limites sont vérifiés dans le domaine et bUnit, pas dans le navigateur :
le catalogue fictif actuel ne permet pas de composer exactement 75,00 $ après rabais.
Les fonctionnalités reportées ou bloquées décrites plus haut ne sont pas déclarées réalisées.
