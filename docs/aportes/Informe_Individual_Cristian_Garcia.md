# Informe de aportes individuales

**Proyecto:** Actas Bajo Lupa (AuditaActas)  
**Estudiante:** Cristián García Bustamante  
**Cuenta GitHub:** `estcristian-creator`  
**Materia:** Probabilidad y Estadística, Ingeniería en Sistemas, UNIFRANZ Cochabamba  
**Hito:** 5 – Final Product Release  
**Fecha:** diciembre de 2026

## 1. Participación y responsabilidad

Mi responsabilidad asignada fue la interfaz, reportes y pruebas de calidad (RF6, RF8 en UI). Los commits de mi cuenta muestran trabajo adicional en autenticación, permisos, documentación de estadística y el modelo separado de resultados históricos. Mi contribución conecta la lógica estadística con una interfaz donde las personas pueden examinar resultados y exportar evidencia.

## 2. Interfaz, seguridad y reportes

La interfaz WinForms permite generar, importar, registrar y consultar actas, verificar integridad, auditar y exportar CSV. Añadí el inicio de sesión obligatorio, el alta inicial del administrador, creación de usuarios, cambio de contraseña y roles vinculados a la sesión. Las claves se protegen con PBKDF2-HMAC-SHA256, sal individual y 600.000 iteraciones; el bloqueo temporal mitiga intentos fallidos. No se almacenan contraseñas en claro ni se comparte la base local. Los permisos limitan auditoría/exportación a Auditor y Administrador, y la bitácora al Administrador. Es protección de un prototipo local, no una garantía ante control del equipo.

## 3. Estadística aplicada a la interfaz

Los datos y alertas deben ser interpretables: participación = emitidos/habilitados × 100. Un z robusto compara la proporción con la mediana y el MAD del grupo. Si mediana=74 %, MAD=2 puntos y x=95 %, z≈7,08. La pantalla de evaluación muestra VP=101, FP=53, FN=5, VN=1.841 en 2.000 mesas. Recall=101/(101+5)=95,3 %, precisión=101/(101+53)=65,6 %, y tasa de falsos positivos=53/(53+1.841)=2,8 %. La aplicación muestra los indicadores para que el auditor sepa qué revisar; no demuestra fraude.

## 4. Datos oficiales, investigación y calidad

Documenté el ejemplo de Cochabamba 2021 y complementé Bolivia, Chile y México con fuentes institucionales identificadas. El modelo ResultadosHistoricos conserva agregados por proceso por separado, porque los totales nacionales no son actas de mesa y no permiten probar el detector. Elaboré refuerzo de probabilidad/estadística, gráficos y pruebas de autenticación. La ejecución de CI del 10/12 aprobó 56 pruebas y el reporte de verificación. La bitácora y los permisos refuerzan la trazabilidad, pero no convierten el prototipo en un sistema oficial.

## Evidencias directas en GitHub

- [06/12: formulario de login y configuración inicial](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/24758f67547d941bb5b013cd8fadeb04fdea01f5)
- [06/12: PBKDF2 y sal individual](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/90f757c408243ec00f5d95689ad8e68183bff4e5)
- [06/12: almacenamiento protegido y bloqueo](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/de092e257ca7472a24f2c9f1b858b1f36d2125a0)
- [06/12: roles vinculados a sesión](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/f7e0d379e33e7017d67ab4f7d00bd24a6216686d)
- [06/12: pruebas de autenticación y contraseñas](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/04bcd6c1f7edbc001a1262c6190229bc29c3dc42)
- [06/12: demostración matemática y evaluación estadística](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/b35166e3aac87ea5fa7fb7facc0701b4d09d6672)
- [10/12: comparación oficial Bolivia, Chile y México](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/e95832c4702ff6fec352fdb89416c513740446ae)
- [10/12: modelo de resultados oficiales separado](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/commit/fa0e0dbe0da8530503ea05c154b82238335fb070)
- [src/AuditaActas.UI/FormPrincipal.cs](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/src/AuditaActas.UI/FormPrincipal.cs)
- [docs/13-refuerzo-probabilidad-estadistica.md](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/docs/13-refuerzo-probabilidad-estadistica.md)

## Conclusión

Mi aporte permitió usar el sistema de manera organizada y con acceso por roles, mostrar las métricas de forma comprensible y ampliar la documentación de las fuentes y los límites. La estadística ayuda a fundamentar decisiones, siempre sujetas a revisión humana.

**Alcance de la evidencia:** el plan asigna responsabilidades y los commits demuestran cambios registrados; la integración fue grupal. Este informe documenta esas fuentes, no atribuye como exclusivos los archivos incorporados colectivamente. El integrante debe revisar que refleja su participación antes de entregar individualmente.

Repositorio: [actas-bajo-lupa](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa) · [Plan de trabajo](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/blob/e88088d6538ed3beb35720f9bf495e6d8bb43389/docs/04-plan-gantt.md) · [Validación automatizada](https://github.com/zapatanelsonzapata03-design/actas-bajo-lupa/actions/runs/48623412116).
