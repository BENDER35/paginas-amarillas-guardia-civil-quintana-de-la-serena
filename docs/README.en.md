# 📒 Yellow Pages of the Guardia Civil of Quintana de la Serena

Search for **contact details** and **reference people** of the Guardia
Civil in Quintana de la Serena (Badajoz), in two equivalent versions:

| Platform | Technology | Folder | Executable |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (no dependencies) | [`linux-java/`](../linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](../windows-dotnet/) | `BuscadorGuardiaCivilQui.exe` (.NET is cross-platform: the same version is also tested on Linux/macOS) |

**28 contacts** checked on **2026-12-10**: 20 services/offices and
8 reference people **identified by role** (station command, Arms
Intervention Office, Guardia Civil post, citizen services, reports,
victims and firearms paperwork).

- 📍 **Barracks ( territorial post):** Pza. de la Ermita 72, 06450 Quintana de la Serena
  (no local phone published in the sources consulted: use **062**)
  ☎ +34 916 130 102 (address according to official Guardia Civil directory)
- ☎ **062** Guardia Civil emergencies (24/7) · **900 101 062** free
  general information · **112** general emergencies

> ⚠️ **Always verify the data at the source before using it.** Sources
> checked on 2026-12-10: [official Guardia Civil directory](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/),
> the [official Guardia Civil directory and portal](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
> [directorio oficial de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
> for the Pza. de la Ermita 72 barracks. Every row of
> [`datos/contactos.csv`](../datos/contactos.csv) carries its URL.
>
> 👤 **No invented personal names:** the sources consulted do not publish
> office holders' names, so "reference people" are searched **by role**.
> If you need a specific name, ask Citizen Services and you can add it
> to the CSV yourself (see the guide).

> ℹ️ The **Guardia Civil** is a state force. Do not confuse it with the
> **Quintana de la Serena Local/Municipal Police** or the **National Police** in
> Quintana de la Serena: they are different forces with different numbers.

## 🌍 Documentation by language

| Language | README | Teaching guide |
|---|---|---|
| 🇪🇸 Español | [README.es.md](README.es.md) | [guia-didactica-es.md](guia-didactica-es.md) |
| 🇬🇧 English | **this file** | [guia-didactica-en.md](guia-didactica-en.md) |
| 🇪🇺 Euskara | [README.eu.md](README.eu.md) | [guia-didactica-eu.md](guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | [README.ast.md](README.ast.md) | [guia-didactica-ast.md](guia-didactica-ast.md) |

Both programs' interfaces also speak four languages:
`--idioma es|en|eu|ast` (the data — official names and roles — stays in Spanish).

## ⚡ Quick start (30 seconds)

```bash
# Linux / Java — build and try (no internet or Maven needed)
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar ermita
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar                  # interactive mode

# Windows / .NET — in PowerShell or CMD, inside windows-dotnet\
compilar-windows.bat                     # or: dotnet publish -c Release
publish\BuscadorGuardiaCivilQui.exe --buscar trafico
```

Accent- and case-insensitive search: `trafico` finds «Tráfico» and
`--buscar armas --tipo servicio`, `--buscar jefatura --tipo persona`,
`--buscar 062`.

## ✅ Tests

```bash
./probar-todo.sh        # data + Java + .NET (on Windows: the .bat files in windows-dotnet\)
```

## 🔄 Mirrored code (GitHub ⇄ GitLab)

Main repo on **GitHub** (`BENDER35/paginas-amarillas-guardia-civil-quintana-de-la-serena`)
with an automatic **bidirectional** mirror on **GitLab**
(`BENDER_5000/paginas-amarillas-guardia-civil-quintana-de-la-serena`):
GitHub→GitLab via GitHub Actions on push; GitLab→GitHub via the GitLab CI
job plus a 10-minute poll from GitHub Actions.
Architecture, secrets and verification: [MIRROR.md](MIRROR.md).

## 📦 Ready-to-download release

Every `v*` tag publishes a ZIP on GitHub Releases with the Java `.jar`,
the Windows `.exe`, the data and the four-language documentation.
You can also download the project without a tag via *Code → Download ZIP*.

## 📄 Licence

MIT — use, copy and modify freely. This is an independent project, not
affiliated with the Guardia Civil or official Guardia Civil directory. Local
directorio oficial de la Guardia Civil data is published under the ODbL licence: verify the data
at the source before use.

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
