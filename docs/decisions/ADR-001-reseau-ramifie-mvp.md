# ADR-001 — Réseau ramifié pour le MVP

- **Statut :** accepté
- **Date :** 2026-12-21
- **Décideur :** propriétaire du projet
- **Portée :** première version de BTP_Projets

## Contexte

Le logiciel doit aider au dimensionnement des réseaux d'adduction et de distribution d'eau. Les réseaux ramifiés et les réseaux maillés impliquent des périmètres de calcul différents. La première version doit rester suffisamment ciblée pour que les résultats puissent être testés et vérifiés.

## Décision

Le propriétaire confirme que le MVP prend en charge les **réseaux ramifiés**.

Les réseaux maillés sont explicitement exclus du MVP. Leur prise en charge pourra faire l'objet d'une décision ultérieure et d'une évolution séparée.

## Conséquences

- Le modèle de réseau et les cas d'utilisation du MVP seront limités à une topologie ramifiée sans boucle.
- Le moteur devra vérifier la cohérence et la connexité de la topologie avant de calculer.
- Les demandes des nœuds et la conservation du débit devront être traitées avec une convention de signe et des règles documentées.
- Le produit ne devra pas laisser croire qu'un réseau maillé est pris en charge.
- Les hypothèses complémentaires (source unique, écoulement permanent, fluide incompressible) restent à confirmer et ne sont pas implicitement approuvées par cette décision.

## Décisions non couvertes

Cette ADR ne choisit pas :
- la méthode de perte de charge (Darcy-Weisbach ou Hazen-Williams) ;
- les seuils admissibles de vitesse ou de pression ;
- le référentiel réglementaire ou la zone géographique cible ;
- le type d'application (web ou desktop) ;
- le runtime .NET, la base de données ou le modèle commercial.

## Vérification

La conformité à cette décision devra être démontrée par des tests de validation topologique : cycle détecté, nœud inaccessible, tronçon orphelin et arbre ramifié valide.
