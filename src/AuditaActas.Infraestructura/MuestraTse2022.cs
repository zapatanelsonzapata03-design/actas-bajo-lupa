using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using AuditaActas.Dominio;

namespace AuditaActas.Infraestructura;

public sealed record SeccionTse2022(
    string Uf, int CodigoMunicipio, int Zona, int Seccion, int LocalVotacion,
    int Abstenciones, Acta Acta);

/// <summary>Importa exclusivamente la muestra publicada con el proyecto.</summary>
public static class MuestraTse2022
{
    public const string Ruta = "datos/reales/tse-brasil-2022-ac.csv";
    public const string Sha256 = "45EBDB248A6C7309E8B47F851B3970C2AF7004C5D366FE734795C6B9E5501083";
    public const string Fuente = "https://dadosabertos.tse.jus.br/dataset/resultados-2022-boletim-de-urna/resource/fc894e35-4ab9-4ee7-a4e4-fc4658be8348";

    public static IReadOnlyList<SeccionTse2022> Importar(string ruta)
    {
        using var archivo = File.OpenRead(ruta);
        if (archivo.Length is 0 or > 4096)
            throw new InvalidDataException("Tamaño inválido para la muestra del TSE.");

        var bytes = new byte[(int)archivo.Length];
        archivo.ReadExactly(bytes);
        if (archivo.ReadByte() != -1 || Convert.ToHexString(SHA256.HashData(bytes)) != Sha256)
            throw new InvalidDataException("El SHA-256 no coincide con la muestra publicada.");

        // El generador escribe un formato fijo, con campos sin comas internas y UTF-8/LF.
        var secciones = new List<SeccionTse2022>();
        var claves = new HashSet<(string, int, int, int)>();
        foreach (string linea in Encoding.UTF8.GetString(bytes).TrimEnd('\n').Split('\n').Skip(1))
        {
            string[] c = linea.Split(',');
            int Numero(int indice) => int.Parse(c[indice], NumberStyles.None, CultureInfo.InvariantCulture);
            int municipio = Numero(5);
            int zona = Numero(7);
            int seccion = Numero(8);
            int local = Numero(9);
            int abstenciones = Numero(12);
            var acta = new Acta
            {
                Departamento = $"BR-{c[4]}",
                Municipio = $"{municipio} {c[6]}",
                Recinto = $"Zona {zona} - Local {local}",
                Mesa = seccion,
                Habilitados = Numero(10),
                Emitidos = Numero(11),
                Blancos = Numero(15),
                Nulos = Numero(16),
                Votos = new() { ["13 LULA"] = Numero(13), ["22 JAIR BOLSONARO"] = Numero(14) }
            };
            if (!claves.Add((c[4], municipio, zona, seccion)) ||
                acta.Validar().Count != 0 || (long)acta.Emitidos + abstenciones != acta.Habilitados)
                throw new InvalidDataException($"Datos inconsistentes en la sección {seccion}.");

            secciones.Add(new(c[4], municipio, zona, seccion, local, abstenciones, acta));
        }
        return secciones.AsReadOnly();
    }
}
