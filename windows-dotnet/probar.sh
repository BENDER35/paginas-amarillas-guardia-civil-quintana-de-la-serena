#!/usr/bin/env bash
# Pruebas de la version .NET desde Linux/macOS (dotnet es multiplataforma).
# En Windows usa probar-windows.bat.
set -euo pipefail
cd "$(dirname "$0")"
exec dotnet run --project BuscadorGuardiaCivilQui/BuscadorGuardiaCivilQui.csproj -c Release -- --pruebas --datos ../datos/contactos.csv
