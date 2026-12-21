using System.Text;
using System.Text.Encodings.Web;

namespace NorthwindWeb.Services;

/// <summary>
/// Renderiza plantillas HTML de correo almacenadas en disco, sustituyendo marcadores
/// con valores codificados de forma segura.
/// </summary>
public interface IEmailTemplateRenderer
{
    Task<string> RenderAsync(
        string nombrePlantilla,
        IReadOnlyDictionary<string, string?> valores,
        CancellationToken cancellationToken = default);
}

public sealed class EmailTemplateRenderer : IEmailTemplateRenderer
{
    private const string CarpetaPlantillas = "EmailTemplates";
    private readonly IWebHostEnvironment _environment;

    public EmailTemplateRenderer(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> RenderAsync(
        string nombrePlantilla,
        IReadOnlyDictionary<string, string?> valores,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nombrePlantilla))
        {
            throw new ArgumentException("El nombre de la plantilla es obligatorio.", nameof(nombrePlantilla));
        }

        if (Path.IsPathRooted(nombrePlantilla) ||
            nombrePlantilla.Contains("..", StringComparison.Ordinal) ||
            nombrePlantilla.Contains(Path.DirectorySeparatorChar) ||
            nombrePlantilla.Contains(Path.AltDirectorySeparatorChar))
        {
            throw new ArgumentException("El nombre de la plantilla no es válido.", nameof(nombrePlantilla));
        }

        var rutaPlantilla = Path.Combine(_environment.ContentRootPath, CarpetaPlantillas, nombrePlantilla);
        if (!File.Exists(rutaPlantilla))
        {
            throw new FileNotFoundException(
                $"No se encontró la plantilla de correo '{nombrePlantilla}' en '{CarpetaPlantillas}'.",
                rutaPlantilla);
        }

        var html = await File.ReadAllTextAsync(rutaPlantilla, Encoding.UTF8, cancellationToken);

        foreach (var (clave, valor) in valores)
        {
            var marcador = "{{" + clave + "}}";
            var valorCodificado = HtmlEncoder.Default.Encode(valor ?? string.Empty);
            html = html.Replace(marcador, valorCodificado, StringComparison.Ordinal);
        }

        return html;
    }
}
