using System.Globalization;
using Microsoft.AspNetCore.Identity.UI.Services;
using NorthwindWeb.Models;

namespace NorthwindWeb.Services;

public record OrderNotificationResult(bool Enviado, string? Destinatario, string? MensajeError);

public interface IOrderNotificationService
{
    Task<OrderNotificationResult> NotifyNewOrderAsync(Order pedido, string registradoPor);
}

public sealed class OrderNotificationService : IOrderNotificationService
{
    private const string NombrePlantilla = "NuevoPedido.html";
    private readonly IEmailSender _emailSender;
    private readonly IEmailTemplateRenderer _templateRenderer;
    private readonly IConfiguration _config;
    private readonly ILogger<OrderNotificationService> _logger;

    public OrderNotificationService(
        IEmailSender emailSender,
        IEmailTemplateRenderer templateRenderer,
        IConfiguration config,
        ILogger<OrderNotificationService> logger)
    {
        _emailSender = emailSender;
        _templateRenderer = templateRenderer;
        _config = config;
        _logger = logger;
    }

    public async Task<OrderNotificationResult> NotifyNewOrderAsync(Order pedido, string registradoPor)
    {
        var destinatario = _config["Email:NotificationRecipient"];
        if (string.IsNullOrWhiteSpace(destinatario))
        {
            destinatario = _config["Email:Username"];
        }

        if (string.IsNullOrWhiteSpace(destinatario))
        {
            const string mensaje = "No se configuró un destinatario para las notificaciones (Email:NotificationRecipient o Email:Username).";
            _logger.LogWarning("No se pudo notificar el pedido {OrderId}: {Mensaje}", pedido.OrderId, mensaje);
            return new OrderNotificationResult(false, null, mensaje);
        }

        var nombreCliente = pedido.Customer?.CompanyName ?? pedido.CustomerId ?? "No especificado";
        var nombreEmpleado = pedido.Employee is null
            ? "No asignado"
            : $"{pedido.Employee.FirstName} {pedido.Employee.LastName}".Trim();
        var nombreTransportista = pedido.ShipViaNavigation?.CompanyName ?? "No asignado";
        var destinoEnvio = ConstruirDestinoEnvio(pedido);
        var flete = pedido.Freight.HasValue
            ? string.Format(CultureInfo.InvariantCulture, "{0:N2} USD", pedido.Freight.Value)
            : "No especificado";
        var fechaPedido = pedido.OrderDate.HasValue
            ? pedido.OrderDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            : "No especificada";
        var usuarioRegistro = string.IsNullOrWhiteSpace(registradoPor)
            ? "Usuario autenticado"
            : registradoPor;
        var fechaGeneracion = DateTimeOffset.Now.ToString(
            "dd/MM/yyyy HH:mm:ss zzz",
            CultureInfo.GetCultureInfo("es-EC"));

        var valores = new Dictionary<string, string?>
        {
            ["TituloEvento"] = "Nuevo pedido registrado",
            ["MensajeDescriptivo"] = $"Se registró en PostgreSQL un nuevo pedido de {nombreCliente}. A continuación se detallan los datos de la operación.",
            ["OrderId"] = pedido.OrderId.ToString(CultureInfo.InvariantCulture),
            ["OrderDate"] = fechaPedido,
            ["CustomerName"] = nombreCliente,
            ["EmployeeName"] = nombreEmpleado,
            ["ShipperName"] = nombreTransportista,
            ["ShippingDestination"] = destinoEnvio,
            ["Freight"] = flete,
            ["RegisteredBy"] = usuarioRegistro,
            ["GeneratedAt"] = fechaGeneracion
        };

        var asunto = $"Nuevo pedido #{pedido.OrderId} registrado en Northwind";

        try
        {
            var html = await _templateRenderer.RenderAsync(NombrePlantilla, valores);
            await _emailSender.SendEmailAsync(destinatario, asunto, html);

            _logger.LogInformation(
                "Notificación del pedido {OrderId} enviada correctamente a {Destinatario}.",
                pedido.OrderId,
                destinatario);

            return new OrderNotificationResult(true, destinatario, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "No se pudo enviar la notificación por correo del pedido {OrderId} a {Destinatario}.",
                pedido.OrderId,
                destinatario);

            return new OrderNotificationResult(false, destinatario, ex.Message);
        }
    }

    private static string ConstruirDestinoEnvio(Order pedido)
    {
        var partes = new[]
        {
            pedido.ShipAddress,
            pedido.ShipCity,
            pedido.ShipRegion,
            pedido.ShipPostalCode,
            pedido.ShipCountry
        }
        .Where(p => !string.IsNullOrWhiteSpace(p))
        .Select(p => p!.Trim());

        var destino = string.Join(", ", partes);
        return string.IsNullOrWhiteSpace(destino) ? "No especificado" : destino;
    }
}
