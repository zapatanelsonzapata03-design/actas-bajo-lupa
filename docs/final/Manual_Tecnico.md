# Manual técnico — Actas Bajo Lupa

**Versión de entrega:** 1.0.1 · Probabilidad y Estadística, UNIFRANZ Cochabamba

## 1. Propósito y alcance

AuditaActas es una aplicación académica de escritorio para registrar actas sintéticas y conteos públicos reales por mesa, validar consistencia, comprobar integridad, sumar resultados por nivel geográfico y priorizar revisión de valores atípicos. No recibe votos ciudadanos ni certifica fraude. Los resultados históricos agregados son contexto documental; la segunda vuelta de Bolivia 2025 es una prueba funcional adicional con conteos por mesa.

## 2. Arquitectura y requisitos

| Capa/proyecto | Responsabilidad | Implementación |
|---|---|---|
| Dominio | Acta, validación de categorías, modelos, permisos | `src/AuditaActas.Dominio` |
| Aplicación | Simular, calcular, encadenar, auditar, evaluar, proteger claves | `src/AuditaActas.Aplicacion` |
| Infraestructura | Importar/exportar CSV, persistencia SQLite, cuentas | `src/AuditaActas.Infraestructura` |
| UI | Formularios WinForms, navegación, tablas, bitácora | `src/AuditaActas.UI` |
| Evidencia | Corrida reproducible de aceptación | `src/AuditaActas.Evidencia` |
| Pruebas | xUnit, integración y rendimiento | `tests/AuditaActas.Tests` |

C#/.NET 8, Windows 10/11 para WinForms, SQLite (Microsoft.Data.Sqlite), xUnit y GitHub Actions. La capa de lógica no depende de la interfaz. Ver [arquitectura detallada](../03-arquitectura.md).

## 3. Instalación e implementación

Desde terminal en la raíz del proyecto:
```bash
dotnet restore
dotnet build -warnaserror
dotnet test
dotnet run --project src/AuditaActas.Evidencia
dotnet run --project src/AuditaActas.UI
```
En Visual Studio, abrir AuditaActas.sln y seleccionar AuditaActas.UI como proyecto de inicio. Configurar administrador local en el primer acceso; usar contraseña exclusiva de 12–128 caracteres. La aplicación funciona sin red tras restaurar paquetes. La evidencia puede ejecutarse sin WinForms.

## 4. Datos y tratamiento

- `datos/ejemplo_minimo.csv` contiene registros sintéticos válidos; `datos/ejemplo_con_errores.csv` muestra rechazos.
- `GeneradorService` genera por defecto 2.000 mesas, media de participación 0,80, alteración nominal 0,05, semilla 42. Cada acta registra división territorial, mesa, habilitados, emitidos, blancos, nulos, votos por candidatura, etiqueta de simulación y hash.
- Regla de consistencia: emitidos ≤ habilitados, conteos enteros no negativos, suma de válidos + blancos + nulos = emitidos y clave única.
- Datos oficiales agregados: Cochabamba (OEP), Chile (SERVEL), México (INE), con fuentes, fechas y límites en [investigación](../12-observaciones-docente-y-datos-electorales.md). `ResultadosHistoricos.cs` los modela por separado y no los pasa a AuditoriaService.

## 5. Metodología y algoritmos

1. **Generación:** Random(semilla) reproducible, participación aproximadamente normal acotada (0,40–0,98), pesos por candidatura y asignación multinomial condicionada; etiqueta Bernoulli configurable. El número esperado de alteraciones es np.
2. **Cómputo:** participación = emitidos/habilitados; apoyo = votos de candidatura/válidos; agregación por suma de numeradores y denominadores.
3. **Integridad:** CadenaHashService calcula SHA-256 sobre representación canónica de acta y hash previo. Una modificación parcial invalida coincidencia; verificar antes de auditar. No protege contra quien recalcula completamente la cadena.
4. **Auditoría:** por municipio (≥8 actas), luego grupos pendientes por departamento y finalmente conjunto residual nacional. Calcular mediana, MAD y z=(x−mediana)/(1,4826×MAD) por participación y apoyo de cada candidato. MAD≈0 devuelve ceros. Puntaje = máximo de z absolutos; alerta si puntaje > 3,0 por defecto. La consola permite evaluar umbrales alternativos.
5. **Evaluación:** comparar alerta con etiqueta sintética. VP=101, FP=53, FN=5, VN=1841. Recall=VP/(VP+FN); precisión=VP/(VP+FP); tasa FP=FP/(FP+VN); exactitud=(VP+VN)/N; F1=2VP/(2VP+FP+FN).
6. **Reporte:** exportar CSV con puntaje y motivo, registrar eventos de sesión. La interfaz muestra métricas solo si hay alteraciones etiquetadas.

## 6. Seguridad y persistencia

ActaRepositorio guarda las actas y conserva orden; UsuarioRepositorio utiliza una base local separada de cuentas. PBKDF2-HMAC-SHA256 (600.000 iteraciones, sal 32 bytes, derivación 32 bytes) y comparación en tiempo constante. Bloqueo de 15 minutos tras 5 fallos. La sesión fija rol; Operador registra, Auditor puede auditar/exportar, Administrador gestiona cuentas y bitácora. La base no está cifrada ni protegida de quien controla los archivos. No publique usuarios.db, contraseñas, actas privadas ni datos personales. [Detalle de seguridad](../14-inicio-sesion-y-seguridad.md).

## 7. Verificación y mantenimiento

[CI del 10/12/2026](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116): 56 pruebas aprobadas, compilación sin advertencias ni errores, evidencia generada. Ver [pruebas](../06-pruebas.md), [capturas](../evidencias/) y [validación estadística](Validacion_Estadistica.md). La UI requiere una demostración manual; una compilación no acredita todos los clics. La auditoría sintética no acredita validez externa. Recomendación futura: validación con datos autorizados, grupos representativos, tratamiento de MAD=0 y custodia externa de hash.

## 8. Equipo

Alex Cristhian Vásquez Pérez: arquitectura, coordinación e integración. Nelson Alejandro Zapata Jiménez: simulación, estadística y evaluación. Cristián García Bustamante: UI, calidad, reportes y aportes adicionales de autenticación e investigación. Los aportes verificables están en [informes individuales](../aportes/).

## 9. Prueba funcional con datos reales

[Bolivia 2025, segunda vuelta](Prueba_Eleccion_Real_2025.md): conteos por 35.253 mesas, subconjunto Sacaba de 668 mesas. La clase `PruebaEleccionReal` comprueba ambas importaciones, conciliación de totales, integridad, almacenamiento y recuperación SQLite, exportación/reimportación CSV y reporte. [Ejecución CI aprobada](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/49190123461), [archivos generados](../evidencias/eleccion_real/). Se conserva la separación entre validación funcional real y evaluación estadística sintética del detector.
