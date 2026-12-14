# Informe de aportes individuales

**Proyecto:** Actas Bajo Lupa (AuditaActas)  
**Estudiante:** Nelson Alejandro Zapata Jiménez  
**Cuenta GitHub:** `zapatanelsonzapata03-design`  
**Materia:** Probabilidad y Estadística, Ingeniería en Sistemas, UNIFRANZ Cochabamba  
**Hito:** 5 – Final Product Release  
**Fecha:** diciembre de 2026

## 1. Participación y responsabilidad

Según mi ensayo individual y el plan de trabajo, me encargué del generador de actas, la estadística robusta, la auditoría y la evaluación del detector (RF1, RF5 y RF7). El objetivo de mi participación es que el sistema pueda reproducir escenarios y comparar alertas con etiquetas conocidas de alteración simulada.

## 2. Probabilidad aplicada a la simulación

El generador usa una distribución aproximadamente normal de participación con media 0,80 y desviación estándar 0,06; acota al intervalo [0,40; 0,98] y redondea los emitidos. Los votos válidos se asignan con probabilidades por candidatura que suman uno y varían por municipio; condicionado al total válido y los pesos, los conteos siguen un modelo multinomial. Cada mesa recibe una alteración simulada con probabilidad 0,05. Bajo el modelo binomial X ~ Bin(2.000; 0,05), E(X)=100, Var(X)=95 y desviación estándar=√95 ≈ 9,75. La ejecución con semilla 42 obtuvo 106, una realización compatible con la variabilidad del modelo.

## 3. Método robusto

Para una mesa con 180 emitidos de 220 habilitados, P = 180/220 × 100 = 81,82 %. El apoyo se calcula respecto a válidos. Se compara por municipio, luego departamento y finalmente conjunto nacional si no hay al menos ocho actas. La mediana y MAD resisten valores extremos. z=(x−mediana)/(1,4826×MAD). Con mediana 74 %, MAD de 2 puntos porcentuales y una participación de 95 %, z≈7,08, que supera el umbral 3,0. Si MAD=0 el código devuelve cero; puede omitir atípicos y requiere mejora.

## 4. Validación e interpretación

Con 2.000 actas, 106 alteradas y 154 alertas: VP=101, FP=53, FN=5, VN=1.841. Recall=101/106=95,3 %; precisión=101/154=65,6 %; tasa FP=53/1.894=2,8 %; exactitud=(101+1.841)/2.000=97,1 %. Al umbral 3,5 las alertas bajan a 108 y la sensibilidad a 81,1 %, mientras la tasa FP es 1,2 %. El umbral 3,0 equilibra la detección y la carga de revisión según las metas establecidas. La alerta no prueba fraude, y el simulador no sustituye una validación externa.

## Evidencias directas en GitHub

- [19/11: preparación del proyecto para publicación (integración)](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/fb937d410081f1f5c98a083d03b95600e49fdcd6)
- [19/11: actualización integral del proyecto e integración de CI](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/081b93e59e267ecf599a8d95780a9bc78c471338)
- [21/11: correcciones y evidencia de validación de UI](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/6263fe5be627b047ff77591eeb949a70e3b42149)
- [21/11: notas de validación de Windows](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/42c073eb9267ad34ec75c40dac17512c9ac58a40)
- [PR #2, proyecto corregido y evidencia](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/pull/2)
- [src/AuditaActas.Aplicacion/GeneradorService.cs](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.Aplicacion/GeneradorService.cs)
- [src/AuditaActas.Aplicacion/Estadistica.cs](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.Aplicacion/Estadistica.cs)
- [src/AuditaActas.Aplicacion/AuditoriaService.cs](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.Aplicacion/AuditoriaService.cs)
- [src/AuditaActas.Aplicacion/EvaluacionService.cs](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.Aplicacion/EvaluacionService.cs)
- [docs/evidencias/reporte-verificacion.md](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/docs/evidencias/reporte-verificacion.md)

## Conclusión

Aprendí a distinguir un resultado estadísticamente inusual de una irregularidad comprobada. Evaluar sensibilidad y falsos positivos ayuda a priorizar revisión, manteniendo las limitaciones del escenario simulado.

**Alcance de la evidencia:** el plan asigna responsabilidades y los commits demuestran cambios registrados; la integración fue grupal. Este informe documenta esas fuentes, no atribuye como exclusivos los archivos incorporados colectivamente. El integrante debe revisar que refleja su participación antes de entregar individualmente.

Repositorio: [actas-bajo-lupa](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa) · [Plan de trabajo](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/docs/04-plan-gantt.md) · [Validación automatizada](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116).
