# Refuerzo de Probabilidad y Estadística para la defensa final de AuditaActas

**Preparado:** 6 de diciembre de 2026  
**Objetivo:** mostrar con fórmulas, ejemplos manuales y evidencia reproducible qué aporta la materia al proyecto.  
**Datos:** distinguir siempre **ejemplos didácticos**, **actas simuladas del sistema** y **resultados electorales oficiales agregados**.

## 1. Resumen para explicar al ingeniero

AuditaActas utiliza Probabilidad y Estadística en cuatro momentos:

1. **Modelación probabilística:** genera actas sintéticas con participación variable, preferencias por candidato y alteraciones introducidas con probabilidad configurable.
2. **Estadística descriptiva:** calcula participación, proporciones de votos y totales por distintas divisiones territoriales.
3. **Estadística robusta:** obtiene mediana y desviación absoluta mediana (MAD), construye un z-score robusto y señala actas con participación o proporción de apoyo extraordinariamente alejadas del grupo de comparación.
4. **Evaluación del detector:** utiliza una matriz de confusión para calcular sensibilidad (*recall*), precisión, falsos positivos, exactitud y F1; compara umbrales y escenarios simulados.

**Mensaje central:** el algoritmo señala **observaciones atípicas para revisión humana**; un z-score elevado no demuestra manipulación ni fraude.

## 2. Dónde aparece en el código

| Tema | Archivo implementado | Evidencia |
|---|---|---|
| Aleatoriedad y distribuciones | [GeneradorService.cs](../src/AuditaActas.Aplicacion/GeneradorService.cs) | Pruebas de reproducibilidad, datos simulados |
| Mediana y MAD | [Estadistica.cs](../src/AuditaActas.Aplicacion/Estadistica.cs) | EstadisticaTests |
| Z-score y umbral | [AuditoriaService.cs](../src/AuditaActas.Aplicacion/AuditoriaService.cs) | AuditoriaTests |
| Métricas y matriz de confusión | [EvaluacionService.cs](../src/AuditaActas.Aplicacion/EvaluacionService.cs) | EvaluacionTests |
| Resultados reproducibles | [Reporte de verificación](evidencias/reporte-verificacion.md) | Dataset estándar y barrido de umbrales |

## 3. Probabilidad aplicada a la simulación

El generador usa un número pseudoaleatorio inicializado con **semilla**. Mantener la misma semilla y configuración permite repetir el experimento.

### 3.1 Participación de cada mesa

Para generar la participación de una mesa, el código utiliza una variable aproximadamente normal con:

- Media configurable: **0,80**, es decir, 80 %.
- Desviación estándar configurada en el generador: **0,06**, equivalente a 6 puntos porcentuales.
- Acotación por el software al rango 0,40–0,98; por ello, la distribución final es una **normal transformada y acotada**, no una normal pura.

Formalmente, antes de acotar:

```text
P ~ N(0,80; 0,06²)
P_final = limitar(P, 0,40, 0,98)
Emitidos = redondear(Habilitados × P_final)
```

Los votos por candidatura se asignan de forma aleatoria con probabilidades que varían por municipio y se normalizan para sumar 1.

### 3.2 Probabilidad de alteración simulada

Cada acta se etiqueta para una alteración sintética con una prueba aleatoria de probabilidad `p` (por defecto 0,05). Para `n=2.000` actas:

```text
E(X) = n p = 2.000 × 0,05 = 100 actas
Var(X) = n p (1-p) = 95
Desviación estándar = sqrt(95) ≈ 9,75 actas
```

La expectativa de 100 **no** obliga a que el resultado sea exactamente 100. En la semilla 42, el reporte registró **106 actas alteradas en la simulación** (5,3 %).

**Pregunta probable:** «¿Por qué se usa una semilla?» — Para lograr reproducibilidad y permitir que el profesor obtenga resultados comparables al ejecutar el sistema otra vez.

## 4. Estadística descriptiva: ejemplo con participación

La tasa de participación de una mesa es:

```text
Participación (%) = (Emitidos / Habilitados) × 100
```

**Ejemplo didáctico, no real:** 180 votos emitidos entre 220 habilitados:

```text
Participación = (180 / 220) × 100 = 81,82 %
Abstención = (220 - 180) / 220 × 100 = 18,18 %
```

La proporción de apoyo para una candidatura se calcula con votos **válidos**:

```text
Apoyo a candidato A = votos válidos de A / total de votos válidos
```

No se debe dividir por habilitados cuando se desea medir **proporción de apoyo entre votos válidos**.

## 5. Ejercicio manual completo: mediana, MAD y z-score robusto

Este es un conjunto **didáctico** de diez mesas para enseñar el cálculo. No corresponde a la evidencia de los 2.000 registros del programa.

```text
Participación (%) = [70, 71, 72, 73, 74, 74, 75, 76, 77, 95]
```

### Paso 1: mediana

Los diez valores están ordenados. Como `n=10` es par, la mediana es el promedio de los valores quinto y sexto:

```text
Mediana = (74 + 74) / 2 = 74 %
```

### Paso 2: desviaciones absolutas respecto a la mediana

| Participación | |x − 74| |
|---:|---:|
| 70 | 4 |
| 71 | 3 |
| 72 | 2 |
| 73 | 1 |
| 74 | 0 |
| 74 | 0 |
| 75 | 1 |
| 76 | 2 |
| 77 | 3 |
| 95 | 21 |

Ordenando las desviaciones: `[0, 0, 1, 1, 2, 2, 3, 3, 4, 21]`.

```text
MAD = mediana(desviaciones absolutas) = (2 + 2)/2 = 2
Escala robusta = 1,4826 × MAD = 2,9652
```

### Paso 3: z-score robusto de la mesa con 95 %

```text
z = (x − mediana) / (1,4826 × MAD)
z = (95 − 74) / 2,9652
z ≈ 7,08
```

Con un **umbral 3,0**, se señalaría esa mesa porque `|7,08| > 3`.

Para una mesa con participación 77 %:

```text
z = (77 − 74) / 2,9652 ≈ 1,01
```

La mesa de 77 % **no supera el umbral**. El valor de 95 % **sí es atípico** en este ejemplo; no se puede concluir una causa sin investigación adicional.

**Nota técnica:** el código devuelve z=0 para todo el grupo cuando `MAD=0`. Esta decisión evita división por cero, pero puede **ocultar valores extremos** cuando casi todos los datos son idénticos. Conviene declarar esta limitación y estudiarla como mejora.

## 6. Qué realiza exactamente el detector del proyecto

- Agrupa inicialmente por **municipio**; con grupos de menos de 8 actas recurre a **departamento** y luego a **nacional**.
- Calcula el z-score robusto de la **participación** y del **porcentaje de votos válidos de cada candidatura**.
- Toma el máximo valor absoluto de ambos indicadores como puntaje.
- Si alguno de los indicadores supera el umbral configurable (**3,0 por defecto**) incluye la mesa entre las que requieren revisión.
- El sistema describe el motivo: «Participación atípica» o «Apoyo atípico» con valor z.

**Limitación que conviene explicar:** el grupo de comparación debe ser apropiado en términos territoriales y de comportamiento. Municipios heterogéneos o grupos muy pequeños pueden producir alertas poco informativas. La comparación automática no sustituye un análisis de contexto.

## 7. Matriz de confusión y fórmulas de evaluación

La evaluación se efectúa **solo porque en los datos simulados sabemos cuáles registros fueron alterados**. En elecciones reales no existe una etiqueta automática equivalente.

En el [reporte reproducible del 19 de noviembre de 2026](evidencias/reporte-verificacion.md) se indica:

| Clasificación | Conteo |
|---|---:|
| VP: alteración simulada y alerta | 101 |
| FP: sin alteración simulada, pero con alerta | 53 |
| FN: alteración simulada sin alerta | 5 |
| VN: sin alteración simulada y sin alerta | 1.841 |
| **Total** | **2.000** |

Comprobación: `101 + 53 + 5 + 1.841 = 2.000`.

### Operaciones para explicar en la defensa

```text
Recall = VP / (VP + FN)
       = 101 / 106 ≈ 95,28 %

Precisión = VP / (VP + FP)
          = 101 / 154 ≈ 65,58 %

Tasa de falsos positivos = FP / (FP + VN)
                         = 53 / 1.894 ≈ 2,80 %

Exactitud = (VP + VN) / 2.000
          = 1.942 / 2.000 = 97,10 %

F1 = 2 VP / (2 VP + FP + FN)
   = 202 / 260 ≈ 77,69 %
```

### Por qué la precisión no es 95 %

El **recall** considera las 106 actas con alteración simulada, mientras que la **precisión** considera las 154 actas que recibieron alerta. Son denominadores distintos. Los 53 falsos positivos hacen que la precisión sea aproximadamente 65,6 %, aunque la sensibilidad es 95,3 %.

Esto es un punto importante de la defensa: **no utilizar la exactitud del 97,1 % como única demostración**, porque la mayoría de actas no tiene alteración simulada. Mostrar simultáneamente recall, precisión, tasa de falsos positivos y matriz.

## 8. Experimento: sensibilidad del detector frente al umbral

Estos resultados se extrajeron del **reporte del proyecto**, no de una elección real.

| Umbral z | Alertas | Recall | Tasa FP | Precisión |
|---:|---:|---:|---:|---:|
| 2,0 | 505 | 100,0 % | 21,1 % | 21,0 % |
| 2,5 | 254 | 99,1 % | 7,9 % | 41,3 % |
| 3,0 | 154 | 95,3 % | 2,8 % | 65,6 % |
| 3,5 | 108 | 81,1 % | 1,2 % | 79,6 % |
| 4,0 | 91 | 78,3 % | 0,4 % | 91,2 % |

![Comparación de sensibilidad y tasa de falsos positivos según umbral](estadistica-umbral.svg)

**Lectura:** al aumentar el umbral, suelen reducirse las alertas y los falsos positivos, pero también pueden quedar más alteraciones sintéticas sin detectar. El valor 3,0 cumple las metas declaradas del proyecto **en ese conjunto simulado**, no necesariamente en datos reales.

## 9. Estadística aplicada a una elección real (análisis documental)

Para responder a la observación del docente se seleccionó la **elección subnacional de Cochabamba, Bolivia, 2021**. En una nota de cierre, el **OEP / Fuente Directa (26/04/2021)** informa:

| Indicador oficial publicado | Valor |
|---|---:|
| Personas habilitadas | 1.352.936 |
| Participación ciudadana | 86,13 % |
| Votos válidos | 1.061.981 |
| Votos blancos | 58.513 |
| Votos nulos | 44.732 |

Fuente: [OEP / Fuente Directa — Cochabamba cierra proceso electoral (26/04/2021)](https://fuentedirecta.oep.org.bo/noticia/cochabamba-cierra-proceso-electoral-con-mas-de-700-nuevas-autoridades-y-una-participacion-del-86/).

**Cálculo descriptivo de comprobación:**

```text
Emitidos reconstruidos = 1.061.981 + 58.513 + 44.732
                        = 1.165.226 votos

Participación = (1.165.226 / 1.352.936) × 100
              ≈ 86,13 %

Abstención = (1.352.936 − 1.165.226) / 1.352.936 × 100
           ≈ 13,87 %

Porcentaje de votos válidos = 1.061.981 / 1.165.226 × 100
                            ≈ 91,14 %
```

![Composición de votos emitidos en Cochabamba 2021](cochabamba-2021-composicion.svg)

**Advertencias de fuente:** estos valores proceden de **una nota institucional agregada**, no de una importación de actas individuales. Otra nota del OEP del **14/03/2021** registra un intercambio de una unidad entre blancos y nulos (58.514 blancos y 44.731 nulos). Ambas desagregaciones suman el mismo total; para el informe final es preferible citar **una publicación consolidada, con cargo electoral y página exacta**, y anotar esta diferencia documental. El dato agregado **no permite calcular un z-score por mesa** ni evaluar el rendimiento del detector.

Fuentes:
- [OEP, publicación de cierre 26/04/2021](https://fuentedirecta.oep.org.bo/noticia/cochabamba-cierra-proceso-electoral-con-mas-de-700-nuevas-autoridades-y-una-participacion-del-86/)
- [TED/OEP, nota de cómputo 14/03/2021](https://fuentedirecta.oep.org.bo/noticia/el-ted-cochabamba-concluye-el-computo-de-actas-de-votacion-y-registra-86-de-participacion-ciudadana/)
- [OEP, portal de elecciones subnacionales 2021](https://web.oep.org.bo/elecciones-subnacionales-2021/)

### Siguiente ampliación de datos reales

1. Obtener de publicaciones oficiales de 2021 las mismas variables **por departamento**, cargo y vuelta. Calcular participación y abstención sin mezclar gobernadores y alcaldes.
2. Elegir dos elecciones nacionales extranjeras y verificar fuentes electorales primarias.
3. Comparar participación y abstención dejando claro el año, tipo de elección, obligatoriedad del voto y denominador.
4. Documentar datos originales, operaciones, gráficas y limitaciones.

[International IDEA](https://www.idea.int/es/data-tools/data/base-de-datos-de-participacion-electoral) ofrece una base comparativa de **elecciones nacionales**; no debe tratarse como base de elecciones subnacionales.

## 10. Validación y mejoras para defender ante el ingeniero

| Actividad | Estado verificado en el repositorio | Próxima evidencia |
|---|---|---|
| Simulación aleatoria reproducible | Implementada | Mostrar misma semilla y mismos resultados |
| Mediana / MAD / z robusto | Implementados | **Ejercicio manual de esta guía** y prueba `EstadisticaTests` |
| Matriz de confusión y métricas | Implementadas | Repetir la matriz y explicar los denominadores |
| Barrido de umbrales | Reportado | Mostrar tabla y gráfico de esta guía |
| Análisis oficial Cochabamba 2021 | **Ejemplo documental agregado** | Contrastar publicación consolidada y documentar el tipo exacto de elección |
| Comparación entre departamentos | Pendiente | Tabla homogénea con fuentes y gráficos |
| Comparación internacional | Pendiente | Dos fuentes nacionales verificadas y criterios metodológicos |
| Validación del detector con actas reales | No realizada | Diseñar protocolo independiente, sin etiquetar estadísticas atípicas como fraude |
| Intervalos de confianza | Referidos en el reporte ampliado; requieren justificación de supuestos | Explicar la incertidumbre y dependencia de la simulación |
| Prueba en equipo del docente | Pendiente | Capturas / constancia de ejecución |

**Limitaciones técnicas para mencionar:** el código retorna z=0 si MAD=0; los resultados dependen del generador de datos; se usa un único escenario estándar para las métricas principales; el archivo de actas reales a nivel mesa no forma parte de las pruebas actuales.

## 11. Guion oral de 90 segundos

> “Ingeniero, Probabilidad y Estadística es el núcleo de AuditaActas. Usamos números pseudoaleatorios y una distribución aproximadamente normal para construir actas de prueba reproducibles. Aplicamos estadística descriptiva para medir participación y proporciones de votos. Después calculamos mediana, MAD y z-score robusto para señalar mesas que se apartan del comportamiento de su grupo; el umbral inicial es 3,0.
>
> Para comprobar el método con datos simulados conocemos qué actas modificó el generador: con una matriz de confusión de 2.000 casos obtuvimos 101 verdaderos positivos, 53 falsos positivos, 5 falsos negativos y 1.841 verdaderos negativos. Esto corresponde a 95,3 % de sensibilidad y 2,8 % de falsos positivos.
>
> Estos resultados no demuestran fraude ni validan el modelo sobre elecciones reales. Atendiendo sus observaciones, agregamos un análisis descriptivo de información oficial de Cochabamba 2021 y estamos ampliando las comparaciones departamentales e internacionales”.

## 12. Tres preguntas que deberían dominar los integrantes

**¿Por qué mediana y MAD en vez de media y desviación estándar?** Porque la mediana y el MAD son menos sensibles a observaciones extremas y ayudan a evitar que esas observaciones modifiquen en exceso el propio criterio de comparación.

**¿Qué significa la alerta?** Que una variable supera un umbral estadístico respecto al grupo seleccionado. No determina causas ni permite concluir fraude.

**¿Por qué 95,3 % no equivale a éxito comprobado en elecciones reales?** Porque se midió con actas generadas y etiquetadas por el mismo simulador. La validez externa requiere datos adecuados, protocolo independiente y análisis del contexto.
