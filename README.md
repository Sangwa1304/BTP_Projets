# BTP Projets — Dimensionnement des réseaux d'adduction d'eau

Application professionnelle destinée à aider les techniciens et bureaux d'études à préparer, calculer et documenter le pré-dimensionnement de réseaux d'adduction et de distribution d'eau.

> **Périmètre confirmé du MVP :** réseaux ramifiés. **Méthode confirmée pour les pertes linéaires :** Darcy-Weisbach. Les choix de plateforme et les critères réglementaires restent ouverts.

## Objectifs du produit

- Décrire un réseau ramifié sous forme de nœuds et de tronçons.
- Saisir les besoins en eau, les altitudes et les caractéristiques des conduites.
- Calculer les débits, vitesses, pressions et pertes de charge après validation des hypothèses applicables.
- Identifier les tronçons ou nœuds qui ne satisfont pas les critères configurés.
- Produire des rapports traçables présentant les hypothèses, données d'entrée, méthodes et résultats.

## Référentiel documentaire

- [Cadrage produit](docs/01-cadrage-produit.md)
- [Règles métier et calculs](docs/02-regles-metier-et-calculs.md)
- [Proposition d'architecture](docs/03-proposition-architecture.md)
- [Plan de vérification](docs/04-plan-de-verification.md)
- [ADR-001 : réseau ramifié](docs/decisions/ADR-001-reseau-ramifie-mvp.md)
- [ADR-002 : Darcy-Weisbach](docs/decisions/ADR-002-darcy-weisbach.md)

## Gouvernance

Le travail suit [Project Architecture Governance](https://github.com/Sangwa1304/Workspace_IA_Supervisor/blob/main/skills/project-architecture-governance/SKILL.md). Une proposition n'est pas une décision approuvée. Les exigences réglementaires locales, coefficients de dimensionnement et critères d'acceptation doivent être confirmés avant toute utilisation professionnelle des résultats.

## Exécuter les tests du moteur

Avec le SDK .NET 10 installé :

```bash
dotnet test tests/BTP.Projets.Calculation.Tests/BTP.Projets.Calculation.Tests.csproj
```

## État actuel

- [x] Périmètre topologique ramifié confirmé.
- [x] Darcy-Weisbach confirmé pour les pertes linéaires.
- [x] Première bibliothèque C# de calcul hydraulique ajoutée.
- [x] Tests unitaires écrits pour les cas fondamentaux et limites.
- [ ] Compilation et exécution des tests.
- [ ] Modèle complet de réseau ramifié et calcul des débits aval.
- [ ] Pressions nodales, pertes singulières et dimensionnement automatique.
- [ ] Plateforme applicative, persistance et interface approuvées.
- [ ] Validation métier et réglementaire.
