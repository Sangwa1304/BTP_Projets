# ADR-002 — Darcy-Weisbach pour les pertes de charge

- **Statut :** accepté
- **Date :** 2026-12-21
- **Décideur :** propriétaire du projet
- **Portée :** moteur hydraulique du MVP

## Contexte

Le MVP couvre les réseaux ramifiés (ADR-001). Le moteur doit calculer les pertes de charge linéaires dans les conduites avec une méthode explicite et traçable.

## Décision

Le propriétaire confirme l'utilisation de **Darcy-Weisbach** pour le calcul des pertes de charge linéaires du MVP :

\[
h_f = f \frac{L}{D}\frac{v^2}{2g}
\]

Le facteur de frottement de Darcy dépend du nombre de Reynolds et de la rugosité relative.

## Conséquences

- Les entrées internes du moteur sont exprimées en unités SI.
- Le moteur calcule la section, la vitesse et le nombre de Reynolds.
- En régime laminaire pleinement développé dans une conduite circulaire, le facteur utilisé est \(f=64/Re\).
- En régime turbulent, le prototype utilise l'équation implicite de Colebrook-White résolue numériquement.
- Le régime de transition \(2300 \le Re \le 4000\) est explicitement refusé par cette première implémentation, faute de modèle de transition approuvé. Ce choix est une limite de l'implémentation, pas une règle réglementaire.
- Un débit nul retourne une perte nulle et un facteur nul conventionnel, car le facteur n'est pas nécessaire au calcul dans ce cas.
- Les pertes singulières, pompes, turbines, critères de pression/vitesse et le dimensionnement automatique du diamètre ne sont pas inclus dans cette première tranche.

## Baseline technique de l'implémentation

Le premier projet de calcul cible net10.0, proposé comme base LTS pour le développement. Ce choix technique reste révisable et ne vaut pas décision sur la future interface web ou desktop.

## Vérification attendue

- Tests de référence du facteur laminaire.
- Tests de calcul turbulent et de cohérence des résultats.
- Tests des limites de régime et des entrées invalides.
- Compilation et exécution des tests sur un SDK .NET 10.
