# Document de besoin — Panier en ligne « Épicerie fine Zava »

> **Statut :** version 1.0 — remis par le client au début du projet.
> **Auteure :** la propriétaire de l'Épicerie fine Zava (entreprise et personnage fictifs).
> Ce document est le **point de départ** de la démo : tout ce qui suit (cas d'usage, diagrammes, code,
> tests, traçabilité, matrice d'écart) doit pouvoir être relié à un besoin `BES-nn` ci-dessous.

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

| ID       | Besoin                                                                                                                                                         |
|----------|----------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `BES-01` | **Voir le catalogue.** Le client voit nos produits sous forme de cartes : nom, courte description, prix et une étiquette « Nouveau » ou « Populaire » si applicable. |
| `BES-02` | **Ajouter au panier.** Un clic sur « Ajouter » met le produit dans le panier. Si le produit y est déjà, on augmente simplement la quantité.                    |
| `BES-03` | **Modifier le panier.** Le client peut augmenter, diminuer ou retirer un produit. On limite à **10 unités par produit** (nos stocks sont petits).              |
| `BES-04` | **Code promo.** Le client peut entrer un code promo. Pour le lancement, `ZAVA10` donne **10 % de rabais** sur les produits. Un seul code à la fois. Un code invalide affiche un message clair. |
| `BES-05` | **Livraison.** La livraison coûte **9,95 $**. Elle est **gratuite dès 75 $ d'achats** (montant des produits après rabais).                                     |
| `BES-06` | **Taxes du Québec.** On applique la **TPS (5 %)** et la **TVQ (9,975 %)** sur les produits après rabais **et** sur la livraison. Chaque taxe est affichée séparément, arrondie au cent. |
| `BES-07` | **Récapitulatif clair.** Le panneau du panier est toujours visible et montre : sous-total, rabais, livraison, TPS, TVQ et **total**. Les montants sont en dollars canadiens (`12,50 $`). |
| `BES-08` | **Confirmer la commande.** Un bouton « Passer la commande » affiche un numéro de commande et vide le panier. Le paiement n'est **pas** géré en ligne pour l'instant : on appelle le client. |
| `BES-09` | **Garder le panier.** Si le client ferme la page et revient plus tard, il retrouve son panier.                                                                 |
| `BES-10` | **Courriel de confirmation.** Le client reçoit un courriel récapitulatif après sa commande.                                                                   |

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
