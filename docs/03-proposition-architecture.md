# 3. Proposition d'architecture

**Statut :** proposition non approuvée. Aucune technologie applicative n'est considérée comme une décision du propriétaire à ce stade.

## 3.1 Principes

- C# comme langage principal, conformément à la demande.
- Séparer les calculs scientifiques de l'interface afin de tester le moteur indépendamment.
- Garder les unités et conversions explicites.
- Éviter les dépendances externes dans les formules fondamentales lorsque le code .NET suffit.
- Ne pas introduire de moteur de simulation avancé tant que le périmètre réseau ne le justifie pas.

## 3.2 Option de stack proposée

| Zone | Option proposée | Statut |
|---|---|---|
| Langage | C# | Demandé par le propriétaire |
| Runtime | Version LTS de .NET à confirmer au démarrage | À confirmer |
| Interface web | ASP.NET Core / Blazor | Proposition |
| Persistance | PostgreSQL ou SQLite pour un prototype local | À arbitrer selon déploiement |
| Accès aux données | EF Core si persistance relationnelle retenue | Proposition |
| Rapports | PDF/Excel après choix des besoins | À confirmer |
| Tests | xUnit ou NUnit | Proposition |
| CI | GitHub Actions | Proposition |

## 3.3 Découpage logique envisagé

- **Domain :** projets d'étude, nœuds, tronçons, demandes, propriétés des fluides, hypothèses.
- **Calculation :** conversions, continuité, Reynolds, pertes de charge, bilan énergétique et validations scientifiques.
- **Application :** cas d'utilisation, orchestration, validation des entrées et génération des résultats.
- **Infrastructure :** persistance, export et intégrations retenues.
- **Presentation :** interface utilisateur et visualisations.

Ce découpage est conceptuel. Il ne constitue pas une autorisation d'ajouter cinq projets .NET ou des abstractions avant que le périmètre soit confirmé.

## 3.4 Contrats à préserver

- Les fonctions du moteur doivent être déterministes pour des entrées identiques et une version de méthode identique.
- Les calculs ne doivent pas dépendre de l'interface ou de la base de données.
- Les résultats doivent exposer les unités.
- Les erreurs de domaine doivent être distinguées des erreurs techniques.
- Les méthodes de calcul doivent être sélectionnées explicitement, pas implicitement par une valeur magique.

## 3.5 Décisions requises avant le développement applicatif

1. Application web, desktop ou autre.
2. Type de réseau couvert en première version.
3. Méthode de pertes de charge retenue pour le MVP.
4. Référentiel de dimensionnement et zone géographique cible.
5. Besoin d'un fonctionnement hors ligne.
6. Utilisateurs, rôles et besoin de comptes.
7. Modèle de distribution et de commercialisation.

## 3.6 Risques

- Des critères métier inventés peuvent produire des recommandations dangereuses.
- Un réseau maillé exige une méthode numérique et des tests de convergence.
- Des unités incohérentes peuvent produire des résultats plausibles mais faux.
- Un rapport sans hypothèses ni méthode n'est pas auditable.
