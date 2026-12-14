using System.Globalization;
using System.IO.Compression;
using System.Text;
using AuditaActas.Aplicacion;
using AuditaActas.Dominio;
using AuditaActas.Infraestructura;

namespace AuditaActas.Evidencia;

/// <summary>Prueba funcional de importación, cómputo, persistencia y exportación
/// sobre los resultados públicos por mesa de Bolivia 2025 (segunda vuelta).
/// No evalúa la detección de fraude: no hay verdad de terreno.</summary>
internal static class PruebaEleccionReal
{
    private sealed record Esperado(int Mesas, int Habilitados, int Emitidos, int Blancos, int Nulos, int Libre, int Pdc);

    public static void Ejecutar(string raiz, Action<string, bool, string> verificar)
    {
        string destino = Path.Combine(raiz, "docs", "evidencias", "eleccion_real");
        Directory.CreateDirectory(destino);
        var informe = new StringBuilder("# Prueba funcional con resultados electorales reales — Bolivia 2025, segunda vuelta\n\n");
        informe.AppendLine("Datos públicos agregados por mesa, sin datos personales ni etiquetas verificadas de fraude.");
        informe.AppendLine("Se emplean las mismas clases que usa la interfaz: ActaCsv, CadenaHashService, ComputoService, ActaRepositorio, AuditoriaService y ReporteCsv.");
        informe.AppendLine();
        informe.AppendLine("| Escenario | Mesas | Habilitados | Emitidos | Blancos | Nulos | LIBRE | PDC | Alertas |");
        informe.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|");
        Probar("mundial", new(35253, 7936515, 6771811, 49769, 317847, 2884661, 3519534), raiz, destino, informe, verificar);
        Probar("sacaba", new(668, 156174, 136940, 822, 6413, 56597, 73108), raiz, destino, informe, verificar);
        informe.AppendLine();
        informe.AppendLine("Una alerta es una desviación estadística respecto al grupo de comparación; no demuestra fraude. No se calculan recall, precisión, exactitud ni falsos positivos sin etiquetas independientes.");
        informe.AppendLine("La cadena SHA-256 acredita integridad a partir de la importación, no autenticidad previa del documento electoral.");
        File.WriteAllText(Path.Combine(destino, "resultado_prueba_real.md"), informe.ToString(), new UTF8Encoding(false));
    }

    private static void Probar(string escenario, Esperado esperado, string raiz, string destino,
        StringBuilder informe, Action<string, bool, string> verificar)
    {
        string csv = Path.Combine(raiz, "datos", "reales", $"bolivia_2025_2v_{escenario}.csv");
        var (actas, errores) = ActaCsv.Importar(csv);
        bool valido = actas.Count == esperado.Mesas && errores.Count == 0 && actas.All(a => !a.EsFraudeSimulado);
        verificar($"REAL {escenario}: importación", valido, $"{actas.Count} actas; {errores.Count} errores; sin etiquetas de fraude");
        if (!valido) return;

        var agregado = ComputoService.Computar(actas, NivelGeografico.Nacional).Single();
        bool totales = agregado.Mesas == esperado.Mesas && agregado.Habilitados == esperado.Habilitados
            && agregado.Emitidos == esperado.Emitidos && agregado.Blancos == esperado.Blancos
            && agregado.Nulos == esperado.Nulos && agregado.Votos.GetValueOrDefault("LIBRE") == esperado.Libre
            && agregado.Votos.GetValueOrDefault("PDC") == esperado.Pdc;
        verificar($"REAL {escenario}: cómputo conciliado", totales, $"habilitados={agregado.Habilitados}; emitidos={agregado.Emitidos}; blancos={agregado.Blancos}; nulos={agregado.Nulos}; LIBRE={agregado.Votos.GetValueOrDefault("LIBRE")}; PDC={agregado.Votos.GetValueOrDefault("PDC")}");

        CadenaHashService.Encadenar(actas);
        var integridad = CadenaHashService.Verificar(actas);
        verificar($"REAL {escenario}: integridad de importación", integridad.Integra, integridad.Mensaje);

        string tmp = Path.Combine(Path.GetTempPath(), "AuditaActas-real-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmp);
        try
        {
            string rutaDb = Path.Combine(tmp, $"bolivia_2025_2v_{escenario}.db");
            using (var repo = new ActaRepositorio($"Data Source={rutaDb};Pooling=False"))
                repo.InsertarVarias(actas);

            List<Acta> recuperadas;
            using (var repo = new ActaRepositorio($"Data Source={rutaDb};Pooling=False"))
                recuperadas = repo.ObtenerTodas();

            bool iguales = recuperadas.Count == actas.Count && actas.Zip(recuperadas)
                .All(x => x.First.Clave == x.Second.Clave && x.First.Hash == x.Second.Hash);
            var verificada = CadenaHashService.Verificar(recuperadas);
            verificar($"REAL {escenario}: guardar/cargar SQLite", iguales && verificada.Integra, $"{recuperadas.Count} actas; {verificada.Mensaje}");

            // Prueba de la ruta de exportación de actas y reimportación.
            string exportadas = Path.Combine(destino, $"actas_exportadas_{escenario}.csv");
            ActaCsv.Exportar(exportadas, recuperadas, incluirEtiquetas: false);
            var (reimportadas, erroresExportacion) = ActaCsv.Importar(exportadas);
            CadenaHashService.Encadenar(reimportadas);
            bool viajeCsv = erroresExportacion.Count == 0 && reimportadas.Count == actas.Count
                && reimportadas.Select(a => a.Hash).SequenceEqual(actas.Select(a => a.Hash));
            verificar($"REAL {escenario}: exportación y reimportación CSV", viajeCsv, $"{reimportadas.Count} actas; {erroresExportacion.Count} filas rechazadas");

            var alertas = new AuditoriaService().Auditar(recuperadas)
                .Where(a => a.EsSospechosa).OrderByDescending(a => a.Puntaje).ToList();
            string reporte = Path.Combine(destino, $"alertas_revision_{escenario}.csv");
            ReporteCsv.Exportar(reporte, alertas);
            bool exportacionAlertas = File.ReadLines(reporte).Count() == alertas.Count + 1;
            verificar($"REAL {escenario}: auditoría y exportación de alertas", exportacionAlertas,
                $"{alertas.Count} señales estadísticas de {recuperadas.Count}; no son casos de fraude confirmados");

            if (escenario == "mundial")
            {
                string archivoZip = Path.Combine(destino, "bolivia_2025_2v_mundial_db.zip");
                using var archivo = new FileStream(archivoZip, FileMode.Create, FileAccess.Write);
                using var zip = new ZipArchive(archivo, ZipArchiveMode.Create);
                zip.CreateEntryFromFile(rutaDb, Path.GetFileName(rutaDb), CompressionLevel.Optimal);
            }
            else
            {
                File.Copy(rutaDb, Path.Combine(destino, Path.GetFileName(rutaDb)), overwrite: true);
            }

            informe.AppendLine($"| {escenario} | {agregado.Mesas} | {agregado.Habilitados} | {agregado.Emitidos} | {agregado.Blancos} | {agregado.Nulos} | {agregado.Votos.GetValueOrDefault("LIBRE")} | {agregado.Votos.GetValueOrDefault("PDC")} | {alertas.Count} |");
            Console.WriteLine($"[REAL] {escenario}: primer hash={actas[0].Hash}, último hash={actas[^1].Hash}, alertas={alertas.Count}, tasa de alertas={(double)alertas.Count / actas.Count:P2}");
        }
        finally
        {
            Directory.Delete(tmp, recursive: true);
        }
    }
}
