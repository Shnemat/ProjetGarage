using System;
using System.Collections.Generic;
using Npgsql;
using ProjetGarage.classesMetier;

namespace ProjetGarage.coucheAccesBD
{
    internal class AccesBD
    {
        private readonly string chaineConnexion =
            "Host=localhost;Port=5432;Database=ProjetGarage;Username=postgres;Password=REMPLACER";

        private NpgsqlConnection Ouvrir()
        {
            var c = new NpgsqlConnection(chaineConnexion);
            c.Open();
            return c;
        }

        private static object Val(object v) => v ?? DBNull.Value;

        private int Exec(string sql, params (string n, object v)[] ps)
        {
            try
            {
                using (var c = Ouvrir())
                using (var q = new NpgsqlCommand(sql, c))
                {
                    foreach (var p in ps)
                        q.Parameters.AddWithValue(p.n, Val(p.v));

                    return q.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Erreur SQL", e.Message);
            }
        }

        private List<string[]> Lire(string sql, int nb, params (string n, object v)[] ps)
        {
            var res = new List<string[]>();

            try
            {
                using (var c = Ouvrir())
                using (var q = new NpgsqlCommand(sql, c))
                {
                    foreach (var p in ps)
                        q.Parameters.AddWithValue(p.n, Val(p.v));

                    using (var rd = q.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var a = new string[nb];

                            for (int i = 0; i < nb; i++)
                                a[i] = rd.IsDBNull(i) ? "" : Convert.ToString(rd.GetValue(i));

                            res.Add(a);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Erreur lecture SQL", e.Message);
            }

            return res;
        }

        private static DateTime? DN(string s) =>
            string.IsNullOrEmpty(s) ? (DateTime?)null : Convert.ToDateTime(s);

        private static decimal? DecN(string s) =>
            string.IsNullOrEmpty(s) ? (decimal?)null : Convert.ToDecimal(s);


        // CLIENTS

        public int AjouterPersonne(Personne p) =>
            Exec("INSERT INTO personne(identifiant,nom,prenom,gsm,rue,codepostal,localite) VALUES(@id,@n,@p,@g,@r,@cp,@l)",
                ("id", p.NumeroClient),
                ("n", p.Nom),
                ("p", p.Prenom),
                ("g", p.GSM),
                ("r", p.Adressepersonne?.Rue),
                ("cp", p.Adressepersonne?.CodePostal),
                ("l", p.Adressepersonne?.Localite));

        public int ModifierPersonne(Personne p) =>
            Exec("UPDATE personne SET nom=@n,prenom=@p,gsm=@g,rue=@r,codepostal=@cp,localite=@l WHERE identifiant=@id",
                ("id", p.NumeroClient),
                ("n", p.Nom),
                ("p", p.Prenom),
                ("g", p.GSM),
                ("r", p.Adressepersonne?.Rue),
                ("cp", p.Adressepersonne?.CodePostal),
                ("l", p.Adressepersonne?.Localite));

        public int SupprimerPersonne(string id)
        {
            try
            {
                using (var c = Ouvrir())
                using (var q = new NpgsqlCommand(
                    "DELETE FROM personne WHERE identifiant=@id", c))
                {
                    q.Parameters.AddWithValue("id", id);
                    return q.ExecuteNonQuery();
                }
            }
            catch (PostgresException e) when (e.SqlState == "23503")
            {
                throw new ExceptionAccesBD(
                    "Suppression impossible",
                    "Cette personne est encore associée à un véhicule ou à un mécanicien.");
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Suppression personne", e.Message);
            }
        }

        public Personne InfoPersonne(string id)
        {
            var a = Lire("SELECT identifiant,nom,prenom,gsm,rue,codepostal,localite FROM personne WHERE identifiant=@id",
                7, ("id", id));

            return a.Count == 0 ? null :
                new Personne(a[0][0], a[0][1], a[0][2], a[0][3],
                    new Adresse(a[0][4], a[0][5], a[0][6]));
        }

        public List<Personne> ListePersonne()
        {
            var a = Lire("SELECT identifiant,nom,prenom,gsm,rue,codepostal,localite FROM personne ORDER BY nom,prenom", 7);
            var l = new List<Personne>();

            foreach (var x in a)
                l.Add(new Personne(x[0], x[1], x[2], x[3],
                    new Adresse(x[4], x[5], x[6])));

            return l;
        }


        // VEHICULES

        public int AjouterVehicule(Vehicule v)
        {
            if (v.Proprietaire == null)
                throw new ExceptionAccesBD(
                    "Ajout véhicule",
                    "Le propriétaire est obligatoire.");

            return Exec(@"INSERT INTO vehicule
        (immatriculation,date_mise_circulation,kilometrage,
         carburant,couleur,marque,modele,identifiantclient)
        VALUES(@i,@d,@k,@ca,@co,@ma,@mo,@cl)",
                ("i", v.Immatriculation),
                ("d", v.DateMiseCirculation),
                ("k", v.Kilometrage),
                ("ca", v.Carburant),
                ("co", v.Couleur),
                ("ma", v.Marque),
                ("mo", v.Modele),
                ("cl", v.Proprietaire.NumeroClient));
        }

        public int ModifierVehicule(Vehicule v)
        {
            if (v.Proprietaire == null)
                throw new ExceptionAccesBD(
                    "Modification véhicule",
                    "Le propriétaire est obligatoire.");

            return Exec(@"UPDATE vehicule
                  SET date_mise_circulation=@d,
                      kilometrage=@k,
                      carburant=@ca,
                      couleur=@co,
                      marque=@ma,
                      modele=@mo,
                      identifiantclient=@cl
                  WHERE immatriculation=@i
                  AND (kilometrage IS NULL OR @k >= kilometrage)",
                ("i", v.Immatriculation),
                ("d", v.DateMiseCirculation),
                ("k", v.Kilometrage),
                ("ca", v.Carburant),
                ("co", v.Couleur),
                ("ma", v.Marque),
                ("mo", v.Modele),
                ("cl", v.Proprietaire.NumeroClient));
        }

        public int SupprimerVehicule(string id)
        {
            try
            {
                using (var c = Ouvrir())
                using (var q = new NpgsqlCommand(
                    "DELETE FROM vehicule WHERE immatriculation=@i", c))
                {
                    q.Parameters.AddWithValue("i", id);
                    return q.ExecuteNonQuery();
                }
            }
            catch (PostgresException e) when (e.SqlState == "23503")
            {
                throw new ExceptionAccesBD(
                    "Suppression impossible",
                    "Ce véhicule est encore référencé dans une autre table.");
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Suppression véhicule", e.Message);
            }
        }

        public Vehicule InfoVehicule(string id)
        {
            var a = Lire("SELECT immatriculation,marque,modele,date_mise_circulation,kilometrage,carburant,couleur,identifiantclient FROM vehicule WHERE immatriculation=@i",
                8, ("i", id));

            if (a.Count == 0)
                return null;

            return new Vehicule(a[0][0], a[0][1], a[0][2],
                DN(a[0][3]), DecN(a[0][4]), a[0][5], a[0][6],
                InfoPersonne(a[0][7]));
        }

        public List<Vehicule> ListeVehiculeClient(string id)
        {
            var a = Lire("SELECT immatriculation,marque,modele,date_mise_circulation,kilometrage,carburant,couleur,identifiantclient FROM vehicule WHERE identifiantclient=@id ORDER BY marque,modele",
                8, ("id", id));

            var l = new List<Vehicule>();

            foreach (var x in a)
                l.Add(new Vehicule(x[0], x[1], x[2],
                    DN(x[3]), DecN(x[4]), x[5], x[6],
                    InfoPersonne(x[7])));

            return l;
        }

        public List<string[]> HistoriqueVehicule(string id) =>
            Lire(@"SELECT rv.date_rendez_vous,rv.heure,rv.motif,rv.statut,
                          r.numero,r.etat,r.date_ouverture,r.date_cloture,
                          i.description,i.temps_reel
                   FROM rendezvous rv
                   LEFT JOIN reparation r ON r.numero=rv.numeroreparation
                   LEFT JOIN intervention i ON i.numero_reparation=r.numero
                   WHERE rv.immatriculation=@i
                   ORDER BY rv.date_rendez_vous,rv.heure",
                10, ("i", id));
        // RENDEZ-VOUS

        public int AjouterRendezVous(RendezVous r) =>
            Exec("INSERT INTO rendezvous(immatriculation,date_rendez_vous,heure,motif,statut,numeroreparation) VALUES(@i,@d,@h,@m,@s,@n)",
                ("i", r.Immatriculation),
                ("d", r.DateRendezVous),
                ("h", r.Heure),
                ("m", r.Motif),
                ("s", r.Statut),
                ("n", (object?)r.NumeroReparation ?? DBNull.Value));

        public int ModifierRendezVous(string ancienneImmat, DateTime ancienneDate,
            TimeSpan ancienneHeure, RendezVous r) =>
            Exec(@"UPDATE rendezvous
               SET immatriculation=@ni,date_rendez_vous=@nd,heure=@nh,motif=@m,statut=@s
               WHERE immatriculation=@ai AND date_rendez_vous=@ad AND heure=@ah
               AND numeroreparation IS NULL
               AND @s <> 'réalisé'",
                ("ni", r.Immatriculation),
                ("nd", r.DateRendezVous),
                ("nh", r.Heure),
                ("m", r.Motif),
                ("s", r.Statut),
                ("ai", ancienneImmat),
                ("ad", ancienneDate),
                ("ah", ancienneHeure));

        public int AnnulerRendezVous(string i, DateTime d, TimeSpan h) =>
            Exec("UPDATE rendezvous SET statut='annulé' WHERE immatriculation=@i AND date_rendez_vous=@d AND heure=@h AND statut<>'réalisé' AND numeroreparation IS NULL",
                ("i", i), ("d", d), ("h", h));

        public List<string[]> Planning() =>
            Lire("SELECT date_rendez_vous,heure,immatriculation,motif,statut,numeroreparation FROM rendezvous ORDER BY date_rendez_vous,heure", 6);


        // REPARATIONS, MECANICIENS ET INTERVENTIONS

        public int OuvrirReparation(int n, DateTime d, string immat,
    DateTime dateRdv, TimeSpan heure)
        {
            try
            {
                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    using (var q = new NpgsqlCommand(
                        @"INSERT INTO reparation(numero, date_ouverture, etat)
                  VALUES(@n, @d, 'ouvert')",
                        c, tx))
                    {
                        q.Parameters.AddWithValue("n", n);
                        q.Parameters.AddWithValue("d", d);
                        q.ExecuteNonQuery();
                    }

                    using (var q = new NpgsqlCommand(
                        @"UPDATE rendezvous
                  SET numeroreparation = @n
                  WHERE immatriculation = @i
                  AND date_rendez_vous = @d
                  AND heure = @h
                  AND numeroreparation IS NULL
                  AND statut IN ('prévu', 'confirmé')",
                        c, tx))
                    {
                        q.Parameters.AddWithValue("n", n);
                        q.Parameters.AddWithValue("i", immat);
                        q.Parameters.AddWithValue("d", dateRdv);
                        q.Parameters.AddWithValue("h", heure);

                        if (q.ExecuteNonQuery() == 0)
                            throw new Exception(
                                "Rendez-vous introuvable ou déjà lié à une réparation.");
                    }

                    tx.Commit();
                    return 1;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD(
                    "Ouverture d'une réparation", e.Message);
            }
        }

        public int AffecterMecanicien(int identifiant, string matricule)
        {
            try
            {
                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    int nb;

                    using (var q = new NpgsqlCommand(@"
                        UPDATE intervention i
                        SET matricule_mecanicien = @m
                        WHERE i.identifiant = @i
                        AND EXISTS (
                            SELECT 1 FROM mecanicien me
                            WHERE me.matricule = @m
                        )
                        AND EXISTS (
                            SELECT 1 FROM reparation r
                            WHERE r.numero = i.numero_reparation
                            AND r.etat IN ('ouvert', 'en cours')
                        )", c, tx))
                    {
                        q.Parameters.AddWithValue("m", matricule);
                        q.Parameters.AddWithValue("i", identifiant);

                        nb = q.ExecuteNonQuery();

                        if (nb == 0)
                            throw new Exception("Intervention inexistante, mécanicien inconnu ou réparation déjà clôturée.");
                    }

                    using (var st = new NpgsqlCommand(@"
                        UPDATE reparation
                        SET etat = 'en cours'
                        WHERE numero = (
                            SELECT numero_reparation
                            FROM intervention
                            WHERE identifiant = @i
                        )
                        AND etat = 'ouvert'", c, tx))
                    {
                        st.Parameters.AddWithValue("i", identifiant);
                        st.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return nb;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Affectation mécanicien", e.Message);
            }
        }

        public int UtiliserPiece(int intervention, string reference,
            int quantite)
        {
            try
            {
                if (quantite <= 0)
                    throw new Exception("La quantité doit être positive.");

                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    using (var verif = new NpgsqlCommand(@"
                        SELECT COUNT(*)
                        FROM intervention i
                        JOIN reparation r ON r.numero = i.numero_reparation
                        WHERE i.identifiant = @i AND r.etat = 'en cours'", c, tx))
                    {
                        verif.Parameters.AddWithValue("i", intervention);

                        if (Convert.ToInt32(verif.ExecuteScalar()) == 0)
                            throw new Exception("Intervention introuvable ou réparation non en cours.");
                    }

                    using (var u = new NpgsqlCommand(@"
                        UPDATE piecedetachee
                        SET quantite_stock = quantite_stock - @q
                        WHERE reference = @r AND quantite_stock >= @q", c, tx))
                    {
                        u.Parameters.AddWithValue("q", quantite);
                        u.Parameters.AddWithValue("r", reference);

                        if (u.ExecuteNonQuery() == 0)
                            throw new Exception("Pièce introuvable ou stock insuffisant.");
                    }

                    using (var n = new NpgsqlCommand(@"
                        INSERT INTO necessite(identifiantintervention, referencepiece, quantite)
                        VALUES(@i, @r, @q)
                        ON CONFLICT(identifiantintervention, referencepiece)
                        DO UPDATE SET quantite = necessite.quantite + EXCLUDED.quantite", c, tx))
                    {
                        n.Parameters.AddWithValue("i", intervention);
                        n.Parameters.AddWithValue("r", reference);
                        n.Parameters.AddWithValue("q", quantite);
                        n.ExecuteNonQuery();
                    }

                    using (var m = new NpgsqlCommand(@"
                        INSERT INTO mouvement_stock
                        (date_mouvement, type_mouvement, quantite, referencepiece)
                        VALUES(CURRENT_DATE, 'sortie', @q, @r)", c, tx))
                    {
                        m.Parameters.AddWithValue("q", quantite);
                        m.Parameters.AddWithValue("r", reference);
                        m.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return 1;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Utilisation d'une pièce", e.Message);
            }
        }

        public int CloturerReparation(int n, DateTime d)
        {
            try
            {
                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    int nb;

                    using (var q = new NpgsqlCommand(
                        "UPDATE reparation SET date_cloture=@d,etat='terminé' WHERE numero=@n AND etat='en cours' AND @d>=date_ouverture", c, tx))
                    {
                        q.Parameters.AddWithValue("n", n);
                        q.Parameters.AddWithValue("d", d);
                        nb = q.ExecuteNonQuery();
                    }

                    if (nb > 0)
                    {
                        using (var q = new NpgsqlCommand(
                            "UPDATE rendezvous SET statut='réalisé' WHERE numeroreparation=@n", c, tx))
                        {
                            q.Parameters.AddWithValue("n", n);
                            q.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                    return nb;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Clôture réparation", e.Message);
            }
        }
        public int AjouterMecanicien(Mecanicien m)
        {
            try
            {
                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    using (var q = new NpgsqlCommand(@"
                        INSERT INTO personne(identifiant,nom,prenom,gsm,rue,codepostal,localite)
                        VALUES(@id,@n,@p,@g,@r,@cp,@l)", c, tx))
                    {
                        q.Parameters.AddWithValue("id", m.Personne.NumeroClient);
                        q.Parameters.AddWithValue("n", m.Personne.Nom);
                        q.Parameters.AddWithValue("p", m.Personne.Prenom);
                        q.Parameters.AddWithValue("g", Val(m.Personne.GSM));
                        q.Parameters.AddWithValue("r", Val(m.Personne.Adressepersonne?.Rue));
                        q.Parameters.AddWithValue("cp", Val(m.Personne.Adressepersonne?.CodePostal));
                        q.Parameters.AddWithValue("l", Val(m.Personne.Adressepersonne?.Localite));
                        q.ExecuteNonQuery();
                    }

                    using (var q = new NpgsqlCommand(@"
                        INSERT INTO mecanicien(matricule,specialite,date_embauche,identifiantpersonne)
                        VALUES(@m,@s,@d,@p)", c, tx))
                    {
                        q.Parameters.AddWithValue("m", m.Matricule);
                        q.Parameters.AddWithValue("s", m.Specialite);
                        q.Parameters.AddWithValue("d", m.DateEmbauche);
                        q.Parameters.AddWithValue("p", m.Personne.NumeroClient);
                        q.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return 1;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Ajout mécanicien", e.Message);
            }
        }

        public int AjouterIntervention(Intervention i)
        {
            try
            {
                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    using (var q = new NpgsqlCommand(@"
                        INSERT INTO intervention(identifiant,description,temps_prevu,temps_reel,cout_horaire,numero_reparation,matricule_mecanicien)
                        SELECT @id,@d,@tp,@tr,@c,r.numero,@m
                        FROM reparation r
                        JOIN mecanicien me ON me.matricule=@m
                        WHERE r.numero=@r AND r.etat IN ('ouvert','en cours')", c, tx))
                    {
                        q.Parameters.AddWithValue("id", i.Identifiant);
                        q.Parameters.AddWithValue("d", i.Description ?? "");
                        q.Parameters.AddWithValue("tp", i.TempsPrevu);
                        q.Parameters.AddWithValue("tr", i.TempsReel);
                        q.Parameters.AddWithValue("c", i.CoutHoraire);
                        q.Parameters.AddWithValue("r", i.NumeroReparation);
                        q.Parameters.AddWithValue("m", i.MatriculeMecanicien);

                        if (q.ExecuteNonQuery() == 0)
                            throw new Exception("Réparation inexistante/terminée ou mécanicien inconnu.");
                    }

                    using (var q = new NpgsqlCommand(
                        "UPDATE reparation SET etat='en cours' WHERE numero=@r AND etat='ouvert'", c, tx))
                    {
                        q.Parameters.AddWithValue("r", i.NumeroReparation);
                        q.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return 1;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Ajout intervention", e.Message);
            }
        }

        public List<string[]> Interventions() =>
            Lire("SELECT identifiant,description,temps_prevu,temps_reel,cout_horaire,numero_reparation,matricule_mecanicien FROM intervention ORDER BY numero_reparation,identifiant", 7);

        public List<string[]> ReparationsEntre(DateTime d1, DateTime d2) =>
            Lire("SELECT numero,date_ouverture,date_cloture,etat,numero_facture FROM reparation WHERE date_ouverture BETWEEN @a AND @b ORDER BY date_ouverture",
                5, ("a", d1), ("b", d2));

        public List<string[]> ReparationsMecanicien(string m) =>
            Lire("SELECT DISTINCT r.numero,r.date_ouverture,r.date_cloture,r.etat FROM reparation r JOIN intervention i ON i.numero_reparation=r.numero WHERE i.matricule_mecanicien=@m ORDER BY r.date_ouverture",
                4, ("m", m));


        // STOCK

        public int ModifierPiece(PieceDetachee p) =>
            Exec(@"UPDATE piecedetachee
                   SET designation=@d,
                       prix_achat=@a,
                       prix_vente=@v,
                       seuil_min=@s
                   WHERE reference=@r",
                ("r", p.Reference),
                ("d", p.Designation),
                ("a", p.PrixAchat),
                ("v", p.PrixVente),
                ("s", p.SeuilMinimum));

        public int AjouterPiece(PieceDetachee p)
        {
            try
            {
                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    // Ajouter la pièce
                    using (var q = new NpgsqlCommand(@"
                        INSERT INTO piecedetachee
                        (reference, designation, prix_achat, prix_vente, quantite_stock, seuil_min)
                        VALUES(@r, @d, @a, @v, @q, @s)", c, tx))
                    {
                        q.Parameters.AddWithValue("r", p.Reference);
                        q.Parameters.AddWithValue("d", p.Designation ?? "");
                        q.Parameters.AddWithValue("a", p.PrixAchat);
                        q.Parameters.AddWithValue("v", p.PrixVente);
                        q.Parameters.AddWithValue("q", p.QuantiteStock);
                        q.Parameters.AddWithValue("s", p.SeuilMinimum);

                        q.ExecuteNonQuery();
                    }

                    // Enregistrer l'entrée initiale en stock
                    // L'identifiant du mouvement est généré automatiquement par PostgreSQL.
                    using (var m = new NpgsqlCommand(@"
                        INSERT INTO mouvement_stock
                        (date_mouvement, type_mouvement, quantite, referencepiece)
                        VALUES(CURRENT_DATE, 'entree', @q, @r)", c, tx))
                    {
                        m.Parameters.AddWithValue("q", p.QuantiteStock);
                        m.Parameters.AddWithValue("r", p.Reference);
                        m.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return 1;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD(
                    "Ajout pièce et entrée initiale en stock", e.Message);
            }
        }

        public int SupprimerPiece(string r)
        {
            try
            {
                using (var c = Ouvrir())
                using (var q = new NpgsqlCommand(
                    "DELETE FROM piecedetachee WHERE reference=@r", c))
                {
                    q.Parameters.AddWithValue("r", r);
                    return q.ExecuteNonQuery();
                }
            }
            catch (PostgresException e) when (e.SqlState == "23503")
            {
                throw new ExceptionAccesBD(
                    "Suppression impossible",
                    "Cette pièce est déjà utilisée dans une intervention ou possède des mouvements de stock.");
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Suppression pièce", e.Message);
            }
        }
        public int Reapprovisionner(string r, int q)
        {
            try
            {
                if (q <= 0)
                    throw new Exception("La quantité doit être positive.");

                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    using (var u = new NpgsqlCommand(
                        "UPDATE piecedetachee SET quantite_stock=quantite_stock+@q WHERE reference=@r", c, tx))
                    {
                        u.Parameters.AddWithValue("q", q);
                        u.Parameters.AddWithValue("r", r);

                        if (u.ExecuteNonQuery() == 0)
                            throw new Exception("Pièce introuvable.");
                    }

                    using (var m = new NpgsqlCommand(
                        @"INSERT INTO mouvement_stock
                          (date_mouvement,type_mouvement,quantite,referencepiece)
                          VALUES(CURRENT_DATE,'entree',@q,@r)", c, tx))
                    {
                        m.Parameters.AddWithValue("q", q);
                        m.Parameters.AddWithValue("r", r);
                        m.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return 1;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Réapprovisionnement", e.Message);
            }
        }

        public List<string[]> Mouvements() =>
            Lire("SELECT id_mouvement,date_mouvement,type_mouvement,quantite,referencepiece FROM mouvement_stock ORDER BY date_mouvement DESC", 5);

        public List<string[]> PiecesSousSeuil() =>
            Lire("SELECT reference,designation,quantite_stock,seuil_min FROM piecedetachee WHERE quantite_stock<seuil_min ORDER BY quantite_stock", 4);

        public List<string[]> TopPieces() =>
            Lire("SELECT p.reference,p.designation,SUM(n.quantite) FROM piecedetachee p JOIN necessite n ON n.referencepiece=p.reference GROUP BY p.reference,p.designation ORDER BY SUM(n.quantite) DESC LIMIT 10", 3);


        // FACTURATION

        public int GenererFacture(int nf, int nr, DateTime date)
        {
            try
            {
                using (var c = Ouvrir())
                using (var tx = c.BeginTransaction())
                {
                    decimal ht;

                    // Calcul du montant hors TVA
                    using (var q = new NpgsqlCommand(@"
                        SELECT COALESCE(SUM(i.temps_reel * i.cout_horaire), 0)
                        + COALESCE((
                            SELECT SUM(n.quantite * p.prix_vente)
                            FROM intervention ix
                            JOIN necessite n
                                ON n.identifiantintervention = ix.identifiant
                            JOIN piecedetachee p
                                ON p.reference = n.referencepiece
                            WHERE ix.numero_reparation = @r
                        ), 0)
                        FROM intervention i
                        WHERE i.numero_reparation = @r", c, tx))
                    {
                        q.Parameters.AddWithValue("r", nr);
                        ht = Convert.ToDecimal(q.ExecuteScalar());
                    }

                    if (ht <= 0)
                        throw new Exception("Aucun montant à facturer.");

                    decimal tva = Math.Round(ht * 0.21m, 2);
                    decimal tvac = ht + tva;

                    // Enregistrer la facture
                    using (var q = new NpgsqlCommand(@"
                        INSERT INTO facture
                        (numero, date_facture, statut,
                         montanthtva, montanttva, montanttvac,
                         numero_reparation)
                        VALUES
                        (@n, @d, 'non payé', @h, @t, @tt, @r)", c, tx))
                    {
                        q.Parameters.AddWithValue("n", nf);
                        q.Parameters.AddWithValue("d", date);
                        q.Parameters.AddWithValue("h", ht);
                        q.Parameters.AddWithValue("t", tva);
                        q.Parameters.AddWithValue("tt", tvac);
                        q.Parameters.AddWithValue("r", nr);

                        q.ExecuteNonQuery();
                    }

                    // Mettre à jour la réparation
                    using (var q = new NpgsqlCommand(@"
                        UPDATE reparation
                        SET numero_facture = @f,
                            etat = 'facturé'
                        WHERE numero = @r
                        AND etat = 'terminé'
                        AND numero_facture IS NULL", c, tx))
                    {
                        q.Parameters.AddWithValue("f", nf);
                        q.Parameters.AddWithValue("r", nr);

                        if (q.ExecuteNonQuery() == 0)
                            throw new Exception(
                                "L'ordre doit être terminé et non facturé.");
                    }

                    tx.Commit();
                    return 1;
                }
            }
            catch (Exception e)
            {
                throw new ExceptionAccesBD("Génération facture", e.Message);
            }
        }

        public int EnregistrerPaiement(int n) =>
            Exec("UPDATE facture SET statut='payée' WHERE numero=@n AND statut='non payé'", ("n", n));

        public List<string[]> FacturesImpayees() =>
            Lire("SELECT numero,date_facture,montanthtva,montanttva,montanttvac FROM facture WHERE statut='non payé' ORDER BY date_facture", 5);
    }
}