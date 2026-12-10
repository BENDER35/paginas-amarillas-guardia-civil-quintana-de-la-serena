# Guía didáctica — Páginas Amarillas de la Guardia Civil de Quintana de la Serena

> Para quién es: quien sabe usar un ordenador y quiere entender, paso a paso,
> cómo funciona un programa buscador sencillo escrito en dos lenguajes
> (Java para Linux y C#/.NET para Windows) con los **mismos datos**.
> No necesitas saber programar para seguir los capítulos 1–3.

## 1. El problema, en lenguaje llano

«Necesito el teléfono de la Intervención de Armas», «¿dónde está el
Puesto de la Guardia Civil?» o «quiero poner una denuncia». La solución no es
memorizar 28 contactos: es guardarlos en una tabla (un CSV) y escribir un
programa que la lea y responda preguntas. Eso es exactamente este proyecto:
un buscador de las **Páginas Amarillas de la Guardia Civil de Quintana de la Serena**.

Ojo con un matiz importante: la **Guardia Civil** es un cuerpo estatal
(puestos territoriales, tráfico, armas, denuncias). La **Policía
Municipal de Quintana de la Serena** y la **Policía Nacional** son otros cuerpos. Este
programa busca solo la primera. En Quintana de la Serena hay tres referencias locales:

- el **cuartel** de la Pza. de la Ermita 72 (puesto territorial),
- el **Puesto de la Guardia Civil (puesto)**, en Pza. de la Ermita 72,
- la **Intervención de Armas**, en Pza. de la Ermita 72 según el Ayuntamiento.

Y dos teléfonos que lo cubren casi todo: el **062** (emergencias de la
Guardia Civil, 24 horas) y el **900 101 062** (información general gratuita).

## 2. Los datos: una tabla con 10 columnas

`datos/contactos.csv` es texto plano, separador `;` (punto y coma, porque
las direcciones llevan comas). Cada línea es un contacto:

```
id;tipo;nombre;cargo_area;telefono;email;direccion;horario;notas;fuente
S02;servicio;Atención presencial y denuncias en el puesto local;Denuncias - Atención al Ciudadano;924786001;ba-pto-quintanadelaserena@guardiacivil.org;Pza. de la Ermita 72|06450 Quintana de la Serena (Badajoz);;Atención presencial en el puesto indicado en S01. Ante una urgencia o si hay violencia llama al 062 o al 112. Datos del directorio oficial de la Guardia Civil, consultado el 2026-12-10;https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/
```

- `tipo` = `servicio` (20 oficinas/servicios: cuartel, puesto, armas,
  atención a la ciudadanía, 062, 112, sede electrónica…) o `persona`
  (8 personas de referencia).
- La última columna, `fuente`, es la URL de donde salió el dato. Un dato
  sin fuente caduca en silencio; con fuente, siempre se puede comprobar.
- Si un campo está vacío, quedan dos `;;` seguidos. Cuidado: si falta un
  `;`, todas las columnas de esa fila se desplazan y el validador lo dice.

**Las personas de referencia van por cargo, y es a propósito.**
Las fuentes públicas consultadas dan la dirección y los teléfonos de cada
oficina, pero **no publican el nombre** de quien la dirige. Inventar un
nombre sería crear un dato falso que puede hacer perder el tiempo a
alguien que necesita ayuda. Por eso las filas `P01`–`P08` dicen, por
ejemplo, «Responsable del Puesto de la Guardia Civil» con su teléfono, y el
validador de datos comprueba que ninguna fila de tipo `persona` inventa un
nombre. Si un día una fuente oficial publica un nombre, añádelo como fila
nueva (`P09`) con su cargo, su teléfono y la URL de la fuente.

**Fuentes de esta tabla** (consultadas el 2026-12-10, cada fila lleva la suya):
la ficha de la [Guardia Civil en web.guardiacivil.es](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
(Intervención de Armas en Pza. de la Ermita 72, teléfono 924 786 001; Oficina de
Atención al Ciudadano 900 101 062; Destacamento en Pza. de la Ermita 72,
924 786 001), el [directorio oficial de unidades](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
(puesto Quintana de la Serena: Pza. de la Ermita 72, 924786001,
ba-pto-quintanadelaserena@guardiacivil.org), la página oficial de
[contacto](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
(062 las 24 horas; 900 101 062 gratuito) y
[directorio oficial de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/)
(el cuartel de la Pza. de la Ermita 72, 06450, sin teléfono local publicado).

**Ejercicio 1.** Abre el CSV con un editor de texto, cambia un teléfono
ficticio, guarda y ejecuta el buscador: encontrará el cambio *sin
recompilar nada*. Esa es la ventaja de separar datos y programa.

## 3. La idea del buscador: normalizar

Buscar «quintanadelaserena» debe encontrar «Quintana de la Serena», y «trafico» debe encontrar
«Tráfico». Por eso, antes de comparar, ambos programas convierten el texto
a minúsculas y le quitan los acentos (*normalización*):

- Java: `Normalizer` + quitar las marcas `\p{Mn}` (ver `Buscador.java`).
- C#: `Normalize(FormD)` + descartar `NonSpacingMark` (ver `Buscador.cs`).

La búsqueda es «AND»: si escribes `intervencion armas`, la ficha debe
contener las dos palabras. Con una palabra basta en la mayoría de los casos.

**Ejercicio 2.** Prueba en ambos programas: `ermita`, `ERMITA`,
`Ermita` y compara. Luego prueba `xyzzy`: ningún resultado y código de
salida 2.

## 4. Mapa del proyecto (2 programas, 1 tabla)

```
datos/contactos.csv            ← la ÚNICA fuente de datos (28 filas)
datos/contactos.json           ← derivado del CSV (no editar a mano)
herramientas/generar-json.py   ← regenera el JSON desde el CSV
herramientas/validar-datos.py  ← comprueba el CSV (fuentes, ids, personas…)
linux-java/                    ← versión Java (Linux): src/, compilar.sh, probar.sh
windows-dotnet/                ← versión .NET (Windows): .csproj, .bat, probar.sh
probar-todo.sh                 ← batería completa: datos + Java + .NET
docs/                          ← README y guías en es/en/eu/ast + MIRROR.md
```

## 5. Versión Java (Linux)

Sin Maven ni internet: solo hace falta un JDK 17 o superior.

```bash
cd linux-java
./compilar.sh                                   # crea buscador.jar
java -jar buscador.jar --buscar ermita
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar --buscar trafico --idioma en
java -jar buscador.jar                          # modo interactivo
./probar.sh                                     # pruebas automáticas
```

Dentro hay cuatro clases: `Contacto` (una fila, es un *record*),
`Datos` (lee el CSV buscando `../datos/contactos.csv` y rutas parecidas),
`Buscador` (normaliza y filtra) e `Idioma` (textos es/en/eu/ast), más
`Main` (reparte las opciones `--buscar`, `--listar`, `--exportar`,
`--idioma`, `--datos`, `--tipo`).

## 6. Versión .NET (Windows)

Hace falta el SDK de .NET 8 (en [dotnet.microsoft.com](https://dotnet.microsoft.com/download)).
En PowerShell o CMD, dentro de `windows-dotnet\`:

```bat
compilar-windows.bat          :: publica y deja publish\BuscadorGuardiaCivilQui.exe
publish\BuscadorGuardiaCivilQui.exe --buscar ermita
publish\BuscadorGuardiaCivilQui.exe --listar --tipo persona
probar-windows.bat            :: pruebas automáticas
```

Es la misma idea que en Java, clase por clase (`Contacto`, `Datos`,
`Buscador`, `Idioma`, `Program`, `Pruebas`). .NET es multiplataforma,
así que esta versión también se puede probar en Linux y macOS con `dotnet run`.

## 7. Pruebas: qué se verifica y cómo

Desde la raíz del proyecto:

```bash
./probar-todo.sh
```

Esa batería comprueba: el CSV (≥24 filas, ids únicos, fuentes oficiales
en todas las filas, personas sin nombre inventado, JSON sincronizado),
la versión Java y la versión .NET con los mismos casos (`ermita`
encuentra el puesto S02, `trafico` sin acento encuentra a la persona P03,
búsqueda por teléfono 924786001 y 924786001, filtro por tipo, los cuatro
idiomas de interfaz, exportación a CSV y códigos de salida 0/1/2).
Si algo falla, el script sale con código 1 y marca `FALLO`: corrige el
dato o el código y vuelve a probar hasta ver `TODAS LAS PRUEBAS PASAN ✅`.

## 8. Ejercicios propuestos

1. Añade una fila `P09` con un cargo real y comprueba que el validador la
   acepta solo si lleva fuente y la coletilla «no publicado» en las notas.
2. Busca `062`: ¿cuántas fichas salen? Explica por qué salen también
   servicios que no son el teléfono 062 (pista: se busca en *todas* las
   columnas, incluidas las notas).
3. Exporta las personas a un CSV (`--exportar personas.csv --tipo persona`)
   y ábrelo en una hoja de cálculo. ¿En qué columna está el `;`?

## 9. Problemas frecuentes

| Síntoma | Causa probable | Solución |
|---|---|---|
| «No se encuentra contactos.csv» | Ejecutas lejos de la raíz y el jar no lo halló | Ejecuta desde la raíz o pasa `--datos ../datos/contactos.csv` |
| «trafico» no encuentra nada | Consulta con caracteres de más, p. ej. `tráfico,` | Quita la puntuación: la búsqueda es por palabras sueltas |
| Una fila sale «desplazada» | Falta un `;` en el CSV (campos vacíos = `;;`) | Ejecuta `validar-datos.py`: marca la fila y el número de campos |
| «comando no encontrado: java/dotnet» | Falta el JDK o el SDK de .NET | Instala Java 17+ o el SDK de .NET 8 y reabre la terminal |
| Código de salida 2 | Sin resultados para esa búsqueda | Prueba con menos palabras o con `--listar` |

## 10. Espejo GitHub ⇄ GitLab y descargas

El código vive en GitHub (`BENDER35/paginas-amarillas-guardia-civil-quintana-de-la-serena`)
y se espeja automáticamente a GitLab (`BENDER_5000/…`): un commit en un
lado aparece en el otro sin tocar nada a mano. Los detalles (arquitectura,
secretos y cómo se verificó) están en [MIRROR.md](MIRROR.md). Cada etiqueta
`v*` publica además un ZIP de release con el jar, el exe, los datos y estas
guías; y el ZIP del proyecto se puede descargar sin compilar nada.

---
*Datos consultados el 2026-12-10 en web.guardiacivil.es, en el directorio y portal
oficiales de la Guardia Civil (web.guardiacivil.es / sede.guardiacivil.gob.es)
y en directorio oficial de la Guardia Civil (directorio oficial de unidades). Proyecto independiente, sin
afiliación con la Guardia Civil ni con el directorio oficial de la Guardia Civil.*
