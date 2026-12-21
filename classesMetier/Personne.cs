namespace ProjetGarage.classesMetier {
 internal class Personne {
  private string numeroClient,nom,prenom,gsm; private Adresse adressepersonne;
  public string NumeroClient { get{return numeroClient;} set{numeroClient=value;} }
  public string Nom { get{return nom;} set{nom=value;} }
  public string Prenom { get{return prenom;} set{prenom=value;} }
  public string GSM { get{return gsm;} set{gsm=value;} }
  public Adresse Adressepersonne { get{return adressepersonne;} set{adressepersonne=value;} }
  public Personne() {}
  public Personne(string id,string n,string p,string g,Adresse a){numeroClient=id;nom=n;prenom=p;gsm=g;adressepersonne=a;}
  public Personne(Personne p):this(p.NumeroClient,p.Nom,p.Prenom,p.GSM,p.Adressepersonne==null?null:new Adresse(p.Adressepersonne)){}
 }
}
