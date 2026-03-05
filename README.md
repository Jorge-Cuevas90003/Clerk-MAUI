# AuthDemo: Clerk + MAUI + .NET 8 Web API

Ejemplo completo de arquitectura de identidad federada (Passwordless OTP).

## Arquitectura
1. **Frontend (MAUI):** Login nativo interceptando OAuth con `Microsoft.Identity.Client` y `WebAuthenticator`.
2. **Backend (.NET 8):** Valida la existencia del usuario en una base de datos local.
3. **Clerk:** Proveedor de identidad que gestiona el envío y validación de códigos OTP.

## Cómo ejecutar localmente
1. Clona el repositorio.
2. Copia `appsettings.json.example` y renómbralo a `appsettings.json`. Configura tus credenciales de Clerk.
3. Ejecuta el script Python en `/src/migration/` para crear la base de datos SQLite de prueba.
4. Ejecuta la Web API.
5. Ejecuta la aplicación MAUI.