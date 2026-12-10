#!/usr/bin/env bash
# Compila la versión Java (Linux) sin Maven ni internet: solo javac + jar.
set -euo pipefail
cd "$(dirname "$0")"
rm -rf build && mkdir -p build/clases
find src -name '*.java' > build/fuentes.txt
javac --release 17 -encoding UTF-8 -d build/clases @build/fuentes.txt
printf 'Main-Class: es.guardiacivilqui.paginasamarillas.Main\n' > build/manifest.mf
jar --create --file buscador.jar --manifest=build/manifest.mf -C build/clases .
echo "OK: buscador.jar creado. Prueba:  java -jar buscador.jar --buscar ermita"
