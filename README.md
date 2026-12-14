# AuditaActas | Conteo y auditoría estadística de actas electorales

> **En 30 segundos:** AuditaActas es una aplicación de escritorio en C# y .NET 8 que permite registrar actas electorales **simuladas y resultados públicos reales por mesa**, validar sus datos, comprobar modificaciones posteriores mediante hashes SHA-256, calcular totales por recinto, municipio y departamento, y señalar resultados estadísticamente atípicos para revisión humana. **No prueba fraude, no autentica las actas originales del OEP y no reemplaza a los sistemas electorales oficiales.**

**Proyecto académico:** Ingeniería en Sistemas, UNIFRANZ Cochabamba · Probabilidad y Estadística (P2) · Docente registrado: Ing. Diego Cárdenas.

## Entrega final del Hito 5

| Entregable | Evidencia |
|---|---|
| 1. Solución tecnológica | [Código fuente](src/) y [CI](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116) |
| 2. Repositorio | [Código, documentación y datos](datos/) · [Releases](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/releases) |
| 3. Manual de usuario | [Manual actualizado](docs/09-manual-usuario.md) y [seguridad](docs/14-inicio-sesion-y-seguridad.md) |
| 4. Manual técnico | [Manual técnico consolidado](docs/final/Manual_Tecnico.md) |
| 5. Validación estadística | [Informe final](docs/final/Validacion_Estadistica.md), [evidencia](docs/evidencias/) |
| 6. Video comercial | [Video comercial (4:54)](docs/videos/Video_Comercial_Actas_Bajo_Lupa.mp4) · [Ficha](docs/final/Video_Comercial.md) |
| 7. Presentación y defensa | [Presentación final PPTX](docs/final/Defensa_Actas_Bajo_Lupa.pptx), [guion](docs/10-guion-demo.md) |
| 8. Aportes individuales | [Tres informes con evidencias y PDF](docs/aportes/) |

**Moodle:** cada integrante entrega el enlace de este repositorio y su propio informe individual. El proyecto trabaja con actas simuladas y una prueba funcional sobre resultados públicos por mesa; no afirma fraude. No publicar credenciales, bases de usuarios ni información privada.

## Prueba con votos reales — Bolivia 2025, segunda vuelta

- **35.253 mesas**, 7.936.515 habilitados y 6.771.811 votos emitidos (ámbito mundial). La base de demostración de Sacaba contiene 668 mesas.
- [CSV completo](datos/reales/bolivia_2025_2v_mundial.csv) · [CSV de Sacaba](datos/reales/bolivia_2025_2v_sacaba.csv) · [Procedimiento y fuentes](docs/final/Prueba_Eleccion_Real_2025.md).
- [Base SQLite mundial (ZIP)](docs/evidencias/eleccion_real/bolivia_2025_2v_mundial_db.zip) · [Base SQLite Sacaba (.db)](docs/evidencias/eleccion_real/bolivia_2025_2v_sacaba.db) · [Resultados de la prueba](docs/evidencias/eleccion_real/resultado_prueba_real.md) · [Exportaciones completas](docs/evidencias/eleccion_real/).\n- Prueba reproducible: `dotnet run --project src/AuditaActas.Evidencia`. [CI aprobado](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/49190123461): 56 pruebas existentes y 12 verificaciones funcionales nuevas (6 por escenario). Importación, cómputo, SQLite, exportación y cadena de hashes correctos. Las alertas fueron 1.237 de 35.253 (3,51 %) y 9 de 668 (1,35 %), respectivamente; no son casos de fraude confirmados.
- Sin etiquetas de fraude reales: no se calculan precisión, recall ni tasa de falsos positivos para esta elección.

## ¿Qué problema resuelve y cómo lo hace?

| Pregunta | Respuesta |
|---|---|
| ¿Cuál es el problema? | Revisar miles de actas manualmente requiere tiempo; detectar registros duplicados, inconsistencias o modificaciones puede ser difícil. |
| ¿Qué propone? | Un prototipo que centraliza registro, validaciones, cómputo y auditoría estadística. |
| ¿Cómo funciona? | Generar/importar actas → Validar → Verificar integridad → Computar → Detectar anomalías → Exportar. |
| ¿Quién lo usa? | Operador, Auditor y Administrador en un entorno académico local. |
| ¿Qué produce? | Totales electorales, alertas explicadas y un reporte CSV de actas para revisión humana. |
| ¿Qué límites tiene? | Una alerta no prueba fraude; las métricas de detección se evaluaron exclusivamente con datos sintéticos etiquetados. |

## Observaciones del docente y próximos pasos

Según el equipo, el **jueves 26 de noviembre de 2026** el docente indicó presencialmente que el proyecto era interesante y dio un **visto bueno verbal con observaciones**. Solicitó dos mejoras principales:

1. **Complementar la investigación** con elecciones departamentales bolivianas y/o elecciones de otros países, **analizando sus resultados** con fuentes oficiales.
2. **Ordenar el README** para explicar a primera vista de qué trata el proyecto.

El visto bueno es una retroalimentación verbal reportada por el equipo, **no una constancia escrita de aprobación final**. La investigación documental se complementa con la prueba funcional de resultados oficiales publicados por mesa, sin autenticar las actas originales.

**Refuerzo para la defensa:** [Guía de Probabilidad y Estadística con fórmulas, cálculos manuales y gráficos](docs/13-refuerzo-probabilidad-estadistica.md).

**Ruta de investigación:** elegir procesos electorales comparables, registrar votos y participación según fuentes oficiales, calcular porcentajes, construir tablas y gráficos y explicar las limitaciones de cada comparación. Ver [plan de fuentes y análisis electoral](docs/12-observaciones-docente-y-datos-electorales.md).


## Estado

| Requisito | Funcionalidad | Estado |
|---|---|---|
| RF1 | Generador de datos sintéticos reproducibles con fraude etiquetado | Implementado y verificado |
| RF2 | Registro manual e importación CSV con validaciones | Implementado y verificado |
| RF3 | Cadena de hashes SHA-256 y verificación | Implementado y verificado |
| RF4 | Cómputo por recinto, municipio, departamento y nacional | Implementado y verificado |
| RF5 | Auditoría con z-score robusto y umbral configurable | Implementado y verificado |
| RF6 | Reporte CSV de actas sospechosas con motivo | Implementado y verificado |
| RF7 | Evaluación del detector (precisión, recall, FP, F1) | Implementado (post-MVP adelantado) |
| RF8 | Roles (Operador/Auditor/Administrador) y bitácora | Implementado (post-MVP adelantado) |
| RF9 | Inicio de sesión con usuario y contraseña protegida, roles vinculados a cuenta y gestión básica de usuarios | Implementado y verificado por CI; interacción de UI a comprobar en Windows |
| — | Gráfico de dispersión y chi-cuadrado | Pendiente (post-MVP, no bloquea) |

**Validación de la UI:** ejecutada en Windows 11 limpio el 21/11/2026 con el flujo completo, importación CSV, registro de
acta, roles y bitácora; capturas en [`docs/evidencias/validacion-ui-windows.md`](docs/evidencias/validacion-ui-windows.md).
Incluye guardar/cargar la base. Pendiente: probar en el equipo del docente.

**Calidad verificada (10/12/2026):** compilación con **0 advertencias y 0 errores**, **56 pruebas aprobadas** y reporte generado. [Ver ejecución de CI](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116).
## Métricas del objetivo general

Dataset estándar: 2.000 mesas, participación media 0,80, 5 % de fraude, semilla 42.

| Métrica | Meta | Resultado |
|---|---:|---:|
| Recall (detección) | ≥ 80 % | **95,3 %** |
| Tasa de falsos positivos | ≤ 10 % | **2,8 %** |
| Precisión | Informativa | 65,6 % |
| F1 | Informativa | 77,7 % |
| Auditoría de 10.000 actas | < 10 s | **≈34 ms** |

Reporte reproducible: [`docs/evidencias/reporte-verificacion.md`](docs/evidencias/reporte-verificacion.md).
Regenérelo con:

```bash
dotnet run --project src/AuditaActas.Evidencia
```

### Interpretación de la evaluación

Las métricas corresponden a actas **sintéticas** evaluadas contra anomalías introducidas por el mismo generador. La precisión depende de la proporción de casos alterados, de los falsos positivos y del umbral empleado. No se pueden extrapolar directamente a elecciones reales: solo permiten evaluar la consistencia de este escenario controlado. Detalles en [pruebas](docs/06-pruebas.md).

## El problema en 30 segundos

El resultado de una elección se arma sumando miles de actas llenadas a mano. Si un acta se altera, se duplica
o se llena con números inventados, hoy detectarlo depende de que alguien lo note revisando papeles. AuditaActas
ofrece (1) una cadena de hashes que detecta alteraciones parciales posteriores y (2) pruebas estadísticas que
priorizan qué actas revisar. No decide si hubo fraude: entrega indicios para revisión humana.

## Inicio de sesión y contraseñas protegidas

La aplicación ahora solicita **iniciar sesión** antes de mostrar el sistema. En la primera ejecución se configura una cuenta Administrador; **no hay contraseñas predeterminadas**. Los demás usuarios son creados por el administrador, con rol Operador, Auditor o Administrador.

Las contraseñas se almacenan como **hash PBKDF2-HMAC-SHA256 con sal aleatoria**, no como texto claro ni cifrado reversible. También hay cambio de contraseña y bloqueo temporal por intentos fallidos. Los roles ya no se seleccionan libremente desde la ventana principal.

[Manual de inicio de sesión y limitaciones](docs/14-inicio-sesion-y-seguridad.md).

## Cómo ejecutar

Requisitos: Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) y, opcionalmente,
Visual Studio 2022 con la carga de trabajo *Desarrollo de escritorio de .NET*.

```bash
dotnet restore
dotnet build
dotnet test                                   # 56 pruebas (xUnit)
dotnet run --project src/AuditaActas.UI       # abre la aplicación (solo Windows)
dotnet run --project src/AuditaActas.Evidencia # regenera el reporte de evidencias
```

También puede abrir `AuditaActas.sln` en Visual Studio y presionar **F5** con `AuditaActas.UI` como proyecto
de inicio.

**Flujo de demo:** Generar datos → Verificar integridad → Alterar 1 acta (demo) → Verificar → Resultados →
Auditar → Evaluación → Exportar.
## Reportes que genera el sistema

| Reporte | Contenido |
| ------- | --------- |
| `docs/evidencias/reporte-verificacion.md` | Parámetros de la corrida, matriz de confusión, sensibilidad al umbral, resultados del escenario estándar y barrido de umbral |
| CSV de actas sospechosas | Clave completa, z de participación y de apoyo, puntaje y motivo |
| Cómputo (RF4) | Totales por recinto, municipio, departamento y nacional, con verificación de cuadre |

Todo es reproducible con `dotnet run --project src/AuditaActas.Evidencia`.
Una alerta es un indicio para revisión humana, no una prueba de fraude.

## Roles

| Rol | Puede |
|---|---|
| Operador | Generar/importar/registrar, verificar, guardar/cargar base |
| Auditor | Todo lo anterior + auditar, evaluar y exportar (no ve la bitácora) |
| Administrador | Todo + consultar la bitácora |

El rol Operador **no** accede a la auditoría ni a la exportación (RF8). El rol se obtiene de la cuenta **autenticada**; no se puede elegir libremente.

## Estructura

```
AuditaActas/
├─ AuditaActas.sln
├─ Directory.Build.props              # .NET 8, nullable, implicit usings
├─ README.md
├─ CONTRIBUTING.md                    # flujo de trabajo y Definition of Done
├─ docs/                              # problema, requisitos, arquitectura, plan, riesgos, pruebas
│  ├─ 08-cuestionario-aprobacion.md   # respuestas a las 52 preguntas
│  ├─ 08-cuestionario-aprobacion.docx # versión para entregar (Word)
│  ├─ 08-cuestionario-aprobacion.pdf  # versión para entregar (PDF)
│  ├─ 09-manual-usuario.md
│  ├─ 10-guion-demo.md
│  ├─ 11-matriz-trazabilidad.md
│  └─ evidencias/                     # reporte generado + CSV de sospechosas
├─ datos/                             # CSV de ejemplo (válido y con errores)
├─ scripts/                           # exportación del cuestionario a DOCX
├─ src/
│  ├─ AuditaActas.Dominio/            # Acta, modelos, permisos
│  ├─ AuditaActas.Aplicacion/         # generador, hash, cómputo, auditoría, evaluación, registro, bitácora
│  ├─ AuditaActas.Infraestructura/    # CSV y SQLite
│  ├─ AuditaActas.UI/                 # WinForms (sin lógica de negocio)
│  └─ AuditaActas.Evidencia/          # consola que genera el reporte reproducible
└─ tests/AuditaActas.Tests/           # xUnit (56 pruebas)
```

## Equipo

| Integrante | Responsabilidad |
|---|---|
| **Alex Cristhian Vásquez Pérez** | Coordinación, arquitectura, integración, persistencia y cadena de hashes (RF2–RF4) |
| **Nelson Alejandro Zapata Jiménez** | Datos, simulación, estadística y evaluación (RF1, RF5, RF7) |
| **Cristián García Bustamante** | Interfaz, reportes y calidad/pruebas (RF6, RF8 en UI) |

Suplencias: Alex↔Nelson, Nelson↔Cristian, Cristian↔Alex. Plan de 6 semanas y 153 h en
[`docs/04-plan-gantt.md`](docs/04-plan-gantt.md).

## Video comercial (Demo Day)

[**Ver video de presentación de AuditaActas Bajo Lupa (Google Drive)**](https://drive.google.com/file/d/1tBf8m-gb22-KvQ__M2yRVKPJZ3I53F1K/view?usp=drive_link)

El enlace fue proporcionado por un integrante del equipo para la entrega académica. **Pendiente de comprobar:** acceso de solo lectura para el docente, reproducción y duración exigida de 3 a 5 minutos. No se incluye el archivo de video en el repositorio.

## Documentación

1. [Problema y alcance](docs/01-problema-y-alcance.md)
2. [Usuarios y requisitos](docs/02-requisitos.md)
3. [Arquitectura y viabilidad](docs/03-arquitectura.md)
4. [Plan y Gantt](docs/04-plan-gantt.md)
5. [Riesgos y prueba de fracaso](docs/05-riesgos.md)
6. [Pruebas y evidencia](docs/06-pruebas.md)
7. [Backlog](docs/07-backlog.md)
8. [**Cuestionario de aprobación (52 respuestas)**](docs/08-cuestionario-aprobacion.md) —
   también en [DOCX](docs/08-cuestionario-aprobacion.docx) y [PDF](docs/08-cuestionario-aprobacion.pdf)
9. [Manual de usuario](docs/09-manual-usuario.md)
10. [Guion de demo y defensa](docs/10-guion-demo.md)
11. [Matriz de trazabilidad](docs/11-matriz-trazabilidad.md)
12. [Observaciones del docente y plan de datos electorales](docs/12-observaciones-docente-y-datos-electorales.md)
13. [**Refuerzo de Probabilidad y Estadística para la defensa**](docs/13-refuerzo-probabilidad-estadistica.md) — fórmulas resueltas, métricas, gráficos y ejemplo documental de Cochabamba 2021
14. [**Inicio de sesión, usuarios y contraseñas protegidas**](docs/14-inicio-sesion-y-seguridad.md)

## Supuestos y pendientes
- **Entorno:** el proyecto apunta a .NET 8 (`net8.0` / `net8.0-windows`). El CI debe
  compilar y probar con el SDK 8; la validación local con SDK 10 es adicional. La UI
  (WinForms) requiere Windows; el núcleo y la consola de evidencia son multiplataforma.

## Limitaciones declaradas

- Las métricas de detección se obtienen de datos sintéticos y alteraciones que el propio simulador inyecta; eso mide
  consistencia interna, no validez contra datos reales.
- La cadena de hashes detecta alteraciones, pero no protege contra un atacante que reescriba toda la base y
  recalcule los hashes. Para producción se necesitaría firma digital y anclaje externo.
- Hay autenticación con contraseña protegida por hash, pero **la base SQLite no está cifrada y puede manipularse si alguien tiene acceso al sistema de archivos**. Es un prototipo local.
- El gráfico de dispersión y chi-cuadrado no están implementados.
- Mejora prevista para la cadena de hashes: usar HMAC-SHA256 con clave externa y/o
  exportar el último hash como "ancla" fuera de la base (impreso, correo, repositorio
  aparte). Así, reescribir toda la base y recalcular hashes dejaría de ser suficiente.

## Flujo de trabajo

`main` siempre compila y pasa las pruebas; una rama por funcionalidad; PR con revisión cruzada; CI en Windows.
Ver [`CONTRIBUTING.md`](CONTRIBUTING.md) y `.github/workflows/ci.yml`.
