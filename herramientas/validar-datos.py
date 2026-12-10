#!/usr/bin/env python3
"""Valida datos/contactos.csv y que el JSON derivado esté al día.

Uso:  python3 herramientas/validar-datos.py   (sale 1 si algo falla)
"""
import csv, json, re, subprocess, sys, pathlib

raiz = pathlib.Path(__file__).resolve().parent.parent
fallos = []
def ok(cond, msg):
    print(("  OK   " if cond else "  FALLO") + " " + msg)
    if not cond: fallos.append(msg)

FUENTES_OK = (
    "https://web.guardiacivil.es",
    "https://sede.guardiacivil.gob.es",
    "https://administracion.gob.es",
)

filas = list(csv.DictReader((raiz/"datos/contactos.csv").open(encoding="utf-8"), delimiter=";"))
ok(len(filas) >= 24, f">=24 filas ({len(filas)})")
ok(all(re.fullmatch(r"[SP]\d{2}", f["id"].strip()) for f in filas), "ids con formato S##/P##")
ok(len({f["id"].strip() for f in filas}) == len(filas), "ids únicos")
ok(all(f["tipo"].strip() in ("servicio", "persona") for f in filas), "tipo siempre servicio|persona")
ok(all(f["fuente"].strip().startswith(FUENTES_OK) for f in filas), "fuente verificada en todas las filas")
ok(all(f["nombre"].strip() for f in filas), "ningún nombre vacío")
ok(sum(f["tipo"].strip()=="persona" for f in filas) >= 7, ">=7 personas de referencia (por cargo)")
ok(sum(f["tipo"].strip()=="servicio" for f in filas) >= 18, ">=18 servicios/oficinas")
tel = re.compile(r"^[\d\s/+\-()]+$")
ok(all(tel.match(f["telefono"].strip() or "1") for f in filas), "teléfonos con caracteres válidos")
ok(any("Ermita" in f["direccion"] for f in filas), "está la dirección de la unidad local (Pza. de la Ermita 72)")
ok(any(f["telefono"].strip()=="062" for f in filas), "está el teléfono de emergencias 062")
ok(any(f["telefono"].strip()=="924786001" for f in filas), "está el teléfono de la unidad local (924786001)")
# Ninguna «persona» debe inventar un nombre propio: todas se identifican por cargo.
ok(all("no publicado" in f["notas"] or "sin nombre publicado" in f["notas"] or "sin línea" in f["notas"] or "Sin línea" in f["notas"]
       for f in filas if f["tipo"].strip()=="persona"),
   "las personas de referencia son cargos, sin nombres personales inventados")

subprocess.run([sys.executable, str(raiz/"herramientas/generar-json.py")], check=True)
datos_json = json.loads((raiz/"datos/contactos.json").read_text(encoding="utf-8"))
ok(datos_json["total"] == len(filas), "JSON derivado sincronizado con el CSV")

print("\nDATOS VÁLIDOS ✅" if not fallos else f"\nFALLOS: {len(fallos)} ❌")
sys.exit(1 if fallos else 0)
