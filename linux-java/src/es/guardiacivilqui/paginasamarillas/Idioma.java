package es.guardiacivilqui.paginasamarillas;

import java.util.LinkedHashMap;
import java.util.Map;

/**
 * Textos de la interfaz en español, inglés, euskera y asturiano (bable).
 * Los datos (denominaciones oficiales y cargos) permanecen en castellano
 * porque son nombres propios oficiales; la interfaz sí cambia de idioma.
 */
public final class Idioma {
    private final String codigo;
    private final Map<String, String> t;

    private Idioma(String codigo, Map<String, String> t) { this.codigo = codigo; this.t = t; }

    public String get(String clave) { return t.getOrDefault(clave, clave); }
    public String codigo() { return codigo; }

    public static Idioma de(String codigo) {
        String c = codigo == null ? "es" : codigo.toLowerCase();
        return switch (c) {
            case "en", "english" -> new Idioma("en", EN);
            case "eu", "euskera", "basque" -> new Idioma("eu", EU);
            case "ast", "bable", "asturiano", "asturian" -> new Idioma("ast", AST);
            default -> new Idioma("es", ES);
        };
    }

    /** Map.of solo admite 10 pares; este helper admite los que hagan falta. */
    static Map<String, String> crearMapa(String... pares) {
        Map<String, String> m = new LinkedHashMap<>();
        for (int i = 0; i + 1 < pares.length; i += 2) m.put(pares[i], pares[i + 1]);
        return Map.copyOf(m);
    }

    static final Map<String, String> ES = crearMapa(
        "titulo", "Páginas Amarillas de la Guardia Civil de Quintana de la Serena",
        "fuente", "Fuentes: directorio oficial de unidades de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultado 2026-12-10). Comprueba siempre el dato en la fuente antes de usarlo.",
        "resultados", "resultados",
        "sinResultados", "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        "prompt", "buscar> ",
        "ayudaInter", "Escribe un término (ej: ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        "salir", "salir", "listar", "listar", "servicios", "servicios", "personas", "personas", "ayuda", "ayuda",
        "exportado", "Exportado a", "cargados", "contactos cargados",
        "uso", """
            Uso:
              java -jar buscador.jar [--idioma es|en|eu|ast] [--datos ruta/contactos.csv]
              java -jar buscador.jar --listar [--tipo servicio|persona]
              java -jar buscador.jar --buscar <texto...> [--tipo servicio|persona]
              java -jar buscador.jar --exportar <fichero.csv> [consulta...]
              java -jar buscador.jar --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «quintanadelaserena» encuentra a «Quintana de la Serena» y
            «trafico» encuentra a «Tráfico».
            """);

    static final Map<String, String> EN = crearMapa(
        "titulo", "Yellow Pages of the Guardia Civil of Quintana de la Serena",
        "fuente", "Sources: the official Guardia Civil units directory (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) and official portal (web.guardiacivil.es / sede.guardiacivil.gob.es) (checked 2026-12-10). Always verify the data at the source before use.",
        "resultados", "results",
        "sinResultados", "No results for that search. Try fewer words or --listar.",
        "prompt", "search> ",
        "ayudaInter", "Type a term (e.g. ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        "salir", "salir", "listar", "listar", "servicios", "servicios", "personas", "personas", "ayuda", "ayuda",
        "exportado", "Exported to", "cargados", "contacts loaded",
        "uso", """
            Usage:
              java -jar buscador.jar [--idioma es|en|eu|ast] [--datos path/contactos.csv]
              java -jar buscador.jar --listar [--tipo servicio|persona]
              java -jar buscador.jar --buscar <text...> [--tipo servicio|persona]
              java -jar buscador.jar --exportar <file.csv> [query...]
              java -jar buscador.jar --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "quintanadelaserena" finds "Quintana de la Serena" and
            "trafico" finds "Tráfico".
            """);

    static final Map<String, String> EU = crearMapa(
        "titulo", "Quintana de la Serenako Guardia Zibilaren Orri Horiak",
        "fuente", "Iturriak: Guardia Zibilaren unitateen direktorio ofiziala (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) eta ataria ofiziala (web.guardiacivil.es / sede.guardiacivil.gob.es) (2026-12-10ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        "resultados", "emaitza",
        "sinResultados", "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        "prompt", "bilatu> ",
        "ayudaInter", "Idatzi termino bat (adib. ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        "salir", "salir", "listar", "listar", "servicios", "servicios", "personas", "personas", "ayuda", "ayuda",
        "exportado", "Esportatua hona", "cargados", "kontaktu kargatuak",
        "uso", """
            Erabilera:
              java -jar buscador.jar [--idioma es|en|eu|ast] [--datos bidea/contactos.csv]
              java -jar buscador.jar --listar [--tipo servicio|persona]
              java -jar buscador.jar --buscar <testua...> [--tipo servicio|persona]
              java -jar buscador.jar --exportar <fitxategia.csv> [kontsulta...]
              java -jar buscador.jar --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «quintanadelaserena»
            hitzak «Quintana de la Serena» aurkitzen du.
            """);

    static final Map<String, String> AST = crearMapa(
        "titulo", "Páxines Marielles de la Guardia Civil de Quintana de la Serena",
        "fuente", "Fontes: direutoriu oficial d'unidaes de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/PUESTO-DE-QUINTANA-DE-LA-SERENA/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultáu'l 2026-12-10). Comprueba siempre'l datu na fonte enantes d'usalu.",
        "resultados", "resultaos",
        "sinResultados", "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        "prompt", "buscar> ",
        "ayudaInter", "Escribi un términu (ex: ermita, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        "salir", "salir", "listar", "listar", "servicios", "servicios", "personas", "personas", "ayuda", "ayuda",
        "exportado", "Exportáu a", "cargados", "contactos cargaos",
        "uso", """
            Usu:
              java -jar buscador.jar [--idioma es|en|eu|ast] [--datos ruta/contactos.csv]
              java -jar buscador.jar --listar [--tipo servicio|persona]
              java -jar buscador.jar --buscar <testu...> [--tipo servicio|persona]
              java -jar buscador.jar --exportar <ficheru.csv> [consulta...]
              java -jar buscador.jar --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «quintanadelaserena» atopa a «Quintana de la Serena».
            """);
}
