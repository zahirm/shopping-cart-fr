# Clarification — panier en ligne

Sources : [01-besoin.md](./01-besoin.md) et [02-analyse-besoin.md](./02-analyse-besoin.md). Aucune source n'est modifiée.

Légende : **Bloquante** = à trancher avant d'écrire les scénarios ou les tests ; **Importante** = à trancher avant le codage de la règle ; **Mineure** = peut recevoir une valeur par défaut proposée, à confirmer.

## 1. Questions bloquantes

| # | ID | Contexte (citation) | Impact | Question à poser à la cliente | Statut |
|---|---|---|---|---|---|
| Q1 | BES-21, BES-22 | « à partir de 75 $ d'achats c'est gratuit » / « je pense que ça devrait être calculé après le rabais » | Détermine la règle de livraison gratuite : un panier de 78 $ avec ZAVA10 donne 70,20 $ après rabais. | La livraison est-elle gratuite quand les produits **après rabais** atteignent 75 $ ? Et un total d'exactement 75,00 $ est-il gratuit ? | **Confirmée** — calcul après rabais ; 75,00 $ exact = livraison gratuite. |
| Q2 | BES-30 | « recevoir un courriel de confirmation avec le résumé de la commande » | Le courriel ne dit pas comment obtenir l'adresse du client ; sans compte (CTR-01), il faut un champ à la commande. | Le client doit-il saisir son courriel avant « Passer la commande » ? Est-ce obligatoire ou facultatif ? | **Confirmée** — courriel obligatoire. |
| Q3 | BES-29, CTR-01 | « pouvoir fermer la page et retrouver leur panier plus tard » | Mécanisme (mémoire du navigateur ou autre) et durée de conservation inconnus ; le panier ne sera retrouvé que sur le même appareil si on utilise le navigateur. | Est-il acceptable que le panier ne soit retrouvé que sur le même appareil et le même navigateur ? Pendant combien de temps le conserver ? | **Confirmée** — même appareil et même navigateur acceptables ; conservation de 7 jours. |

## 2. Questions importantes

| # | ID | Contexte (citation) | Impact | Question | Statut |
|---|---|---|---|---|---|
| Q4 | CTR-04, BES-16 | « ça peut juste rouler sur l'ordi du bureau » / « la moitié de nos clients vont commander de leur cell » | Un site hébergé sur l'ordinateur du bureau n'est pas joignable par les clients depuis leur téléphone. Le périmètre de la première version est flou (démonstration interne ou clients réels ?). | Pour la première version, qui utilisera le site : l'équipe seulement (démonstration) ou de vrais clients ? | **Ouverte** |
| Q5 | BES-11 | « pas plus de 10 du même produit par commande » | Comportement non précisé à la 11ᵉ unité : bouton désactivé, message, ou refus silencieux. | Que doit voir le client en tentant d'ajouter une 11ᵉ unité ? (ex. message « Maximum de 10 par produit ».) | **Ouverte** |
| Q6 | BES-25 | « arrondies au cent » | Règle d'arrondi d'une demi-valeur (ex. 0,005 $) non précisée. | Arrondir une demi-valeur vers le haut est-il conforme à ce que fait votre comptable ? | **Ouverte** |
| Q7 | BES-17, BES-18, BES-19 | « Un seul code à la fois » | Le courriel ne dit pas : si le code est insensible à la casse ou aux espaces (« zava10 ») ; ce qui se passe si on saisit un 2ᵉ code valide (remplacement ou refus) ; si on peut retirer le code ; l'arrondi du rabais. | Si le client écrit « zava10 », est-ce accepté ? Un second code remplace-t-il le premier ? | **Ouverte** |
| Q8 | BES-04, BES-05, BES-06 | « on vend des produits du terroir, du sirop d'érable, des fromages… » | Le courriel ne donne que 2 produits avec prix (sirop 18,50 $, fromage 16 $). Liste, prix, descriptions et étiquettes manquent. | Pouvez-vous fournir la liste des produits (nom, prix, description, étiquette éventuelle) ou accepter une liste de démonstration fictive ? | **Ouverte** |

## 3. Questions mineures

| # | ID | Contexte (citation) | Impact | Question | Statut |
|---|---|---|---|---|---|
| Q9 | BES-27 | « on lui donne un numéro de commande » | Format du numéro non précisé. | Un numéro simple (ex. ZAVA-0001) vous convient-il ? | **Ouverte** |
| Q10 | BES-26 | « il clique sur « Passer la commande » » | Comportement avec un panier vide non précisé. | Le bouton doit-il être désactivé quand le panier est vide ? | **Ouverte** |
| Q11 | BES-04, BES-06 | « idéalement en petites cartes » / « Ce serait cool » | Souhaits plutôt qu'obligations ; priorité non indiquée. | Les cartes et les étiquettes sont-elles obligatoires pour la première version ou facultatives ? | **Ouverte** |
| Q12 | CRS-01 | « en moins d'une minute » | Critère difficile à vérifier : point de départ, point d'arrivée et nombre de produits du parcours non définis. | Quel parcours type mesurer (ex. 3 produits, avec code promo) ? | **Ouverte** |
| Q13 | BES-03 | « beau et clair, même pour ma mère » | Critère subjectif, non mesurable tel quel. | Acceptez-vous une revue visuelle avec vous (ou votre mère) comme preuve ? | **Ouverte** |

## 4. Décisions confirmées

| Question | Décision de la cliente | Liens |
|---|---|---|
| Q1 | Seuil de 75 $ calculé **après rabais** ; un montant exactement égal à 75,00 $ donne la livraison gratuite. | BES-21, BES-22 |
| Q2 | Le courriel du client est **obligatoire** à la commande. | BES-30 |
| Q3 | Panier retrouvé sur le **même appareil et navigateur**, conservé **7 jours**. | BES-29, CTR-01 |

Les autres valeurs ne sont pas déduites du silence de la cliente.

## 5. Reste à clarifier avant les scénarios et les tests

Les questions bloquantes Q1 à Q3 sont tranchées. Restent ouvertes : Q4 à Q8 (à trancher avant le codage des règles correspondantes, notamment Q4 sur le périmètre de la première version et Q8 sur le catalogue) et Q9 à Q13 (valeur par défaut à confirmer). Les scénarios sur la livraison, le courriel et le panier conservé peuvent être rédigés ; ceux sur le plafond de 10, l'arrondi et le code promo attendent Q5 à Q7.

## 6. Choix provisoires du sprint 1

Ces choix ont été communiqués pour ce sprint ; ils ne constituent pas des décisions confirmées par la cliente.
Les questions correspondantes restent ouvertes pour une validation ultérieure.

- Q5 : refuser la 11ᵉ unité avec le message « Maximum de 10 par produit. ».
- Q6 : arrondir les taxes au cent le plus proche, une demi-valeur au cent supérieur.
- Q7 : arrondir le rabais au cent le plus proche, une demi-valeur au cent supérieur ;
  accepter uniquement le code exact `ZAVA10` ; permettre son retrait.
  Une nouvelle saisie valide affiche un indicateur positif, une saisie invalide un indicateur négatif.
  L'effet d'un code invalide saisi alors qu'un code valide est actif reste bloqué.
- Diminuer une quantité de 1 retire la ligne.
- Un panier vide affiche tous ses montants à zéro et ne peut pas être commandé.

Le format et l'unicité du numéro de commande (Q9) restent à préciser. Les indicateurs visuels et le
refus de commande vide relèvent des étapes d'interface et de commande : leur mention ne prouve pas leur réalisation.
