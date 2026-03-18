
namespace Metlife.Certificates.Common;

public class ResultExecution
{
    public enum Type
    {
        OK = 0,
        OK_WARNING = 1,
        ERROR_NEGOCIO = 2,
        ERROR_SISTEMA = 3
    }

    public static string GetDescription(Error argCodigo, string argDescripcion_1 = "", string argDescripcion_2 = "", string argDescripcion_3 = "", string argDescripcion_4 = "", string argDescripcion_5 = "", string argDescripcion_6 = "")
    {
        string tmpDescripcion = "";

        switch (argCodigo)
        {
            case Error.NO_CONTROLADO:
                tmpDescripcion = "Error no controlado en capa .NET";
                break;
            case Error.LOGIN_DIRECTO_BASE:
                tmpDescripcion = "Usuario y/o contraseña incorrecta, intente nuevamente por favor";
                break;
        }
        return tmpDescripcion;
    }

    public enum Error
    {
        NO_CONTROLADO = 60000,
        LOGIN_DIRECTO_BASE = 50001

    }
}

