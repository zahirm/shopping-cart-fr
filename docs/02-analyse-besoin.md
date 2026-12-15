# Analyse du besoin — panier en ligne

Source unique : [01-besoin.md](./01-besoin.md) (courriel de la propriétaire, Épicerie fine Zava).

## 1. Résumé

L'épicerie fine prend ses commandes à la main (courriel, téléphone), se trompe parfois dans les totaux et perd des ventes
parce que les clients ignorent le prix final avant d'appeler. Elle veut une page web simple, en français, où le client
compose son panier et connaît son total exact (rabais, livraison, taxes) avant de confirmer.

## 2. Exigences fonctionnelles (`BES-nn`)

| ID | Titre | Besoin reformulé | Citation exacte |
|---|---|---|---|
| BES-01 | Page de commande simple | Une page web unique où le client choisit ses produits et voit son panier se remplir. | « une page web toute simple où le client choisit ses produits, voit son panier se remplir » |
| BES-02 | Total exact avant confirmation | Le client connaît le montant exact à payer, rabais, livraison et taxes compris, avant de confirmer. | « sait exactement combien il va payer, avec le rabais, la livraison et les taxes, avant de confirmer » |
| BES-03 | Interface claire | L'interface est belle et claire, utilisable par une personne peu à l'aise avec l'ordinateur. | « Il faut que ce soit beau et clair, même pour ma mère qui n'est pas à l'aise avec l'ordi. » |
| BES-04 | Produits visibles à l'arrivée | Les produits sont affichés dès l'arrivée sur la page, de préférence sous forme de cartes. | « en arrivant sur la page, le monde devrait voir tout de suite nos produits, idéalement en petites cartes » |
| BES-05 | Contenu d'une carte produit | Chaque produit affiche son nom, son prix et une courte description. | « avec le nom, le prix et une petite description » |
| BES-06 | Étiquettes | Certains produits peuvent porter une étiquette, par exemple « Nouveau » ou « Populaire ». | « Ce serait cool de pouvoir mettre une étiquette sur certains, genre « Nouveau » ou « Populaire ». » |
| BES-07 | Ajout au panier | Un bouton permet d'ajouter un produit au panier. | « Il faut un bouton pour ajouter au panier, évidemment. » |
| BES-08 | Fusion des lignes identiques | Ajouter deux fois le même produit augmente la quantité au lieu de créer une seconde ligne. | « Si la personne clique deux fois sur le même sirop, je ne veux pas avoir deux lignes de sirop, juste la quantité qui monte. » |
| BES-09 | Modifier les quantités | Le client augmente ou diminue la quantité d'une ligne du panier. | « pouvoir changer les quantités (plus, moins) » |
| BES-10 | Retirer un produit | Le client retire une ligne complète du panier. | « ou enlever un produit au complet » |
| BES-11 | Plafond de quantité | Une commande contient au plus 10 unités d'un même produit. | « pas plus de 10 du même produit par commande » |
| BES-12 | Panier toujours visible | Le panier reste affiché à côté des produits, sans changement de page. | « qu'il soit toujours à côté, qu'on n'ait pas à changer de page pour le voir » |
| BES-13 | Détail des montants | Le panier affiche sous-total, rabais éventuel, livraison, taxes et total. | « le sous-total, le rabais s'il y en a un, la livraison, les taxes et le total » |
| BES-14 | Format monétaire québécois | Les montants s'écrivent à la québécoise. | « En dollars à la québécoise (12,50 $, pas $12.50). » |
| BES-15 | Site en français | Tout le site est en français. | « tout le site doit être en français » |
| BES-16 | Utilisable sur téléphone | L'affichage fonctionne sur un téléphone. | « il faut que ça marche sur un téléphone aussi » |
| BES-17 | Code promo ZAVA10 | Le code ZAVA10 donne 10 % de rabais sur les produits, pas sur la livraison. | « le code ZAVA10 qui donne 10 % sur les produits (pas sur la livraison) » |
| BES-18 | Un seul code à la fois | Un seul code promo peut être appliqué à la fois. | « Un seul code à la fois. » |
| BES-19 | Code invalide | Un code inconnu produit un message courtois indiquant qu'il ne fonctionne pas. | « Si quelqu'un tape n'importe quoi, il faut lui dire gentiment que le code ne marche pas. » |
| BES-20 | Frais de livraison | La livraison coûte 9,95 $. | « La livraison c'est 9,95 $. » |
| BES-21 | Livraison gratuite | La livraison est gratuite à partir de 75 $ d'achats. | « à partir de 75 $ d'achats c'est gratuit » |
| BES-22 | Base du seuil de gratuité | La cliente pense que le seuil se calcule après le rabais (incertitude conservée, voir §5). | « je pense que ça devrait être calculé après le rabais » |
| BES-23 | Taux de taxes | TPS 5 % et TVQ 9,975 %. | « TPS 5 % et TVQ 9,975 % » |
| BES-24 | Assiette des taxes | Les taxes s'appliquent aux produits après rabais et à la livraison. | « ça s'applique sur les produits (après le rabais) et aussi sur la livraison » |
| BES-25 | Taxes séparées et arrondies | Les deux taxes sont affichées séparément, arrondies au cent. | « il veut voir les deux taxes séparément, arrondies au cent » |
| BES-26 | Passer la commande | Un bouton « Passer la commande » valide la commande. | « il clique sur « Passer la commande » » |
| BES-27 | Numéro de commande | Le client reçoit un numéro de commande. | « on lui donne un numéro de commande » |
| BES-28 | Panier vidé | Le panier se vide après la commande. | « le panier se vide » |
| BES-29 | Panier conservé | Le client retrouve son panier après avoir fermé la page. | « pouvoir fermer la page et retrouver leur panier plus tard » |
| BES-30 | Courriel de confirmation | Le client reçoit un courriel de confirmation avec le résumé de la commande. | « recevoir un courriel de confirmation avec le résumé de la commande » |

## 3. Contraintes, critères de réussite et exclusions

### Contraintes (`CTR-nn`)

| ID | Contrainte | Citation exacte |
|---|---|---|
| CTR-01 | Aucun compte client à créer. | « Pas de compte à créer, les gens détestent ça. » |
| CTR-02 | Aucun paiement en ligne pour l'instant ; la cliente rappelle le client. | « Pas de paiement en ligne pour l'instant, on le rappelle pour ça. » |
| CTR-03 | Aucun numéro de carte de crédit sur le site. | « je ne veux surtout aucun numéro de carte de crédit sur le site » |
| CTR-04 | La première version s'exécute sur l'ordinateur du bureau. | « pour la première version, ça peut juste rouler sur l'ordi du bureau » |

### Critères de réussite (`CRS-nn`)

| ID | Critère | Citation exacte |
|---|---|---|
| CRS-01 | Un client fait son panier et connaît son total exact en moins d'une minute. | « si un client peut faire son panier et connaître son total exact en moins d'une minute » |
| CRS-02 | Les totaux du site égalent ceux calculés à la main. | « si les totaux sont les mêmes que ceux qu'on calcule à la main » |
| CRS-03 | On sait clairement ce qui est fait et ce qui reste à faire par rapport à la demande. | « si on sait clairement ce qui est fait et ce qui reste à faire par rapport à tout ce que je vous ai demandé ici » |
| CRS-04 | L'exemple de la cliente doit donner 66,28 $. | « Si le site me donne pas la même chose, il y a un problème. » |

### Exclusions explicites

| ID | Exclusion | Citation exacte |
|---|---|---|
| EXC-01 | Gestion des stocks en temps réel. | « on ne pense pas gérer les stocks en temps réel » |
| EXC-02 | Comptes clients avec historique des commandes. | « ni les comptes clients avec l'historique des commandes » |
| EXC-03 | Paiement en ligne. | « ni le paiement en ligne. On verra plus tard. » |

## 4. Calcul à la main, ligne par ligne

Exemple de la cliente : 2 sirops d'érable ambré à 18,50 $, 1 fromage cendré du terroir à 16 $, code ZAVA10.

| Étape | Calcul vérifié | Résultat vérifié | Montant du courriel | Écart |
|---|---|---|---|---|
| Sirops | 2 × 18,50 $ | 37,00 $ | non cité | — |
| Fromage | 1 × 16,00 $ | 16,00 $ | non cité | — |
| Sous-total | 37,00 + 16,00 | 53,00 $ | 53 $ | aucun |
| Rabais ZAVA10 | 10 % × 53,00 | 5,30 $ | 5,30 $ | aucun |
| Produits après rabais | 53,00 − 5,30 | 47,70 $ | 47,70 $ | aucun |
| Seuil de gratuité | 47,70 < 75,00 | livraison non gratuite (avant ou après rabais : 53,00 < 75,00) | « en bas de 75 $ » | aucun |
| Livraison | tarif fixe | 9,95 $ | 9,95 $ | aucun |
| Base taxable | 47,70 + 9,95 | 57,65 $ | 57,65 $ | aucun |
| TPS | 5 % × 57,65 = 2,8825 | 2,88 $ | 2,88 $ | aucun |
| TVQ | 9,975 % × 57,65 = 5,75059 | 5,75 $ | 5,75 $ | aucun |
| Total | 57,65 + 2,88 + 5,75 | 66,28 $ | 66,28 $ | aucun |

**Constat :** aucune différence entre le courriel et le calcul vérifié. Le courriel n'est pas modifié.
Cet exemple ne départage pas les deux bases possibles du seuil de livraison (avant ou après rabais), car les deux donnent
le même résultat ici.

## 5. Incertitudes conservées (non tranchées)

- **Base du seuil de 75 $** : « je pense que ça devrait être calculé après le rabais » — avis non confirmé.
- **Seuil « à partir de 75 $ »** : le courriel ne précise pas le cas d'un montant exactement égal à 75 $ (la formulation « à partir de » est citée telle quelle).
- **Cartes et étiquettes** : « idéalement » et « Ce serait cool » expriment un souhait plus qu'une obligation.
- **Panier conservé et courriel** : présentés comme « deux autres affaires » sans priorité ; le courriel ne dit pas comment obtenir l'adresse du client, ce qui doit être clarifié avec la cliente.
- **Panier conservé** et **CTR-01 (pas de compte)** : le courriel ne précise pas le mécanisme de conservation.
- **Mode d'arrondi** : seul « arrondies au cent » est dit ; la règle pour une demi-valeur n'est pas précisée.
- **Hébergement** : « ça peut juste rouler sur l'ordi du bureau » vaut pour la première version seulement.
