# 2. Règles métier et base de calcul

**Statut :** base scientifique initiale. Darcy-Weisbach est confirmé pour les pertes linéaires du MVP ; les critères réglementaires de dimensionnement restent à confirmer.

## 2.1 Grandeurs et unités SI

| Grandeur | Symbole | Unité SI |
|---|---|---|
| Débit volumique | Q | m³/s |
| Vitesse moyenne | v | m/s |
| Diamètre intérieur | D | m |
| Section | A | m² |
| Longueur | L | m |
| Masse volumique | ρ | kg/m³ |
| Pression | p | Pa |
| Charge/hauteur | H | m |
| Accélération gravitationnelle | g | m/s² |
| Viscosité dynamique | μ | Pa·s |
| Viscosité cinématique | ν | m²/s |
| Rugosité absolue | ε | m |

L'interface pourra accepter des unités usuelles (par exemple mm, m³/h, bar), mais les calculs du noyau utilisent une convention SI cohérente. Les conversions d'interface seront testées lorsqu'elles seront implémentées.

## 2.2 Relations fondamentales

Section circulaire :

\[
A = \frac{\pi D^2}{4}
\]

Débit volumique :

\[
Q = v A
\]

Vitesse moyenne :

\[
v = \frac{Q}{A}
\]

Équation de continuité pour un écoulement incompressible :

\[
\sum Q_{entrant} - \sum Q_{sortant}=0
\]

La convention de signe et les demandes ou apports aux nœuds devront être documentés dans le modèle de réseau.

Nombre de Reynolds :

\[
Re = \frac{\rho v D}{\mu}
\]

Pression hydrostatique relative :

\[
p = \rho g h
\]

Charge de pression :

\[
\frac{p}{\rho g}
\]

## 2.3 Énergie et pertes de charge

Équation d'énergie entre deux sections, sous forme de charge :

\[
z_1 + \frac{p_1}{\rho g} + \alpha_1\frac{v_1^2}{2g} + H_p
= z_2 + \frac{p_2}{\rho g} + \alpha_2\frac{v_2^2}{2g} + H_t + h_L
\]

où \(H_p\) représente la charge ajoutée par une pompe, \(H_t\) la charge retirée par une turbine si applicable et \(h_L\) les pertes de charge totales.

### 2.3.1 Perte linéaire Darcy-Weisbach — méthode confirmée

\[
h_f = f \frac{L}{D}\frac{v^2}{2g}
\]

Le facteur de frottement de Darcy \(f\) dépend du régime d'écoulement et de la rugosité relative \(\varepsilon/D\).

- Régime laminaire : \(f=64/Re\), pour un écoulement pleinement développé dans une conduite circulaire.
- Régime turbulent : l'implémentation initiale résout l'équation de Colebrook-White :

\[
\frac{1}{\sqrt f}=-2\log_{10}\left(\frac{\varepsilon}{3.7D}+\frac{2.51}{Re\sqrt f}\right)
\]

La résolution numérique par dichotomie est utilisée pour obtenir une solution déterministe dans le domaine turbulent traité.

- Régime de transition : la première implémentation refuse les valeurs \(2300 \le Re \le 4000\), au lieu d'extrapoler une corrélation non approuvée.
- Débit nul : la perte linéaire est nulle ; le facteur de frottement est retourné à zéro par convention car il n'est pas requis dans ce cas.

Les seuils de régime ci-dessus sont des limites explicites de l'implémentation initiale et devront être comparés aux références techniques retenues avant validation métier.

### 2.3.2 Pertes non incluses dans la première tranche

La perte singulière :

\[
h_s=K\frac{v^2}{2g}
\]

est documentée comme relation de base, mais les accessoires, coefficients K, pompes et turbines ne sont pas calculés par le premier composant livré ici.

## 2.4 Autres méthodes

Hazen-Williams n'est pas retenue pour le calcul du MVP. Son ajout ultérieur nécessitera une décision distincte, avec unités, coefficient C et domaine de validité documentés.

## 2.5 Types de réseau à distinguer

- **Conduite simple / réseau ramifié :** calcul de débit par tronçon à partir des demandes en aval et calcul de charge le long du parcours.
- **Réseau maillé :** nécessite une résolution itérative cohérente des équations de conservation aux nœuds et des pertes de charge dans les boucles. Exclu du MVP (ADR-001).

### 2.5.1 Modèle topologique initial implémenté

Le modèle C# initial représente les nœuds par un identifiant et une altitude en mètres. Chaque tronçon porte un identifiant, un nœud amont, un nœud aval et une géométrie de conduite SI.

Le validateur topologique vérifie :
- la présence d'au moins un nœud ;
- l'unicité et la non-vacuité des identifiants de nœuds et de tronçons ;
- la finitude des altitudes ;
- l'existence des deux extrémités de chaque tronçon ;
- l'absence de tronçon auto-référencé et de tronçons parallèles entre la même paire de nœuds ;
- l'absence de cycle dans le graphe non orienté ;
- l'absence de nœud isolé et la connexité de l'ensemble.

La direction amont/aval est conservée dans les données, mais ce validateur ne lui attribue pas de signification hydraulique. Un réseau valide à ce stade est un graphe non orienté non vide, connexe et acyclique.

Ce contrôle ne détermine ni la source, ni les demandes nodales, ni les débits, ni le régime de fonctionnement. Il ne confirme donc pas les hypothèses de source unique, d'écoulement permanent ou de fluide incompressible, qui restent à confirmer. La validité géométrique détaillée des conduites demeure contrôlée par le calculateur hydraulique au moment du calcul.

## 2.6 Contrôles de validité minimaux

- Diamètre intérieur strictement positif.
- Longueur strictement positive pour le calcul d'une conduite.
- Rugosité absolue positive ou nulle et inférieure au diamètre intérieur.
- Masse volumique, viscosité et gravité strictement positives.
- Débit volumique positif ou nul.
- Valeurs numériques finies (pas de NaN ni d'infini).
- Prévention des divisions par zéro et des conversions d'unités ambiguës.
- Refus explicite des nombres de Reynolds dans le domaine de transition non couvert.

## 2.7 Traçabilité scientifique

Chaque résultat expose les données d'entrée SI, les grandeurs intermédiaires, la méthode et les limites de validité. Les seuils de pression, vitesse, pertes admissibles et coefficients de sécurité ne sont pas définis ici : ils dépendent du référentiel et du contexte à approuver.
