# 4. Plan de vérification

**Statut :** plan de vérification, partiellement matérialisé par les tests du moteur de conduite et du validateur topologique. Les tests ne sont considérés comme réussis qu'après exécution effective.

## 4.1 Vérification scientifique

Constituer un jeu de cas de référence indépendants, calculés manuellement ou validés par une source technique fiable. Chaque cas doit inclure les entrées, unités, méthode, résultat attendu, tolérance et provenance.

Cas minimaux :
- conversion m³/h vers m³/s et mm vers m ;
- section et vitesse dans une conduite circulaire ;
- continuité à un nœud ;
- nombre de Reynolds en régime laminaire et turbulent ;
- facteur de frottement laminaire 64/Re ;
- facteur turbulent par Colebrook-White ;
- perte de charge Darcy-Weisbach ;
- bilan de charge entre deux points ;
- cas limites : débit nul, diamètre nul, viscosité nulle, rugosité invalide, valeurs non finies et données incohérentes ;
- refus explicite du domaine de transition.

## 4.2 Tests logiciels

- Tests unitaires des formules et validations du moteur.
- Tests de propriétés : Q = vA, conservation de masse et cohérence dimensionnelle.
- Tests de non-régression sur chaque cas de référence.
- Tests d'intégration de la persistance et des exports lorsque ces composants seront approuvés.

### 4.2.1 Couverture topologique ajoutée

Le projet de tests contient des cas pour :
- un réseau à un tronçon et un arbre ramifié valides ;
- la détection d'un cycle ;
- un nœud isolé et plusieurs composantes connexes ;
- une extrémité de tronçon inconnue ;
- les identifiants de nœuds et de tronçons dupliqués ;
- des tronçons parallèles et un tronçon auto-référencé ;
- un réseau vide ;
- une altitude non finie.

Ces cas sont écrits mais leur réussite reste conditionnée à l'exécution effective avec le SDK .NET 10.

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
