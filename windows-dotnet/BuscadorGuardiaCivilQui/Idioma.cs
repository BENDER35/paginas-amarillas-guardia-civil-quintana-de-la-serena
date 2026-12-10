namespace BuscadorGuardiaCivilQui;

/// <summary>
/// Textos de la interfaz en español, inglés, euskera y asturiano (bable).
/// Los datos (denominaciones oficiales y cargos) permanecen en castellano.
/// Misma tabla que Idioma.java: las dos versiones se comportan igual.
/// </summary>
public sealed class Idioma
{
    private readonly Dictionary<string, string> _t;
    public string Codigo { get; }
    private Idioma(string codigo, Dictionary<string, string> t) { Codigo = codigo; _t = t; }
    public string Get(string clave) => _t.TryGetValue(clave, out var v) ? v : clave;

    public static Idioma De(string? codigo) => codigo?.ToLowerInvariant() switch
    {
        "en" or "english" => new Idioma("en", En),
        "eu" or "euskera" or "basque" => new Idioma("eu", Eu),
        "ast" or "bable" or "asturiano" or "asturian" => new Idioma("ast", Ast),
        _ => new Idioma("es", Es),
    };

    private static readonly Dictionary<string, string> Es = new()
    {
        ["titulo"] = "Páginas Amarillas de la Guardia Civil de Quintana de la Serena",
        ["fuente"] = "Fuentes: directorio oficial de unidades de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultado 2026-12-10). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorGuardiaCivilQui.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilQui.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --exportar <fichero.csv> [consulta...]
              BuscadorGuardiaCivilQui.exe --pruebas     (pruebas automáticas)
              BuscadorGuardiaCivilQui.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «quintanadelaserena» encuentra a «Quintana de la Serena» y
            «trafico» encuentra a «Tráfico».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the Guardia Civil of Quintana de la Serena",
        ["fuente"] = "Sources: the official Guardia Civil units directory (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) and official portal (web.guardiacivil.es / sede.guardiacivil.gob.es) (checked 2026-12-10). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorGuardiaCivilQui.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorGuardiaCivilQui.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --exportar <file.csv> [query...]
              BuscadorGuardiaCivilQui.exe --pruebas     (automated tests)
              BuscadorGuardiaCivilQui.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "quintanadelaserena" finds "Quintana de la Serena" and
            "trafico" finds "Tráfico".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Quintana de la Serenako Guardia Zibilaren Orri Horiak",
        ["fuente"] = "Iturriak: Guardia Zibilaren unitateen direktorio ofiziala (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) eta ataria ofiziala (web.guardiacivil.es / sede.guardiacivil.gob.es) (2026-12-10ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorGuardiaCivilQui.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorGuardiaCivilQui.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorGuardiaCivilQui.exe --pruebas     (proba automatikoak)
              BuscadorGuardiaCivilQui.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «quintanadelaserena»
            hitzak «Quintana de la Serena» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Guardia Civil de Quintana de la Serena",
        ["fuente"] = "Fontes: direutoriu oficial d'unidaes de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultáu'l 2026-12-10). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorGuardiaCivilQui.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilQui.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorGuardiaCivilQui.exe --exportar <ficheru.csv> [consulta...]
              BuscadorGuardiaCivilQui.exe --pruebas     (pruebes automátiques)
              BuscadorGuardiaCivilQui.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «quintanadelaserena» atopa a «Quintana de la Serena».
            """,
    };
}
