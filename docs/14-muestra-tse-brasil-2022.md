# Brasil 2022 · Muestra oficial por sección

La muestra cubre las secciones 3 a 6 de Rio Branco (municipio TSE 1392), zona 1, Acre (AC), en la segunda vuelta presidencial del 30 de octubre de 2022 (elección 545, cargo 1). Los votos son conteos agregados por sección y candidatura. La selección es deliberadamente pequeña y no representativa.

Fuente y atribución: Tribunal Superior Eleitoral (TSE/AGEL), [Boletim de Urna de Acre, segunda vuelta](https://dadosabertos.tse.jus.br/dataset/resultados-2022-boletim-de-urna/resource/fc894e35-4ab9-4ee7-a4e4-fc4658be8348), bajo Creative Commons Attribution según el catálogo. El [archivo SHA-512 oficial](https://cdn.tse.jus.br/estatistica/sead/eleicoes/eleicoes2022/buweb/bweb_2t_AC_311020221535.zip.sha512) corresponde al ZIP completo. El CSV derivado está en [datos/reales](../datos/reales/tse-brasil-2022-ac.csv) e incluye la URL del recurso en cada fila.

## Correspondencia con AuditaActas

| TSE | AuditaActas |
|---|---|
| UF + código de municipio + zona + sección | Identidad de la sección, dentro de la elección y el cargo indicados |
| UF, municipio, zona y local de votación, sección | Departamento (`BR-AC`), Municipio (`1392 RIO BRANCO`), Recinto (`Zona 1 - Local …`), Mesa |
| `QT_APTOS` | Habilitados |
| `QT_COMPARECIMENTO` | Emitidos después de verificar la suma presidencial por sección |
| `QT_VOTOS` nominal, números 13 y 22 | Votos por LULA y JAIR BOLSONARO |
| `QT_VOTOS` de tipo 2, número 95 | Blancos |
| `QT_VOTOS` de tipo 3, número 96 | Nulos |
| `QT_ABSTENCOES` | Conservado en el registro de importación y en el CSV |

La extracción exige cuatro categorías explícitas, metadatos coherentes entre las filas del mismo boletín y secciones sin agregadas registradas. También verifica que emitidos = 13 + 22 + blancos + nulos y que habilitados = emitidos + abstenciones. Los conteos repetidos del boletín se toman una sola vez por sección.

La consulta usa la consola de evidencia en modo de lectura. Rechaza cambios al CSV con el SHA-256 fijado en código y valida cada acta en memoria. El CSV real tiene un esquema propio. Las métricas de detección y las etiquetas de simulación se aplican en el flujo sintético.

## Regenerar, importar y probar

Desde la raíz del repositorio, con PowerShell y el SDK de .NET 8 o posterior:

```powershell
$url = 'https://cdn.tse.jus.br/estatistica/sead/eleicoes/eleicoes2022/buweb/bweb_2t_AC_311020221535.zip'
Invoke-WebRequest $url -OutFile bweb_2t_AC_311020221535.zip
Invoke-WebRequest "$url.sha512" -OutFile bweb_2t_AC_311020221535.zip.sha512
$esperado = ((Get-Content bweb_2t_AC_311020221535.zip.sha512) -split '\s+')[0]
if ((Get-FileHash bweb_2t_AC_311020221535.zip -Algorithm SHA512).Hash -ne $esperado) {
    throw 'El SHA-512 difiere del publicado por el TSE'
}
./scripts/Generar-MuestraTse2022.ps1 -Zip bweb_2t_AC_311020221535.zip
Get-FileHash datos/reales/tse-brasil-2022-ac.csv
dotnet run --project src/AuditaActas.Evidencia -- --tse-brasil-2022
dotnet test
```

SHA-256 esperado para el CSV: `45EBDB248A6C7309E8B47F851B3970C2AF7004C5D366FE734795C6B9E5501083`.

## Evidencia de la muestra

| Zona / sección / local | Habilitados | Emitidos | Abstenciones | 13 Lula | 22 Jair Bolsonaro | Blancos | Nulos |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1 / 3 / 1279 | 185 | 147 | 38 | 48 | 96 | 2 | 1 |
| 1 / 4 / 1139 | 339 | 259 | 80 | 83 | 167 | 2 | 7 |
| 1 / 5 / 1031 | 341 | 260 | 81 | 72 | 183 | 3 | 2 |
| 1 / 6 / 1031 | 343 | 245 | 98 | 72 | 168 | 1 | 4 |
| **Muestra** | **1.208** | **911** | **297** | **275** | **614** | **8** | **14** |

La evidencia verifica procedencia, integridad del archivo y conciliación aritmética de las cuatro secciones.
