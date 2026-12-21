using System;
namespace ProjetGarage.coucheAccesBD {
 internal class ExceptionAccesBD : Exception {
  private string details;
  public ExceptionAccesBD(string cause,string details):base(cause){this.details=details;}
  public string GetDetails(){return details;}
 }
}
