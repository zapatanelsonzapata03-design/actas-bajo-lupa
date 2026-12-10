using AuditaActas.Infraestructura;

namespace AuditaActas.Tests;

public class MuestraTse2022Tests
{
    private static string Ruta => Path.Combine(AppContext.BaseDirectory, "tse-brasil-2022-ac.csv");

    [Fact]
    public void ImportaYConciliaLasCuatroSeccionesOficiales()
    {
        var secciones = MuestraTse2022.Importar(Ruta);
        Assert.Equal(new[] { 3, 4, 5, 6 }, secciones.Select(s => s.Seccion));
        Assert.Equal(new[] { 1279, 1139, 1031, 1031 }, secciones.Select(s => s.LocalVotacion));
        Assert.All(secciones, s =>
        {
            Assert.Equal(("AC", 1392, 1), (s.Uf, s.CodigoMunicipio, s.Zona));
            Assert.Empty(s.Acta.Validar());
            Assert.Equal(s.Acta.Habilitados, s.Acta.Emitidos + s.Abstenciones);
        });
        Assert.Equal(1208, secciones.Sum(s => s.Acta.Habilitados));
        Assert.Equal(911, secciones.Sum(s => s.Acta.Emitidos));
        Assert.Equal(8, secciones.Sum(s => s.Acta.Blancos));
        Assert.Equal(14, secciones.Sum(s => s.Acta.Nulos));
        Assert.Equal(275, secciones.Sum(s => s.Acta.Votos["13 LULA"]));
        Assert.Equal(614, secciones.Sum(s => s.Acta.Votos["22 JAIR BOLSONARO"]));
    }

    [Fact]
    public void RechazaUnaMuestraAlteradaAunqueLosTotalesSiganCuadrando()
    {
        string temporal = Path.GetTempFileName();
        try
        {
            File.WriteAllText(temporal, File.ReadAllText(Ruta).Replace(",48,96,", ",49,95,"));
            Assert.Throws<InvalidDataException>(() => MuestraTse2022.Importar(temporal));
        }
        finally { File.Delete(temporal); }
    }

    [Fact]
    public void ElImportadorDeSimulacionesRechazaElCsvReal()
    {
        var (actas, errores) = ActaCsv.Importar(Ruta);
        Assert.Empty(actas);
        Assert.NotEmpty(errores);
    }
}
