# BTP Projets — Dimensionnement des réseaux d'adduction d'eau

Application professionnelle destinée à aider les techniciens et bureaux d'études à préparer, calculer et documenter le pré-dimensionnement de réseaux d'adduction et de distribution d'eau.

> **Périmètre confirmé du MVP :** réseaux ramifiés. Les choix de calcul et de plateforme encore ouverts restent identifiés comme propositions ou décisions à prendre.

## Objectifs du produit

- Décrire un réseau ramifié sous forme de nœuds et de tronçons.
- Saisir les besoins en eau, les altitudes et les caractéristiques des conduites.
- Calculer les débits, vitesses, pressions et pertes de charge après validation des hypothèses de calcul.
- Identifier les tronçons ou nœuds qui ne satisfont pas les critères configurés.
- Produire des rapports traçables présentant les hypothèses, données d'entrée, méthodes et résultats.

## Référentiel documentaire

- [Cadrage produit](docs/01-cadrage-produit.md)
- [Règles métier et calculs](docs/02-regles-metier-et-calculs.md)
- [Proposition d'architecture](docs/03-proposition-architecture.md)
- [Plan de vérification](docs/04-plan-de-verification.md)
- [ADR-001 : réseau ramifié pour le MVP](docs/decisions/ADR-001-reseau-ramifie-mvp.md)

## Gouvernance

Le travail suit [Project Architecture Governance](https://github.com/Sangwa1304/Workspace_IA_Supervisor/blob/main/skills/project-architecture-governance/SKILL.md). Une proposition n'est pas une décision approuvée. Les exigences réglementaires locales, coefficients de dimensionnement et critères d'acceptation doivent être confirmés avant toute utilisation professionnelle des résultats.

## État actuel

- [x] Dépôt initialisé et documentation centralisée.
- [x] Périmètre topologique ramifié confirmé.
- [ ] Méthode de pertes de charge et hypothèses hydrauliques confirmées.
- [ ] Plateforme applicative et persistance approuvées.
- [ ] Moteur de calcul implémenté et testé.
- [ ] Interface utilisateur implémentée.
- [ ] Validation métier et préparation à la commercialisation.
