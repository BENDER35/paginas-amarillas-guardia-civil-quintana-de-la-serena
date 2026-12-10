#!/usr/bin/env bash
# Prueba automática de la versión Java. Sale con código !=0 si algo falla.
set -euo pipefail
cd "$(dirname "$0")"
[ -f buscador.jar ] || ./compilar.sh
mkdir -p build/pruebas
find src pruebas -name '*.java' > build/fuentes-pruebas.txt
javac --release 17 -encoding UTF-8 -d build/pruebas @build/fuentes-pruebas.txt
java -cp build/pruebas es.guardiacivilqui.paginasamarillas.Pruebas ../datos/contactos.csv
echo "== también vale la ruta genérica del jar =="
# Desde la raíz del repo el jar encuentra ../datos/contactos.csv automáticamente;
# aquí lo ejecutamos desde linux-java/ (sube un nivel hasta datos/).
java -jar buscador.jar --buscar ermita | head -20
