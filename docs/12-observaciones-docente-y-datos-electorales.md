# Seguimiento del visto bueno docente y plan de análisis electoral

**Proyecto:** AuditaActas · **Repositorio:** actas-bajo-lupa  
**Fecha de registro documental:** 6 de diciembre de 2026  
**Estado:** plan de investigación y registro de observaciones; no es acta firmada ni evidencia de validación externa.

## 1. Retroalimentación del docente

Según lo informado por un integrante del equipo, el **jueves 26 de noviembre de 2026** el docente expresó en persona que el proyecto le parecía **interesante** y le dio un **visto bueno verbal con observaciones**. El equipo deberá confirmar la fecha exacta y quiénes estuvieron presentes.

Observaciones comunicadas:

1. Investigar datos electorales de **otras elecciones de otros países** y/o **elecciones departamentales bolivianas**.
2. **Analizar resultados electorales** y usarlos para complementar el proyecto, no solamente incluir enlaces.
3. Reorganizar el **README.md** para que la explicación del proyecto aparezca a primera vista.

**Alcance:** retroalimentación académica favorable, pero con mejoras pendientes. No equivale automáticamente a aprobación final, ratificación escrita ni confirmación de que el sistema actual fue validado con datos reales.

## 2. Objetivo de la ampliación

Construir un **análisis documental y estadístico de elecciones reales** usando resultados públicos oficiales, para explicar qué variables y controles serían relevantes en una futura validación externa de AuditaActas.

Esta ampliación **no reemplaza** las pruebas actuales del software: sus métricas se basan en actas simuladas con alteraciones etiquetadas por el generador. Tampoco demuestra fraude ni permite atribuir intenciones.

## 3. Primera fase: elecciones subnacionales de Bolivia (2021)

El **Órgano Electoral Plurinacional (OEP)** dispone de una página específica del proceso de **Elección de Autoridades Políticas Departamentales, Regionales y Municipales de 2021**, celebrado el 7 de marzo de 2021, con materiales y resultados oficiales.

- [OEP — Elecciones subnacionales 2021](https://web.oep.org.bo/elecciones-subnacionales-2021/)
- [OEP — Publicación consolidada de resultados 2021 (PDF)](https://web.oep.org.bo/wp-content/uploads/2021/05/Separata_Resultados_EDRM_2021.pdf)

**Caso inicial:** Cochabamba; después se ampliará a La Paz, Santa Cruz, Chuquisaca, Oruro, Potosí, Tarija, Beni y Pando.

### Campos que deben extraerse de una tabla oficial

| Campo | Uso |
|---|---|
| Proceso y fecha | Identificar exactamente la elección |
| Departamento y municipio | Ubicar el resultado |
| Cargo elegido | Evitar mezclar gobernador, alcalde, asambleístas o concejales |
| Primera o segunda vuelta | Comparar etapas equivalentes |
| Personas habilitadas | Denominador de participación |
| Participantes / votos emitidos | Medir participación, según definición oficial |
| Votos válidos, blancos y nulos | Describir composición del resultado |
| Votos por candidatura u organización | Describir resultados electorales |
| Actas o mesas computadas | Evaluar cobertura del cómputo, si se publica |
| Institución, URL, página y fecha de consulta | Permitir verificar cada cifra |

### Tabla de extracción — no completar sin verificación

| Departamento | Tipo de elección y vuelta | Habilitados | Participantes | Válidos | Blancos | Nulos | Fuente y página |
|---|---|---:|---:|---:|---:|---:|---|
| Cochabamba | Pendiente de precisar | — | — | — | — | — | OEP |
| La Paz | Pendiente | — | — | — | — | — | OEP |
| Santa Cruz | Pendiente | — | — | — | — | — | OEP |
| Chuquisaca | Pendiente | — | — | — | — | — | OEP |
| Oruro | Pendiente | — | — | — | — | — | OEP |
| Potosí | Pendiente | — | — | — | — | — | OEP |
| Tarija | Pendiente | — | — | — | — | — | OEP |
| Beni | Pendiente | — | — | — | — | — | OEP |
| Pando | Pendiente | — | — | — | — | — | OEP |

Se deben leer las cifras del cuadro oficial y aclarar el tipo de elección, **sin inferir que todos los cargos o vueltas representan el mismo universo**.

## 4. Segunda fase: comparación internacional

- [International IDEA — Base de datos de participación electoral](https://www.idea.int/es/data-tools/data/base-de-datos-de-participacion-electoral)

Esta base se centra en **elecciones nacionales y al Parlamento Europeo**, no en elecciones departamentales. Puede utilizarse para comparar participación y abstención, pero para resultados por partido o candidato se consultará además el **organismo electoral oficial** del país seleccionado.

| País | Proceso y año | Tipo de elección | Habilitados | Participantes | Fuente oficial | Observaciones de comparabilidad |
|---|---|---|---:|---:|---|---|
| Por seleccionar | — | — | — | — | — | — |
| Por seleccionar | — | — | — | — | — | — |

**Regla fundamental:** no comparar porcentajes de gobernador en Bolivia con resultados presidenciales de otro país como si midieran exactamente lo mismo. Anotar si el voto es obligatorio, qué población se usa como denominador, qué vuelta se estudia y cuáles son las definiciones oficiales.

## 5. Análisis estadístico esperado

### Fórmulas

- **Participación:** (participantes / personas habilitadas) × 100.
- **Abstención:** [(habilitados − participantes) / habilitados] × 100.
- **Votos válidos:** (votos válidos / votos emitidos) × 100.
- **Votos blancos:** (votos blancos / votos emitidos) × 100.
- **Votos nulos:** (votos nulos / votos emitidos) × 100.
- **Diferencia entre porcentajes:** porcentaje A − porcentaje B, en **puntos porcentuales**.

### Controles

- Verificar que las sumas coincidan con los totales según el diseño de cada publicación.
- Explicar el denominador de cada porcentaje.
- No completar datos faltantes con estimaciones.
- Separar el análisis descriptivo de cualquier hipótesis de anomalía.
- Evitar interpretar una desviación aislada como irregularidad o fraude.

### Resultados a presentar

1. Tabla de datos originales con enlaces verificables.
2. Cálculos desarrollados de participación y abstención.
3. Gráfico de barras por departamento, cuando las series sean comparables.
4. Gráfico de proporciones de votos válidos, blancos y nulos.
5. Comparación internacional contextualizada.
6. Interpretación neutral y limitaciones metodológicas.

## 6. Relación con las capacidades de AuditaActas

| Capacidad del software | Conexión con la investigación | Límite actual |
|---|---|---|
| Registro/CSV | Analizar formatos de datos electorales públicos y sus campos | No consta una importación oficial compatible y probada |
| Cómputo geográfico | Comprender distintos niveles de resultados electorales | El análisis de fuentes no es ejecución del sistema |
| Estadística robusta | Considerar qué distribuciones requieren controles de calidad antes de señalar valores atípicos | Un valor atípico no prueba manipulación |
| Integridad por hash | Explicar la necesidad de trazabilidad al registrar y conservar datos | El hash local no autentica el origen del resultado oficial |
| Evaluación del detector | Diseñar un futuro protocolo de validación externa, si se autoriza | Las métricas existentes proceden de simulaciones |

## 7. Tareas pendientes

- [ ] Confirmar fecha, asistentes y todas las observaciones del docente.
- [x] Reorganizar el README para resumir el proyecto y sus límites desde el inicio.
- [x] Identificar fuentes institucionales iniciales para Bolivia y comparación internacional.
- [ ] Extraer y verificar cuadros departamentales oficiales de la elección seleccionada.
- [ ] Elegir procesos de dos países y sus respectivas fuentes electorales oficiales.
- [ ] Calcular indicadores, revisar totales y construir gráficos.
- [ ] Redactar conclusiones descriptivas y limitaciones.
- [ ] Mostrar al docente la investigación y confirmar si espera además una prueba técnica con datos oficiales.
- [ ] Si se solicita ampliar el software, preparar primero un protocolo de normalización, pruebas y manejo responsable de datos públicos.

## 8. Referencias

- Órgano Electoral Plurinacional (Bolivia). *Elección de Autoridades Políticas Departamentales, Regionales y Municipales 2021*. https://web.oep.org.bo/elecciones-subnacionales-2021/
- Órgano Electoral Plurinacional (Bolivia). *Publicación de resultados — Elecciones Subnacionales 2021*. https://web.oep.org.bo/wp-content/uploads/2021/05/Separata_Resultados_EDRM_2021.pdf
- International IDEA. *Base de datos de participación electoral*. https://www.idea.int/es/data-tools/data/base-de-datos-de-participacion-electoral

---

**Nota de alcance:** este documento es un plan documentado; hasta completar y verificar las tablas no se debe decir que se ha realizado una evaluación del detector con datos electorales reales.

---

## 6. Ampliación verificada de evidencia oficial para la pregunta 3 (10 de diciembre de 2026)

**Propósito y procedencia:** esta sección amplía la *pregunta 3 del cuestionario de 52 preguntas* con tres fuentes primarias institucionales. Las cifras electorales se citan con su proceso y momento de publicación; los resultados numéricos señalados como «cálculo» se obtienen mediante operaciones aritméticas sobre esas cifras. **No se ha alimentado el detector de AuditaActas con estas elecciones.**

### 6.1 Datos electorales documentados

| País y proceso | Tipo, fecha de elección y alcance | Información institucional | Cálculo o indicador | Fuente |
|---|---|---|---|---|
| Bolivia, Cochabamba 2021 | Elección subnacional, 7 de marzo de 2021; resumen departamental del proceso | 1.352.936 habilitados; 6.481 mesas; 1.061.981 votos válidos; 58.513 blancos; 44.732 nulos | Emitidos reconstruidos = 1.165.226; participación = 86,13 %; abstención ≈ 13,87 % | [OEP / Fuente Directa (26/04/2021)](https://fuentedirecta.oep.org.bo/noticia/cochabamba-cierra-proceso-electoral-con-mas-de-700-nuevas-autoridades-y-una-participacion-del-86/) |
| Chile, segunda vuelta presidencial 2021 | Elección presidencial, 19 de diciembre de 2021; total nacional informado en archivo institucional | 8.364.481 votos emitidos | No se calcula tasa aquí sin integrar y cotejar el padrón correspondiente en una misma tabla oficial | [SERVEL, archivo histórico](https://archivo.servel.cl/index.php/informationobject/browse?collection=5120&media=print&sort=referenceCode&sortDir=desc&subjects=3675&topLod=0) |
| México, presidencial 2024 | Elección presidencial, 2 de junio de 2024; cómputos distritales comunicados el 9 de junio | 60.115.184 votos cuantificados; participación publicada 61,04 % de lista nominal | Abstención complementaria ≈ 38,96 % a partir del porcentaje publicado | [INE (09/06/2024)](https://central-estatico.ine.mx/2024/06/09/informa-ine-que-se-computaron-60-millones-115-mil-184-votos-en-la-eleccion-presidencial/) |

**Aclaración boliviana:** las tres cifras de votos se citan tal como las desglosa la nota institucional de cierre del proceso. El total reconstruido debe etiquetarse como *suma aritmética de categorías publicadas*; si se usa para una comparación más fina por cargo o papeleta, se debe obtener antes la tabla consolidada específica correspondiente. La publicación habla de varias autoridades y cargos electos, no de una sola candidatura.

### 6.2 Operaciones reproducibles

Para la fuente OEP de Cochabamba 2021:

```text
Emitidos reconstruidos = válidos + blancos + nulos
                      = 1.061.981 + 58.513 + 44.732
                      = 1.165.226

Participación = (1.165.226 / 1.352.936) × 100
              ≈ 86,13 %

Abstención = (1.352.936 - 1.165.226) / 1.352.936 × 100
           ≈ 13,87 %
```

Para México 2024, usando el **porcentaje oficial redondeado**, no un denominador reconstruido:

```text
Abstención complementaria (%) = 100 - participación publicada (%)
                              = 100 - 61,04 = 38,96 %
```

### 6.3 Interpretación de relevancia para AuditaActas

- Las cifras de 6.481 mesas en Cochabamba, 8.364.481 votos en Chile y 60.115.184 votos en México ejemplifican la **escala** de los registros y la conveniencia de validación, trazabilidad y recuentos verificables. No miden por sí mismas la incidencia de errores ni la necesidad cuantificada de un algoritmo particular.
- Las sumas de válidos, blancos y nulos y las tasas de participación son operaciones descriptivas que permiten diseñar **controles de consistencia**; no permiten identificar intenciones ni demostrar alteraciones.
- Las tres elecciones son de **años, niveles territoriales, reglas y denominadores diferentes**. No deben utilizarse para elaborar una clasificación de países o sacar conclusiones causales de sus tasas.
- El sistema académico **solo ha sido evaluado con datos sintéticos**. Una validación externa requeriría actas desagregadas autorizadas, normalización de variables y un protocolo independiente de revisión humana de las alertas.

### 6.4 Evidencia todavía pendiente

1. Obtener documentos oficiales desagregados **por mesa, cargo y vuelta** cuando legal y técnicamente proceda, y registrar una definición homogénea de la participación.
2. Verificar la tabla consolidada para cada cargo de Cochabamba 2021 antes de usar los totales para inferencias más específicas.
3. Repetir las pruebas del programa con datos de prueba independientes y registrar qué controles detectan inconsistencias, sin etiquetar casos reales como fraude.
4. Documentar la revisión del docente o un evaluador externo; el análisis documental no equivale a aprobación final.
