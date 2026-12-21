# 1. Cadrage produit

**Statut :** cadrage initial, avec périmètre topologique et méthode de pertes linéaires confirmés par le propriétaire.  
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

## 1.3 Objectifs fonctionnels

1. Créer et gérer des projets d'étude.
2. Définir les unités, les hypothèses et les critères de calcul du projet.
3. Définir les nœuds : altitude, demande, pression de référence et caractéristiques pertinentes.
4. Définir les tronçons : nœuds amont/aval, longueur, diamètre intérieur, matériau, rugosité et accessoires.
5. Calculer les débits et vitesses selon la topologie et les demandes saisies.
6. Calculer les pertes de charge et les charges/pressions aux nœuds selon la méthode retenue.
7. Signaler les données manquantes, incohérences et résultats hors critères.
8. Générer un rapport présentant les entrées, hypothèses, méthode, résultats et limites.

## 1.4 Périmètre topologique du MVP

**Décision confirmée par le propriétaire : réseau ramifié.** Voir [ADR-001](decisions/ADR-001-reseau-ramifie-mvp.md).

Le MVP ne résoudra pas les réseaux maillés. Le réseau ramifié sera représenté par une topologie sans boucle. Les règles exactes de validation de la source, des branches, des nœuds terminaux et des demandes seront détaillées dans la spécification technique avant implémentation.

Le choix d'une source unique et d'un écoulement permanent incompressible est une hypothèse de modélisation proposée, pas encore une exigence approuvée.

## 1.5 Hors périmètre initial

- Résolution CFD tridimensionnelle.
- Réseaux maillés et calcul itératif des boucles.
- Pilotage temps réel de capteurs ou d'équipements.
- Commande automatique de pompes ou de vannes.
- Production automatique de plans d'exécution certifiés.
- Garantie de conformité réglementaire sans référentiel local explicitement configuré et validé.

## 1.6 Critères de réussite proposés

- Les calculs unitaires sont reproductibles et couverts par des tests de référence.
- Chaque résultat peut être retracé jusqu'aux données d'entrée et à la méthode utilisée.
- Les unités sont explicites et les conversions testées.
- Les cas invalides sont refusés avec un message exploitable plutôt que de produire un résultat trompeur.
- Un rapport peut être généré sans perdre les hypothèses ou la version du moteur de calcul.
- La topologie ramifiée est validée avant tout calcul ; les cycles et tronçons déconnectés sont signalés.

## 1.7 Décisions métier et techniques encore ouvertes

| Sujet | État | Pourquoi c'est important |
|---|---|---|
| Type de réseau initial | Confirmé : ramifié | Limite le périmètre de résolution |
| Méthode des pertes linéaires | Confirmé : Darcy-Weisbach | Fixe la relation de calcul des pertes distribuées |
| Source unique | À confirmer | Définit les règles topologiques |
| Régime permanent et fluide incompressible | Hypothèse proposée | Définit les équations du moteur |
| Zone réglementaire cible | À confirmer | Les règles et pressions minimales varient |
| Critères de vitesse et pression | À confirmer | Ils ne doivent pas être inventés |
| Application web ou desktop | À confirmer | Impacte l'architecture et le déploiement |
| Fonctionnement hors ligne | À confirmer | Impacte la persistance et la distribution |
| Modèle commercial | À confirmer | Licence, abonnement ou autre |
| Langues de l'interface | Proposition : français | À confirmer avant conception UI détaillée |

## 1.8 Traçabilité des statuts

- **Confirmé :** explicitement demandé ou approuvé par le propriétaire.
- **Proposé :** recommandé, mais non approuvé.
- **À confirmer :** choix ayant un impact métier ou architectural.
- **Implémenté :** présent dans le dépôt.
- **Vérifié :** contrôlé par un test ou une procédure explicitement décrite.
