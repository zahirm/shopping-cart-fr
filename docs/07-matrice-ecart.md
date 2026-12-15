# Matrice d'écart — demande d'origine et livraison

## 1. Résumé pour la cliente

Vous pouvez composer et modifier un panier, appliquer la promotion et lire les montants détaillés.
Votre exemple donne bien **66,28 $** ; les **67 cas de test exécutés réussissent**.
Sur les 30 besoins : **17 sont couverts, 8 partiels et 5 non livrés**.
Il manque la commande, son numéro, le vidage après commande, le panier conservé et le courriel.
Le catalogue, l'affichage sur téléphone et la simplicité d'utilisation restent notamment à valider avec vous.

## 2. Sources, méthode et limites

Évaluation du **15 décembre 2026**, sur les fichiers présents dans le dépôt, sans modifier le besoin d'origine.
Il s'agit de l'application locale de démonstration, pas d'une preuve de mise en service pour des clients réels.

1. Partir du [courriel original](./01-besoin.md) et des 30 BES, 4 CTR et 4 CRS définis dans
   l'[analyse](./02-analyse-besoin.md). Chaque ligne ci-dessous reprend une citation exacte du courriel.
2. Appliquer les [décisions confirmées Q1 à Q3](./03-clarification.md#4-décisions-confirmées),
   sans transformer les [choix provisoires du sprint](./03-clarification.md#6-choix-provisoires-du-sprint-1)
   en exigences approuvées.
3. Comparer les [CU, RG et TST définis](./04-cas-usage.md) et la
   [traçabilité](./06-tracabilite.md) aux implémentations et aux assertions des tests.
4. Exécuter les tests pour distinguer une fonction présente d'un comportement effectivement vérifié.

**Légende**

- **✅ Couvert** : comportement demandé implémenté et vérifié par au moins un test réussi, dans la portée indiquée.
  Ce statut ne remplace ni une recette cliente ni la confirmation des choix provisoires.
- **🟡 Partiel** : réalisation partielle, comportement encore bloqué, contenu non validé ou preuve insuffisante.
- **❌ Non livré** : comportement demandé absent ; un texte de report ou un bouton désactivé ne le réalise pas.

Les preuves des tableaux se lisent avec ces fichiers :

- CU-01 à CU-05 : [Home.razor](../src/Panier.Web/Components/Pages/Home.razor),
  [Home.razor.css](../src/Panier.Web/Components/Pages/Home.razor.css),
  [CatalogueDemonstration.cs](../src/Panier.Domaine/CatalogueDemonstration.cs) et
  [Produit.cs](../src/Panier.Domaine/Produit.cs).
- Quantités et promotion : [Panier.cs](../src/Panier.Domaine/Panier.cs) ;
  montants : [CalculateurMontants.cs](../src/Panier.Domaine/CalculateurMontants.cs).
- TST-01 à TST-14 : [PanierTests.cs](../tests/Panier.Domaine.Tests/PanierTests.cs) ;
  TST-15 à TST-23 : [CalculsTests.cs](../tests/Panier.Domaine.Tests/CalculsTests.cs) ;
  TST-24 à TST-35 : [HomeTests.cs](../tests/Panier.Web.Tests/HomeTests.cs).
  Les noms exacts et les traits sont dans le [catalogue des tests](./06-tracabilite.md#4-catalogue-des-tests-réellement-présents).

## 3. Matrice des besoins

Une ligne par BES de l'analyse ; les citations relient les statuts à la demande, pas seulement au périmètre du sprint.
Les TST cités sont tous réussis lors de l'exécution décrite en section 7, mais leur portée peut rester partielle.

| Besoin et citation exacte | Statut | Preuve (CU / RG / TST) | Écart constaté | Action recommandée |
|---|---|---|---|---|
| BES-01 — Page unique : « une page web toute simple où le client choisit ses produits, voit son panier se remplir » | ✅ Couvert | CU-01, CU-02 ; aucune RG déclarée pour BES-01 ; TST-24, TST-25. | Catalogue et panier interactifs sur la même page ; preuve au niveau du composant, pas du parcours navigateur complet. | Conserver ce parcours dans la recette. |
| BES-02 — Total avant confirmation : « sait exactement combien il va payer, avec le rabais, la livraison et les taxes, avant de confirmer » | ✅ Couvert | CU-04 / RG-12 ; TST-21, TST-22, TST-29, TST-30. | Total affiché et recalculé pour les scénarios vérifiés ; la confirmation elle-même manque (BES-26). Arrondis provisoires, voir section 5. | Préserver ces calculs lors du raccordement de la commande. |
| BES-03 — Clarté : « Il faut que ce soit beau et clair, même pour ma mère qui n'est pas à l'aise avec l'ordi. » | 🟡 Partiel | CU-01 ; aucune RG ; présentation réalisée en CSS ; aucun TST d'utilisabilité. | Une interface existe, mais sa clarté pour le public visé n'est pas démontrée ; Q13 ouverte. | Convenir d'une revue avec la cliente et une personne peu à l'aise avec l'ordinateur. |
| BES-04 — Produits à l'arrivée : « en arrivant sur la page, le monde devrait voir tout de suite nos produits, idéalement en petites cartes » | 🟡 Partiel | CU-01 ; aucune RG ; TST-24 vérifie le rendu initial de deux cartes. | Seuls deux produits fictifs sont fournis, pas le catalogue validé de la cliente ; Q8/Q11 ouvertes. | Obtenir le catalogue et confirmer la priorité des cartes. |
| BES-05 — Contenu produit : « avec le nom, le prix et une petite description » | 🟡 Partiel | CU-01 ; aucune RG ; TST-24 vérifie noms, descriptions et prix affichés. | Structure livrée et testée ; descriptions et liste de démonstration non validées, Q8 ouverte. | Faire valider les données à afficher, puis vérifier leur rendu. |
| BES-06 — Étiquettes : « Ce serait cool de pouvoir mettre une étiquette sur certains, genre « Nouveau » ou « Populaire ». » | 🟡 Partiel | CU-01 ; aucune RG ; propriété facultative et rendu conditionnel présents ; aucun TST de cette branche. | Aucun produit livré ne porte d'étiquette ; présence du code sans démonstration ni test du résultat. Q8/Q11 ouvertes. | Confirmer les étiquettes souhaitées et tester un produit étiqueté. |
| BES-07 — Ajout : « Il faut un bouton pour ajouter au panier, évidemment. » | ✅ Couvert | CU-02 / RG-01 ; TST-25. | Aucun écart sur l'ajout par bouton. | Maintenir le test d'interaction. |
| BES-08 — Fusion : « juste la quantité qui monte » | ✅ Couvert | CU-02 / RG-01 ; TST-01, TST-25. | Une ligne unique lors d'ajouts répétés. | Maintenir ces tests. |
| BES-09 — Quantités : « pouvoir changer les quantités (plus, moins) » | ✅ Couvert | CU-03 / RG-02 ; TST-05, TST-06, TST-26, TST-27. | Plus et moins fonctionnent ; moins à une unité retire la ligne, choix provisoire et non décision cliente. | Faire confirmer ce dernier comportement. |
| BES-10 — Retrait : « ou enlever un produit au complet » | ✅ Couvert | CU-03 / RG-03 ; TST-07, TST-28. | Retrait complet vérifié avec 1 et 10 unités. | Maintenir ces limites. |
| BES-11 — Plafond : « pas plus de 10 du même produit par commande » | ✅ Couvert | CU-02, CU-03 / RG-02 ; TST-02, TST-03, TST-26. | Limite respectée dans le panier ; message au 11e ajout encore provisoire, Q5 ouverte. La commande reste absente. | Confirmer le message et préserver le plafond dans la future commande. |
| BES-12 — Panier visible : « qu'il soit toujours à côté, qu'on n'ait pas à changer de page pour le voir » | 🟡 Partiel | CU-04 ; aucune RG ; même page et grille CSS ; aucun TST de visibilité permanente. | Sous 800 px, panier sous les produits ; pas de maintien visible au défilement. TST-35 ne vérifie qu'une demande de focus. | Valider une disposition acceptable sur téléphone et tester la visibilité en navigateur. |
| BES-13 — Détail : « le sous-total, le rabais s'il y en a un, la livraison, les taxes et le total » | ✅ Couvert | CU-04 / RG-04, RG-08, RG-12 ; TST-15, TST-21, TST-29, TST-34. | Détail présent et vérifié ; montants nuls à vide selon le choix du sprint. | Maintenir la vérification de chaque montant. |
| BES-14 — Monnaie : « En dollars à la québécoise (12,50 $, pas $12.50). » | ✅ Couvert | CU-04 / RG-13 ; TST-24, TST-29. | Format fr-CA vérifié sur les montants ; les tests normalisent les espaces insécables. | Préserver le format à la commande et dans le courriel futurs. |
| BES-15 — Français : « tout le site doit être en français » | 🟡 Partiel | CU-01 ; aucune RG ; page principale, page d'erreur et message de rechargement en français ; TST-26, TST-31 vérifient certains messages seulement. | Pas de vérification exhaustive de la langue, notamment des erreurs du système en fonctionnement réel. | Vérifier les pages et états d'erreur en navigateur, puis couvrir les messages pertinents. |
| BES-16 — Téléphone : « il faut que ça marche sur un téléphone aussi » | 🟡 Partiel | CU-01 ; aucune RG ; adaptation CSS présente ; aucun TST de taille d'écran. | Les contrôles antérieurs sont consignés dans le document 04, non réexécutés ici ; usage réel et accès depuis le téléphone à préciser, Q4 ouverte. | Définir l'accès attendu et réaliser une recette sur téléphone. |
| BES-17 — Promotion : « le code ZAVA10 qui donne 10 % sur les produits (pas sur la livraison) » | ✅ Couvert | CU-05 / RG-05 ; RG-08 via CU-04 ; TST-18, TST-21, TST-29. | Rabais sur les produits seulement vérifié ; code exact et arrondi du rabais restent provisoires, Q7 ouverte. | Confirmer ces modalités sans changer le taux demandé. |
| BES-18 — Code unique : « Un seul code à la fois. » | ✅ Couvert | CU-05 / RG-06 ; TST-09, TST-32. | Réappliquer le code valide ne cumule pas les rabais. Le cas d'un code erroné avec code actif relève de BES-19. | Maintenir le non-cumul. |
| BES-19 — Code invalide : « il faut lui dire gentiment que le code ne marche pas » | 🟡 Partiel | CU-05 / RG-07 ; TST-10, TST-31 ; TST-11, TST-33 prouvent le blocage du cas avec code actif. | Message courtois sans code actif ; avec un code actif, le traitement reste à préciser et le rabais existant demeure. Ce n'est pas une résolution de Q7. | Faire décider du sort du code actif, puis implémenter et tester cette règle. |
| BES-20 — Livraison : « La livraison c'est 9,95 $. » | ✅ Couvert | CU-04 / RG-09 ; TST-16, TST-17, TST-21, TST-29. | Tarif vérifié pour un panier non vide sous le seuil. Panier vide à zéro : choix du sprint. | Maintenir ces cas. |
| BES-21 — Gratuité : « à partir de 75 $ d'achats c'est gratuit » | ✅ Couvert | CU-04 / RG-09 ; Q1 confirmée ; TST-16, TST-17, TST-22, TST-30. | Seuil inclusif vérifié sous, à et au-dessus de 75,00 $. | Maintenir les limites testées. |
| BES-22 — Seuil après rabais : « je pense que ça devrait être calculé après le rabais » | ✅ Couvert | CU-04 / RG-09 ; Q1 confirmée ; TST-17, TST-30. | L'incertitude d'origine est levée par Q1 ; calcul après rabais vérifié. | Conserver la décision Q1 comme référence. |
| BES-23 — Taux : « TPS 5 % et TVQ 9,975 % » | ✅ Couvert | CU-04 / RG-11 ; TST-19 à TST-22, TST-29. | Les taux produisent les montants attendus dans les cas exécutés. | Maintenir les exemples chiffrés. |
| BES-24 — Assiette : « ça s'applique sur les produits (après le rabais) et aussi sur la livraison » | ✅ Couvert | CU-04 / RG-10 ; TST-21, TST-22, TST-29 via CU-04. | Base taxable et taxes vérifiées, livraison incluse après rabais. | Maintenir ces assertions. |
| BES-25 — Taxes séparées : « il veut voir les deux taxes séparément, arrondies au cent » | ✅ Couvert | CU-04 / RG-11 ; TST-19, TST-20, TST-29. | Deux montants distincts et arrondis vérifiés ; demi-cent vers le haut selon le choix provisoire, Q6 ouverte. | Faire confirmer le traitement des demi-centimes par la cliente et son comptable. |
| BES-26 — Commander : « il clique sur « Passer la commande » » | ❌ Non livré | CU-06 / RG-15 ; aucun test de commande réussie ; TST-34 constate le bouton désactivé. | Bouton indisponible même avec un panier rempli ; aucune finalisation. | Réaliser le parcours de commande après clarification des modalités restantes. |
| BES-27 — Numéro : « on lui donne un numéro de commande » | ❌ Non livré | CU-06 / RG-15 ; aucun TST d'attribution. | Aucun numéro généré ; format et unicité à préciser, Q9 ouverte. | Définir les garanties attendues et tester l'attribution. |
| BES-28 — Vidage après commande : « le panier se vide » | ❌ Non livré | CU-06 / RG-15 ; aucun TST après commande. | Retirer manuellement les lignes fonctionne, mais il n'existe aucun vidage déclenché par une commande acceptée. | Raccorder le vidage au succès de la commande et tester le maintien du panier en cas d'échec. |
| BES-29 — Conservation : « pouvoir fermer la page et retrouver leur panier plus tard » | ❌ Non livré | CU-07 / RG-17 ; Q3 confirmée ; aucun TST de restauration ou d'expiration. | Pas de conservation durable ; report de sprint malgré la décision même appareil/navigateur pendant 7 jours. | Implémenter et tester sauvegarde, restauration et expiration selon Q3. |
| BES-30 — Courriel : « recevoir un courriel de confirmation avec le résumé de la commande » | ❌ Non livré | CU-06 / RG-14, RG-15 ; Q2 confirmée ; aucun TST de validation ou d'envoi. | Ni saisie du courriel obligatoire, ni validation, ni envoi ; TST-34 constate l'absence de champ. Report, pas exclusion cliente. | Livrer le courriel obligatoire et son résumé ; clarifier le traitement d'un échec d'envoi. |

## 4. Contraintes et critères de réussite

Même exigence de preuve que pour les BES : une absence de fonctionnalité interdite observée à la lecture
ne suffit pas à revendiquer une vérification complète par un test réussi.
Ces huit éléments ne sont pas inclus dans le graphique des 30 besoins.

### Contraintes

| Contrainte et citation exacte | Statut | Preuve (CU / RG / TST) | Écart constaté | Action recommandée |
|---|---|---|---|---|
| CTR-01 — Sans compte : « Pas de compte à créer, les gens détestent ça. » | 🟡 Partiel | CU-06, CU-07 ; TST-24/TST-25 utilisent le composant sans compte ; TST-34 constate l'absence de champ mot de passe. | Aucun mécanisme de compte observé dans l'application ; absence de test du parcours complet sans inscription, commande non livrée. | Vérifier l'accès anonyme jusqu'à la confirmation lors de la livraison de CU-06. |
| CTR-02 — Sans paiement en ligne : « Pas de paiement en ligne pour l'instant, on le rappelle pour ça. » | 🟡 Partiel | CU-06 / RG-16 ; mention visible dans la page ; aucun TST de RG-16. | Aucun paiement en ligne observé ; le rappel est hors du site et aucune preuve du parcours de commande complet n'existe. | Vérifier que la future commande ne demande aucun paiement ; préciser hors site les informations utiles au rappel. |
| CTR-03 — Sans carte : « je ne veux surtout aucun numéro de carte de crédit sur le site » | 🟡 Partiel | CU-06 / RG-16 ; aucun champ de carte observé ; aucun TST de non-collecte/non-conservation. | Pas de collecte constatée, mais pas de test dédié ; TST-34 ne recherche que les champs courriel et mot de passe. | Vérifier la non-demande et la non-conservation dans le futur parcours, sans utiliser de données réelles. |
| CTR-04 — Exécution locale : « pour la première version, ça peut juste rouler sur l'ordi du bureau » | 🟡 Partiel | Aucun CU déclaré ; lancement documenté dans le [README](../README.md#exécuter-localement-après-létape-1) ; compilation par les tests. | Aucun lancement de l'application sur l'ordinateur cible effectué ici ; compilation ≠ application démarrée et accessible. Q4 ouverte. | Préciser démonstration ou clients réels, puis vérifier démarrage et accès sur la cible retenue. |

### Critères de réussite

| Critère et citation exacte | Statut | Preuve (CU / RG / TST) | Écart constaté | Action recommandée |
|---|---|---|---|---|
| CRS-01 — Moins d'une minute : « si un client peut faire son panier et connaître son total exact en moins d'une minute » | 🟡 Partiel | CU-01 à CU-05 / RG-12 ; TST-25/TST-29 vérifient les interactions et montants, pas leur durée pour un client. | Parcours réalisable sur le composant ; aucune mesure chronométrée, protocole Q12 ouvert. La durée des tests ne mesure pas ce critère. | Définir le parcours et chronométrer des utilisateurs représentatifs. |
| CRS-02 — Totaux conformes : « si les totaux sont les mêmes que ceux qu'on calcule à la main » | 🟡 Partiel | CU-04 / RG-04, RG-05, RG-08 à RG-12 ; TST-16 à TST-22, TST-29, TST-30. | Exemples et limites réussis ; conformité générale aux pratiques de la cliente encore réservée aux arrondis Q6/Q7 non confirmés. | Valider les arrondis et un jeu de calculs accepté avec le comptable. |
| CRS-03 — État transparent : « si on sait clairement ce qui est fait et ce qui reste à faire par rapport à tout ce que je vous ai demandé ici » | 🟡 Partiel | Pas de CU/RG propre ; [traçabilité](./06-tracabilite.md) et présente matrice ; TST-34 vérifie certaines explications de report à l'écran. | État documentaire fourni, mais TST-34 n'en vérifie ni l'exhaustivité ni la compréhension ; aucune validation cliente de cet état. | Relire cette matrice avec la cliente et consigner son accord ou ses corrections. |
| CRS-04 — Exemple à 66,28 $ : « Si le site me donne pas la même chose, il y a un problème. » | ✅ Couvert | CU-04 / RG-04, RG-05, RG-08 à RG-12 ; TST-21, TST-29. | Domaine et affichage donnent 53,00 $ de sous-total, 5,30 $ de rabais, 9,95 $ de livraison, 2,88 $ de TPS, 5,75 $ de TVQ et **66,28 $** au total. | Conserver ce scénario de non-régression. |

## 5. Décisions, exclusions et liens manquants

### Ce qui est décidé, et ce qui ne l'est pas

Les décisions confirmées de la [clarification](./03-clarification.md) sont respectées pour le calcul :
Q1 fixe le seuil après rabais et inclut 75,00 $. En revanche, Q2 (courriel obligatoire) et Q3
(conservation 7 jours sur le même appareil et navigateur) restent **non livrées**.

Toutes les autres questions du document restent ouvertes :

- **Q4** : usage de la première version et accès depuis un téléphone.
- **Q5** : retour lors du 11e ajout ; refus avec message seulement provisoire.
- **Q6** : demi-centime de taxe ; arrondi supérieur seulement provisoire.
- **Q7** : casse/espaces du code, réapplication ou remplacement, retrait, arrondi du rabais ;
  code exact, non-cumul et retrait implémentés à titre provisoire.
  Le code invalide avec un code actif reste bloqué, sans décision métier validée.
- **Q8** : catalogue, prix, descriptions et étiquettes réels à fournir ou démonstration à accepter.
- **Q9** : format et unicité du numéro de commande.
- **Q10** : commande avec panier vide ; refus prévu au sprint, mais bouton actuellement désactivé dans tous les cas.
- **Q11** : priorité des cartes et étiquettes.
- **Q12** : parcours à mesurer en moins d'une minute.
- **Q13** : méthode de validation de la clarté.

Le retrait de la ligne à une unité et les montants nuls à vide sont aussi des choix de sprint.
Les tests réussis de ces comportements prouvent leur réalisation, pas leur approbation par la cliente.

### Exclusions de la cliente, pas demandes oubliées

| Exclusion définie dans l'analyse | Citation exacte du courriel | Conséquence |
|---|---|---|
| EXC-01 — Stocks en temps réel | « on ne pense pas gérer les stocks en temps réel » | Ne pas compter leur absence comme un besoin non livré ; le plafond BES-11 reste demandé. |
| EXC-02 — Comptes avec historique | « ni les comptes clients avec l'historique des commandes » | Ne pas ajouter de compte pour réaliser le panier conservé ; respecter Q3 et CTR-01. |
| EXC-03 — Paiement en ligne | « ni le paiement en ligne. On verra plus tard. » | Ne pas ajouter de paiement pour débloquer la commande ; respecter CTR-02 et CTR-03. |

**BES-29 et BES-30 sont des reports du sprint, pas des exclusions de la cliente.**
De même, l'absence de finalisation BES-26 à BES-28 n'est pas autorisée par l'exclusion du paiement.

### Réserves de traçabilité

Le [registre A01 à A19](./06-tracabilite.md#6-registre-des-anomalies) détaille les liens manquants.
Ils sont conservés sans renuméroter les identifiants :

- BES-01, BES-03, BES-04, BES-05, BES-06, BES-12, BES-15 et BES-16 n'ont pas de RG déclarée ;
  CU-01 n'a aucune RG. Cela n'annule pas les preuves directes portant un trait CU.
- RG-08, RG-10, RG-12 et RG-13 sont vérifiées indirectement via les CU, sans trait RG direct.
  RG-14 à RG-17 n'ont aucun test du comportement demandé.
- Le tableau BES → CU → RG du document 04 relie BES-17/CU-05 à RG-08, alors que le catalogue
  des règles rattache RG-08 à CU-04 ; incohérence documentaire, pas absence du calcul.
- Les « 20 couverts par au moins un test, éventuellement partiellement » du document 06 ne sont pas
  20 besoins entièrement couverts : la présente évaluation les répartit selon la portée réelle.
  Aucun taux de réussite des tests ne doit être présenté comme un taux de satisfaction du besoin.

## 6. Répartition des 30 besoins

Comptage des seules lignes BES de la section 3 : **17 couverts + 8 partiels + 5 non livrés = 30**.
Ce n'est ni un pourcentage d'effort réalisé ni une pondération de l'importance des besoins.

```mermaid
pie showData
    title État des 30 besoins d'origine
    "Couverts" : 17
    "Partiels" : 8
    "Non livrés" : 5
```

Les contraintes comptent **0 couvert, 4 partiels, 0 non livré** ;
les critères de réussite **1 couvert, 3 partiels, 0 non livré**.
Leurs réserves de preuve restent distinctes de l'absence fonctionnelle d'une commande.

## 7. Vérifications exécutées

Commande exécutée à la racine du dépôt le **15 décembre 2026** :

```powershell
dotnet test --no-restore --logger "console;verbosity=normal"
```

L'option `--no-restore` utilise les dépendances déjà présentes ; la compilation n'est pas désactivée.
Code de sortie : **0**.

| Ensemble | Méthodes identifiées | Cas réussis | Cas échoués | Cas ignorés |
|---|---:|---:|---:|---:|
| Domaine, TST-01 à TST-23 | 23 | 41 | 0 | 0 |
| Composant Blazor avec bUnit, TST-24 à TST-35 | 12 | 26 | 0 | 0 |
| **Total** | **35** | **67** | **0** | **0** |

- **Exécutés** : lecture des sources, du code et des assertions ; compilation et tests des deux projets.
  Les théories expliquent les 67 cas pour 35 méthodes identifiées.
- **Échoués** : aucun cas de test.
- **Non exécutés ici** : démarrage de l'application cible, parcours navigateur, téléphone physique,
  mesure de la minute, revue cliente et vérification exhaustive d'accessibilité ou de langue.
  Les contrôles navigateur antérieurs du document 04 restent des résultats rapportés, pas une nouvelle exécution.
- **Sans test de réalisation** : commande acceptée, numéro, vidage après commande, conservation et courriel.
  TST-34 réussit en vérifiant leur indisponibilité ; il ne valide pas leur livraison.

## 8. Prochaines étapes proposées, par priorité

Ce sont des recommandations pour la suite, par exemple un sprint 2, et non de nouveaux engagements de la cliente.

1. **Trancher les décisions nécessaires à la commande** : Q9, Q10, traitement d'un échec d'envoi,
   et informations utiles au rappel, pour éviter de coder une règle implicite.
2. **Livrer la commande sans paiement** : BES-26, BES-27, BES-28 et BES-30 ensemble,
   avec courriel obligatoire selon Q2 ; vérifier succès, refus et échec d'envoi sans perte de panier injustifiée.
3. **Livrer la conservation du panier** : BES-29 selon Q3 ; tester restauration et limites des 7 jours.
4. **Résoudre le cas promotionnel bloqué et confirmer les arrondis** : BES-19, Q5 à Q7 et CRS-02 ;
   adapter les tests aux décisions, sans les présenter comme déjà acquises.
5. **Valider les produits et les étiquettes** : Q8/Q11, BES-04 à BES-06 ;
   remplacer les données fictives seulement après obtention ou acceptation du contenu.
6. **Faire la recette de présentation et d'accès** : Q4, Q12/Q13, BES-03, BES-12, BES-15, BES-16,
   CTR-04 et CRS-01 ; vérifier le téléphone, le panier au défilement, la langue et le parcours chronométré.
7. **Compléter les preuves et faire accepter l'état** : CTR-01 à CTR-03, CRS-03 et liens de traçabilité ;
   rejouer les tests et mettre à jour cette matrice après chaque livraison.

## 9. Vérification finale — besoins non livrés et partiels

### ❌ Non livrés

- **BES-26** : aucune commande ne peut être confirmée, le bouton reste désactivé.
- **BES-27** : aucun numéro de commande n'est attribué.
- **BES-28** : aucun vidage du panier n'est déclenché par une commande acceptée.
- **BES-29** : le panier n'est pas conservé et restauré pendant les 7 jours confirmés.
- **BES-30** : le courriel obligatoire n'est ni saisi ni validé, et aucune confirmation n'est envoyée.

### 🟡 Partiels

- **BES-03** : la présentation existe, mais sa clarté pour le public visé n'est pas vérifiée.
- **BES-04** : les cartes sont visibles à l'arrivée, mais leur catalogue fictif n'est pas validé.
- **BES-05** : noms, prix et descriptions sont affichés et testés, mais les contenus restent à valider.
- **BES-06** : le code permet une étiquette, mais aucun produit étiqueté ni test du rendu n'est livré.
- **BES-12** : le panier est sur la même page, sans garantie de visibilité permanente et sous les cartes sur téléphone.
- **BES-15** : les textes observés sont français, sans vérification exhaustive de tous les états du site.
- **BES-16** : une adaptation aux petits écrans existe, mais la recette téléphone et les modalités d'accès restent à confirmer.
- **BES-19** : le message fonctionne sans code actif, mais le traitement d'un code invalide avec code actif reste bloqué.
