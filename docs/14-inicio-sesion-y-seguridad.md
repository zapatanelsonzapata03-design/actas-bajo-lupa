# Inicio de sesión, usuarios y contraseñas protegidas

## Estado y alcance

Se agregó un inicio de sesión obligatorio a la aplicación de escritorio de AuditaActas. El administrador inicial se crea **en la primera ejecución**; no existen credenciales de prueba ni contraseñas predeterminadas publicadas en el repositorio.

Esta solución corresponde al **prototipo académico local**. No es un servicio de identidad empresarial y no sustituye los controles de seguridad para un sistema electoral oficial.

## Primera ejecución

1. En Windows, instalar .NET 8 SDK y ejecutar `dotnet run --project src/AuditaActas.UI`.
2. La aplicación abre **Configurar administrador inicial**.
3. Elegir un nombre de usuario de 3 a 32 caracteres (letras, números, punto, guion o guion bajo).
4. Elegir una contraseña **única** de 12 a 128 caracteres y confirmarla.
5. Se crea la cuenta de **Administrador** y se abre la ventana principal.

No compartir la contraseña ni incorporarla a un archivo Markdown, captura, issue, repositorio o mensaje.

## Inicios posteriores

1. La aplicación abre un formulario de **Inicio de sesión**.
2. Introducir usuario y contraseña.
3. Si se verifican las credenciales, se abre la interfaz con el rol almacenado en la base de usuarios.
4. El campo de usuario y el selector de rol libre de la versión anterior fueron retirados. **El rol no se elige al entrar:** lo establece la cuenta autenticada.

## Alta de cuentas

- Solo la cuenta **Administrador** tiene habilitado el botón **Crear usuario**.
- Puede dar de alta cuentas con los roles **Operador**, **Auditor** y **Administrador**.
- En el formulario introduce el nombre, una contraseña inicial nueva, la confirmación y el rol.
- Cada integrante debe usar su propia contraseña y puede cambiarla desde **Cambiar contraseña**, aportando primero la actual.
- **Cerrar sesión** cierra la ventana principal; para entrar con otra cuenta, volver a iniciar la aplicación.

## Protección de contraseñas

La contraseña **no se guarda con cifrado reversible** ni en texto claro.

- Algoritmo: **PBKDF2-HMAC-SHA256** (`Rfc2898DeriveBytes.Pbkdf2` de .NET).
- **600.000 iteraciones**, **sal aleatoria individual de 32 bytes**, resultado de **32 bytes**.
- En SQLite se almacena: `PBKDF2-SHA256$iteraciones$sal_base64$hash_base64`.
- Verificación mediante `CryptographicOperations.FixedTimeEquals`, comparación en tiempo constante.
- La tabla de usuarios y sus contraseñas está separada de las bases de actas que el usuario carga o guarda.
- Después de **cinco intentos incorrectos**, la cuenta tiene un bloqueo temporal de **15 minutos**.
- Las consultas e inserciones SQL se parametrizan para evitar interpolar directamente nombres de usuario en instrucciones SQL.

**Base local de cuentas:** `%LOCALAPPDATA%\AuditaActas\usuarios.db` (se crea automáticamente). **No compartir, copiar públicamente ni subir esta base a GitHub.** El archivo almacena hashes de contraseñas, que siguen siendo material sensible.

## Roles existentes

| Función | Operador | Auditor | Administrador |
|---|:---:|:---:|:---:|
| Generar, importar y registrar actas | Sí | Sí | Sí |
| Guardar y cargar base | Sí | Sí | Sí |
| Verificar integridad y resultados | Sí | Sí | Sí |
| Auditar, evaluar y exportar | No | Sí | Sí |
| Demostración de alteración | No | Sí | Sí |
| Ver bitácora | No | No | Sí |
| Crear nuevos usuarios | No | No | Sí |
| Cambiar su propia contraseña | Sí | Sí | Sí |

## Pruebas

```bash
dotnet restore
dotnet build -warnaserror
dotnet test
dotnet run --project src/AuditaActas.UI
```

En `tests/AuditaActas.Tests/AutenticacionTests.cs` se añadieron pruebas para:

- Sal única y verificación de PBKDF2.
- Rechazo de contraseñas cortas y hashes corruptos.
- Creación inicial solo si no existen cuentas.
- Inicio de sesión con rol persistido.
- Alta de nuevas cuentas por administrador.
- Bloqueo después de intentos fallidos.
- Cambio de contraseña y rechazo de la contraseña anterior.

GitHub Actions del 10/12/2026 confirmó 56 pruebas aprobadas, 0 errores y 0 advertencias: [ejecución](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116). La interacción de cada formulario debe comprobarse al presentar en Windows.

## Límites y riesgos declarados

- Protege frente a ataques de prueba de contraseñas en la **interfaz**, pero una cuenta de Windows con acceso al archivo de usuarios puede **copiar o modificar la base SQLite**. Los hashes pueden sufrir ataques de adivinación fuera de línea; usar contraseñas fuertes.
- No hay recuperación de contraseña por correo, segundo factor, firmas digitales, control del sistema operativo ni gestión centralizada de sesiones.
- El rol se verifica en los flujos de interfaz y servicios que ya incorporan controles; **no se debe asumir protección total frente a un atacante que modifique el ejecutable o controle el ordenador**.
- Perder la contraseña del único administrador puede dejar inaccesible la aplicación: conservar un mecanismo de recuperación administrado fuera del repositorio; para despliegues reales se requeriría un procedimiento seguro adicional.
- **No utilizar este prototipo para administrar elecciones reales ni para almacenar credenciales reales de terceros.**
