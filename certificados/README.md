# Metlife.Certificates

Herramienta de línea de comandos (CLI) desarrollada en .NET 8 para la gestión de certificados digitales X.509 y la generación de tokens de acceso (Client Assertions) para integración con Microsoft Azure AD.

## 📋 Descripción General

Esta aplicación de consola permite:

- **Gestión de Certificados Digitales**: Carga, validación y gestión de certificados X.509
- **Generación de Client Assertions**: Creación de aserciones JWT firmadas con certificados
- **Obtención de Access Tokens**: Generación de tokens de acceso OAuth 2.0 desde Azure AD
- **Validación de Certificados**: Verificación de fechas de expiración y estado del certificado

## 📊 Componentes Principales

### Program.cs
- Punto de entrada de la aplicación
- Configura logging con Serilog
- Registra servicios en el contenedor de DI (Dependency Injection)
- Maneja excepciones globales
- Establece exit codes (0 = éxito, 1 = error)

### App.cs
- Lógica principal de la CLI
- Parsea argumentos de línea de comandos
- Valida parámetros requeridos (-p, -c, -e)
- Utiliza Use Cases para obtener certificados y tokens
- Imprime resultados en consola
- Registra operaciones en logs

### IApp.cs
- Interfaz que define el contrato de la aplicación
- Método `Run(string[] args)` principal

## 📝 Uso de la Aplicación

### Mostrar Ayuda

```bash
Metlife.Certificates.CLI --help
```

Salida:
```
Para la correcta ejecución debes agregar los siguientes argumentos:
-p : Donde debe venir el proyecto a utilizar
-c : Donde debe venir el channel a utilizar
-e : Donde debe venir el environment a utilizar ejemplo: dev, qa, prod
Si quieres saber cuales son las opciones existentes debes agregar un? luego del argumento

Ejemplo: Metlife.Certificates.CLI -p dpsonline -c internal -e qa
```

### Listar Opciones Disponibles

```bash
# Listar proyectos disponibles
Metlife.Certificates.CLI -p ?

# Listar channels disponibles para un proyecto
Metlife.Certificates.CLI -p dpsonline -c ?

# Listar environments disponibles
Metlife.Certificates.CLI -p dpsonline -c internal -e ?
```

### Ejecutar CLI Completo

```bash
# Obtener token para dpsonline, internal, ambiente qa
Metlife.Certificates.CLI -p dpsonline -c internal -e qa

# Obtener token para apisponsor
Metlife.Certificates.CLI -p apisponsor -c internal -e prod
```

**Salida esperada:**
```
CLIENT_ASSERTION: {
  "ClientAssertion":"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCIsIng1dCI6InVKNlhaU1lmSWhndkIwWDYyXzVIOHk1UzdaayJ9....",
  "Name":"name consumer",
  "ExpirationDate":"10/03/2027",
  "Mensaje":""
  }
ACCESS_TOKEN: {
  "token_type":"Bearer",
  "expires_in":"2026-03-17T16:49:11.384712Z",
  "ext_expires_in":"2026-03-17T16:49:11.3847506Z",
  "access_token":"eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsIng1dCI6IlFaZ045SHFOa0dORU00R2VLY3pEMDJQY1Z2NCIsImtpZC..."
  }
```