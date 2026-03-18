using FluentValidation;

namespace Metlife.Certificates.Common;

public static class ValidationsHandlers
{
  public static IRuleBuilderOptions<T, string> IsValidRutCompleto<T>(this IRuleBuilder<T, string> ruleBuilder)
  {
    return ruleBuilder.Must(rutCompleto =>
    {
      var rutSinDigto = int.Parse(rutCompleto.Substring(0, rutCompleto.Length - 1));

      var digito = Convert.ToChar(rutCompleto[^1].ToString());

      return ValidationsHelpers.RutIsValidSeparated(rutSinDigto, digito);
    }
  );
  }
  // public static IRuleBuilderOptions<T, string> IsValidRutandDv<T>(this IRuleBuilder<T, string> ruleBuilder, Func<T, int> rutSelector, Func<T, string> dvSelector)
  // {
  //   return ruleBuilder.Must((obj, _, context) =>
  //   {

  //     var rutSinDigto = rutSelector(obj).ToString();

  //     var digito = dvSelector(obj).ToUpper();

  //     return ValidationsHelpers.RutIsValidSeparated(rutSinDigto, digito);
  //   }
  // );
  // }

  public static IRuleBuilderOptions<T, int> IsValidRutandDv<T>(this IRuleBuilder<T, int> ruleBuilder, Func<T, char> dvSelector)
  {
    return ruleBuilder.Must((obj, rut, context) =>
    {

      //var rutSinDigto = rutSelector(obj).ToString();

      var digito = dvSelector(obj);

      return ValidationsHelpers.RutIsValidSeparated(rut, digito);
    }
  );
  }
}