# 1. Cadrage produit

**Statut :** proposition de cadrage, à confirmer par le propriétaire.  
**Produit :** logiciel de dimensionnement des réseaux d'adduction et de distribution d'eau.  
**Dépôt :** BTP_Projets.

## 1.1 Problème visé

Les études de réseaux d'eau exigent de combiner les besoins des usagers, la topographie, les caractéristiques des conduites, les débits, les pressions et les pertes de charge. Le produit vise à centraliser ces données, automatiser les calculs répétitifs et rendre les résultats vérifiables.

Le logiciel est un outil d'aide à l'étude. Il ne remplace pas la validation d'un ingénieur habilité ni les prescriptions réglementaires applicables au site étudié.

## 1.2 Utilisateurs visés

- Ingénieurs et techniciens en hydraulique / BTP.
- Bureaux d'études.
- Entreprises de plomberie, adduction et distribution d'eau.
- Enseignants et étudiants, dans un mode pédagogique distinct si celui-ci est retenu.

## 1.3 Objectifs fonctionnels proposés

1. Créer et gérer des projets d'étude.
2. Définir les unités, les hypothèses et les critères de calcul du projet.
3. Définir les nœuds : altitude, demande, pression de référence et caractéristiques pertinentes.
4. Définir les tronçons : nœuds amont/aval, longueur, diamètre intérieur, matériau, rugosité et accessoires.
5. Calculer les débits et vitesses selon la topologie et les demandes saisies.
6. Calculer les pertes de charge et les charges/pressions aux nœuds selon la méthode retenue.
7. Signaler les données manquantes, incohérences et résultats hors critères.
8. Générer un rapport présentant les entrées, hypothèses, méthode, résultats et limites.

## 1.4 Hors périmètre initial proposé

- Résolution CFD tridimensionnelle.
- Pilotage temps réel de capteurs ou d'équipements.
- Commande automatique de pompes ou de vannes.
- Production automatique de plans d'exécution certifiés.
- Garantie de conformité réglementaire sans référentiel local explicitement configuré et validé.

## 1.5 Critères de réussite proposés

- Les calculs unitaires sont reproductibles et couverts par des tests de référence.
- Chaque résultat peut être retracé jusqu'aux données d'entrée et à la méthode utilisée.
- Les unités sont explicites et les conversions testées.
- Les cas invalides sont refusés avec un message exploitable plutôt que de produire un résultat trompeur.
- Un rapport peut être généré sans perdre les hypothèses ou la version du moteur de calcul.

## 1.6 Décisions métier ouvertes

| Sujet | État | Pourquoi c'est important |
|---|---|---|
| Zone réglementaire cible | À confirmer | Les règles et pressions minimales varient selon le contexte |
| Type de réseau initial | À confirmer | Gravitaire, refoulement ou réseau maillé n'ont pas le même périmètre |
| Méthodes de pertes de charge | À confirmer | Darcy-Weisbach, Hazen-Williams et leurs domaines d'emploi diffèrent |
| Critères de vitesse et pression | À confirmer | Ils ne doivent pas être inventés par le logiciel |
| Monnaie et modèle commercial | À confirmer | Sans impact sur le moteur scientifique initial |
| Langues de l'interface | Proposition : français | À confirmer avant conception UI détaillée |

## 1.7 Traçabilité des statuts

- **Confirmé :** explicitement demandé ou approuvé par le propriétaire.
- **Proposé :** recommandé, mais non approuvé.
- **À confirmer :** choix ayant un impact métier ou architectural.
- **Implémenté :** présent dans le dépôt.
- **Vérifié :** contrôlé par un test ou une procédure explicitement décrite.
