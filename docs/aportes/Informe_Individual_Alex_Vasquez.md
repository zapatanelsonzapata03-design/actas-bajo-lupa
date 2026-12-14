# Informe de aportes individuales

**Proyecto:** Actas Bajo Lupa (AuditaActas)  
**Estudiante:** Alex Cristhian Vásquez Pérez  
**Cuenta GitHub:** `estalexcristhianvasquezpe-debug`  
**Materia:** Probabilidad y Estadística, Ingeniería en Sistemas, UNIFRANZ Cochabamba  
**Hito:** 5 – Final Product Release  
**Fecha:** diciembre de 2026

## 1. Participación y responsabilidad

Mi responsabilidad asignada en el equipo fue la coordinación, la arquitectura e integración del sistema, la persistencia y la cadena de hashes (RF2–RF4). En GitHub constan mis aportes directos al README y a la guía de fórmulas; los módulos de arquitectura y persistencia son entregables del plan grupal, no commits exclusivamente de mi cuenta.

## 2. Componentes y funcionalidades

El flujo que debo defender comienza con el registro manual o importación CSV. La validación exige que emitidos no superen habilitados, que las categorías cuadren y que no se repitan claves de mesa. El almacenamiento SQLite mantiene las actas en orden; el cómputo agrega por recinto, municipio, departamento y nivel nacional. La cadena SHA-256 vincula cada acta con el hash anterior. Si se modifica un dato almacenado y no se recalculan las huellas, la verificación identifica el primer desacuerdo. La cadena no autentica el origen oficial ni impide una reescritura completa de la base.

## 3. Fundamentos probabilísticos y estadísticos

El cómputo calcula participación como emitidos/habilitados × 100. Ejemplo: una mesa con 160 votos de 200 habilitados tiene 80 %; otra con 90 de 100 tiene 90 %. El total conjunto es (160+90)/(200+100) × 100 = 83,33 %, no 85 %, porque las mesas tienen tamaños distintos. El denominador y la consistencia de las categorías son esenciales. La proporción de votos por candidato usa el total de válidos. Para explicar la interpretación del detector, la precisión es 101/154 = 65,6 %, mientras que la sensibilidad es 101/106 = 95,3 %. Con baja prevalencia de alteraciones, 53 falsos positivos pueden representar una parte importante de las alertas aunque la tasa sobre las 1.894 actas limpias sea 2,8 %.

## 4. Calidad, integración y límites

Mi trabajo documental incluye explicar cómo se interpretan métricas, describir reportes, precisar el entorno .NET y plantear un anclaje externo del hash como mejora futura. La última ejecución documentada aprobó 56 pruebas, sin errores ni advertencias. La validación del detector es interna para datos sintéticos; la prueba en un proceso electoral real sigue fuera del alcance.

## Evidencias directas en GitHub

- [21/11: explicación de precisión y tasa base en README](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/a97c3399014f11e0148c72864d40c18a2d9d64ce)
- [21/11: descripción de reportes](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/7977a81395857c8876ea1a027097b12625ec5221)
- [21/11: mejora futura de integridad mediante anclaje externo](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/cbd63cdbbf3eb465035e7059b7cfcb6b2964b627)
- [21/11: actualización de entorno y supuestos](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/8d817d1d0d831986e159e4136c18aa8df46b9a4f)
- [03/12: identificación de la materia](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/72e7e75a3353679e7dc978ce7cdc768e1a2a2edd)
- [10/12: edición del encabezado de la guía de fórmulas](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/e88088d6538ed3beb35720f9bf495e6d8bb43389)
- [Módulo de persistencia (entregable del rol)](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.Infraestructura/ActaRepositorio.cs)
- [Cadena de hash (entregable del rol)](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.Aplicacion/CadenaHashService.cs)
- [Cómputo por niveles (entregable del rol)](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.Aplicacion/ComputoService.cs)

## Conclusión

El valor de mi participación es que el análisis estadístico tenga datos coherentes y trazables. La agregación correcta y la integridad son condiciones previas para interpretar alertas responsablemente.

**Alcance de la evidencia:** el plan asigna responsabilidades y los commits demuestran cambios registrados; la integración fue grupal. Este informe documenta esas fuentes, no atribuye como exclusivos los archivos incorporados colectivamente. El integrante debe revisar que refleja su participación antes de entregar individualmente.

Repositorio: [actas-bajo-lupa](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa) · [Plan de trabajo](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/docs/04-plan-gantt.md) · [Validación automatizada](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116).
