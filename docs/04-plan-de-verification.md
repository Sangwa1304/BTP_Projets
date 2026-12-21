# 4. Plan de vérification

**Statut :** plan proposé. Aucun test logiciel n'a encore été exécuté car le code applicatif n'est pas initialisé.

## 4.1 Vérification scientifique

Constituer un jeu de cas de référence indépendants, calculés manuellement ou validés par une source technique fiable. Chaque cas doit inclure les entrées, unités, méthode, résultat attendu, tolérance et provenance.

Cas minimaux :
- conversion m³/h vers m³/s et mm vers m ;
- section et vitesse dans une conduite circulaire ;
- continuité à un nœud ;
- nombre de Reynolds en régime laminaire et turbulent ;
- perte de charge Darcy-Weisbach en régime laminaire ;
- pertes singulières ;
- bilan de charge entre deux points ;
- cas limites : diamètre nul, viscosité nulle, valeurs non finies et données incohérentes.

## 4.2 Tests logiciels

- Tests unitaires des conversions et formules.
- Tests de validation des entrées.
- Tests de propriétés : Q = vA, conservation de masse et cohérence dimensionnelle.
- Tests de non-régression sur chaque cas de référence.
- Tests d'intégration de la persistance et des exports lorsque ces composants seront approuvés.

## 4.3 Vérification de l'application

- Création, sauvegarde et réouverture d'un projet.
- Modification des nœuds et tronçons.
- Recalcul après modification d'une donnée.
- Affichage des avertissements et erreurs.
- Génération d'un rapport qui reproduit les hypothèses et résultats affichés.

## 4.4 Statuts de validation

Chaque vérification sera rapportée comme :
- **Réussi :** exécutée et passée.
- **Échoué :** exécutée et échouée, avec résultat observé.
- **Non exécuté :** non lancée.
- **Indisponible :** environnement ou matériel manquant.
- **Partiellement vérifié :** seule une partie explicitement décrite a été contrôlée.

Aucun calcul ne sera qualifié de validé professionnellement sur la seule base d'une compilation ou de tests unitaires.
