param(
    [Parameter(Mandatory)][string]$Zip,
    [string]$Salida = (Join-Path $PSScriptRoot '../datos/reales/tse-brasil-2022-ac.csv')
)
$ErrorActionPreference = 'Stop'
$sha512 = 'f600ddb4b770bea09d0b88209b566b4992424fab21821bf20ea5e733a38a4a3d7fa6f5f441897e907a448e870d6d812d9e5bdbbdbb60ab167ca108f248991b2f'
if ((Get-FileHash -LiteralPath $Zip -Algorithm SHA512).Hash -ne $sha512) {
    throw 'El ZIP no coincide con el SHA-512 publicado por el TSE.'
}
$fuente = 'https://dadosabertos.tse.jus.br/dataset/resultados-2022-boletim-de-urna/resource/fc894e35-4ab9-4ee7-a4e4-fc4658be8348'
$archivo = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Zip).Path)
try {
    $entrada = $archivo.GetEntry('bweb_2t_AC_311020221535.csv')
    $lector = [IO.StreamReader]::new($entrada.Open(), [Text.Encoding]::GetEncoding(28591))
    try { $filas = $lector.ReadToEnd() | ConvertFrom-Csv -Delimiter ';' }
    finally { $lector.Dispose() }
} finally { $archivo.Dispose() }

$seleccion = $filas | Where-Object {
    $_.ANO_ELEICAO -ceq '2022' -and $_.NR_TURNO -ceq '2' -and $_.CD_ELEICAO -ceq '545' -and
    $_.CD_CARGO_PERGUNTA -ceq '1' -and $_.SG_UF -ceq 'AC' -and $_.CD_MUNICIPIO -ceq '1392' -and
    $_.NR_ZONA -ceq '1' -and $_.NR_SECAO -in '3','4','5','6'
}
$lineas = foreach ($seccion in 3..6) {
    $grupo = @($seleccion | Where-Object { $_.NR_SECAO -eq "$seccion" })
    if ($grupo.Count -ne 4) { throw "Sección ${seccion}: se requieren cuatro categorías explícitas." }
    $base = $grupo[0]
    foreach ($fila in $grupo) {
        if ($fila.DS_AGREGADAS -cne '#NULO#' -or $fila.DS_TIPO_URNA -cne 'APURADA') {
            throw "Sección ${seccion}: boletín agrupado o estado inesperado."
        }
        foreach ($campo in 'NM_MUNICIPIO','NR_LOCAL_VOTACAO','QT_APTOS','QT_COMPARECIMENTO','QT_ABSTENCOES') {
            if ($fila.$campo -cne $base.$campo) { throw "Sección ${seccion}: discrepancia en $campo." }
        }
    }
    $votos = @{}
    foreach ($tipo in @('13:1:LULA','22:1:JAIR BOLSONARO','95:2:Branco','96:3:Nulo')) {
        $numero, $codigo, $nombre = $tipo.Split(':')
        $fila = @($grupo | Where-Object {
            $_.NR_VOTAVEL -ceq $numero -and $_.CD_TIPO_VOTAVEL -ceq $codigo -and $_.NM_VOTAVEL -ceq $nombre
        })
        if ($fila.Count -ne 1) { throw "Sección ${seccion}: categoría $tipo ausente o duplicada." }
        $votos[$numero] = [int]$fila[0].QT_VOTOS
    }
    $emitidos = [int]$base.QT_COMPARECIMENTO
    if (($votos.Values | Measure-Object -Sum).Sum -ne $emitidos -or
        ($emitidos + [int]$base.QT_ABSTENCOES) -ne [int]$base.QT_APTOS) {
        throw "Sección ${seccion}: los totales no concilian."
    }
    @($base.ANO_ELEICAO, $base.NR_TURNO, $base.CD_ELEICAO, $base.CD_CARGO_PERGUNTA,
        $base.SG_UF, $base.CD_MUNICIPIO, $base.NM_MUNICIPIO, $base.NR_ZONA, $base.NR_SECAO,
        $base.NR_LOCAL_VOTACAO, $base.QT_APTOS, $base.QT_COMPARECIMENTO, $base.QT_ABSTENCOES,
        $votos['13'], $votos['22'], $votos['95'], $votos['96'], $fuente) -join ','
}
$encabezado = 'ANO_ELEICAO,NR_TURNO,CD_ELEICAO,CD_CARGO_PERGUNTA,SG_UF,CD_MUNICIPIO,NM_MUNICIPIO,NR_ZONA,NR_SECAO,NR_LOCAL_VOTACAO,QT_APTOS,QT_COMPARECIMENTO,QT_ABSTENCOES,QT_VOTOS_13,QT_VOTOS_22,QT_VOTOS_95,QT_VOTOS_96,URL_FONTE'
[IO.File]::WriteAllText($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Salida),
    ((@($encabezado) + $lineas) -join "`n") + "`n", [Text.UTF8Encoding]::new($false))
