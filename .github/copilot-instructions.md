# Instructions Copilot — Conventions de développement

## Méthode de travail
- Rédige le code métier, les commentaires, la documentation et l'interface en français.
- Utilise des noms fictifs et des données de démonstration génériques, sans marques réelles.
- Réalise uniquement la tâche du prompt courant. Ne suppose aucun contexte d'une session précédente.
- Si une source nécessaire manque, indique l'étape à exécuter et arrête-toi.
- Préserve le courriel original (`docs/01-besoin.md`). Lui seul établit le besoin initial.
- Respecte les décisions confirmées. Si une ambiguïté bloque une règle, demande une clarification
  avant de la coder. Ne transforme pas un choix technique ou de sprint en exigence de la cliente.

## Traçabilité
- Relie chaque besoin (`BES-nn`), contrainte (`CTR-nn`) et critère de réussite (`CRS-nn`)
  à une citation exacte de la source.
- Relie chaque cas d'usage (`CU-nn`) à au moins un besoin et chaque règle (`RG-nn`) à un cas d'usage.
- Définis chaque identifiant dans sa source avant de le référencer. Ne renumérote pas les éléments existants.
- Chaque test porte `[Trait("Exigence", "RG-nn")]` (ou `CU-nn`) et `[Trait("Test", "TST-nn")]`.
- Signale les liens manquants et les écarts, même volontaires. Ne confonds pas présence et preuve.

## C# et .NET 8
- Active les références nullables et utilise les espaces de noms à portée de fichier.
- Préfère les `record` pour les objets valeur et les exceptions spécifiques aux valeurs sentinelles.
- Représente les montants en centimes entiers (`int` ou `long`), jamais en `double` ou `float`.
- Documente les types et méthodes publics en XML (`///`) : paramètres, retour et exceptions.
- Limite les méthodes à 30 lignes. Journalise avec `Microsoft.Extensions.Logging`, pas `Console.WriteLine`.

## Interface Blazor
- Privilégie une interface aérée : dégradé indigo → cyan, fond gris-bleu pâle, police Segoe UI,
  cartes arrondies, ombres douces et étiquettes colorées en forme de pilule.
- Utilise du CSS isolé par composant (`*.razor.css`), sans bibliothèque d'interface externe ni CDN.
- Assure un contraste suffisant, un focus visible, la navigation au clavier et des boutons-icônes
  dotés d'un `aria-label`.

## Tests
- Utilise xUnit sous `tests/`, des fichiers `<Type>Tests.cs` et des noms `Methode_Scenario_ResultatAttendu`.
- Couvre dans chaque fichier le cas nominal, au moins deux limites et un échec.
- Paramètre les limites avec `[Theory]` et `[InlineData]`. Ne teste pas les méthodes privées.
- Distingue les vérifications exécutées, échouées et non exécutées.

## Documentation et Mermaid
- Explique l'idée en langage simple, puis donne des étapes numérotées.
- Intègre les diagrammes Mermaid au Markdown. Ajoute un seul élément par étape et explique pourquoi.
- Réserve les flèches aux flux réels. Présente les options côte à côte, sans flèche.

## Sécurité et revue
- Valide et normalise les entrées à la frontière du domaine.
- N'utilise aucune donnée de paiement réelle. Ne journalise aucune donnée sensible et ne versionne aucun secret.
- En revue, concentre-toi sur la justesse, la sécurité, la traçabilité et la clarté de l'API publique.
  Laisse le formatage à `dotnet format`.
