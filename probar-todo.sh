#!/usr/bin/env bash
# Prueba TODO: datos + versión Java (Linux) + versión .NET (Windows).
# En Windows ejecuta los .bat equivalentes (ver docs/guia-didactica-es.md).
set -euo pipefail
cd "$(dirname "$0")"
echo "=== 1/3 Datos ==="
python3 herramientas/validar-datos.py
echo "=== 2/3 Java (Linux) ==="
./linux-java/probar.sh > /tmp/opencode-prueba-java.log 2>&1 || { cat /tmp/opencode-prueba-java.log; exit 1; }
grep -E "TODAS|FALLO" /tmp/opencode-prueba-java.log || true
echo "=== 3/3 .NET (Windows) ==="
./windows-dotnet/probar.sh > /tmp/opencode-prueba-dotnet.log 2>&1 || { cat /tmp/opencode-prueba-dotnet.log; exit 1; }
grep -E "TODAS|FALLO" /tmp/opencode-prueba-dotnet.log || true
echo ""
echo "✅ TODO FUNCIONA: datos, Java y .NET"
