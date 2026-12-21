using System;
namespace ProjetGarage.classesMetier {
 internal class Vehicule {
  public string Immatriculation {get;set;} public string Marque {get;set;} public string Modele {get;set;}
  public DateTime? DateMiseCirculation {get;set;} public decimal? Kilometrage {get;set;}
  public string Carburant {get;set;} public string Couleur {get;set;} public Personne Proprietaire {get;set;}
  public Vehicule(){}
  public Vehicule(string i,string ma,string mo,DateTime? d,decimal? k,string ca,string co,Personne p)
  {Immatriculation=i;Marque=ma;Modele=mo;DateMiseCirculation=d;Kilometrage=k;Carburant=ca;Couleur=co;Proprietaire=p;}
  public Vehicule(Vehicule v):this(v.Immatriculation,v.Marque,v.Modele,v.DateMiseCirculation,v.Kilometrage,v.Carburant,v.Couleur,v.Proprietaire){}
 }
}
