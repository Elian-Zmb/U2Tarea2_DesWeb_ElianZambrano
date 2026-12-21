# NorthwindWeb — Tarea 2

Aplicación web **ASP.NET Core MVC (.NET 10)** para la gestión comercial de **Northwind** sobre **PostgreSQL** con **Entity Framework Core 10 (Database First)**. La **Tarea 2** integra tres componentes de seguridad y comunicación:

1. **Autenticación en dos pasos (MFA/TOTP)** con generación de códigos QR mediante **QRCoder**.
2. **Inicio de sesión federado con Google (OAuth 2.0)** usando **Microsoft.AspNetCore.Authentication.Google**.
3. **Notificaciones automáticas por correo SMTP** al registrar un pedido, con una **plantilla HTML desacoplada** renderizada de forma segura.

---

## Funcionalidades principales

### Gestión comercial

- CRUD de **productos**, **clientes**, **pedidos** y **empleados** sobre el esquema `Northwind` en PostgreSQL.
- Consultas y reportes con **55 ejercicios LINQ** integrados en la sección de productos.
- Vistas en español con **Bootstrap** y navegación unificada.

### Seguridad y roles

- **ASP.NET Core Identity** con almacenamiento en PostgreSQL mediante `ApplicationIdentityContext`.
- Roles **Administrador** y **Vendedor**.
- Reglas de autorización con `[Authorize]`:
  - `OrdersController` y `CustomersController`: acceso para `Administrador` y `Vendedor`.
  - Eliminación de pedidos y clientes: exclusiva para `Administrador`.
- Cuentas locales con confirmación de correo obligatoria (`RequireConfirmedAccount = true`).
- Semilla de roles y usuarios de laboratorio en entorno `Development` mediante `Security/IdentitySeed.cs`.

### MFA/TOTP con QRCoder

- Pantalla de configuración de autenticador en `Areas/Identity/Pages/Account/Manage/EnableAuthenticator.cshtml`.
- Generación del código QR **en el servidor** con `QRCoder`:
  - `PngByteQRCodeHelper.GetQRCode(...)` con corrección de errores `ECCLevel.Q`.
  - Imagen embebida como `data:image/png;base64,...`.
- Clave manual visible para ingresar en aplicaciones compatibles con TOTP.
- URI `otpauth://totp/...` con emisor **NorthwindWeb**.
- Verificación de códigos de 6 dígitos y generación de códigos de recuperación.

### Google OAuth 2.0

- Registro del proveedor con `AddAuthentication().AddGoogle(...)`.
- Botón **«Iniciar sesión con Google»** en la página de inicio de sesión.
- Flujo de asociación de cuenta externa en `Areas/Identity/Pages/Account/ExternalLogin.cshtml.cs`:
  - El usuario nuevo se crea en `AspNetUsers` y su identidad externa se guarda en `AspNetUserLogins` mediante `AddLoginAsync`.
  - **No se asigna ningún rol** a los usuarios creados desde Google: quedan con privilegios mínimos de usuario autenticado.
  - Si el correo verificado de Google coincide con el correo ingresado, la cuenta se marca como confirmada y se inicia sesión de inmediato.
  - Si no coincide o no está verificado, se mantiene la confirmación por correo.
  - El envío del correo de confirmación está protegido con `try/catch` e `ILogger`.

### Notificaciones SMTP con plantilla HTML

- Envío automático al registrar un pedido real en `OrdersController.Create` (POST).
- El pedido se persiste **primero** en PostgreSQL (`_context.Add(order); await _context.SaveChangesAsync();`).
- **Solo después** de confirmar la persistencia se consultan los nombres descriptivos (`Customer`, `Employee`, `ShipViaNavigation`) y se invoca `IOrderNotificationService.NotifyNewOrderAsync(...)`.
- La notificación es **resiliente**: si SMTP falla, el pedido **no se revierte** y se muestra una advertencia en la vista.
- Plantilla desacoplada `EmailTemplates/NuevoPedido.html`:
  - HTML tabular con CSS en línea, compatible con Gmail, Outlook y clientes habituales.
  - Paleta institucional verde: `#10553D`, `#17734F`, `#f3f6f4` y `#ffffff`.
  - Marcadores dinámicos: `{{TituloEvento}}`, `{{MensajeDescriptivo}}`, `{{OrderId}}`, `{{OrderDate}}`, `{{CustomerName}}`, `{{EmployeeName}}`, `{{ShipperName}}`, `{{ShippingDestination}}`, `{{Freight}}`, `{{RegisteredBy}}` y `{{GeneratedAt}}`.
- Renderizado seguro en `Services/EmailTemplateRenderer.cs`:
  - Carga la plantilla desde `IWebHostEnvironment.ContentRootPath`.
  - Codifica **cada valor** con `System.Text.Encodings.Web.HtmlEncoder.Default.Encode(...)` antes de sustituir los marcadores, previniendo inyección HTML/XSS.
- `Services/OrderNotificationService.cs`:
  - Destinatario desde `Email:NotificationRecipient`, con respaldo en `Email:Username`.
  - Si faltan ambos, devuelve `OrderNotificationResult(false, null, mensaje)` sin lanzar excepción.
  - Registra fallos con `ILogger.LogError` y devuelve `OrderNotificationResult(false, destinatario, ex.Message)`.
- `Services/SmtpEmailSender.cs`:
  - Envío con **MailKit** y `SecureSocketOptions.StartTls`.
  - Tiempo de espera de conexión de **10 segundos** (`client.Timeout = 10000`) para fallar de forma controlada.

---

## Requisitos previos

- [.NET SDK 10](https://dotnet.microsoft.com/)
- PostgreSQL con la base de datos **Northwind** cargada (esquema `orders`, `products`, `customers`, etc.).
- Una cuenta de correo SMTP con acceso por contraseña de aplicación o credenciales SMTP válidas.
- Credenciales de una aplicación OAuth 2.0 en Google Cloud Console.
- Aplicación de autenticación TOTP (Google Authenticator, Microsoft Authenticator, Authy, etc.) para probar MFA.

---

## Paquetes NuGet

Versiones declaradas en `NorthwindWeb.csproj`:

| Paquete | Versión | Uso |
| --- | --- | --- |
| `MailKit` | `5.0.0` | Envío de correo SMTP con TLS |
| `Microsoft.AspNetCore.Authentication.Google` | `10.0.4` | Inicio de sesión federado con Google OAuth 2.0 |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | `10.0.4` | Identity con Entity Framework Core |
| `Microsoft.AspNetCore.Identity.UI` | `10.0.4` | Páginas y servicios de Identity |
| `Microsoft.EntityFrameworkCore.Design` | `10.0.4` | Herramientas de diseño de EF Core |
| `Microsoft.EntityFrameworkCore.Tools` | `10.0.4` | Comandos de tooling de EF Core |
| `Microsoft.VisualStudio.Web.CodeGeneration.Design` | `10.0.2` | Soporte de scaffolding |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | `10.0.3` | Proveedor de EF Core para PostgreSQL |
| `QRCoder` | `1.10.0` | Generación de códigos QR para MFA/TOTP |

Framework objetivo: `net10.0`.

---

## Configuración del proyecto

### 1. Clonar el repositorio

```bash
git clone https://github.com/Elian-Zmb/U2Tarea2_DesWeb_ElianZambrano.git
cd U2Tarea2_DesWeb_ElianZambrano
```

### 2. Restaurar dependencias

```bash
dotnet restore
```

### 3. Configurar la conexión a PostgreSQL

`appsettings.json` contiene únicamente un marcador de ejemplo para la conexión de Northwind:

```json
"ConnectionStrings": {
  "NorthwindConnection": "Host=localhost;Port=5432;Database=northwind;Username=postgres;Password=CAMBIAR_CLAVE"
}
```

Reemplaza `CAMBIAR_CLAVE` por la contraseña real en tu entorno local o sobrescribe la cadena con User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:NorthwindConnection" "Host=localhost;Port=5432;Database=northwind;Username=postgres;Password=CAMBIAR_CLAVE"
```

> **Importante:** no escribas contraseñas, correos reales ni secretos en `appsettings.json` ni en el código fuente. Los valores reales deben residir en **User Secrets** durante el desarrollo.

### 4. Configurar User Secrets

El proyecto tiene `UserSecretsId` configurado en `NorthwindWeb.csproj`, por lo que puedes usar `dotnet user-secrets` desde la raíz del proyecto. Sustituye cada marcador por tu valor real:

```bash
# Base de datos de Identity
dotnet user-secrets set "ConnectionStrings:NorthwindIdentity" "Host=localhost;Port=5432;Database=northwind;Username=postgres;Password=CAMBIAR_CLAVE"

# Google OAuth 2.0
dotnet user-secrets set "Authentication:Google:ClientId" "TU_CLIENT_ID"
dotnet user-secrets set "Authentication:Google:ClientSecret" "TU_CLIENT_SECRET"

# Servidor SMTP
dotnet user-secrets set "Email:SmtpHost" "TU_HOST_SMTP"
dotnet user-secrets set "Email:SmtpPort" "587"
dotnet user-secrets set "Email:Username" "TU_USUARIO_SMTP"
dotnet user-secrets set "Email:Password" "TU_CLAVE_SMTP"
dotnet user-secrets set "Email:FromName" "Northwind"

# Destinatario de las notificaciones de pedidos (opcional; si falta se usa Email:Username)
dotnet user-secrets set "Email:NotificationRecipient" "TU_CORREO_NOTIFICACIONES"

# Semilla de Identity en desarrollo
dotnet user-secrets set "BootstrapAdmin:Email" "TU_CORREO_ADMIN"
dotnet user-secrets set "BootstrapAdmin:Password" "TU_CLAVE_ADMIN"
dotnet user-secrets set "DemoSeller:Email" "TU_CORREO_VENDEDOR"
```

Claves reconocidas por la aplicación:

| Clave | Origen | Obligatoria | Descripción |
| --- | --- | --- | --- |
| `ConnectionStrings:NorthwindConnection` | `appsettings.json` / User Secrets | Sí | Conexión al esquema Northwind |
| `ConnectionStrings:NorthwindIdentity` | User Secrets | Sí | Conexión para las tablas de Identity |
| `Authentication:Google:ClientId` | User Secrets | Sí | Client ID de Google OAuth |
| `Authentication:Google:ClientSecret` | User Secrets | Sí | Client Secret de Google OAuth |
| `Email:SmtpHost` | User Secrets | Sí | Servidor SMTP |
| `Email:SmtpPort` | User Secrets | Sí | Puerto SMTP (por defecto `587`) |
| `Email:Username` | User Secrets | Sí | Usuario SMTP y respaldo del destinatario |
| `Email:Password` | User Secrets | Sí | Contraseña SMTP |
| `Email:FromName` | User Secrets | No | Nombre visible del remitente (por defecto `Northwind`) |
| `Email:NotificationRecipient` | User Secrets | No | Destinatario de las notificaciones de pedidos |
| `BootstrapAdmin:Email` | User Secrets | No | Correo del administrador inicial en `Development` |
| `BootstrapAdmin:Password` | User Secrets | No | Contraseña del administrador inicial en `Development` |
| `DemoSeller:Email` | User Secrets | No | Correo de un vendedor existente para asignarle el rol `Vendedor` en `Development` |

> No subas el archivo `secrets.json` ni valores reales al repositorio. `appsettings.Development.json` está incluido en `.gitignore`.

### 5. Configurar Google OAuth 2.0

1. Crea un **ID de cliente OAuth 2.0** de tipo *Aplicación web* en Google Cloud Console.
2. Agrega los orígenes autorizados de JavaScript y las URI de redirección autorizadas, por ejemplo:
   - Origen: `https://localhost:7066`
   - Redirección: `https://localhost:7066/signin-google`
3. Registra `Authentication:Google:ClientId` y `Authentication:Google:ClientSecret` con `dotnet user-secrets set`.

La aplicación lanza una `InvalidOperationException` en español si falta alguna de esas dos claves.

---

## Ejecución

```bash
dotnet build
dotnet run
```

La configuración de lanzamiento (`Properties/launchSettings.json`) usa:

- HTTP: `http://localhost:5107`
- HTTPS: `https://localhost:7066`

En entorno `Development`, `IdentitySeed.RunAsync` crea los roles `Administrador` y `Vendedor`, aprovisiona el administrador si `BootstrapAdmin:Email` y `BootstrapAdmin:Password` están definidos, y asigna el rol `Vendedor` al usuario indicado en `DemoSeller:Email` si existe.

---

## Flujos de prueba recomendados

### MFA/TOTP con QRCoder

1. Inicia sesión con una cuenta local.
2. Ve a **Administrar cuenta → Autenticación de dos factores**.
3. Escanea el código QR generado por `QRCoder` con tu aplicación TOTP o ingresa la clave manual.
4. Confirma con un código de 6 dígitos y guarda los códigos de recuperación.
5. Cierra sesión y vuelve a iniciar sesión para verificar la solicitud del segundo factor.

### Google OAuth 2.0

1. En la página de inicio de sesión, pulsa **«Iniciar sesión con Google»**.
2. Autoriza la cuenta en Google.
3. Si la cuenta es nueva y el correo verificado coincide, se crea el usuario sin roles y se inicia sesión directamente.
4. Comprueba en la base de datos que el usuario existe en `AspNetUsers` y su identidad externa en `AspNetUserLogins`, sin roles asignados.
5. Si necesitas que ese usuario opere pedidos o clientes, asígnale manualmente el rol correspondiente desde una cuenta administradora.

### Notificación SMTP con plantilla HTML

1. Inicia sesión con un usuario `Administrador` o `Vendedor`.
2. Ve a **Pedidos → Crear pedido**.
3. Completa cliente, empleado, fechas, empresa de envío, flete y datos de destino.
4. Al guardar:
   - El pedido se persiste en PostgreSQL y se redirige a **Detalles**.
   - Si SMTP funciona, se muestra una alerta de éxito y el destinatario recibe el correo HTML con la plantilla `EmailTemplates/NuevoPedido.html`.
   - Si SMTP falla, el pedido permanece guardado y se muestra una alerta de advertencia con el detalle del error.
5. Para probar el fallo controlado, configura temporalmente un `Email:SmtpHost` o puerto inválido: la conexión expira en un máximo de 10 segundos y el pedido no se pierde.

---

## Estructura del proyecto

```text
NorthwindWeb/
├─ Areas/
│  └─ Identity/Pages/Account/
│     ├─ Login.cshtml(.cs)
│     ├─ ExternalLogin.cshtml(.cs)
│     └─ Manage/EnableAuthenticator.cshtml(.cs)
├─ Controllers/
│  ├─ CustomersController.cs
│  ├─ OrdersController.cs
│  └─ ProductsController.cs
├─ Data/
│  ├─ ApplicationIdentityContext.cs
│  └─ NorthwindContext.cs
├─ EmailTemplates/
│  └─ NuevoPedido.html
├─ Models/
├─ Security/
│  └─ IdentitySeed.cs
├─ Services/
│  ├─ EmailTemplateRenderer.cs
│  ├─ OrderNotificationService.cs
│  └─ SmtpEmailSender.cs
├─ Views/
├─ appsettings.json
├─ NorthwindWeb.csproj
├─ Program.cs
├─ .gitignore
└─ README.md
```

---

## Seguridad

- Los secretos se administran con **User Secrets** y nunca se versionan.
- `appsettings.json` solo contiene el marcador `Password=CAMBIAR_CLAVE`.
- Las plantillas de correo se copian al directorio de salida mediante `CopyToOutputDirectory=PreserveNewest` y se renderizan con codificación HTML de cada valor dinámico.
- La notificación de pedidos captura cualquier excepción de SMTP para no afectar la transacción comercial ya confirmada.
- Los usuarios creados mediante Google OAuth no reciben roles automáticamente.
- La confirmación de correo sigue siendo obligatoria para registros locales.

---

## Autor

**Elian Zambrano** — Tarea 2 de Desarrollo Web.
Repositorio: <https://github.com/Elian-Zmb/U2Tarea2_DesWeb_ElianZambrano>
