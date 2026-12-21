using System;
using System.Collections.Generic;
using System.Linq;
using ProjetGarage.classesMetier;
using ProjetGarage.coucheAccesBD;

namespace ProjetGarage.couchePresentation
{
    internal class Presentation
    {
        private readonly AccesBD bd = new AccesBD();

        public void MenuPrincipal()
        {
            int c;
            do
            {
                AccesConsole.CreerEcran("GARAGE AUTOMOBILE");
                Console.WriteLine("1 Clients\n2 Véhicules\n3 Rendez-vous\n4 Réparations\n5 Stock\n6 Facturation\n0 Quitter");
                c = AccesConsole.SaisirInt("Choix : ");

                switch (c)
                {
                    case 1: MenuClients(); break;
                    case 2: MenuVehicules(); break;
                    case 3: MenuRendezVous(); break;
                    case 4: MenuReparations(); break;
                    case 5: MenuStock(); break;
                    case 6: MenuFacturation(); break;
                    case 0: Console.WriteLine("Au revoir."); break;
                    default:
                        Console.WriteLine("Choix invalide.");
                        AccesConsole.Attendre();
                        break;
                }
            } while (c != 0);
        }

        private void Action(Action a)
        {
            try
            {
                a();
            }
            catch (Exception e)
            {
                Console.WriteLine("\nErreur : " + e.Message);

                if (e is ExceptionAccesBD x)
                    Console.WriteLine(x.GetDetails());
            }

            AccesConsole.Attendre();
        }

        private void AfficherLignes(List<string[]> lignes)
        {
            if (lignes.Count == 0)
            {
                Console.WriteLine("Aucun résultat.");
                return;
            }

            foreach (string[] ligne in lignes)
                Console.WriteLine(string.Join(" | ", ligne));
        }


        // CLIENTS

        private void MenuClients()
        {
            int c;
            do
            {
                AccesConsole.CreerEcran("GESTION DES CLIENTS");
                Console.WriteLine("1 Ajouter\n2 Modifier\n3 Supprimer\n4 Consulter tous les clients\n5 Rechercher un client\n0 Retour");
                c = AccesConsole.SaisirInt("Choix : ");

                switch (c)
                {
                    case 1: Action(AjouterClient); break;
                    case 2: Action(ModifierClient); break;
                    case 3: Action(SupprimerClient); break;

                    case 4:
                        Action(() =>
                        {
                            foreach (Personne p in bd.ListePersonne())
                                AfficherPersonne(p);
                        });
                        break;

                    case 5:
                        Action(() =>
                            AfficherPersonne(
                                bd.InfoPersonne(
                                    AccesConsole.SaisirChaine("Identifiant : "))));
                        break;
                }
            } while (c != 0);
        }

        private void AfficherPersonne(Personne p)
        {
            if (p == null)
            {
                Console.WriteLine("Client introuvable.");
                return;
            }

            Console.WriteLine(
                $"{p.NumeroClient} - {p.Nom} {p.Prenom} - GSM : {p.GSM} - " +
                $"{p.Adressepersonne?.Rue}, {p.Adressepersonne?.CodePostal} " +
                $"{p.Adressepersonne?.Localite}");
        }

        private Personne SaisirPersonne(string id = null)
        {
            if (id == null)
                id = AccesConsole.SaisirChaine(
                    "Identifiant (6 chiffres, sans zéro initial) : ");

            if (string.IsNullOrWhiteSpace(id) ||
                id.Length != 6 ||
                id[0] == '0' ||
                !id.All(char.IsDigit))
            {
                throw new Exception(
                    "L'identifiant doit comporter six chiffres et ne pas commencer par zéro.");
            }

            string nom = AccesConsole.SaisirChaine("Nom : ");
            string prenom = AccesConsole.SaisirChaine("Prénom : ");
            string gsm = AccesConsole.SaisirChaine("GSM : ");

            if (string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(prenom) ||
                string.IsNullOrWhiteSpace(gsm))
            {
                throw new Exception(
                    "Le nom, le prénom et le numéro de GSM sont obligatoires.");
            }

            string rue = AccesConsole.SaisirChaine("Rue : ");
            string codePostal = AccesConsole.SaisirChaine("Code postal : ");
            string localite = AccesConsole.SaisirChaine("Localité : ");

            if (string.IsNullOrWhiteSpace(rue) ||
                string.IsNullOrWhiteSpace(codePostal) ||
                string.IsNullOrWhiteSpace(localite))
            {
                throw new Exception(
                    "Tous les champs de l'adresse sont obligatoires.");
            }

            Adresse a = new Adresse(rue, codePostal, localite);

            return new Personne(id, nom, prenom, gsm, a);
        }

        private void AjouterClient()
        {
            bd.AjouterPersonne(SaisirPersonne());
            Console.WriteLine("Client ajouté avec succès.");
        }

        private void ModifierClient()
        {
            string id = AccesConsole.SaisirChaine("Identifiant : ");

            if (bd.InfoPersonne(id) == null)
            {
                Console.WriteLine("Client introuvable.");
                return;
            }

            Console.WriteLine(
                bd.ModifierPersonne(SaisirPersonne(id)) > 0
                ? "Client modifié avec succès."
                : "Aucune modification effectuée.");
        }

        private void SupprimerClient()
        {
            string id = AccesConsole.SaisirChaine("Identifiant : ");

            if (string.IsNullOrWhiteSpace(id))
                throw new Exception("L'identifiant est obligatoire.");

            Console.WriteLine(
                bd.SupprimerPersonne(id) > 0
                ? "Client supprimé."
                : "Client introuvable.");
        }


        // VEHICULES

        private void MenuVehicules()
        {
            int c;
            do
            {
                AccesConsole.CreerEcran("GESTION DES VEHICULES");
                Console.WriteLine("1 Ajouter\n2 Modifier\n3 Supprimer\n4 Consulter l'historique\n5 Véhicules d'un client\n0 Retour");
                c = AccesConsole.SaisirInt("Choix : ");

                switch (c)
                {
                    case 1: Action(AjouterVehicule); break;
                    case 2: Action(ModifierVehicule); break;

                    case 3:
                        Action(() =>
                        {
                            Console.WriteLine(
                                bd.SupprimerVehicule(
                                    AccesConsole.SaisirChaine("Immatriculation : ")) > 0
                                ? "Véhicule supprimé."
                                : "Véhicule introuvable.");
                        });
                        break;

                    case 4: Action(HistoriqueVehicule); break;
                    case 5: Action(AfficherVehiculesClient); break;
                }
            } while (c != 0);
        }

        private Vehicule SaisirVehicule(string immat = null)
        {
            if (immat == null)
                immat = AccesConsole.SaisirChaine("Immatriculation : ");

            if (string.IsNullOrWhiteSpace(immat))
                throw new Exception("L'immatriculation est obligatoire.");

            DateTime date = AccesConsole.SaisirDate(
                "Date de mise en circulation : ");

            decimal km = AccesConsole.SaisirDecimal("Kilométrage : ");

            string carburant = AccesConsole.SaisirChaine(
                "Carburant (essence/diesel/biocarburant/carburant gazeux) : ")
                .ToLowerInvariant();

            if (!new[] { "essence", "diesel", "biocarburant",
                         "carburant gazeux" }.Contains(carburant))
            {
                throw new Exception("Type de carburant invalide.");
            }

            if (date.Date > DateTime.Today || km <= 0)
                throw new Exception("Date ou kilométrage invalide.");

            string couleur = AccesConsole.SaisirChaine("Couleur : ");
            string marque = AccesConsole.SaisirChaine("Marque : ");
            string modele = AccesConsole.SaisirChaine("Modèle : ");

            if (string.IsNullOrWhiteSpace(couleur) ||
                string.IsNullOrWhiteSpace(marque) ||
                string.IsNullOrWhiteSpace(modele))
            {
                throw new Exception(
                    "La couleur, la marque et le modèle sont obligatoires.");
            }

            string idProprietaire =
                AccesConsole.SaisirChaine("Numéro du propriétaire : ");

            Personne proprietaire = bd.InfoPersonne(idProprietaire);

            if (proprietaire == null)
                throw new Exception("Client introuvable.");

            return new Vehicule(
                immat, marque, modele, date, km,
                carburant, couleur, proprietaire);
        }

        private void AjouterVehicule()
        {
            bd.AjouterVehicule(SaisirVehicule());
            Console.WriteLine("Véhicule ajouté avec succès.");
        }

        private void ModifierVehicule()
        {
            string id = AccesConsole.SaisirChaine("Immatriculation : ");

            Vehicule ancien = bd.InfoVehicule(id);

            if (ancien == null)
            {
                Console.WriteLine("Véhicule introuvable.");
                return;
            }

            Vehicule nouveau = SaisirVehicule(id);

            if (ancien.Kilometrage.HasValue &&
                nouveau.Kilometrage < ancien.Kilometrage)
            {
                throw new Exception(
                    "Le nouveau kilométrage doit être supérieur ou égal à l'ancien.");
            }

            Console.WriteLine(
                bd.ModifierVehicule(nouveau) > 0
                ? "Véhicule modifié."
                : "Modification refusée.");
        }

        private void AfficherVehiculesClient()
        {
            string id = AccesConsole.SaisirChaine("Identifiant du client : ");

            if (bd.InfoPersonne(id) == null)
            {
                Console.WriteLine("Client introuvable.");
                return;
            }

            List<Vehicule> vehicules = bd.ListeVehiculeClient(id);

            if (vehicules.Count == 0)
                Console.WriteLine("Ce client ne possède aucun véhicule.");

            foreach (Vehicule v in vehicules)
            {
                Console.WriteLine(
                    $"{v.Immatriculation} - {v.Marque} {v.Modele} - {v.Kilometrage} km");
            }
        }

        private void HistoriqueVehicule()
        {
            string id = AccesConsole.SaisirChaine("Immatriculation : ");

            if (bd.InfoVehicule(id) == null)
            {
                Console.WriteLine("Véhicule introuvable.");
                return;
            }

            AfficherLignes(bd.HistoriqueVehicule(id));
        }
        // RENDEZ-VOUS

        private void MenuRendezVous()
        {
            int c;
            do
            {
                AccesConsole.CreerEcran("GESTION DES RENDEZ-VOUS");
                Console.WriteLine("1 Ajouter\n2 Modifier\n3 Annuler\n4 Consulter le planning\n0 Retour");
                c = AccesConsole.SaisirInt("Choix : ");

                switch (c)
                {
                    case 1: Action(AjouterRendezVous); break;
                    case 2: Action(ModifierRendezVous); break;
                    case 3: Action(AnnulerRendezVous); break;
                    case 4:
                        Action(() => AfficherLignes(bd.Planning()));
                        break;
                }
            } while (c != 0);
        }

        private RendezVous SaisirRendezVous()
        {
            RendezVous r = new RendezVous();

            r.Immatriculation =
                AccesConsole.SaisirChaine("Immatriculation : ");

            if (bd.InfoVehicule(r.Immatriculation) == null)
                throw new Exception("Véhicule introuvable.");

            r.DateRendezVous = AccesConsole.SaisirDate("Date : ");

            if (r.DateRendezVous.Date < DateTime.Today)
                throw new Exception("La date ne peut pas être dans le passé.");

            r.Heure = AccesConsole.SaisirHeure("Heure (HH:mm) : ");
            r.Motif = AccesConsole.SaisirChaine("Motif : ");

            if (string.IsNullOrWhiteSpace(r.Motif))
                throw new Exception("Le motif est obligatoire.");

            r.Statut = AccesConsole.SaisirChaine(
                "Statut (prévu/confirmé) : ").ToLowerInvariant();

            if (r.Statut != "prévu" && r.Statut != "confirmé")
                throw new Exception(
                    "Statut invalide pour un nouveau rendez-vous.");

            return r;
        }

        private void AjouterRendezVous()
        {
            bd.AjouterRendezVous(SaisirRendezVous());
            Console.WriteLine("Rendez-vous ajouté.");
        }

        private void ModifierRendezVous()
        {
            string ancienneImmat =
                AccesConsole.SaisirChaine("Immatriculation actuelle : ");

            DateTime ancienneDate =
                AccesConsole.SaisirDate("Date actuelle : ");

            TimeSpan ancienneHeure =
                AccesConsole.SaisirHeure("Heure actuelle : ");

            RendezVous nouveau = new RendezVous();
            nouveau.Immatriculation = ancienneImmat;

            if (bd.InfoVehicule(nouveau.Immatriculation) == null)
                throw new Exception("Véhicule introuvable.");

            nouveau.DateRendezVous =
                AccesConsole.SaisirDate("Nouvelle date : ");

            if (nouveau.DateRendezVous.Date < DateTime.Today)
                throw new Exception("La date ne peut pas être dans le passé.");

            nouveau.Heure =
                AccesConsole.SaisirHeure("Nouvelle heure : ");

            nouveau.Motif =
                AccesConsole.SaisirChaine("Nouveau motif : ");

            if (string.IsNullOrWhiteSpace(nouveau.Motif))
                throw new Exception("Le motif est obligatoire.");

            nouveau.Statut = AccesConsole.SaisirChaine(
                "Nouveau statut (prévu/confirmé) : ").ToLowerInvariant();

            if (nouveau.Statut != "prévu" &&
                nouveau.Statut != "confirmé")
            {
                throw new Exception("Statut invalide.");
            }

            Console.WriteLine(
                bd.ModifierRendezVous(
                    ancienneImmat, ancienneDate, ancienneHeure, nouveau) > 0
                ? "Rendez-vous modifié."
                : "Rendez-vous introuvable ou non modifiable.");
        }

        private void AnnulerRendezVous()
        {
            string i = AccesConsole.SaisirChaine("Immatriculation : ");

            if (string.IsNullOrWhiteSpace(i))
                throw new Exception("L'immatriculation est obligatoire.");

            DateTime d = AccesConsole.SaisirDate("Date : ");
            TimeSpan h = AccesConsole.SaisirHeure("Heure : ");

            Console.WriteLine(
                bd.AnnulerRendezVous(i, d, h) > 0
                ? "Rendez-vous annulé."
                : "Rendez-vous introuvable ou non annulable.");
        }


        // REPARATIONS

        private void MenuReparations()
        {
            int c;
            do
            {
                AccesConsole.CreerEcran("GESTION DES REPARATIONS");
                Console.WriteLine(
                    "1 Ouvrir un ordre\n2 Clôturer un ordre\n3 Ajouter une intervention\n" +
                    "4 Affecter un mécanicien\n5 Consulter les interventions\n" +
                    "6 Réparations entre deux dates\n7 Réparations par mécanicien\n" +
                    "8 Utiliser une pièce\n9 Ajouter un mécanicien\n0 Retour");

                c = AccesConsole.SaisirInt("Choix : ");

                switch (c)
                {
                    case 1: Action(OuvrirReparation); break;
                    case 2: Action(CloturerReparation); break;
                    case 3: Action(AjouterIntervention); break;
                    case 4: Action(AffecterMecanicien); break;

                    case 5:
                        Action(() => AfficherLignes(bd.Interventions()));
                        break;

                    case 6:
                        Action(() =>
                        {
                            DateTime a = AccesConsole.SaisirDate("Du : ");
                            DateTime b = AccesConsole.SaisirDate("Au : ");

                            if (b < a)
                                throw new Exception("Période invalide.");

                            AfficherLignes(bd.ReparationsEntre(a, b));
                        });
                        break;

                    case 7:
                        Action(() =>
                            AfficherLignes(
                                bd.ReparationsMecanicien(
                                    AccesConsole.SaisirChaine("Matricule : "))));
                        break;

                    case 8: Action(UtiliserPiece); break;
                    case 9: Action(AjouterMecanicien); break;
                }
            } while (c != 0);
        }

        private void OuvrirReparation()
        {
            int n = AccesConsole.SaisirInt("Numéro de l'ordre : ");

            if (n <= 0)
                throw new Exception(
                    "Le numéro de l'ordre doit être positif.");

            DateTime date =
                AccesConsole.SaisirDate("Date d'ouverture : ");

            if (date.Date > DateTime.Today)
                throw new Exception(
                    "La date d'ouverture ne peut pas être future.");

            string immat = AccesConsole.SaisirChaine(
                "Immatriculation du rendez-vous lié : ");

            if (string.IsNullOrWhiteSpace(immat))
                throw new Exception("L'immatriculation est obligatoire.");

            DateTime dateRdv =
                AccesConsole.SaisirDate("Date du rendez-vous : ");

            TimeSpan heure =
                AccesConsole.SaisirHeure("Heure du rendez-vous : ");

            bd.OuvrirReparation(n, date, immat, dateRdv, heure);

            Console.WriteLine("Ordre ouvert et lié au rendez-vous.");
        }

        private void CloturerReparation()
        {
            int n = AccesConsole.SaisirInt("Numéro de l'ordre : ");

            if (n <= 0)
                throw new Exception(
                    "Le numéro de l'ordre doit être positif.");

            Console.WriteLine(
                bd.CloturerReparation(n, DateTime.Today) > 0
                ? "Ordre clôturé."
                : "Ordre introuvable ou déjà clôturé.");
        }

        private void AjouterIntervention()
        {
            Intervention i = new Intervention();

            i.Identifiant =
                AccesConsole.SaisirInt("Identifiant intervention : ");

            if (i.Identifiant <= 0)
                throw new Exception(
                    "L'identifiant de l'intervention doit être positif.");

            i.Description =
                AccesConsole.SaisirChaine("Description : ");

            if (string.IsNullOrWhiteSpace(i.Description))
                throw new Exception(
                    "La description de l'intervention est obligatoire.");

            i.TempsPrevu =
                AccesConsole.SaisirDecimal("Temps prévu : ");

            i.TempsReel =
                AccesConsole.SaisirDecimal("Temps réel : ");

            i.CoutHoraire =
                AccesConsole.SaisirDecimal("Coût horaire : ");

            if (i.TempsPrevu <= 0 ||
                i.TempsReel <= 0 ||
                i.CoutHoraire <= 0)
            {
                throw new Exception(
                    "Les temps et le coût horaire doivent être positifs.");
            }

            i.NumeroReparation =
                AccesConsole.SaisirInt("Numéro réparation : ");

            if (i.NumeroReparation <= 0)
                throw new Exception(
                    "Le numéro de réparation doit être positif.");

            i.MatriculeMecanicien =
                AccesConsole.SaisirChaine("Matricule mécanicien : ");

            if (string.IsNullOrWhiteSpace(i.MatriculeMecanicien))
                throw new Exception(
                    "Le matricule du mécanicien est obligatoire.");

            bd.AjouterIntervention(i);

            Console.WriteLine("Intervention ajoutée.");
        }

        private void AfficherInterventions()
        {
            AfficherLignes(bd.Interventions());
        }

        private void AffecterMecanicien()
        {
            int id = AccesConsole.SaisirInt(
                "Identifiant de l'intervention : ");

            if (id <= 0)
                throw new Exception(
                    "L'identifiant de l'intervention doit être positif.");

            string matricule = AccesConsole.SaisirChaine(
                "Matricule du mécanicien : ");

            if (string.IsNullOrWhiteSpace(matricule))
                throw new Exception(
                    "Le matricule du mécanicien est obligatoire.");

            Console.WriteLine(
                bd.AffecterMecanicien(id, matricule) > 0
                ? "Mécanicien affecté."
                : "Intervention introuvable.");
        }

        private void UtiliserPiece()
        {
            int id = AccesConsole.SaisirInt(
                "Identifiant de l'intervention : ");

            if (id <= 0)
                throw new Exception(
                    "L'identifiant de l'intervention doit être positif.");

            string reference =
                AccesConsole.SaisirChaine("Référence de la pièce : ");

            if (string.IsNullOrWhiteSpace(reference))
                throw new Exception(
                    "La référence de la pièce est obligatoire.");

            int quantite =
                AccesConsole.SaisirInt("Quantité utilisée : ");

            if (quantite <= 0)
                throw new Exception("La quantité doit être positive.");

            bd.UtiliserPiece(id, reference, quantite);

            Console.WriteLine(
                "Pièce associée à l'intervention et stock mis à jour.");
        }

        private void AjouterMecanicien()
        {
            Personne p = SaisirPersonne();

            Mecanicien m = new Mecanicien();
            m.Personne = p;

            m.Matricule =
                AccesConsole.SaisirChaine("Matricule : ");

            m.Specialite =
                AccesConsole.SaisirChaine("Spécialité : ");

            m.DateEmbauche =
                AccesConsole.SaisirDate("Date d'embauche : ");

            if (string.IsNullOrWhiteSpace(m.Matricule) ||
                string.IsNullOrWhiteSpace(m.Specialite) ||
                m.DateEmbauche.Date > DateTime.Today)
            {
                throw new Exception(
                    "Le matricule et la spécialité sont obligatoires. " +
                    "La date d'embauche ne peut pas être future.");
            }

            bd.AjouterMecanicien(m);

            Console.WriteLine("Mécanicien ajouté avec succès.");
        }
        // STOCK

        private void MenuStock()
        {
            int c;
            do
            {
                AccesConsole.CreerEcran("GESTION DU STOCK");
                Console.WriteLine(
                    "1 Ajouter une pièce\n2 Modifier une pièce\n3 Supprimer une pièce\n" +
                    "4 Réapprovisionner\n5 Consulter les mouvements\n" +
                    "6 Pièces sous le seuil minimum\n7 Top 10 des pièces utilisées\n0 Retour");

                c = AccesConsole.SaisirInt("Choix : ");

                switch (c)
                {
                    case 1: Action(AjouterPiece); break;
                    case 2: Action(ModifierPiece); break;

                    case 3:
                        Action(() =>
                        {
                            string reference =
                                AccesConsole.SaisirChaine("Référence : ");

                            if (string.IsNullOrWhiteSpace(reference))
                                throw new Exception(
                                    "La référence est obligatoire.");

                            Console.WriteLine(
                                bd.SupprimerPiece(reference) > 0
                                ? "Pièce supprimée."
                                : "Pièce introuvable.");
                        });
                        break;

                    case 4: Action(Reapprovisionner); break;

                    case 5:
                        Action(() => AfficherLignes(bd.Mouvements()));
                        break;

                    case 6:
                        Action(() => AfficherLignes(bd.PiecesSousSeuil()));
                        break;

                    case 7:
                        Action(() => AfficherLignes(bd.TopPieces()));
                        break;
                }
            } while (c != 0);
        }

        private PieceDetachee SaisirPiece(bool nouvelle)
        {
            PieceDetachee p = new PieceDetachee();

            p.Reference =
                AccesConsole.SaisirChaine("Référence : ");

            p.Designation =
                AccesConsole.SaisirChaine("Désignation : ");

            if (string.IsNullOrWhiteSpace(p.Reference) ||
                string.IsNullOrWhiteSpace(p.Designation))
            {
                throw new Exception(
                    "La référence et la désignation sont obligatoires.");
            }

            p.PrixAchat =
                AccesConsole.SaisirDecimal("Prix d'achat : ");

            p.PrixVente =
                AccesConsole.SaisirDecimal("Prix de vente : ");

            p.SeuilMinimum =
                AccesConsole.SaisirInt("Seuil minimum : ");

            if (nouvelle)
                p.QuantiteStock =
                    AccesConsole.SaisirInt("Quantité initiale : ");

            if (p.PrixAchat <= 0 ||
                p.PrixVente <= 0 ||
                p.SeuilMinimum <= 0 ||
                (nouvelle && p.QuantiteStock <= 0))
            {
                throw new Exception(
                    "Les prix, le seuil et la quantité doivent être positifs.");
            }

            return p;
        }

        private void AjouterPiece()
        {
            bd.AjouterPiece(SaisirPiece(true));
            Console.WriteLine("Pièce ajoutée.");
        }

        private void ModifierPiece()
        {
            Console.WriteLine(
                bd.ModifierPiece(SaisirPiece(false)) > 0
                ? "Pièce modifiée."
                : "Pièce introuvable.");
        }

        private void Reapprovisionner()
        {
            string reference =
                AccesConsole.SaisirChaine("Référence : ");

            if (string.IsNullOrWhiteSpace(reference))
                throw new Exception(
                    "La référence de la pièce est obligatoire.");

            int quantite =
                AccesConsole.SaisirInt("Quantité à ajouter : ");

            if (quantite <= 0)
                throw new Exception(
                    "La quantité doit être positive.");

            bd.Reapprovisionner(reference, quantite);

            Console.WriteLine("Stock réapprovisionné.");
        }


        // FACTURATION

        private void MenuFacturation()
        {
            int c;
            do
            {
                AccesConsole.CreerEcran("GESTION DE LA FACTURATION");
                Console.WriteLine(
                    "1 Générer une facture\n2 Enregistrer un paiement\n" +
                    "3 Consulter les factures impayées\n0 Retour");

                c = AccesConsole.SaisirInt("Choix : ");

                switch (c)
                {
                    case 1:
                        Action(() =>
                        {
                            int nf = AccesConsole.SaisirInt(
                                "Numéro facture : ");

                            int nr = AccesConsole.SaisirInt(
                                "Numéro réparation terminée : ");

                            if (nf <= 0 || nr <= 0)
                                throw new Exception(
                                    "Les numéros de facture et de réparation doivent être positifs.");

                            bd.GenererFacture(nf, nr, DateTime.Today);

                            Console.WriteLine(
                                "Facture générée avec succès.");
                        });
                        break;

                    case 2:
                        Action(() =>
                        {
                            int numero = AccesConsole.SaisirInt(
                                "Numéro facture : ");

                            if (numero <= 0)
                                throw new Exception(
                                    "Le numéro de facture doit être positif.");

                            Console.WriteLine(
                                bd.EnregistrerPaiement(numero) > 0
                                ? "Paiement enregistré."
                                : "Facture introuvable ou déjà payée.");
                        });
                        break;

                    case 3:
                        Action(() =>
                            AfficherLignes(bd.FacturesImpayees()));
                        break;
                }
            } while (c != 0);
        }
    }
}