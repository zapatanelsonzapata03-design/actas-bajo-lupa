namespace AuditaActas.Aplicacion;

/// <summary>
/// Totales de procesos reales publicados por autoridades electorales.
/// NO representan actas por mesa y NO deben ingresarse a AuditoriaService.
/// </summary>
public sealed record ResultadoHistorico(
    string Pais, string Proceso, DateOnly FechaEleccion, string Ambito,
    long VotosEmitidos, long? Habilitados, long? VotosValidos,
    long? Blancos, long? Nulos, decimal? ParticipacionPublicada,
    string Organismo, string UrlFuente, string Nota)
{
    public decimal? ParticipacionCalculada =>
        Habilitados is > 0 ? decimal.Round(100m * VotosEmitidos / Habilitados.Value, 2) : null;

    public bool? CuadraCategorias =>
        VotosValidos is not null && Blancos is not null && Nulos is not null
            ? VotosValidos.Value + Blancos.Value + Nulos.Value == VotosEmitidos
            : null;
}

public static class ResultadosHistoricos
{
    /// <summary>Datos agregados referenciales, no votos individuales ni actas importadas.</summary>
    public static IReadOnlyList<ResultadoHistorico> Listar() =>
        new List<ResultadoHistorico>
        {
            new(
                "Bolivia", "Elecciones subnacionales - Gobernación de Cochabamba", new DateOnly(2021,3,7),
                "Cochabamba", 1165226, 1352936, 1061981, 58514, 44731, 86.13m,
                "OEP / TED Cochabamba",
                "https://fuentedirecta.oep.org.bo/noticia/el-ted-cochabamba-concluye-el-computo-de-actas-de-votacion-y-registra-86-de-participacion-ciudadana/",
                "Totales para elección de gobernador. Nota del 14/03/2021: blancos 58.514, nulos 44.731. Otra nota de cierre invierte una unidad entre estas categorías."),
            new(
                "Chile", "Segunda vuelta presidencial", new DateOnly(2021,12,19),
                "Nacional", 8364481, null, null, null, null, null,
                "SERVEL - Archivo Histórico",
                "https://archivo.servel.cl/index.php/informationobject/browse?collection=5120&media=print&sort=referenceCode&sortDir=desc&subjects=3675&topLod=0",
                "Total nacional de votos emitidos publicado en archivo histórico. No se ha incorporado padrón en esta versión."),
            new(
                "México", "Elección presidencial - cómputos distritales", new DateOnly(2024,6,2),
                "Nacional", 60115184, null, null, null, null, 61.04m,
                "INE - Central Electoral",
                "https://central-estatico.ine.mx/2024/06/09/informa-ine-que-se-computaron-60-millones-115-mil-184-votos-en-la-eleccion-presidencial/",
                "Total cuantificado de cómputos distritales (09/06/2024). El 61,04 % de participación fue publicado por INE.")
        }.AsReadOnly();
}
