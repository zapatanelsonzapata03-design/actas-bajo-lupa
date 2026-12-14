#!/usr/bin/env python3
"""Reconstruye los CSV de importación desde la copia pública y fijada del OEP.
Python 3 estándar. Use --origen DIR para los tres CSV originales sin conexión."""
import argparse
import csv
import hashlib
import io
from pathlib import Path
from urllib.request import urlopen

REF = "c9053f29a36c5d3bb093cfd5cb6b3fa2086808f2"
BASE = f"https://raw.githubusercontent.com/datosbolivia/elecciones2025/{REF}/resultados/datos/segunda_vuelta/presidente"
BLOBS = {
    "admin": "645144b6ad010148f1029596cc5fca1285a6003d",
    "participacion": "3a40e3d96b20ccf1c8ddc1492e2e01a49a2f3259",
    "validos": "e2f85321cf378194a5112fe7dd426076510a5d7a",
}
COLUMNAS = ["Departamento", "Municipio", "Recinto", "Mesa", "Habilitados",
            "Emitidos", "Blancos", "Nulos", "EsFraudeSimulado", "LIBRE", "PDC"]

def leer(nombre, origen):
    contenido = (origen / f"{nombre}.csv").read_bytes() if origen else urlopen(f"{BASE}/{nombre}.csv", timeout=120).read()
    blob = hashlib.sha1(f"blob {len(contenido)}\0".encode() + contenido).hexdigest()
    if blob != BLOBS[nombre]:
        raise ValueError(f"El archivo {nombre} no corresponde a la revisión fijada: {blob}")
    return list(csv.DictReader(io.StringIO(contenido.decode("utf-8-sig"))))

def clave(r):
    return tuple(r[k] for k in ("CodigoLocalidad", "CodigoRecinto", "CodigoMesa"))

def preparar(origen, salida):
    admin, part, votos = (leer(n, origen) for n in BLOBS)
    participacion = {clave(r): r for r in part}
    validos = {}
    for r in votos:
        dic = validos.setdefault(clave(r), {})
        if r["opcion"] in dic:
            raise ValueError("Opción duplicada")
        dic[r["opcion"]] = int(r["conteo"])
    mundo, sacaba, claves = [], [], set()
    if not (len(admin) == len(part) == len(participacion) == len(validos) == 35253 and len(votos) == 70506):
        raise ValueError("Número de registros de origen inesperado")
    for r in admin:
        k = clave(r)
        p, v = participacion[k], validos[k]
        hab, val, bla, nul, emi = (int(p[c]) for c in ("InscritosHabilitados", "VotoValido", "VotoBlanco", "TotalVotoNulo", "VotoEmitido"))
        libre, pdc = v["LIBRE"], v["PDC"]
        if not (hab > 0 and 0 <= emi <= hab and min(val,bla,nul,libre,pdc) >= 0 and libre+pdc == val and val+bla+nul == emi):
            raise ValueError(f"Conteos inconsistentes en {k}")
        bolivia = r["NombrePais"].upper() == "BOLIVIA"
        dep = r["NombreDepartamento"].strip() if bolivia else f'Exterior - {r["NombrePais"]} - {r["NombreDepartamento"]}'.strip()
        mun = f'{r["NombreMunicipio"].strip()} [{r["CodigoProvincia"]}-{r["CodigoSeccion"]}]'
        rec = f'{r["NombreRecinto"].strip()} [{r["CodigoLocalidad"]}-{r["CodigoRecinto"]}]'
        mesa = int(r["CodigoMesa"])
        ident = (dep.casefold(), mun.casefold(), rec.casefold(), mesa)
        if mesa <= 0 or ident in claves:
            raise ValueError(f"Identificador de mesa inválido o duplicado: {k}")
        claves.add(ident)
        fila = [dep, mun, rec, mesa, hab, emi, bla, nul, 0, libre, pdc]
        mundo.append(fila)
        if bolivia and r["NombreDepartamento"].upper() == "COCHABAMBA" and r["NombreMunicipio"].upper() == "SACABA":
            sacaba.append(fila)
    salida.mkdir(parents=True, exist_ok=True)
    for nombre, filas, esperado in [
        ("mundial", mundo, (35253,7936515,6771811,49769,317847,2884661,3519534)),
        ("sacaba", sacaba, (668,156174,136940,822,6413,56597,73108)),
    ]:
        resumen = (len(filas), *(sum(f[i] for f in filas) for i in (4,5,6,7,9,10)))
        if resumen != esperado:
            raise ValueError(f"Totales inesperados: {nombre} {resumen}")
        with (salida / f"bolivia_2025_2v_{nombre}.csv").open("w",encoding="utf-8",newline="") as archivo:
            escritor = csv.writer(archivo,lineterminator="\n")
            escritor.writerow(COLUMNAS)
            escritor.writerows(filas)
        print(nombre, resumen)

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--origen", type=Path, help="directorio de admin.csv, participacion.csv y validos.csv")
    parser.add_argument("--salida", type=Path, default=Path(__file__).resolve().parents[1] / "datos" / "reales")
    args = parser.parse_args()
    preparar(args.origen,args.salida)
