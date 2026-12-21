-- 1. Nombre de clients
SELECT COUNT(*) AS total_clients FROM personne;

-- 2. Véhicules par client
SELECT p.identifiant, p.nom, COUNT(v.immatriculation) AS total_vehicules
FROM personne p
LEFT JOIN vehicule v ON v.identifiantclient = p.identifiant
GROUP BY p.identifiant, p.nom
ORDER BY p.identifiant;

-- 3. Rendez-vous par statut
SELECT statut, COUNT(*) AS total
FROM rendezvous
GROUP BY statut;

-- 4. Réparations par état
SELECT etat, COUNT(*) AS total
FROM reparation
GROUP BY etat;

-- 5. Interventions par mécanicien
SELECT matricule_mecanicien, COUNT(*) AS total
FROM intervention
GROUP BY matricule_mecanicien;

-- 6. Top 10 des pièces les plus utilisées
SELECT p.reference, p.designation,
       COALESCE(SUM(n.quantite), 0) AS total_utilise
FROM piecedetachee p
LEFT JOIN necessite n ON n.referencepiece = p.reference
GROUP BY p.reference, p.designation
ORDER BY total_utilise DESC
LIMIT 10;

-- 7. Total des factures impayées
SELECT COUNT(*) AS nombre_factures_impayees,
       COALESCE(SUM(montanttvac), 0) AS total_impaye
FROM facture
WHERE statut = 'non payé';

-- 8. Réparations terminées sans facture
SELECT r.numero, r.etat
FROM reparation r
LEFT JOIN facture f ON f.numero_reparation = r.numero
WHERE r.etat = 'terminé'
AND f.numero IS NULL;

-- 9. Réparations facturées sans facture associée
SELECT r.numero
FROM reparation r
LEFT JOIN facture f ON f.numero_reparation = r.numero
WHERE r.etat = 'facturé'
AND f.numero IS NULL;