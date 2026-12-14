# Prueba funcional con resultados electorales reales — Bolivia 2025, segunda vuelta

Datos públicos agregados por mesa, sin datos personales ni etiquetas verificadas de fraude.
Se emplean las mismas clases que usa la interfaz: ActaCsv, CadenaHashService, ComputoService, ActaRepositorio, AuditoriaService y ReporteCsv.

| Escenario | Mesas | Habilitados | Emitidos | Blancos | Nulos | LIBRE | PDC | Alertas |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| mundial | 35253 | 7936515 | 6771811 | 49769 | 317847 | 2884661 | 3519534 | 1237 |
| sacaba | 668 | 156174 | 136940 | 822 | 6413 | 56597 | 73108 | 9 |

Una alerta es una desviación estadística respecto al grupo de comparación; no demuestra fraude. No se calculan recall, precisión, exactitud ni falsos positivos sin etiquetas independientes.
La cadena SHA-256 acredita integridad a partir de la importación, no autenticidad previa del documento electoral.
