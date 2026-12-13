# 📒 Páginas Amarillas de la Guardia Civil de Quintana de la Serena

Buscador de **datos de contacto** y **personas de referencia** de la
Guardia Civil de Quintana de la Serena (Badajoz), con dos versiones equivalentes:

| Plataforma | Tecnología | Carpeta | Ejecutable |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (sin dependencias) | [`linux-java/`](../linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](../windows-dotnet/) | `BuscadorGuardiaCivilQui.exe` (.NET es multiplataforma: la misma versión se prueba también en Linux/macOS) |

**28 contactos** consultados el **2026-12-10**: 20 servicios y 8 personas
de referencia **por cargo** (jefatura, Intervención de Armas, puesto de
Tráfico, atención a la ciudadanía, denuncias, víctimas y armas).

- 📍 **Cuartel:** Pza. de la Ermita 72, 06450 Quintana de la Serena (sin teléfono local
  publicado en las fuentes consultadas: usa el **062**, 24 horas)
- ☎ **900 101 062** información general gratuita

> ⚠️ Verifica cada dato en su fuente (columna `fuente` del CSV):
> [directorio oficial de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/),
> [directorio y portal oficiales de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
> y [directorio oficial de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/).
> 👤 Sin nombres personales inventados: las «personas de referencia» se
> identifican **por su cargo**, porque las fuentes no publican nombres.
>
> ℹ️ La Guardia Civil no es la Policía Municipal de Quintana de la Serena ni la
> Policía Nacional: son cuerpos distintos.

## 🌍 Idiomas

| Idioma | README | Guía didáctica |
|---|---|---|
| 🇪🇸 Español | **este fichero** | [guia-didactica-es.md](guia-didactica-es.md) |
| 🇬🇧 English | [README.en.md](README.en.md) | [guia-didactica-en.md](guia-didactica-en.md) |
| 🇪🇺 Euskara | [README.eu.md](README.eu.md) | [guia-didactica-eu.md](guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | [README.ast.md](README.ast.md) | [guia-didactica-ast.md](guia-didactica-ast.md) |

La interfaz también habla los cuatro idiomas: `--idioma es|en|eu|ast`.

## ⚡ Uso rápido

```bash
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar ermita
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar            # modo interactivo

# Windows / .NET (en windows-dotnet\)
compilar-windows.bat
publish\BuscadorGuardiaCivilQui.exe --buscar trafico
```

La búsqueda ignora acentos y mayúsculas: `trafico` encuentra «Tráfico».

## ✅ Pruebas · 🔄 Espejo · 📦 Release

```bash
./probar-todo.sh
```

GitHub ⇄ GitLab bidireccional: ver [MIRROR.md](MIRROR.md). Cada etiqueta
`v*` publica un ZIP en GitHub Releases con jar, exe, datos y docs.

## 📄 Licencia

MIT. Proyecto independiente, sin afiliación con la Guardia Civil ni con
el directorio oficial de la Guardia Civil. Datos de directorio oficial de la Guardia Civil bajo licencia ODbL.
El README principal del proyecto está en la raíz del repositorio.

---

## Aviso legal

- **Carácter no oficial:** Este proyecto es una iniciativa ciudadana e informativa, sin vinculación con la administración, organismo o empresa cuyos datos se recopilan. No es un canal oficial de atención ni de tramitación.
- **Veracidad y actualización:** Los datos proceden de fuentes públicas y oficiales cuando así se indica, pero pueden contener errores o quedar desactualizados sin previo aviso. Verifica siempre la información en la fuente oficial antes de cualquier uso oficial o relevante.
- **Datos personales:** Solo se incluyen datos de contacto públicos (cargos, teléfonos de centralita/servicios y webs institucionales). Si eres una persona afectada y quieres solicitar la corrección, actualización o eliminación de tus datos, abre un *issue* en este repositorio o contacta con la persona titular del proyecto. El tratamiento se realiza conforme al Reglamento (UE) 2016/679 (RGPD) y la Ley Orgánica 3/2018 (LOPDGDD).
- **Propiedad intelectual y reutilización:** El código se distribuye bajo la licencia indicada en `LICENSE`, si existe. Los datos y contenidos de terceros pertenecen a sus respectivos titulares y deben reutilizarse respetando las condiciones publicadas por cada fuente (por ejemplo, términos de *open data* o licencia ODbL cuando proceda).
- **Responsabilidad:** La persona autora no responde del uso que se haga de la información ni de los daños derivados de decisiones tomadas basándose en ella, ni de los contenidos de los sitios enlazados. El uso de este proyecto implica aceptar este aviso.
- **Emergencias y envío de currículums:** No utilices los teléfonos, correos electrónicos ni direcciones de este directorio para casos de emergencia ni para enviar tu currículum al departamento de recursos humanos de ningún organismo o empresa. En caso de emergencia llama al 112 o contacta directamente con el servicio oficial correspondiente, y para enviar tu currículum utiliza únicamente los canales oficiales de empleo de cada organismo o empresa. Este proyecto es solo un directorio informativo y no es un canal oficial de atención, tramitación ni selección de personal.
