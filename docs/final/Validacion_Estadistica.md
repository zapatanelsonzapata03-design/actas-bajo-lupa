# Validación estadística de la solución

**Proyecto:** Actas Bajo Lupa · Hito 5 · Probabilidad y Estadística

## Pregunta y datos

¿Puede el detector priorizar actas sintéticas alteradas con sensibilidad ≥80 % y falsos positivos ≤10 % bajo un escenario controlado? Usamos 2.000 mesas generadas con semilla 42, participación media nominal de 80 %, desviación 6 puntos porcentuales y probabilidad de alteración 5 %. Las etiquetas se conocen por el simulador, no por una auditoría electoral real. El [reporte reproducible](../evidencias/reporte-verificacion.md) contiene 106 alteradas y 1.894 sin alteración; el CSV [de alertas](../evidencias/actas_sospechosas_semilla42.csv) contiene los resultados prioritarios.

## Modelo probabilístico

Participación aproximadamente normal antes de acotación a [0,40; 0,98] y redondeo. Votos válidos: modelo multinomial condicionado al total y a los pesos de candidatura por municipio. Alteraciones: modelo Bernoulli con p=0,05 por acta; bajo independencia, X~Bin(2000;0,05), E(X)=100, Var(X)=95 y DE=9,75. El valor observado 106 no tiene por qué coincidir con 100, que es la expectativa al repetir.

## Cálculos descriptivos

Participación = emitidos/habilitados × 100. Si 160 de 200 personas votaron, participación = 80 %. Apoyo a candidatura = votos de candidatura/votos válidos × 100. Para agregar mesas se dividen los totales, nunca se promedian porcentajes sin ponderar.

Ejemplo didáctico de detección: participaciones ordenadas (%) 70, 72, 73, 74, 74, 75, 76, 95. Mediana = (74+74)/2=74. Desviaciones absolutas ordenadas = 0, 0, 1, 1, 2, 2, 4, 21; para estos datos MAD=(1+2)/2=1,5. Entonces z=(95−74)/(1,4826×1,5)=9,44. Si una distribución de referencia tiene mediana 74 y MAD=2, z=7,08. Ambos ejemplos superan 3. No son datos de una mesa real. El uso de mediana/MAD reduce el efecto de extremos frente a media/desviación estándar. Se comparan primero municipios (mínimo 8 actas) y se recurre a grupos de respaldo.

## Matriz de confusión: semilla 42, umbral 3,0

| Etiqueta del simulador | Alerta | Sin alerta | Total |
|---|---:|---:|---:|
| Alterada | 101 (VP) | 5 (FN) | 106 |
| Sin alteración | 53 (FP) | 1.841 (VN) | 1.894 |
| Total | 154 | 1.846 | 2.000 |

| Métrica | Fórmula y cálculo | Resultado | Meta |
|---|---|---:|---|
| Sensibilidad/recall | 101 / 106 × 100 | 95,3 % | ≥80 %: cumple |
| Tasa FP | 53 / 1.894 × 100 | 2,8 % | ≤10 %: cumple |
| Precisión | 101 / 154 × 100 | 65,6 % | informativa |
| Exactitud | (101 + 1.841) / 2.000 × 100 | 97,1 % | informativa |
| F1 | 2×101/(2×101+53+5) ×100 | 77,7 % | informativa |

Interpretación: el 95,3 % se refiere a alteraciones simuladas conocidas, no a todas las alertas. La precisión es 65,6 % porque 53 de las 154 alertas son falsos positivos en ese experimento. La exactitud sola puede ser engañosa ante clases desbalanceadas. Revisar 154 (7,7 % del total) en lugar de 2.000 puede priorizar recursos, pero deja 5 alteraciones simuladas sin alerta.

## Sensibilidad al umbral (misma corrida)

| z | Alertas | Recall | Tasa FP | Precisión |
|---:|---:|---:|---:|---:|
| 2,0 | 505 | 100,0 % | 21,1 % | 21,0 % |
| 2,5 | 254 | 99,1 % | 7,9 % | 41,3 % |
| 3,0 | 154 | 95,3 % | 2,8 % | 65,6 % |
| 3,5 | 108 | 81,1 % | 1,2 % | 79,6 % |
| 4,0 | 91 | 78,3 % | 0,4 % | 91,2 % |

![Umbral y métricas](../estadistica-umbral.svg)

3,0 cumple las dos metas y prioriza recall frente a 3,5. 2,0 incumple la tasa FP y 4,0 incumple recall. Este barrido es calibración interna sobre la misma semilla; no es validación independiente.

## Incertidumbre y supuestos

Como ejercicio adicional calculado a partir de la matriz, un intervalo Wilson aproximado al 95 % para 101/106 es 89,4–98,0 %; presupone ensayos Bernoulli suficientemente independientes. Las mesas comparten parámetros por municipio y el detector fue evaluado en el mismo escenario simulado, por lo que este cálculo ilustrativo no es garantía de cobertura para elecciones reales ni parte del reporte generado. La representatividad externa requiere nuevos datasets/semillas, análisis por tipo de alteración y pruebas con datos autorizados. MAD=0 retorna cero, grupos pequeños y heterogéneos pueden enmascarar casos y probar múltiples candidaturas eleva oportunidades de falsas alertas.

## Contexto electoral oficial

El proyecto documenta fuentes institucionales de Bolivia (Cochabamba 2021), Chile (2021) y México (2024). Los totales agregados son descriptivos, no actas por mesa comparables con el simulador. En Cochabamba, 1.165.226 emitidos / 1.352.936 habilitados ≈86,13 %; el cálculo no constituye una prueba del detector. Ver [fuentes y definiciones](../12-observaciones-docente-y-datos-electorales.md).

## Prueba funcional con resultados reales

La segunda vuelta presidencial boliviana de 2025 incorpora un conjunto público de 35.253 mesas y un subconjunto de Sacaba de 668 mesas. La prueba verifica importación, cómputo, integridad posterior a la importación, persistencia SQLite y exportación; no estima sensibilidad/especificidad por ausencia de etiquetas independientes. [Datos, fuente y ejecución](Prueba_Eleccion_Real_2025.md).

## Evidencia y reproducibilidad

Ejecutar `dotnet run --project src/AuditaActas.Evidencia` desde raíz. [CI 10/12/2026](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116) confirma 56 pruebas, compilación sin advertencias ni errores y generación exitosa del reporte. Consultar [fórmulas explicadas](../13-refuerzo-probabilidad-estadistica.md), [pruebas](../06-pruebas.md) y [evidencia original](../evidencias/).

**Conclusión:** se alcanzan las metas del escenario estándar. El sistema ofrece indicios para revisión humana; ninguna alerta ni métrica obtenida con datos sintéticos permite declarar fraude en un proceso real.
