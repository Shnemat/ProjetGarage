namespace ProjetGarage.classesMetier {
 internal class Adresse {
  private string rue, codePostal, localite;
  public string Rue { get { return rue; } set { rue=value; } }
  public string CodePostal { get { return codePostal; } set { codePostal=value; } }
  public string Localite { get { return localite; } set { localite=value; } }
  public Adresse() {}
  public Adresse(string rue,string codePostal,string localite) { this.rue=rue; this.codePostal=codePostal; this.localite=localite; }
  public Adresse(Adresse a) : this(a.Rue,a.CodePostal,a.Localite) {}
 }
}
