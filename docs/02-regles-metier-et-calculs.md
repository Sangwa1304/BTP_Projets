# 2. Règles métier et base de calcul

**Statut :** base scientifique initiale. Les critères de dimensionnement et méthodes applicables au produit restent à confirmer.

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

L'interface pourra accepter des unités usuelles (par exemple mm, m³/h, bar), mais les calculs du noyau devront utiliser une convention SI cohérente et tester toutes les conversions.

## 2.2 Relations fondamentales

Section circulaire :
A = π D² / 4

Débit volumique :
Q = v A

Vitesse moyenne :
v = Q / A

Équation de continuité pour un écoulement incompressible :
ΣQ entrant - ΣQ sortant = 0, en tenant compte des demandes ou apports au nœud selon une convention de signe documentée.

Nombre de Reynolds :
Re = ρ v D / μ = v D / ν

Pression hydrostatique relative :
p = ρ g h

Charge de pression :
p / (ρ g)

## 2.3 Énergie et pertes de charge

Équation d'énergie entre deux sections, sous forme de charge :
z₁ + p₁/(ρg) + α₁v₁²/(2g) + H_p
= z₂ + p₂/(ρg) + α₂v₂²/(2g) + H_t + h_L

où H_p représente la charge ajoutée par une pompe, H_t la charge retirée par une turbine si applicable et h_L les pertes de charge totales. Les conventions de signe et coefficients cinétiques devront être définis dans le moteur.

Perte linéaire de Darcy-Weisbach :
h_f = f (L/D) (v²/(2g))

Perte singulière :
h_s = K (v²/(2g))

La détermination du facteur de frottement f dépend du régime et de la rugosité relative ε/D. Le domaine laminaire utilise f = 64/Re pour un écoulement pleinement développé dans une conduite circulaire. En régime turbulent, la corrélation retenue doit être choisie, documentée et vérifiée contre des cas de référence.

## 2.4 Méthodes de dimensionnement à arbitrer

- **Darcy-Weisbach :** méthode fondée sur le facteur de frottement et le nombre de Reynolds, applicable à un large domaine si le facteur est correctement déterminé.
- **Hazen-Williams :** relation empirique couramment utilisée pour l'eau dans des conditions définies. Elle exige une convention d'unités et un coefficient C explicitement documentés.

Aucune méthode ne sera présentée comme norme universelle. Le choix par défaut, les unités, les domaines de validité et les coefficients devront être approuvés avant implémentation métier.

## 2.5 Types de réseau à distinguer

- **Conduite simple / réseau ramifié :** calcul de débit par tronçon à partir des demandes en aval et calcul de charge le long du parcours.
- **Réseau maillé :** nécessite une résolution itérative cohérente des équations de conservation aux nœuds et des pertes de charge dans les boucles.

Le premier périmètre devra être choisi explicitement. Un calcul de conduite simple ne doit pas être présenté comme une résolution de réseau maillé.

## 2.6 Contrôles de validité minimaux

- Diamètre intérieur strictement positif.
- Longueur non négative, et strictement positive si le modèle de tronçon l'exige.
- Masse volumique, viscosité et gravité strictement positives.
- Débits, pressions et altitudes avec unités explicites.
- Valeurs numériques finies (pas de NaN ni d'infini).
- Prévention des divisions par zéro et des conversions d'unités ambiguës.
- Refus ou avertissement explicite pour les conditions hors domaine d'une corrélation.

## 2.7 Exigences de traçabilité scientifique

Chaque résultat de calcul devra enregistrer ou exposer :
- les données d'entrée utilisées ;
- les unités d'origine et les unités internes ;
- la méthode et sa version ;
- les constantes et coefficients utilisés ;
- les étapes ou termes principaux du calcul ;
- les avertissements et limites de validité.

Les seuils de pression, vitesse, pertes admissibles et coefficients de sécurité ne sont pas définis ici : ils dépendent du référentiel et du contexte à approuver.
