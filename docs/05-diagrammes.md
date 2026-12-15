# Diagrammes — panier en ligne

Sources : [02-analyse-besoin.md](./02-analyse-besoin.md), [03-clarification.md](./03-clarification.md) et
[04-cas-usage.md](./04-cas-usage.md). Aucun code applicatif n'est écrit ici.

## 1. Contexte

**Pourquoi ce diagramme ?** Il montre en un coup d'œil le système, les personnes qui l'utilisent et ce qui reste hors du site.

```mermaid
flowchart LR
    client("Client<br/>sans compte")
    site["Page de commande<br/>(produits, panier, montants)"]
    courriel("Système de courriel")
    proprio("Propriétaire<br/>épicerie fine")
    client -->|"parcourt, remplit le panier, commande"| site
    site -->|"demande l'envoi de la confirmation"| courriel
    courriel -->|"courriel de confirmation"| client
    proprio -.->|"rappelle pour le paiement (hors site)"| client
```

**Ce qu'on y lit :** le client interagit seul avec la page, sans compte (CTR-01), ce qui est visible par BES-01 et BES-03. Le système de courriel n'intervient qu'au moment de la confirmation (BES-30, CU-06). Le propriétaire n'a aucun flux avec le site : le paiement se fait par téléphone (CTR-02, EXC-03).

## 2. Cas d'usage

**Pourquoi ce diagramme ?** Il relie chaque acteur à ses cas d'usage, pour vérifier que chaque acteur a bien une responsabilité couverte. Les traits sont sans flèche, car ce sont des liens d'association, pas des flux.

```mermaid
flowchart LR
    client(["Client"])
    courriel(["Système de courriel"])
    subgraph cas ["Cas d'usage"]
        cu01["CU-01 Consulter les produits"]
        cu02["CU-02 Ajouter un produit au panier"]
        cu03["CU-03 Modifier les quantités ou retirer"]
        cu04["CU-04 Consulter le panier et les montants"]
        cu05["CU-05 Appliquer un code promo"]
        cu06["CU-06 Passer la commande"]
        cu07["CU-07 Retrouver son panier"]
    end
    client --- cu01
    client --- cu02
    client --- cu03
    client --- cu04
    client --- cu05
    client --- cu06
    client --- cu07
    courriel --- cu06
```

**Ce qu'on y lit :** le client est l'acteur principal des sept cas d'usage (CU-01 à CU-07). Le système de courriel n'apparaît que dans CU-06, pour la confirmation (BES-30). Le propriétaire n'a volontairement aucun cas d'usage dans cette version, car le paiement est hors site (CTR-02).

## 3. Séquence

**Pourquoi ce diagramme ?** Il suit le scénario d'acceptation de l'exemple de la cliente (scénario A). Chaque version ajoute une seule interaction à la précédente, jusqu'au résultat attendu : un total de 66,28 $ et une commande confirmée.

### Version 1 — Le client ouvre la page

**Pourquoi cette version ?** Point de départ : les produits doivent apparaître dès l'arrivée (BES-04).

```mermaid
sequenceDiagram
    actor Client
    participant Site as Page de commande
    Client->>Site: Ouvre la page
    Site-->>Client: Affiche les produits en cartes
```

### Version 2 — Ajout d'un sirop

**Pourquoi cette version ?** Premier ajout au panier : une ligne est créée avec une quantité de 1 (BES-07, CU-02).

```mermaid
sequenceDiagram
    actor Client
    participant Site as Page de commande
    Client->>Site: Ajoute 1 sirop d'érable ambré (18,50 $)
    Site-->>Client: Crée une ligne, quantité 1, sous-total 18,50 $
```

### Version 3 — Deuxième ajout du même sirop

**Pourquoi cette version ?** Elle montre la fusion des lignes identiques, demandée explicitement par la cliente (BES-08, RG-01).

```mermaid
sequenceDiagram
    actor Client
    participant Site as Page de commande
    Client->>Site: Ajoute le même sirop une deuxième fois
    Note over Site: Une seule ligne, quantité 2 (RG-01)
```

### Version 4 — Ajout du fromage

**Pourquoi cette version ?** Elle ajoute le second produit de l'exemple et fixe le sous-total à 53,00 $ (RG-04).

```mermaid
sequenceDiagram
    actor Client
    participant Site as Page de commande
    Client->>Site: Ajoute 1 fromage cendré du terroir (16,00 $)
    Site-->>Client: Sous-total 53,00 $
```

### Version 5 — Application du code ZAVA10

**Pourquoi cette version ?** Elle ajoute le rabais et montre que la livraison et les taxes se recalculent (BES-17, RG-05, RG-09, RG-11).

```mermaid
sequenceDiagram
    actor Client
    participant Site as Page de commande
    Client->>Site: Saisit le code ZAVA10
    Site-->>Client: Affiche le rabais 5,30 $ et le total 66,28 $
    Note over Site: Livraison 9,95 $ (sous 75 $), TPS 2,88 $, TVQ 5,75 $
```

### Version 6 — Saisie du courriel

**Pourquoi cette version ?** Le courriel est obligatoire avant de commander (BES-30, décision Q2).

```mermaid
sequenceDiagram
    actor Client
    participant Site as Page de commande
    Client->>Site: Saisit son courriel
```

### Version 7 — Passer la commande (résultat attendu)

**Pourquoi cette version ?** C'est le résultat final : une commande validée, une confirmation envoyée et un panier vidé (BES-26 à BES-28, RG-14, RG-15).

```mermaid
sequenceDiagram
    actor Client
    participant Site as Page de commande
    participant Courriel as Système de courriel
    Client->>Site: Clique sur « Passer la commande »
    Note over Site: Valide le courriel, attribue le numéro, vide le panier
    Site->>Courriel: Demande l'envoi du résumé de commande
    Courriel-->>Client: Courriel de confirmation
    Site-->>Client: Affiche le numéro de commande
```

**Ce qu'on y lit :** la version 3 illustre BES-08 et RG-01 ; la version 5 applique RG-05 et RG-09 ; la version 7 déclenche RG-14 et RG-15 (CU-06). Le résultat attendu est le total de 66,28 $ de la cliente (CRS-04, RG-12). Le scénario ne couvre pas CU-03 (modifier les quantités ou retirer), qui est illustré dans le diagramme d'états.

## 4. Modèle du domaine

**Pourquoi ce diagramme ?** Il déduit les objets et leurs liens à partir des cas d'usage et des règles. Il guidera l'étape 6. Les notes séparent les exigences de la cliente (RG) des propositions de conception.

```mermaid
classDiagram
    class Produit {
        +String nom
        +int prixCentimes
        +String description
        +String etiquette
    }
    class LignePanier {
        +int quantite
        +augmenter()
        +diminuer()
    }
    class Panier {
        +vider()
        +calculerMontants()
    }
    class CodePromo {
        +String code
        +int tauxRabaisPourcent
    }
    class Montants {
        +int sousTotalCentimes
        +int rabaisCentimes
        +int livraisonCentimes
        +int tpsCentimes
        +int tvqCentimes
        +int totalCentimes
    }
    class Commande {
        +String numero
        +String courriel
    }
    Panier "1" *-- "0..*" LignePanier : contient
    LignePanier "0..*" --> "1" Produit : référence
    Panier "0..*" --> "0..1" CodePromo : code actif
    Panier ..> Montants : produit
    Commande "1" ..> "1" Panier : créée à partir de
    note for LignePanier "Exigences : RG-01 une seule ligne par produit ; RG-02 quantité de 1 à 10"
    note for CodePromo "Exigence : RG-06 un seul code actif à la fois"
    note for Panier "Exigence : RG-15 le panier est vidé après la commande"
    note for Produit "Proposition : catalogue en attente (Q8)"
    note for Montants "Proposition de conception : montants en centimes entiers, non exigés par la cliente"
    note for Commande "Proposition : format du numéro en attente (Q9)"
```

**Ce qu'on y lit :** le panier contient des lignes, chacune renvoie à un produit (BES-07, BES-08, CU-02). Le code promo n'est lié qu'à un panier à la fois (BES-18, RG-06). La commande est créée à partir du panier (CU-06). Les attributs en centimes et la classe `Montants` sont des propositions de conception, distinctes des exigences RG.

## 5. Cycle de vie du panier

**Pourquoi ce diagramme ?** Il déduit les états du panier à partir des préconditions et résultats des cas d'usage. Il montre aussi les cas où une transition reste à confirmer.

```mermaid
stateDiagram-v2
    [*] --> Vide
    state "Panier vide" as Vide
    state "Panier actif" as Actif
    state "Commande validée" as Commandee
    state "Panier sauvegardé" as Sauvegarde
    Vide --> Actif : ajout d'un produit (CU-02)
    Actif --> Actif : ajout, plus ou moins dans la limite de 10 (CU-02, CU-03, RG-02)
    Actif --> Vide : dernière ligne retirée (CU-03, RG-03)
    Actif --> Actif : courriel absent ou invalide, refus (RG-14)
    Actif --> Commandee : Passer la commande avec courriel valide (CU-06)
    Commandee --> Vide : panier vidé (RG-15)
    Actif --> Sauvegarde : page fermée, même appareil et navigateur (BES-29)
    Sauvegarde --> Actif : page rouverte en moins de 7 jours (CU-07, RG-17)
    Sauvegarde --> Vide : plus de 7 jours (RG-17)
```

**Ce qu'on y lit :** un panier passe de vide à actif au premier ajout (CU-02) et retourne à vide après une commande validée (RG-15). La sauvegarde de 7 jours sur le même appareil relève de RG-17 (décision Q3). Restent à trancher : le comportement du bouton « Passer la commande » quand le panier est vide (Q10), et le refus d'une 11ᵉ unité (Q5), qui ne changent pas l'état mais le message affiché.

## 6. Calcul

**Pourquoi ce diagramme ?** Il montre l'ordre des calculs imposé par les règles, avec les montants de l'exemple A (la cliente, CRS-04) et de l'exemple B (seuil exact de 75,00 $, décision Q1).

```mermaid
flowchart TD
    A["Sous-total : 2 × 18,50 $ + 1 × 16,00 $<br/>RG-04 · Ex. A : 53,00 $ · Ex. B : 75,00 $"] --> B["Rabais ZAVA10 : 10 % des produits<br/>RG-05 · Ex. A : 5,30 $ · Ex. B : 0,00 $"]
    B --> C["Produits après rabais : sous-total − rabais<br/>RG-08 · Ex. A : 47,70 $ · Ex. B : 75,00 $"]
    C --> D{"Produits après rabais ≥ 75,00 $ ?<br/>RG-09"}
    D -->|"Non (Ex. A)"| E["Livraison : 9,95 $"]
    D -->|"Oui, 75,00 $ exact (Ex. B)"| F["Livraison : 0,00 $"]
    E --> G["Base taxable : produits après rabais + livraison<br/>RG-10 · Ex. A : 57,65 $ · Ex. B : 75,00 $"]
    F --> G
    G --> H["TPS : 5 % de la base, arrondie au cent<br/>RG-11 · Ex. A : 2,88 $ · Ex. B : 3,75 $"]
    G --> I["TVQ : 9,975 % de la base, arrondie au cent<br/>RG-11 · Ex. A : 5,75 $ · Ex. B : 7,48 $"]
    H --> J["Total : base + TPS + TVQ<br/>RG-12 · Ex. A : 66,28 $ · Ex. B : 86,23 $"]
    I --> J
    K["Décisions manquantes, sans transition inventée<br/>Q6 : arrondi d'une demi-valeur<br/>Q7 : arrondi du rabais"]
```

**Ce qu'on y lit :** l'ordre suit RG-04 à RG-12. Le seuil de 75 $ se calcule après rabais (Q1), et la livraison est calculée avant les taxes, qui s'appliquent aux produits et à la livraison (BES-24). L'exemple A donne 66,28 $ (CRS-04). Le bloc K n'est relié à aucun calcul : la règle d'arrondi d'une demi-valeur (Q6) n'a pas été tranchée, et aucun cas de l'exemple ne la touche.

## Vérification

| # | Diagramme | Cas d'usage couverts | Règles et exigences couvertes |
|---|---|---|---|
| 1 | Contexte | CU-01 à CU-07 (via les acteurs) | BES-01, BES-03, BES-30, CTR-01, CTR-02, EXC-03 |
| 2 | Cas d'usage | CU-01 à CU-07 | — (acteurs et associations) |
| 3 | Séquence (7 versions) | CU-01, CU-02, CU-04, CU-05, CU-06 | RG-01, RG-04, RG-05, RG-09, RG-12, RG-14, RG-15 ; CRS-02, CRS-04 |
| 4 | Modèle du domaine | CU-02 à CU-07 | RG-01, RG-02, RG-06, RG-15 |
| 5 | Cycle de vie | CU-02, CU-03, CU-06, CU-07 | RG-02, RG-03, RG-14, RG-15, RG-17 |
| 6 | Calcul | CU-04, CU-05 | RG-04, RG-05, RG-08, RG-09, RG-10, RG-11, RG-12 ; scénarios A et B |

**Non couverts par un diagramme** : RG-07 (code invalide), RG-13 (format des montants) et RG-16 (aucune donnée de paiement). Ce sont des règles d'affichage ou de non-collecte, sans transition ni calcul à représenter. CU-03 n'apparaît pas dans la séquence, mais il est couvert par le cycle de vie.

**Décisions manquantes signalées** : Q5 (message à la 11ᵉ unité), Q6 (arrondi d'une demi-valeur), Q7 (casse du code, remplacement, arrondi du rabais), Q8 (catalogue), Q9 (format du numéro), Q10 (bouton avec panier vide).
