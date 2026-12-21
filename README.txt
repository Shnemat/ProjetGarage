PROJET GARAGE - TRAVAIL 2, PARTIE 1

CONTENU
- classesMetier : Adresse, Personne, Vehicule, RendezVous, Reparation,
  Intervention, Mecanicien, PieceDetachee, Facture, MouvementStock.
- coucheAccesBD : AccesBD et ExceptionAccesBD.
- couchePresentation : Program, Presentation et AccesConsole.
- ProjetGarage.csproj : projet console .NET 10 avec Npgsql 11.

IMPORTANT AVANT UTILISATION
1. Gardez une copie de votre projet Visual Studio actuel.
2. Dans coucheAccesBD/AccesBD.cs, remplacez uniquement
   REMPlACER_PAR_VOTRE_MOT_DE_PASSE par votre mot de passe PostgreSQL local.
   Ne partagez pas ce mot de passe.
3. Le code cible la base ProjetGarage et utilise personne.codepostal
   (sans underscore), conformément à la colonne que vous avez confirmée
   dans votre base actuelle.
4. Ne relancez pas le script CREATE TABLE et ne supprimez pas la base.
5. Le projet utilise le package NuGet Npgsql version 11.0.0.
6. Les numéros des réparations, interventions, factures et mouvements sont
   demandés à l'utilisateur : le script SQL ne définit pas de séquences.

FONCTIONNALITES
Clients : ajouter, modifier, supprimer, consulter, rechercher.
Véhicules : ajouter, modifier, supprimer, historique, véhicules d'un client.
Rendez-vous : ajouter, modifier (clé composée actuelle), annuler, planning.
Réparations : ouvrir un ordre lié à un rendez-vous, clôturer, ajouter une
intervention, affecter un mécanicien, consulter les interventions, lister
les réparations entre deux dates et par mécanicien.
Stock : ajouter, modifier, supprimer une pièce, réapprovisionner, consulter
les mouvements, lister les pièces sous le seuil et top 10 des pièces utilisées.
Utilisation d'une pièce : associe la pièce à une intervention, diminue le stock
et crée un mouvement de sortie dans une transaction.
Facturation : générer une facture pour un ordre terminé, enregistrer un
paiement et consulter les factures impayées.

LIMITES / POINTS A CONNAITRE
- Dans le modèle SQL fourni, reparation est liée au véhicule via rendezvous.
  L'historique du véhicule suit donc ce lien.
- Le mécanicien doit déjà exister dans la table mecanicien avant son affectation
  à une intervention. L’ajout d’une intervention et son affectation vérifient
  également l’existence du mécanicien et l’état actif de la réparation.
- Les suppressions peuvent être refusées par PostgreSQL si des enregistrements
  dépendants existent.
- Le script SQL fourni impose quantite_stock > 0 : l’application ne permet donc
  pas de ramener le stock à zéro.
- L’identifiant de mouvement est demandé lors d’un réapprovisionnement et de
  l’utilisation d’une pièce. À l’ajout initial, il est calculé à partir du maximum
  existant, car le script ne définit pas de séquence.
- L'application est préparée à partir du script SQL fourni et de l'indication
  que la colonne personne de votre base actuelle s'appelle codepostal.
- Je n'ai pas pu lancer une compilation .NET dans cet environnement. Les
  fichiers ont été contrôlés structurellement, mais une compilation et des
  essais sur votre base réelle restent nécessaires dans Visual Studio.
