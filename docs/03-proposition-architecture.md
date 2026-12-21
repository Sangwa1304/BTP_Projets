# 3. Proposition d'architecture

**Statut :** proposition non approuvée pour la plateforme complète. La topologie ramifiée et Darcy-Weisbach sont confirmés. Une première bibliothèque de calcul isolée est implémentée.

## 3.1 Principes

- C# comme langage principal, conformément à la demande initiale.
- Séparer les calculs scientifiques de l'interface afin de tester le moteur indépendamment.
- Garder les unités et conversions explicites.
- Éviter les dépendances externes dans les formules fondamentales lorsque le code .NET suffit.
- Ne pas introduire de moteur de simulation avancé tant que le périmètre réseau ne le justifie pas.
- Ne pas présenter un calcul de réseau ramifié comme une résolution de réseau maillé.

## 3.2 Option de stack proposée

| Zone | Option proposée | Statut |
|---|---|---|
| Langage | C# | Demandé par le propriétaire |
| Runtime du moteur initial | .NET 10 (net10.0) | Cible de prototype implémentée, choix global révisable |
| Interface web | ASP.NET Core / Blazor | Proposition |
| Interface desktop | .NET desktop | Alternative non arbitrée |
| Persistance | PostgreSQL ou SQLite pour un prototype local | À arbitrer selon déploiement |
| Accès aux données | EF Core si persistance relationnelle retenue | Proposition |
| Rapports | PDF/Excel après choix des besoins | À confirmer |
| Tests | xUnit | Utilisé dans le premier projet de tests |
| CI | GitHub Actions | Proposition |

.NET 10 est une version LTS prise en charge trois ans selon la documentation Microsoft. Le ciblage de la bibliothèque sur net10.0 est un choix de démarrage pour le moteur ; il ne tranche pas le choix futur web/desktop ni la stratégie de compatibilité. [Référence Microsoft](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview).

## 3.3 Découpage logique envisagé

- **Domain :** projets d'étude, nœuds, tronçons, demandes, propriétés des fluides, hypothèses et topologie ramifiée.
- **Calculation :** conversions, continuité, Reynolds, pertes de charge, bilan énergétique et validations scientifiques.
- **Application :** cas d'utilisation, orchestration, validation des entrées et génération des résultats.
- **Infrastructure :** persistance, export et intégrations retenues.
- **Presentation :** interface utilisateur et visualisations.

La bibliothèque actuellement créée est limitée au calcul d'une conduite circulaire droite avec Darcy-Weisbach. Elle ne constitue pas encore un modèle complet de réseau ni une application. Ce découpage reste conceptuel et n'autorise pas à créer prématurément toutes les couches.

## 3.4 Contrats à préserver

- Les fonctions du moteur doivent être déterministes pour des entrées identiques et une version de méthode identique.
- Les calculs ne doivent pas dépendre de l'interface ou de la base de données.
- Les résultats doivent exposer les unités.
- Les erreurs de domaine doivent être distinguées des erreurs techniques.
- Les méthodes de calcul doivent être sélectionnées explicitement, pas implicitement par une valeur magique.
- Les cycles, connexions orphelines et nœuds non atteignables depuis la source doivent être détectés avant le calcul du réseau.

## 3.5 Décisions requises avant le développement applicatif

1. Application web ou desktop.
2. Référentiel de dimensionnement et zone géographique cible.
3. Hypothèses de fonctionnement : source unique, régime permanent, fluide incompressible.
4. Besoin d'un fonctionnement hors ligne.
5. Utilisateurs, rôles et besoin de comptes.
6. Modèle de distribution et de commercialisation.

## 3.6 Risques

- Des critères métier inventés peuvent produire des recommandations dangereuses.
- Le régime de transition n'est pas calculé dans la première implémentation.
- Des unités incohérentes peuvent produire des résultats plausibles mais faux.
- Un rapport sans hypothèses ni méthode n'est pas auditable.
- Une topologie mal validée peut conduire à des débits incorrects en aval.
