# Musica — Sistema de Gestión de Música

Proyecto web desarrollado con **ASP.NET Core MVC** y **.NET 8**, orientado a organizar información de artistas y canciones.

> **Estado del repositorio:** esta rama contiene una base MVC inicial y los modelos de dominio `Artista` y `Musica`. La descripción funcional original plantea registro de canciones, metadatos y portadas, pero esas operaciones todavía no están implementadas de forma visible en el código publicado. Este README distingue el alcance descrito del código que puede verificarse en la rama `master`.

## Tecnologías y dependencias

| Tecnología / paquete | Versión |
|---|---|
| C# / ASP.NET Core MVC | .NET 8 |
| Entity Framework Core Design | 8.0.3 |
| Entity Framework Core SQLite | 8.0.3 |
| Entity Framework Core SQL Server | 8.0.3 |
| Entity Framework Core Tools | 8.0.3 |
| Azure.Storage.Blobs | 12.19.1 |
| Visual Studio Web CodeGeneration Design | 8.0.2 |

Las dependencias se encuentran declaradas en `Musica.csproj`. Su presencia no implica que la conexión con base de datos o el almacenamiento de Azure estén configurados o funcionando en esta versión.

## Modelos disponibles

### Artista

Definido en `Models/Artista.cs`:

- `Id_Artista`: clave primaria autogenerada.
- `Nombre`: nombre del artista.
- `Genero`: género musical.
- `Pais`: país del artista.

### Musica

Definido en `Models/Musica.cs`:

- `Id_Cancion`: clave primaria autogenerada.
- `Titulo`: título de la canción.
- `duracion`: duración.
- `Año_Lanzamiento`: año de lanzamiento.
- `Foto`: referencia a la imagen asociada.
- `Artistas`: referencia al artista relacionado.

Los modelos utilizan Data Annotations para definir claves y nombres de tablas.

## Estructura actual

```text
Musica/
├── Controllers/
│   └── HomeController.cs
├── Models/
│   ├── Artista.cs
│   ├── ErrorViewModel.cs
│   └── Musica.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   └── Shared/
├── wwwroot/
├── Musica.csproj
├── Musica.sln
├── Program.cs
├── appsettings.json
└── appsettings.Development.json
```

El controlador publicado contiene las acciones iniciales `Index`, `Privacy` y `Error`. Las vistas Home y Privacy son las páginas iniciales de la plantilla MVC.

## Requisitos

- Windows, macOS o Linux.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- Visual Studio 2022, Visual Studio Code o un editor compatible con proyectos .NET.

## Restaurar, compilar y ejecutar

Clona el repositorio:

```bash
git clone https://github.com/RikaAndrade/Musica.git
cd Musica
```

Restaura los paquetes y compila la solución:

```bash
dotnet restore Musica.sln
dotnet build Musica.sln
```

Inicia la aplicación:

```bash
dotnet run --project Musica.csproj
```

Estos pasos ejecutan la base ASP.NET Core MVC disponible. No configuran por sí mismos una base de datos ni habilitan operaciones CRUD.

## Configuración y seguridad

El repositorio contiene un archivo `appsettings.json` con una clave de conexión. No publiques cadenas de conexión privadas, contraseñas, claves de Azure ni secretos de almacenamiento.

Para una siguiente versión se recomienda:
1. Mantener los valores locales fuera del control de versiones.
2. Agregar una plantilla `appsettings.example.json` con valores de ejemplo no sensibles.
3. Configurar las cadenas reales mediante User Secrets o variables de entorno.
4. Añadir un `.gitignore` que excluya `appsettings*.json`, conservando explícitamente la plantilla de ejemplo.

En la rama actual, `Program.cs` registra controladores con vistas, pero no registra un `DbContext` ni una conexión EF Core.

## Alcance original y trabajo pendiente

La ficha del proyecto describe como objetivo registrar canciones con artista, duración, año, imagen de portada y persistencia en servicios de Azure. Para que el repositorio refleje ese alcance faltaría publicar o completar:

- Un `DbContext` y su registro en el contenedor de servicios.
- Configuración y migraciones de la base de datos elegida.
- Controladores y vistas para crear, consultar, actualizar y eliminar artistas y canciones.
- Implementación de carga y recuperación de portadas con Azure Blob Storage.
- Validación de formularios y manejo de errores.
- Capturas de pantalla de los flujos funcionales.

No se incluye una demo pública ni se afirma que esas funciones estén disponibles en la versión de código actual.

## Enlaces

- [Repositorio GitHub](https://github.com/RikaAndrade/Musica)
- [Modelo Musica.cs](https://github.com/RikaAndrade/Musica/blob/master/Models/Musica.cs)
- [Modelo Artista.cs](https://github.com/RikaAndrade/Musica/blob/master/Models/Artista.cs)
- [Proyecto Musica.csproj](https://github.com/RikaAndrade/Musica/blob/master/Musica.csproj)

**Autor:** Ricardo Andrade
