# 📒 Páxines Marielles de la Guardia Civil de Quintana de la Serena

Buscador de **datos de contautu** y **persones de referencia** de la
Guardia Civil de Quintana de la Serena (Badajoz), con dos versiones equivalentes:

| Plataforma | Teunoloxía | Carpeta | Executable |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (ensin dependencies) | [`linux-java/`](../linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](../windows-dotnet/) | `BuscadorGuardiaCivilQui.exe` (.NET ye multiplataforma: la mesma versión pruébese tamién en Linux/macOS) |

**28 contautos** consultaos el **2026-12-10**: 20 servicios/oficines y
8 persones de referencia **identificaes pol so cargu** (xefatura del
puestu, Intervención d'Armes, Destacamentu de Tráficu, atención a la
ciudadanía, denuncies, víctimes y trámites d'armes).

- 📍 **Cuartel (puestu territorial):** Pza. de la Ermita 72, 06450 Quintana de la Serena
  (ensin teléfonu llocal espublizáu nes fontes consultaes: usa'l **062**)
- ☎ **062** emerxencies de la Guardia Civil (24 h) · **900 101 062**
  información xeneral gratuita · **112** emerxencies xenerales

> ⚠️ **Comprueba siempre'l datu na fonte enantes d'usalu.** Fontes
> consultaes el 2026-12-10: el
> [directoriu oficial de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/),
> el [direutoriu oficial y el portal de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
> [directorio oficial de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
> pal cuartel de la Pza. de la Ermita 72.
> Cada fila de [`datos/contactos.csv`](../datos/contactos.csv) lleva la so URL.
>
> 👤 **Ensin nomes personales inventaos:** les fontes consultaes nun
> espublizen el nome de los responsables de cada oficina, asina que les
> «persones de referencia» búscase **pol cargu**. Si necesitas un nome
> concretu, pídelu en Atención a la Ciudadanía y vas poder añadilu tu
> mesmu al CSV (ve la guía).

> ℹ️ La **Guardia Civil** ye un cuerpu estatal. Nun la confundas cola
> **Policía Municipal/Llocal de Quintana de la Serena** nin cola **Policía
> Nacional** de Quintana de la Serena: son cuerpos distintos, con otros teléfonos.

## 🌍 Documentación por idioma

| Idioma | README | Guía didáctica |
|---|---|---|
| 🇪🇸 Español | [README.es.md](README.es.md) | [guia-didactica-es.md](guia-didactica-es.md) |
| 🇬🇧 English | [README.en.md](README.en.md) | [guia-didactica-en.md](guia-didactica-en.md) |
| 🇪🇺 Euskara | [README.eu.md](README.eu.md) | [guia-didactica-eu.md](guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | **esti ficheru** | [guia-didactica-ast.md](guia-didactica-ast.md) |

La interfaz de dambos programes tamién fala los cuatro idiomes:
`--idioma es|en|eu|ast` (los datos —denominaciones y cargos
oficiales— queden en castellanu).

## ⚡ Usu rápidu (30 segundos)

```bash
# Linux / Java — compilar y probar (nun precisa internet nin Maven)
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar ermita
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar                  # mou interactivu

# Windows / .NET — en PowerShell o CMD, dientro de windows-dotnet\
compilar-windows.bat                     # o: dotnet publish -c Release
publish\BuscadorGuardiaCivilQui.exe --buscar trafico
```

Busqueda ensin acentos nin mayúscules: `trafico` atopa a «Tráfico» y
`--buscar armas --tipo servicio`, `--buscar jefatura --tipo persona`,
`--buscar 062`.

## ✅ Pruebes

```bash
./probar-todo.sh        # datos + Java + .NET (en Windows: los .bat de windows-dotnet\)
```

## 🔄 Códigu espeyu (GitHub ⇄ GitLab)

Repositoriu principal en **GitHub** (`BENDER35/paginas-amarillas-guardia-civil-quintana-de-la-serena`)
y espeyu automáticu **bidireicional** en **GitLab**
(`BENDER_5000/paginas-amarillas-guardia-civil-quintana-de-la-serena`):
GitHub→GitLab per GitHub Actions al empobinar; GitLab→GitHub pol
trabayu de GitLab CI más un sondeo cada 10 minutos dende GitHub
Actions. Arquitectura, secretos y verificación: [MIRROR.md](MIRROR.md).

## 📦 Versión llista pa descargar

Cada etiqueta `v*` espubliza un ZIP en GitHub Releases col `.jar` de
Java, el `.exe` de Windows, los datos y la documentación nos cuatro
idiomes. Ensin etiqueta tamién puedes descargar el proyectu con
*Code → Download ZIP*.

## 📄 Llicencia

MIT — úsalu, cópialu y camúdalu llibremente. Esti proyectu ye
independiente y nun ta afiliáu a la Guardia Civil nin al Conceyu de
Quintana de la Serena. Los datos llocales d'directorio oficial de la Guardia Civil espublícense baxo
llicencia ODbL: comprueba'l datu na fonte enantes d'usalu.

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
