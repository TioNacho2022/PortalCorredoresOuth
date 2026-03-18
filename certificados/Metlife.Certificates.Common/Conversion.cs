using System.Globalization;
using System.ComponentModel;
using System.Data;

namespace Metlife.Certificates.Common;

public class Conversion
{
    public static T Nvl<T>(T argValor, T argDefecto)
    {
        if (argValor == null)
        {
            return argDefecto;
        }
        else if (argValor.GetType() == typeof(String))
        {
            if (String.IsNullOrWhiteSpace(argValor.ToString()))
            {
                return argDefecto;
            }
        }

        return argValor;
    }

    private static Object Convierte(Object value, Type conversionType, String argFormato)
    {
        if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
        {
            if (value == null)
            {
                return null!;
            }

            if (value.GetType() == typeof(String))
            {
                if (String.IsNullOrWhiteSpace(value.ToString()))
                {
                    return null!;
                }
            }

            if ((value.GetType() == typeof(DateTime) || value.GetType() == typeof(DateTime?)) && !String.IsNullOrWhiteSpace(argFormato) && (conversionType == typeof(Decimal) || conversionType == typeof(Decimal?)))
            {
                return Convert.ToDecimal(((DateTime)value).ToString(argFormato));
            }



            conversionType = Nullable.GetUnderlyingType(conversionType)!;
        }
        else
        {
            if (value == null)
            {
                return null!;
            }

            if ((value.GetType() == typeof(Decimal) || value.GetType() == typeof(Decimal?)) && !String.IsNullOrWhiteSpace(argFormato) && (conversionType == typeof(DateTime) || conversionType == typeof(DateTime?)))
            {
                return DateTime.ParseExact(value.ToString()!, argFormato, CultureInfo.InvariantCulture);
            }

            if ((value.GetType() == typeof(DateTime) || value.GetType() == typeof(DateTime?)) && !String.IsNullOrWhiteSpace(argFormato) && (conversionType == typeof(Decimal) || conversionType == typeof(Decimal?)))
            {
                if (argFormato == "yyyyMM")
                {
                    return Convert.ToDecimal(((DateTime)value).Year * 100 + ((DateTime)value).Month);
                }
            }
        }

        return Convert.ChangeType(value, conversionType!);
    }

    public static T A<T>(object argValor)
    {
        return A<T>(argValor);
    }

    public static T A<T>(object argValor, String argFormato)
    {
        return (T)Convierte(argValor, typeof(T), argFormato);
    }

    public static bool IsNumeric(object Expression)
    {
        bool isNum;
        Decimal retNum;

        isNum = Decimal.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
        return isNum;
    }

    public static T aEnum<T>(String argValor)
    {
        return (T)System.Enum.Parse(typeof(T), argValor);
    }

    public static DataTable ConvertToDatatable<T>(IList<T> data)
    {
        PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(T));
        DataTable table = new DataTable();

        for (int i = 0; i < props.Count; i++)
        {
            PropertyDescriptor prop = props[i];
            table.Columns.Add(prop.Name, prop.PropertyType);
        }

        object[] values = new object[props.Count];
        foreach (T item in data)
        {
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = props[i].GetValue(item)!;
            }
            table.Rows.Add(values);
        }

        return table;
    }

    public static string To_String(object argValor)
    {
        return argValor != null ? argValor.ToString()! : string.Empty;
    }

    /// <summary>
    /// SGC - Convierte una fecha yyyy-MM-ddTHH:MM:ss (2016-06-21T09:12:35) a DateTime (año, mes, dia, hh,mm, ss)
    /// </summary>
    /// <param name="dt"></param>
    /// <returns></returns>
    public static DateTime StringToFormatDateTime(string sFecha)
    {
        DateTime salida;

        try
        {
            salida = new DateTime(Convert.ToInt32(sFecha.Substring(0, 4)), Convert.ToInt32(sFecha.Substring(5, 2)), Convert.ToInt32(sFecha.Substring(8, 2)), Convert.ToInt32(sFecha.Substring(11, 2)), Convert.ToInt32(sFecha.Substring(14, 2)), Convert.ToInt32(sFecha.Substring(17, 2)));
        }
        catch (Exception ex)
        {
            // si da error, lo convierte de la forma tradicional:
            DateTimeOffset dtOff = DateTimeOffset.Parse(sFecha, null);
            salida = dtOff.DateTime;
            throw new Exception("ocurred an error", ex);
        }

        return salida;
    }
}