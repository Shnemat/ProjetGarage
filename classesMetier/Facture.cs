using System;
namespace ProjetGarage.classesMetier {
 internal class Facture { public int Numero{get;set;} public DateTime DateFacture{get;set;} public string Statut{get;set;} public decimal MontantHTVA{get;set;} public decimal? MontantTVA{get;set;} public decimal? MontantTVAC{get;set;} public Facture(){} }
}
