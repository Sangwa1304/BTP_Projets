# 3. Proposition d'architecture

**Statut :** proposition non approuvée. La topologie ramifiée du MVP est confirmée ; les choix de plateforme et de persistance ne le sont pas.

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
| Runtime | Version LTS de .NET à confirmer au démarrage | À confirmer |
| Interface web | ASP.NET Core / Blazor | Proposition |
| Interface desktop | .NET desktop | Alternative non arbitrée |
| Persistance | PostgreSQL ou SQLite pour un prototype local | À arbitrer selon déploiement |
| Accès aux données | EF Core si persistance relationnelle retenue | Proposition |
| Rapports | PDF/Excel après choix des besoins | À confirmer |
| Tests | xUnit ou NUnit | Proposition |
| CI | GitHub Actions | Proposition |

## 3.3 Découpage logique envisagé

- **Domain :** projets d'étude, nœuds, tronçons, demandes, propriétés des fluides, hypothèses et topologie ramifiée.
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
- Les cycles, connexions orphelines et nœuds non atteignables depuis la source doivent être détectés avant le calcul.

## 3.5 Décisions requises avant le développement applicatif

1. Application web ou desktop.
2. Méthode de pertes de charge retenue pour le MVP.
3. Référentiel de dimensionnement et zone géographique cible.
4. Hypothèses de fonctionnement : source unique, régime permanent, fluide incompressible.
5. Besoin d'un fonctionnement hors ligne.
6. Utilisateurs, rôles et besoin de comptes.
7. Modèle de distribution et de commercialisation.

## 3.6 Risques

- Des critères métier inventés peuvent produire des recommandations dangereuses.
- La méthode de pertes de charge et ses coefficients doivent être explicités.
- Des unités incohérentes peuvent produire des résultats plausibles mais faux.
- Un rapport sans hypothèses ni méthode n'est pas auditable.
- Une topologie mal validée peut conduire à des débits incorrects en aval.
