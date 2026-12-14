# Prueba funcional sobre votos reales — Bolivia 2025, segunda vuelta

## Datos y procedencia

Elección presidencial de segunda vuelta, 19 de octubre de 2025. Se utilizan conteos públicos por mesa, no boletas individualizadas ni información de electores. Cada registro contiene votos reales agregados de los sufragios emitidos en una mesa. Es una prueba funcional y descriptiva; no una auditoría legal de actas ni una validación de fraude.

- [Cómputo oficial OEP de segunda vuelta](https://computo2025-2v.oep.org.bo/): referencia de totales mundiales.
- [Proclamación oficial de resultados del TSE](https://web.oep.org.bo/institucional-institucional/tse-proclama-resultados-oficiales-de-la-segunda-vuelta-electoral/).
- Copia de datos públicos: [Datos Bolivia, revisión c9053f2](https://github.com/datosbolivia/elecciones2025/tree/c9053f29a36c5d3bb093cfd5cb6b3fa2086808f2/resultados/datos/segunda_vuelta). Licencia del repositorio fuente: [CC0 1.0](https://github.com/datosbolivia/elecciones2025/blob/c9053f29a36c5d3bb093cfd5cb6b3fa2086808f2/LICENSE). La copia indica captura del 22/10/2025 22:16:42 UTC y el script fuente descarga el CSV del OEP. No se afirma que la copia sea un acta original certificada.
- Archivos fuente fijados: [administración de mesas](https://github.com/datosbolivia/elecciones2025/blob/c9053f29a36c5d3bb093cfd5cb6b3fa2086808f2/resultados/datos/segunda_vuelta/presidente/admin.csv), [participación](https://github.com/datosbolivia/elecciones2025/blob/c9053f29a36c5d3bb093cfd5cb6b3fa2086808f2/resultados/datos/segunda_vuelta/presidente/participacion.csv), [votos por candidatura](https://github.com/datosbolivia/elecciones2025/blob/c9053f29a36c5d3bb093cfd5cb6b3fa2086808f2/resultados/datos/segunda_vuelta/presidente/validos.csv).

## Archivos para importar

| Archivo | Alcance |
|---|---|
| [bolivia_2025_2v_mundial.csv](../../datos/reales/bolivia_2025_2v_mundial.csv) | 35.253 mesas de Bolivia y del exterior |
| [bolivia_2025_2v_sacaba.csv](../../datos/reales/bolivia_2025_2v_sacaba.csv) | 668 mesas de Sacaba, Cochabamba; demostración rápida |

Se enlazaron los tres archivos por CódigoLocalidad, CódigoRecinto y CódigoMesa. Los nombres conservan su denominación y códigos de localidad/recinto y provincia/sección para evitar ambigüedad; se eliminó espacio sobrante antes de los códigos. Mesa usa el código original de mesa (no el ordinal local). Para el exterior, Departamento se nombra «Exterior - país - departamento». Se respetan todos los votos publicados: LIBRE, PDC, blancos, nulos totales, habilitados y emitidos. El indicador EsFraudeSimulado es 0 por compatibilidad del CSV; significa que no existe una alteración **simulada**, no que se conozca que todas las mesas carezcan de fraude. No hubo filas descartadas.

Totales conciliados con la copia y, para el ámbito mundial, con los totales publicados por el OEP:

| Concepto | Mundial | Sacaba |
|---|---:|---:|
| Mesas | 35.253 | 668 |
| Habilitados | 7.936.515 | 156.174 |
| Emitidos | 6.771.811 | 136.940 |
| Válidos | 6.404.195 | 129.705 |
| LIBRE | 2.884.661 | 56.597 |
| PDC | 3.519.534 | 73.108 |
| Blancos | 49.769 | 822 |
| Nulos | 317.847 | 6.413 |

Participación mundial = 6.771.811 / 7.936.515 × 100 = 85,32 %. Los válidos + blancos + nulos suman exactamente los emitidos. La aplicación denomina «NACIONAL» al agregado de **todas las filas importadas**: en el archivo mundial incluye exterior.

## Prueba reproducible desde Visual Studio (Windows)

1. Abrir AuditaActas.sln y ejecutar AuditaActas.UI. Usar una cuenta propia de rol Auditor o Administrador.
2. Clic en **Importar CSV** y seleccionar el archivo de Sacaba para la demostración, o el mundial para toda la elección.
3. Confirmar número de actas y cero problemas. Clic en **Verificar integridad**.
4. Nivel **Nacional** → **Resultados**: verificar los valores de la tabla según el archivo.
5. Clic en **Guardar base** y elegir una ruta nueva, por ejemplo bolivia_2025_2v_sacaba.db. No sobrescribir una base ya poblada (es de solo inserción).
6. Clic en **Cargar base**, seleccionar la base guardada y comprobar que la cantidad de actas y la cadena SHA-256 se conservan.
7. Clic en **Auditar**. Se muestran desviaciones de participación o apoyo respecto al grupo comparativo. Después **Exportar sospechosas** y elegir un CSV nuevo; abrirlo con Excel.
8. La evaluación de fraude informa «Sin etiquetas»: no hay fraude etiquetado ni matriz de confusión para datos reales.

## Prueba automatizada con los mismos servicios

Desde la raíz:

```powershell
dotnet restore
dotnet build -warnaserror
dotnet test
dotnet run --project src/AuditaActas.Evidencia --no-build
```

La clase PruebaEleccionReal usa las mismas llamadas de importación, persistencia SQLite, cómputo, integridad, auditoría y exportación que la aplicación. Verifica ambos archivos, guarda/carga en SQLite, exporta y reimporta todas las actas, comprueba la cadena y exporta alertas. Los archivos generados estarán en docs/evidencias/eleccion_real: base de Sacaba .db, base mundial .zip (extraer el .db), CSV de actas exportadas, CSV de alertas y resultado_prueba_real.md. El CI ejecuta este procedimiento y publica el artefacto evidencia-verificacion. La interfaz gráfica debe demostrarse en Windows.

Para reconstruir los CSV de origen, desde la raíz ejecutar `python scripts/preparar_eleccion_real.py`. Descarga la revisión fijada y comprueba los hashes Git de los tres archivos; también admite `--origen RUTA` con los archivos originales descargados. No es necesario ejecutarlo para probar el proyecto: los CSV adaptados ya están incluidos.

## Interpretación y límites

Los votos reales permiten contrastar cómputo y reproducibilidad. Una alerta estadística puede reflejar participación o patrones de preferencia legítimos y no es evidencia suficiente de irregularidad. No se calculan precisión, recall, exactitud ni tasa de falsos positivos sin una referencia independiente. La cadena comienza al importar, no certifica la autenticidad de las actas electorales anteriores. No se cambia la calibración sintética ni se presentan las métricas de la simulación como desempeño real.

## Resultado ejecutado y bases listas para cargar

[GitHub Actions: ejecución 49190123461](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/49190123461) — **éxito**, 56 pruebas unitarias existentes y las 12 verificaciones adicionales ejecutadas con los mismos servicios C# de la interfaz. Se importaron todos los registros sin errores; las bases guardadas conservaron todas las actas y hashes, y las exportaciones CSV se reimportaron sin rechazos. Se descargó el artefacto del CI y se publicó directamente (no se recreó la DB con otro motor). Se comprobó además `PRAGMA integrity_check` de ambas bases, igualdad registro a registro con el CSV exportado, cadena SHA-256 completa y ausencia de tablas de usuarios o entradas de bitácora.

| Archivo generado por CI | Descargar |
|---|---|
| Base mundial SQLite (descomprimir antes de Cargar base) | [ZIP](../evidencias/eleccion_real/bolivia_2025_2v_mundial_db.zip) |
| Base de Sacaba SQLite (Cargar base directamente) | [DB](../evidencias/eleccion_real/bolivia_2025_2v_sacaba.db) |
| Actas exportadas mundial y Sacaba | [Mundial](../evidencias/eleccion_real/actas_exportadas_mundial.csv) · [Sacaba](../evidencias/eleccion_real/actas_exportadas_sacaba.csv) |
| Alertas para revisión humana | [Mundial](../evidencias/eleccion_real/alertas_revision_mundial.csv) · [Sacaba](../evidencias/eleccion_real/alertas_revision_sacaba.csv) |
| Resultado de ejecución | [Informe generado](../evidencias/eleccion_real/resultado_prueba_real.md) |

El umbral 3,0 produjo 1.237 alertas de 35.253 mesas (3,51 %) y nueve alertas de 668 en Sacaba (1,35 %). Se trata de tasas de alertas, **no tasas de fraude ni falsos positivos**. La UI no se operó en vivo en esta ejecución; los servicios de importación, guardado/carga y exportación compartidos con la UI se ejecutaron realmente en Windows mediante CI.
