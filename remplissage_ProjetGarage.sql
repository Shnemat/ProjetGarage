--
-- PostgreSQL database dump
--

\restrict qH9pN1N9MrldnIHjbTNNCRlFvxtBx0CBYhOzxMLqKR5xLMV5TKhZie1PRlTB6xN

-- Dumped from database version 17.10
-- Dumped by pg_dump version 17.10

-- Started on 2026-12-21 19:48:32

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 225 (class 1259 OID 16742)
-- Name: facture; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.facture (
    numero integer NOT NULL,
    date_facture date NOT NULL,
    statut character varying(20) NOT NULL,
    montanthtva numeric NOT NULL,
    montanttva numeric NOT NULL,
    montanttvac numeric,
    numero_reparation integer NOT NULL,
    CONSTRAINT facture_montanthtva_check CHECK ((montanthtva > (0)::numeric)),
    CONSTRAINT facture_montanttva_check CHECK ((montanttva > (0)::numeric)),
    CONSTRAINT facture_statut_check CHECK (((statut)::text = ANY ((ARRAY['payée'::character varying, 'non payé'::character varying])::text[])))
);


ALTER TABLE public.facture OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 16699)
-- Name: intervention; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.intervention (
    identifiant integer NOT NULL,
    description character varying(255),
    temps_prevu numeric NOT NULL,
    temps_reel numeric NOT NULL,
    cout_horaire numeric NOT NULL,
    numero_reparation integer NOT NULL,
    matricule_mecanicien character varying(20) NOT NULL,
    CONSTRAINT intervention_cout_horaire_check CHECK ((cout_horaire > (0)::numeric)),
    CONSTRAINT intervention_temps_prevu_check CHECK ((temps_prevu > (0)::numeric)),
    CONSTRAINT intervention_temps_reel_check CHECK ((temps_reel > (0)::numeric))
);


ALTER TABLE public.intervention OWNER TO postgres;

--
-- TOC entry 218 (class 1259 OID 16662)
-- Name: mecanicien; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.mecanicien (
    matricule character varying(20) NOT NULL,
    specialite character varying(50) NOT NULL,
    date_embauche date NOT NULL,
    identifiantpersonne character(6) NOT NULL
);


ALTER TABLE public.mecanicien OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 16780)
-- Name: mouvement_stock_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.mouvement_stock_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.mouvement_stock_id_seq OWNER TO postgres;

--
-- TOC entry 224 (class 1259 OID 16730)
-- Name: mouvement_stock; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.mouvement_stock (
    id_mouvement integer DEFAULT nextval('public.mouvement_stock_id_seq'::regclass) NOT NULL,
    date_mouvement date NOT NULL,
    type_mouvement character varying(10) NOT NULL,
    quantite integer NOT NULL,
    referencepiece character varying(30) NOT NULL,
    CONSTRAINT mouvement_stock_quantite_check CHECK ((quantite > 0)),
    CONSTRAINT mouvement_stock_type_mouvement_check CHECK (((type_mouvement)::text = ANY ((ARRAY['sortie'::character varying, 'entree'::character varying])::text[])))
);


ALTER TABLE public.mouvement_stock OWNER TO postgres;

--
-- TOC entry 226 (class 1259 OID 16759)
-- Name: necessite; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.necessite (
    identifiantintervention integer NOT NULL,
    referencepiece character varying(30) NOT NULL,
    quantite integer NOT NULL,
    CONSTRAINT necessite_quantite_check CHECK ((quantite > 0))
);


ALTER TABLE public.necessite OWNER TO postgres;

--
-- TOC entry 217 (class 1259 OID 16656)
-- Name: personne; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.personne (
    identifiant character(6) NOT NULL,
    nom character varying(50) NOT NULL,
    prenom character varying(50) NOT NULL,
    gsm character varying(20),
    rue character varying(100),
    codepostal character varying(10),
    localite character varying(100),
    CONSTRAINT personne_identifiant_check CHECK ((identifiant ~ '^[1-9][0-9]{5}$'::text))
);


ALTER TABLE public.personne OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 16719)
-- Name: piecedetachee; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.piecedetachee (
    reference character varying(30) NOT NULL,
    designation character varying(100),
    prix_achat numeric NOT NULL,
    prix_vente numeric NOT NULL,
    quantite_stock integer NOT NULL,
    seuil_min integer NOT NULL,
    CONSTRAINT piecedetachee_prix_achat_check CHECK ((prix_achat > (0)::numeric)),
    CONSTRAINT piecedetachee_prix_vente_check CHECK ((prix_vente > (0)::numeric)),
    CONSTRAINT piecedetachee_quantite_stock_check CHECK ((quantite_stock >= 0)),
    CONSTRAINT piecedetachee_seuil_min_check CHECK ((seuil_min > 0))
);


ALTER TABLE public.piecedetachee OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 16674)
-- Name: rendezvous; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.rendezvous (
    immatriculation character varying(20) NOT NULL,
    date_rendez_vous date NOT NULL,
    heure time without time zone NOT NULL,
    motif character varying(255) NOT NULL,
    statut character varying(20) NOT NULL,
    numeroreparation integer,
    CONSTRAINT rendezvous_statut_check CHECK (((statut)::text = ANY ((ARRAY['prévu'::character varying, 'confirmé'::character varying, 'annulé'::character varying, 'réalisé'::character varying])::text[])))
);


ALTER TABLE public.rendezvous OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 16691)
-- Name: reparation; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.reparation (
    numero integer NOT NULL,
    date_ouverture date NOT NULL,
    date_cloture date,
    etat character varying(20) NOT NULL,
    numero_facture integer,
    CONSTRAINT reparation_etat_check CHECK (((etat)::text = ANY ((ARRAY['ouvert'::character varying, 'en cours'::character varying, 'terminé'::character varying, 'facturé'::character varying])::text[])))
);


ALTER TABLE public.reparation OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 16680)
-- Name: vehicule; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.vehicule (
    immatriculation character varying(20) NOT NULL,
    date_mise_circulation date,
    kilometrage integer,
    carburant character varying(30),
    couleur character varying(30),
    marque character varying(50),
    modele character varying(50),
    identifiantclient character(6) NOT NULL,
    CONSTRAINT vehicule_kilometrage_check CHECK ((kilometrage >= 0))
);


ALTER TABLE public.vehicule OWNER TO postgres;

--
-- TOC entry 4938 (class 0 OID 16742)
-- Dependencies: 225
-- Data for Name: facture; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.facture (numero, date_facture, statut, montanthtva, montanttva, montanttvac, numero_reparation) FROM stdin;
5002	2026-11-16	payée	120.00	25.20	145.20	1002
5003	2026-12-02	non payé	90.00	18.90	108.90	1003
5001	2026-11-11	payée	85.00	17.85	102.85	1001
5004	2026-12-21	non payé	139.5000	29.30	168.8000	1004
\.


--
-- TOC entry 4935 (class 0 OID 16699)
-- Dependencies: 222
-- Data for Name: intervention; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.intervention (identifiant, description, temps_prevu, temps_reel, cout_horaire, numero_reparation, matricule_mecanicien) FROM stdin;
2001	Vidange et remplacement du filtre à huile	1.00	1.00	55.00	1001	MEC001
2002	Remplacement du filtre à air	0.50	0.50	55.00	1001	MEC001
2003	Remplacement des plaquettes de frein	1.50	2.00	60.00	1002	MEC001
2004	Diagnostic électronique	1.00	1.00	65.00	1003	MEC002
2005	Remplacement des bougies	1.00	1.00	55.00	1003	MEC001
2006	Contrôle moteur	1.00	1.50	65.00	1004	MEC002
2007	Contrôle général du véhicule	1.00	1.00	55.00	1005	MEC001
\.


--
-- TOC entry 4931 (class 0 OID 16662)
-- Dependencies: 218
-- Data for Name: mecanicien; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.mecanicien (matricule, specialite, date_embauche, identifiantpersonne) FROM stdin;
MEC001	Mécanique générale	2020-01-15	100005
MEC002	Diagnostic électronique	2021-04-12	100006
\.


--
-- TOC entry 4937 (class 0 OID 16730)
-- Dependencies: 224
-- Data for Name: mouvement_stock; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.mouvement_stock (id_mouvement, date_mouvement, type_mouvement, quantite, referencepiece) FROM stdin;
1	2026-12-11	entree	20	P001
2	2026-12-12	entree	15	P002
4	2026-12-14	sortie	1	P003
5	2026-12-15	entree	10	P004
7	2026-12-17	entree	10	P005
8	2026-12-18	sortie	1	P006
3	2026-12-13	sortie	1	P001
6	2026-12-16	sortie	6	P004
9	2026-12-19	sortie	1	P002
10	2026-12-20	sortie	1	P006
\.


--
-- TOC entry 4939 (class 0 OID 16759)
-- Dependencies: 226
-- Data for Name: necessite; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.necessite (identifiantintervention, referencepiece, quantite) FROM stdin;
2001	P001	1
2001	P006	1
2002	P002	1
2003	P003	1
2004	P004	2
2005	P004	4
2006	P006	1
\.


--
-- TOC entry 4930 (class 0 OID 16656)
-- Dependencies: 217
-- Data for Name: personne; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.personne (identifiant, nom, prenom, gsm, rue, codepostal, localite) FROM stdin;
100001	Dupont	Jean	0470112233	Rue de la Station 12	4000	Liège
100002	Martin	Sophie	0470223344	Rue des Écoles 8	4460	Grâce-Hollogne
100003	Laurent	Marc	0470334455	Rue du Centre 15	4100	Seraing
100004	Simon	Julie	0470445566	Rue des Lilas 4	4430	Ans
100005	Lemaire	Paul	0470556677	Rue Haute 20	4000	Liège
100006	Henry	Thomas	0470667788	Rue du Parc 7	4340	Awans
\.


--
-- TOC entry 4936 (class 0 OID 16719)
-- Dependencies: 223
-- Data for Name: piecedetachee; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.piecedetachee (reference, designation, prix_achat, prix_vente, quantite_stock, seuil_min) FROM stdin;
P001	Filtre à huile	8.00	15.00	25	5
P002	Filtre à air	12.00	22.00	18	5
P003	Plaquettes de frein	30.00	55.00	12	4
P004	Bougie d allumage	6.00	12.00	30	8
P005	Batterie 12V	65.00	110.00	8	3
P006	Huile moteur 5W30	25.00	42.00	20	5
\.


--
-- TOC entry 4932 (class 0 OID 16674)
-- Dependencies: 219
-- Data for Name: rendezvous; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.rendezvous (immatriculation, date_rendez_vous, heure, motif, statut, numeroreparation) FROM stdin;
1-ABC-123	2026-12-23	09:00:00	Entretien général	prévu	\N
1-DEF-456	2026-12-24	10:00:00	Changement des freins	confirmé	\N
1-GHI-789	2026-12-25	11:00:00	Diagnostic moteur	prévu	\N
2-JKL-321	2026-12-26	14:00:00	Vidange	confirmé	\N
2-MNO-654	2026-12-27	15:00:00	Contrôle batterie	prévu	\N
\.


--
-- TOC entry 4934 (class 0 OID 16691)
-- Dependencies: 221
-- Data for Name: reparation; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.reparation (numero, date_ouverture, date_cloture, etat, numero_facture) FROM stdin;
1005	2026-12-15	\N	ouvert	\N
1001	2026-11-10	2026-11-11	facturé	5001
1002	2026-11-15	2026-11-16	facturé	5002
1003	2026-12-01	2026-12-02	facturé	5003
1004	2026-12-10	2026-12-21	facturé	5004
\.


--
-- TOC entry 4933 (class 0 OID 16680)
-- Dependencies: 220
-- Data for Name: vehicule; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.vehicule (immatriculation, date_mise_circulation, kilometrage, carburant, couleur, marque, modele, identifiantclient) FROM stdin;
1-ABC-123	2018-05-10	85000	diesel	Noir	Volkswagen	Golf	100001
1-DEF-456	2020-03-15	52000	essence	Blanc	Peugeot	208	100002
1-GHI-789	2017-09-20	110000	diesel	Gris	BMW	Serie 3	100003
2-JKL-321	2021-06-12	38000	essence	Rouge	Renault	Clio	100004
2-MNO-654	2019-11-08	67000	diesel	Bleu	Audi	A3	100005
\.


--
-- TOC entry 4946 (class 0 OID 0)
-- Dependencies: 227
-- Name: mouvement_stock_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.mouvement_stock_id_seq', 107, true);


--
-- TOC entry 4770 (class 2606 OID 16753)
-- Name: facture facture_numero_reparation_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.facture
    ADD CONSTRAINT facture_numero_reparation_key UNIQUE (numero_reparation);


--
-- TOC entry 4772 (class 2606 OID 16751)
-- Name: facture facture_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.facture
    ADD CONSTRAINT facture_pkey PRIMARY KEY (numero);


--
-- TOC entry 4764 (class 2606 OID 16708)
-- Name: intervention intervention_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.intervention
    ADD CONSTRAINT intervention_pkey PRIMARY KEY (identifiant);


--
-- TOC entry 4752 (class 2606 OID 16668)
-- Name: mecanicien mecanicien_identifiantpersonne_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.mecanicien
    ADD CONSTRAINT mecanicien_identifiantpersonne_key UNIQUE (identifiantpersonne);


--
-- TOC entry 4754 (class 2606 OID 16666)
-- Name: mecanicien mecanicien_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.mecanicien
    ADD CONSTRAINT mecanicien_pkey PRIMARY KEY (matricule);


--
-- TOC entry 4768 (class 2606 OID 16736)
-- Name: mouvement_stock mouvement_stock_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.mouvement_stock
    ADD CONSTRAINT mouvement_stock_pkey PRIMARY KEY (id_mouvement);


--
-- TOC entry 4774 (class 2606 OID 16764)
-- Name: necessite necessite_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.necessite
    ADD CONSTRAINT necessite_pkey PRIMARY KEY (identifiantintervention, referencepiece);


--
-- TOC entry 4750 (class 2606 OID 16661)
-- Name: personne personne_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.personne
    ADD CONSTRAINT personne_pkey PRIMARY KEY (identifiant);


--
-- TOC entry 4766 (class 2606 OID 16729)
-- Name: piecedetachee piecedetachee_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.piecedetachee
    ADD CONSTRAINT piecedetachee_pkey PRIMARY KEY (reference);


--
-- TOC entry 4756 (class 2606 OID 16679)
-- Name: rendezvous rendezvous_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rendezvous
    ADD CONSTRAINT rendezvous_pkey PRIMARY KEY (immatriculation, date_rendez_vous, heure);


--
-- TOC entry 4760 (class 2606 OID 16698)
-- Name: reparation reparation_numero_facture_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.reparation
    ADD CONSTRAINT reparation_numero_facture_key UNIQUE (numero_facture);


--
-- TOC entry 4762 (class 2606 OID 16696)
-- Name: reparation reparation_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.reparation
    ADD CONSTRAINT reparation_pkey PRIMARY KEY (numero);


--
-- TOC entry 4758 (class 2606 OID 16685)
-- Name: vehicule vehicule_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vehicule
    ADD CONSTRAINT vehicule_pkey PRIMARY KEY (immatriculation);


--
-- TOC entry 4782 (class 2606 OID 16754)
-- Name: facture facture_numero_reparation_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.facture
    ADD CONSTRAINT facture_numero_reparation_fkey FOREIGN KEY (numero_reparation) REFERENCES public.reparation(numero);


--
-- TOC entry 4776 (class 2606 OID 16782)
-- Name: rendezvous fk_rendezvous_reparation; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rendezvous
    ADD CONSTRAINT fk_rendezvous_reparation FOREIGN KEY (numeroreparation) REFERENCES public.reparation(numero);


--
-- TOC entry 4777 (class 2606 OID 16775)
-- Name: rendezvous fk_rendezvous_vehicule; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rendezvous
    ADD CONSTRAINT fk_rendezvous_vehicule FOREIGN KEY (immatriculation) REFERENCES public.vehicule(immatriculation);


--
-- TOC entry 4779 (class 2606 OID 16714)
-- Name: intervention intervention_matricule_mecanicien_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.intervention
    ADD CONSTRAINT intervention_matricule_mecanicien_fkey FOREIGN KEY (matricule_mecanicien) REFERENCES public.mecanicien(matricule);


--
-- TOC entry 4780 (class 2606 OID 16709)
-- Name: intervention intervention_numero_reparation_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.intervention
    ADD CONSTRAINT intervention_numero_reparation_fkey FOREIGN KEY (numero_reparation) REFERENCES public.reparation(numero);


--
-- TOC entry 4775 (class 2606 OID 16669)
-- Name: mecanicien mecanicien_identifiantpersonne_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.mecanicien
    ADD CONSTRAINT mecanicien_identifiantpersonne_fkey FOREIGN KEY (identifiantpersonne) REFERENCES public.personne(identifiant);


--
-- TOC entry 4781 (class 2606 OID 16737)
-- Name: mouvement_stock mouvement_stock_referencepiece_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.mouvement_stock
    ADD CONSTRAINT mouvement_stock_referencepiece_fkey FOREIGN KEY (referencepiece) REFERENCES public.piecedetachee(reference);


--
-- TOC entry 4783 (class 2606 OID 16765)
-- Name: necessite necessite_identifiantintervention_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.necessite
    ADD CONSTRAINT necessite_identifiantintervention_fkey FOREIGN KEY (identifiantintervention) REFERENCES public.intervention(identifiant);


--
-- TOC entry 4784 (class 2606 OID 16770)
-- Name: necessite necessite_referencepiece_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.necessite
    ADD CONSTRAINT necessite_referencepiece_fkey FOREIGN KEY (referencepiece) REFERENCES public.piecedetachee(reference);


--
-- TOC entry 4778 (class 2606 OID 16686)
-- Name: vehicule vehicule_identifiantclient_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vehicule
    ADD CONSTRAINT vehicule_identifiantclient_fkey FOREIGN KEY (identifiantclient) REFERENCES public.personne(identifiant);


-- Completed on 2026-12-21 19:48:33

--
-- PostgreSQL database dump complete
--

\unrestrict qH9pN1N9MrldnIHjbTNNCRlFvxtBx0CBYhOzxMLqKR5xLMV5TKhZie1PRlTB6xN

