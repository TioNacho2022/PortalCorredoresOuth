namespace Metlife.Certificates.Common;

public class ValidationsHelpers
{
  public static bool RutIsValidSeparated(int rut, char dv)
  {
    var sum = 0;
    var multiply = 2;
    var ruts = rut.ToString();
    for (int i = ruts.Length - 1; i >= 0; i--)
    {
      sum += int.Parse(ruts[i].ToString()) * multiply;
      multiply = multiply == 7 ? 2 : multiply + 1;
    }

    var resto = sum % 11;
    var dvEsperado = 11 - resto;
    string dvCalculado = dvEsperado switch
    {
      10 => "K",
      11 => "0",
      _ => dvEsperado.ToString()
    };

    return Convert.ToChar(dvCalculado) == dv;
  }

  public static bool RutIsValid(string rut)
  {
    var rusSinDigito = rut.Substring(0, rut.Length - 1);
    var dv = rut[^1].ToString().ToUpper();
    var sum = 0;
    var multiply = 2;

    for (int i = rusSinDigito.Length - 1; i >= 0; i--)
    {
      sum += int.Parse(rusSinDigito[i].ToString()) * multiply;
      multiply = multiply == 7 ? 2 : multiply + 1;
    }

    var resto = sum % 11;
    var dvEsperado = 11 - resto;
    string dvCalculado = dvEsperado switch
    {
      10 => "K",
      11 => "0",
      _ => dvEsperado.ToString()
    };
    return dvCalculado == dv;
  }
}