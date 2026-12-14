# Evidencia de verificación — AuditaActas

Generado por `src/AuditaActas.Evidencia` el 2026-12-14 01:13:16 (hora local).

Este archivo se regenera con:

```bash
dotnet run --project src/AuditaActas.Evidencia
```

## 1. Dataset estándar, reproducibilidad y cadena de hashes

- **[OK] RF1 misma semilla = mismos datos**: 2000 actas, hash final D7E63436033A7413…
- **[OK] RF1 fraude etiquetado ≈ 5 %**: 106 actas etiquetadas (5.3 %).
- **[OK] RF1 actas internamente consistentes**: 2000 actas sin errores de validación.
- **[OK] RF3 cadena íntegra recién creada**: Integridad OK: 2000 actas verificadas, la cadena es válida.
- **[OK] RF3 alterar un voto rompe la cadena en esa acta**: Cadena rota en la posición 1001: el acta D03/M021/R0101/1 no coincide con su hash.
- **[OK] RF3 al restaurar el dato la cadena vuelve a ser válida**: Integridad OK: 2000 actas verificadas, la cadena es válida.

## 2. Detección (RF5) y evaluación (RF7) sobre 2.000 mesas

| Métrica | Valor | Meta | Estado |
|---|---:|---:|---|
| Recall | 95.3 % | ≥ 80 % | OK |
| Tasa de falsos positivos | 2.8 % | ≤ 10 % | OK |
| Precisión | 65.6 % | informativa | OK |
| Exactitud | 97.1 % | informativa | OK |
| F1 | 77.7 % | informativa | OK |
| Alertas emitidas | 154 | informativa | OK |

Matriz de confusión:

| VP | FP | FN | VN |
|---:|---:|---:|---:|
| 101 | 53 | 5 | 1841 |

- **[OK] RF5 recall ≥ 80 %**: 95.3 %
- **[OK] RF5 falsos positivos ≤ 10 %**: 2.8 %

### Detección por tipo de fraude inyectado

| Tipo | Actas | Detectadas | Recall |
|---|---:|---:|---:|
| transferencia_votos | 48 | 48 | 100.0 % |
| relleno_urna | 58 | 53 | 91.4 % |

### Barrido de umbral (calibración)

| Umbral z | Alertas | Recall | Falsos positivos | Precisión |
|---:|---:|---:|---:|---:|
| 2.0 | 505 | 100.0 % | 21.1 % | 21.0 % |
| 2.5 | 254 | 99.1 % | 7.9 % | 41.3 % |
| 3.0 | 154 | 95.3 % | 2.8 % | 65.6 % |
| 3.5 | 108 | 81.1 % | 1.2 % | 79.6 % |
| 4.0 | 91 | 78.3 % | 0.4 % | 91.2 % |

## 3. Rendimiento (10.000 actas)

- **[OK] Calidad: 10.000 actas auditadas en < 10 s**: 47 ms (generación 102 ms, hash 33 ms, 10000 resultados).

## 4. Importación CSV (RF2)

- **[OK] CSV de ejemplo válido se importa completo**: 3 actas, 0 errores.
- **[OK] CSV con errores rechaza las filas inválidas**: 1 acta válida, 2 rechazos: Fila 3: Votos emitidos (120) superan a los habilitados (100). | Fila 4: la mesa D01/M001/R0001/1 está duplicada en el archivo.

## 5. Persistencia SQLite y bitácora (RF2, RF3, RF8)

- **[OK] Persistencia: 500 actas guardadas y recuperadas en orden**: 500 actas en 30 ms.
- **[OK] Persistencia: la cadena de hashes sobrevive al viaje a SQLite**: Integridad OK: 500 actas verificadas, la cadena es válida.
- **[OK] RF8 bitácora registra usuario, rol, acción y hora**: 1 entrada(s), rol Administrador.

## 6. Roles y permisos (RF8)

- **[OK] Operador no audita**: PuedeAuditar(Operador) = false
- **[OK] Auditor audita y exporta**: PuedeAuditar/Auditor = true
- **[OK] Solo el Administrador ve la bitácora**: PuedeVerBitacora(Admin) = true, (Auditor) = false

| Rol | Registrar | Auditar | Exportar | Ver bitácora |
|---|---:|---:|---:|---:|
| Operador | sí | no | no | no |
| Auditor | sí | sí | sí | no |
| Administrador | sí | sí | sí | sí |

## 7. Prueba funcional con resultados reales de Bolivia 2025 (segunda vuelta)

- **[OK] REAL mundial: importación**: 35253 actas; 0 errores; sin etiquetas de fraude
- **[OK] REAL mundial: cómputo conciliado**: habilitados=7936515; emitidos=6771811; blancos=49769; nulos=317847; LIBRE=2884661; PDC=3519534
- **[OK] REAL mundial: integridad de importación**: Integridad OK: 35253 actas verificadas, la cadena es válida.
- **[OK] REAL mundial: guardar/cargar SQLite**: 35253 actas; Integridad OK: 35253 actas verificadas, la cadena es válida.
- **[OK] REAL mundial: exportación y reimportación CSV**: 35253 actas; 0 filas rechazadas
- **[OK] REAL mundial: auditoría y exportación de alertas**: 1237 señales estadísticas de 35253; no son casos de fraude confirmados
- **[OK] REAL sacaba: importación**: 668 actas; 0 errores; sin etiquetas de fraude
- **[OK] REAL sacaba: cómputo conciliado**: habilitados=156174; emitidos=136940; blancos=822; nulos=6413; LIBRE=56597; PDC=73108
- **[OK] REAL sacaba: integridad de importación**: Integridad OK: 668 actas verificadas, la cadena es válida.
- **[OK] REAL sacaba: guardar/cargar SQLite**: 668 actas; Integridad OK: 668 actas verificadas, la cadena es válida.
- **[OK] REAL sacaba: exportación y reimportación CSV**: 668 actas; 0 filas rechazadas
- **[OK] REAL sacaba: auditoría y exportación de alertas**: 9 señales estadísticas de 668; no son casos de fraude confirmados

## 8. Resultado final


**Todas las verificaciones pasaron.**

Reporte de actas sospechosas: `docs/evidencias/actas_sospechosas_semilla42.csv`.
