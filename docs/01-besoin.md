# Document de besoin — Panier en ligne « Épicerie fine Zava »

> **Statut :** version 1.0 — remis par le client au début du projet.
> **Auteure :** la propriétaire de l'Épicerie fine Zava (entreprise et personnage fictifs).
> Ce document est le **point de départ** de la démo : tout ce qui suit (cas d'usage, diagrammes, code,
> tests, traçabilité, matrice d'écart) doit pouvoir être relié à ce document.
> Les besoins y sont exprimés **tels que le client les a formulés** : les structurer fait partie de la démo.

---

## 1. Le contexte

L'Épicerie fine Zava est un petit commerce de Québec. On vend des produits du terroir :
sirop d'érable, fromages, confitures, thés et tisanes, chocolats.

Aujourd'hui, les clients nous écrivent par courriel ou par téléphone pour commander.
On note tout à la main, on se trompe parfois dans les totaux, et on perd des ventes
parce que les clients ne savent pas combien ils vont payer avant de nous appeler.

## 2. Ce qu'on veut

Une page web simple où le client peut **choisir ses produits, voir son panier se remplir
et connaître le montant exact à payer** (rabais, livraison et taxes compris) avant de confirmer.

On veut que ce soit **beau, clair et rapide à comprendre**, même pour quelqu'un qui n'est pas
à l'aise avec l'informatique. Pas besoin de créer un compte.

## 3. Nos besoins

*(Notes prises par la propriétaire après une rencontre avec son équipe — telles quelles.)*

Bon, alors voilà ce qu'on aimerait. En arrivant sur la page, le monde devrait voir tout de suite nos produits,
idéalement en petites cartes comme sur les beaux sites, avec le nom, le prix et une petite description.
Ce serait cool de pouvoir mettre une étiquette sur certains, genre « Nouveau » ou « Populaire ».

Il faut un bouton pour ajouter au panier, évidemment. Si la personne clique deux fois sur le même sirop,
je ne veux pas voir deux lignes de sirop, juste la quantité qui monte. Dans le panier, il faut pouvoir
changer les quantités (plus, moins) ou enlever un produit complètement. Attention par contre : on a de
petits stocks, donc pas plus de 10 du même produit par commande.

Le panier, j'aimerais qu'il soit toujours à côté, qu'on n'ait pas à changer de page pour le voir.
Et surtout qu'on voie clairement combien ça coûte : le sous-total, le rabais s'il y en a un, la livraison,
les taxes, et le total final. En dollars, à la québécoise (12,50 $, pas $12.50).

Pour le lancement, on veut faire une promo : le code ZAVA10 qui donne 10 % sur les produits
(pas sur la livraison, quand même). Un seul code à la fois. Si quelqu'un tape n'importe quoi,
il faut lui dire gentiment que le code ne marche pas.

La livraison, c'est 9,95 $. Mais à partir de 75 $ d'achats, c'est gratuit — Karl me dit que ça
devrait être calculé après le rabais, je pense qu'il a raison.

Les taxes… TPS 5 % et TVQ 9,975 %, comme d'habitude. Notre comptable insiste : ça s'applique sur
les produits (après rabais) et aussi sur la livraison, et il veut voir les deux taxes séparément,
arrondies au cent.

Quand le client est prêt, il clique sur « Passer la commande », on lui donne un numéro de commande
et le panier se vide. Pas de paiement en ligne pour l'instant, on le rappelle pour ça.

Ah, et deux autres affaires que les clients nous demandent souvent : pouvoir fermer la page et
retrouver leur panier plus tard, et recevoir un courriel de confirmation avec le résumé de la commande.
## 4. Nos contraintes

- Tout doit être en **français**.
- Le site doit fonctionner sur un portable comme sur un téléphone.
- On ne veut **aucune donnée de carte de crédit** sur le site.
- Pour la première version, le site tourne sur notre poste (en local).

## 5. Ce qui n'est pas prévu maintenant

- La gestion des stocks en temps réel.
- Les comptes clients et l'historique des commandes.
- Le paiement en ligne.

## 6. Comment on saura que c'est réussi

1. Un client peut composer un panier et connaître son total exact en moins d'une minute.
2. Les totaux affichés sont **identiques** à ceux qu'on calcule à la main (rabais, livraison, taxes).
3. Chaque besoin ci-dessus est soit livré et vérifié par un test, soit clairement identifié comme manquant.

---

### Annexe — Exemple de calcul fourni par le client

> 2 × Sirop d'érable ambré (18,50 $) + 1 × Fromage cendré du terroir (16,00 $), code `ZAVA10`.

| Ligne                         | Montant   |
|-------------------------------|-----------|
| Sous-total produits           | 53,00 $   |
| Rabais ZAVA10 (10 %)        | −5,30 $   |
| Produits après rabais         | 47,70 $   |
| Livraison (moins de 75 $)     | 9,95 $    |
| Base taxable                  | 57,65 $   |
| TPS 5 %                       | 2,88 $    |
| TVQ 9,975 %                   | 5,75 $    |
| **Total**                     | **66,28 $** |
