# Gida didaktikoa — Quintana de la Serenako Guardia Zibilaren Orri Horiak

> Norentzat: ordenagailua erabiltzen dakien eta, pausoz pauso, bi
> hizkuntzatan (Java Linuxerako eta C#/.NET Windowsentzat) idatzitako
> bilatzaile soil bat **datu berberekin** nola dabilen ulertu nahi
> duenarentzat. Ez duzu programatzen jakin behar 1–3 kapituluak
> jarraitzeko.

## 1. Arazoa, hizkera arruntean

«Arma Esku-hartzearen telefonoa behar dut», «non dago Trafiko
Destakamendua?» edo «salaketa bat jarri nahi dut». Irtenbidea ez da 28
kontaktu buruz ikastea: taula batean (CSV) gordetzea eta taula hori
irakurri eta galderei erantzuten dien programa bat idaztea da. Hori da,
zehazki, proiektu hau: **Quintana de la Serenako Guardia Zibilaren Orri Horien**
bilatzailea.

Kontuan hartu ñabardura garrantzitsu hau: **Guardia Zibila** estatuko
indar bat da (postu lurraldekoak, trafikoa, armak, salaketak).
**Quintana de la Serenako Udal Polizia** eta **Polizia Nazionala** beste indar
batzuk dira. Programa honek lehenengoa bakarrik bilatzen du.
Quintana de la Serenaen hiru tokiko erreferentzia daude:

- **kuartela** Pza. de la Ermita 72n (postu lurraldekoa),
- **Trafiko Destakamendua (postu)**, Pza. de la Ermita 72,
- **Arma Esku-hartzea**, Pza. de la Ermita 72 57an Udalaren arabera.

Eta ia dena estaltzen duten bi telefono: **062** (Guardia Zibilaren
larrialdiak, 24 orduz) eta **900 101 062** (doako informazio orokorra).

## 2. Datuak: 10 zutabeko taula

`datos/contactos.csv` testu xumea da, `;` banatzailearekin (puntu eta
komaz, helbideek koma baitaramate). Lerro bakoitza kontaktu bat da:

```
id;tipo;nombre;cargo_area;telefono;email;direccion;horario;notas;fuente
S02;servicio;Atención presencial y denuncias en el puesto local;Denuncias - Atención al Ciudadano;924786001;ba-pto-quintanadelaserena@guardiacivil.org;Pza. de la Ermita 72|06450 Quintana de la Serena (Badajoz);;Atención presencial en el puesto indicado en S01. Ante una urgencia o si hay violencia llama al 062 o al 112. Datos del directorio oficial de la Guardia Civil, consultado el 2026-12-10;https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/
```

- `tipo` = `servicio` (20 bulego/zerbitzu: kuartela, postu, armak,
  herritarren arreta, 062, 112, egoitza elektronikoa…) edo `persona`
  (8 erreferentziazko pertsona).
- Azken zutaba, `fuente`, datua atera den URLa da. Iturririk gabeko
  datu bat isilpean iraungitzen da; iturria badu, beti egiazta daiteke.
- Eremu huts batek bi `;` jarraian esan nahi du. Kontuz: `;` bat faltan
  badago, lerro horretako zutabe guztiak mugitzen dira, eta
  balioztatzaileak esango dizu.

**Erreferentziazko pertsonak karguaren arabera doaz, eta nahita da.**
Kontsultatutako iturri publikoek bulego bakoitzaren helbidea eta
telefonoak ematen dituzte, baina **ez dute arduradunaren izena
argitaratzen**. Izen bat asmatzea datu faltsu bat sortzea litzateke,
eta laguntza behar duen norbaiti denbora galerazi diezaioke.
Horregatik, `P01`–`P08` lerroek, adibidez, «Trafiko Destakamenduko
arduraduna» zerbait esaten dute telefonoarekin, eta datuen
balioztatzaileak egiaztatzen du `persona` motako lerro bakar batek ere
ez duela izenik asmatzen. Egunen batean iturri ofizial batek izen bat
argitaratzen badu, gehitu lerro berri gisa (`P09`) bere kargu,
telefono eta iturri URLa-rekin.

**Taula honen iturriak** (2026-12-10ean kontsultatuak; lerro bakoitzak
bere darama): [web.guardiacivil.es-eko Guardia Zibilaren fitxa](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
(Arma Esku-hartzea, Pza. de la Ermita 72 57, 924 786 001 telefonoa; Herritarren
Arretarako Bulegoa 900 101 062; Destakamendua Pza. de la Ermita 72,
924 786 001), [unitateen direktorio ofiziala](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
(postu Quintana de la Serena: Pza. de la Ermita 72, 924786001,
ba-pto-quintanadelaserena@guardiacivil.org), Guardia Zibilaren
[harreman-orri ofiziala](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
(062, 24 orduz; doako 900 101 062) eta
[directorio oficial de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
(Ermita kaleko kuartela, 06450, tokiko telefonorik argitaratu gabe).

**1. ariketa.** Ireki CSV testu-editore batekin, aldatu telefono bat
asmatu batera, gorde eta exekutatu bilatzailea: aldaketa aurkituko du
*berriz konpilatu gabe*. Horixe da datuak eta programa bereiztearen abantaila.

## 3. Bilatzailearen ideia: normalizatu

«quintanadelaserena» bilatzeak «Quintana de la Serena» aurkitu behar du, eta «trafico»k
«Tráfico». Horregatik, alderatu aurretik, bi programek testua
minuskuletara bihurtzen dute eta azentuak kentzen dizkiote
(*normalizazioa*):

- Java: `Normalizer` + `\p{Mn}` markak kendu (ikus `Buscador.java`).
- C#: `Normalize(FormD)` + `NonSpacingMark` baztertu (ikus `Buscador.cs`).

Bilaketa «AND» da: `intervencion armas` idazten baduzu, fitxategiak bi
hitzak izan behar ditu. Hitz bakar batez nahikoa da kasu gehienetan.

**2. ariketa.** Probatu bi programetan: `ermita`, `ERMITA`, `Ermita`
eta alderatu. Gero probatu `xyzzy`: emaitzarik ez eta irteera-kodea 2.

## 4. Proiektuaren mapa (2 programa, taula 1)

```
datos/contactos.csv            ← datu-iturri BAKARRA (28 lerro)
datos/contactos.json           ← CSV-tik eratorria (ez editatu eskuz)
herramientas/generar-json.py   ← JSONa CSV-tik birsortzen du
herramientas/validar-datos.py  ← CSVa egiaztatzen du (iturriak, id-ak, pertsonak…)
linux-java/                    ← Java bertsioa (Linux): src/, compilar.sh, probar.sh
windows-dotnet/                ← .NET bertsioa (Windows): .csproj, .bat, probar.sh
probar-todo.sh                 ← proba osoa: datuak + Java + .NET
docs/                          ← README eta gidak lau hizkuntzetan (es/en/eu/ast) + MIRROR.md
```

## 5. Java bertsioa (Linux)

Mavenik gabe, internetik gabe: JDK 17 edo berriagoa besterik ez duzu behar.

```bash
cd linux-java
./compilar.sh                                   # buscador.jar sortzen du
java -jar buscador.jar --buscar ermita
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar --buscar trafico --idioma en
java -jar buscador.jar                          # modu interaktiboa
./probar.sh                                     # proba automatikoak
```

Barruan lau klase daude: `Contacto` (lerro bat, *record* bat da),
`Datos` (CSV irakurtzen du, `../datos/contactos.csv` eta antzeko
bideak bilatuz), `Buscador` (normalizatu eta iragazten du) eta `Idioma`
(es/en/eu/ast testuak), gehi `Main` (`--buscar`, `--listar`,
`--exportar`, `--idioma`, `--datos`, `--tipo` aukerak banatzen dituena).

## 6. .NET bertsioa (Windows)

.NET 8 SDKa behar duzu ([dotnet.microsoft.com](https://dotnet.microsoft.com/download)).
PowerShell edo CMDn, `windows-dotnet\` karpetan:

```bat
compilar-windows.bat          :: publish\BuscadorGuardiaCivilQui.exe argitaratzen du
publish\BuscadorGuardiaCivilQui.exe --buscar ermita
publish\BuscadorGuardiaCivilQui.exe --listar --tipo persona
probar-windows.bat            :: proba automatikoak
```

Javaren bertsio bera da, klasez klase (`Contacto`, `Datos`,
`Buscador`, `Idioma`, `Program`, `Pruebas`). .NET multiplataforma da,
eta horregatik bertsio hau Linuxen eta macOSen ere proba daiteke `dotnet run`-ekin.

## 7. Probak: zer egiaztatzen den eta nola

Proiektuaren erroan:

```bash
./probar-todo.sh
```

Proba multzo honek egiaztatzen du: CSVa (≥24 lerro, id bakarrak,
iturri ofizialak lerro guztietan, izen asmatu gabeko pertsonak, JSON
sinkronizatua), Java bertsioa eta .NET bertsioa kasu beraiekin
(`ermita`ek postu S02 aurkitzen du, azenturik gabeko `trafico`k P03
pertsona aurkitzen du, 924786001 eta 924786001 telefonoz bilatzea,
motaren araberako iragazkia, interfazearen lau hizkuntzak, CSVra
esportatzea eta 0/1/2 irteera-kodeak). Zerbait huts egiten badu,
scripta 1 kodearekin ateratzen da eta `FALLO` markatzen du: zuzendu
datua edo kodea eta berriro probatu `TODAS LAS PRUEBAS PASAN ✅`
ikusi arte.

## 8. Proposatutako ariketak

1. Gehitu `P09` lerro bat benetako kargu batekin eta egiaztatu
   balioztatzaileak iturria eta oharretan dagoen «no publicado»
   esaldia bakarrik onartzen duela.
2. Bilatu `062`: zenbat fitxa ateratzen dira? Azaldu zergatik ateratzen
   diren 062 telefonoz gain beste zerbitzuak ere (pista: zutabe
   guztietan bilatzen da, oharrak barne).
3. Esportatu pertsonak CSV batera (`--exportar personas.csv --tipo persona`)
   eta ireki kalkulu-orri batean. Zein zutabetan dago `;`?

## 9. Ohizko problemak

| Sintoma | Kausa litekeena | Irtenbidea |
|---|---|---|
| «No se encuentra contactos.csv» | Errotik urrun exekutatzen duzu eta jarrak ez du aurkitu | Exekutatu errotik edo pasatu `--datos ../datos/contactos.csv` |
| «trafico»k ez du ezer aurkitzen | Kontsultan gehiegizko karaktereak, adib. `tráfico,` | Kendu puntuazioa: bilaketa hitzez hitz da |
| Lerro bat «mugituta» ateratzen da | `;` bat falta da CSVan (eremu hutsak = `;;`) | Exekutatu `validar-datos.py`: lerroa eta eremu-kopurua markatzen ditu |
| «comando no encontrado: java/dotnet» | JDK edo .NET SDK falta da | Instalatu Java 17+ edo .NET 8 SDKa eta berriro ireki terminala |
| Irteera-kodea 2 | Bilaketa horretarako emaitzarik ez | Saiatu hitz gutxiagorekin edo `--listar`-ekin |

## 10. GitHub ⇄ GitLab ispilu eta deskargak

Kodea GitHuben bizi da (`BENDER35/paginas-amarillas-guardia-civil-quintana-de-la-serena`)
eta automatikoki ispilatzen da GitLabera (`BENDER_5000/…`): alde
bateko commit bat bestean agertzen da, eskuz ezer ukitu gabe.
Xehetasunak (arkitektura, sekretuak eta nola egiaztatu zen)
[MIRROR.md](MIRROR.md)-n daude. Gainera, `v*` etiketa bakoitzak
release ZIP bat argitaratzen du jar, exe, datuekin eta gida hauekin;
eta proiektuaren ZIPa ezer konpilatu gabe deskarga daiteke.

---
*Datuak 2026-12-10ean kontsultatuta web.guardiacivil.es-en, Guardia Zibilaren
direktorio eta atari ofizialetan (web.guardiacivil.es /
sede.guardiacivil.gob.es) eta directorio oficial de la Guardia Civilen (directorio oficial de unidades).
Proiektu independentea, Guardia Zibilaren ezta Guardia Zibilaren direktorio ofizialaren
menpekoa ez dena.*
