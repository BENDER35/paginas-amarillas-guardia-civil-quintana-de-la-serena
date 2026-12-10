package es.guardiacivilqui.paginasamarillas;

import java.nio.file.Files;
import java.nio.file.Path;
import java.util.List;

/**
 * Pruebas automáticas sin dependencias (se ejecutan con probar.sh).
 * Si algo falla, el proceso termina con código 1 y un mensaje claro.
 * Equivalente en .NET: windows-dotnet/BuscadorGuardiaCivilQui/Pruebas.cs (--pruebas)
 */
public final class Pruebas {
    static int fallos = 0;
    static void ok(String nombre, boolean cond) {
        System.out.println((cond ? "  OK   " : "  FALLO") + " " + nombre);
        if (!cond) fallos++;
    }

    static boolean fuenteOk(String f) {
        return f.startsWith("https://web.guardiacivil.es")
                || f.startsWith("https://sede.guardiacivil.gob.es")
                || f.startsWith("https://administracion.gob.es");
    }

    public static void main(String[] args) throws Exception {
        String ruta = args.length > 0 ? args[0] : null;
        List<Contacto> d = Datos.cargar(ruta);
        System.out.println("Contactos cargados: " + d.size());
        ok("carga >=24 contactos (servicios + personas)", d.size() >= 24);
        ok("hay personas de referencia (por cargo)", d.stream().anyMatch(c -> c.tipo().equals("persona")));
        ok("hay servicios", d.stream().anyMatch(c -> c.tipo().equals("servicio")));
        ok("todos con id y nombre", d.stream().allMatch(c -> !c.id().isBlank() && !c.nombre().isBlank()));
        ok("todos con fuente verificada", d.stream().allMatch(c -> fuenteOk(c.fuente())));
        ok("ninguna persona inventa un nombre propio (todas por cargo)",
                d.stream().filter(c -> c.tipo().equals("persona"))
                        .allMatch(c -> c.notas().contains("no publicado") || c.notas().contains("sin nombre publicado")));

        var calle = Buscador.buscar(d, "ermita", null);
        ok("buscar 'ermita' encuentra la unidad local (S01)", !calle.isEmpty()
                && calle.stream().anyMatch(c -> c.id().equals("S01")));
        ok("'ERMITA' en mayúsculas también encuentra", !Buscador.buscar(d, "ERMITA", null).isEmpty());

        var trafico = Buscador.buscar(d, "trafico", "persona");
        ok("'trafico' sin acento encuentra la referencia de tráfico (P03)", !trafico.isEmpty()
                && trafico.stream().anyMatch(c -> c.id().equals("P03")));
        ok("'tráfico' con acento también encuentra servicios", !Buscador.buscar(d, "tráfico", "servicio").isEmpty());

        ok("buscar por teléfono 924786001 (unidad local) trae >=3", Buscador.buscar(d, "924786001", null).size() >= 3);
        var armas = Buscador.buscar(d, "armas", "servicio");
        ok("'armas' solo servicios", !armas.isEmpty()
                && armas.stream().allMatch(c -> c.tipo().equals("servicio")));
        var jefatura = Buscador.buscar(d, "jefatura", "persona");
        ok("'jefatura' encuentra P01 (solo personas)", jefatura.size() == 1 && jefatura.get(0).id().equals("P01"));
        var ninguna = Buscador.buscar(d, "xyzzy-inexistente-123", null);
        ok("consulta imposible -> lista vacía (no excepción)", ninguna.isEmpty());
        var dos = Buscador.buscar(d, "atencion victimas", null);
        ok("búsqueda con dos términos (AND)", !dos.isEmpty()
                && dos.stream().allMatch(c -> Buscador.normalizar(c.haystack()).contains("victim")));

        ok("Main --buscar ermita sale 0", Main.ejecutar(new String[]{"--buscar", "ermita"}) == 0);
        ok("Main sin resultados sale 2", Main.ejecutar(new String[]{"--buscar", "xyzzy-inexistente-123"}) == 2);
        ok("Main --ayuda sale 0", Main.ejecutar(new String[]{"--ayuda"}) == 0);
        ok("Main --listar --tipo persona sale 0",
                Main.ejecutar(new String[]{"--listar", "--tipo", "persona"}) == 0);
        ok("Main --idioma en --buscar sale 0",
                Main.ejecutar(new String[]{"--buscar", "ermita", "--idioma", "en"}) == 0);
        ok("Main --idioma eu --buscar sale 0",
                Main.ejecutar(new String[]{"--buscar", "ermita", "--idioma", "eu"}) == 0);
        ok("Main --idioma ast --buscar sale 0",
                Main.ejecutar(new String[]{"--buscar", "ermita", "--idioma", "ast"}) == 0);
        Path tmp = Path.of("prueba-export.csv");
        ok("Main --exportar crea el fichero",
                Main.ejecutar(new String[]{"--exportar", tmp.toString(), "--buscar", "trafico"}) == 0
                        && Files.readAllLines(tmp).size() >= 2);
        Files.deleteIfExists(tmp);
        ok("Main opción desconocida sale 1", Main.ejecutar(new String[]{"--opcion-rara"}) == 1);

        System.out.println(fallos == 0 ? "\nTODAS LAS PRUEBAS PASAN ✅" : "\nFALLOS: " + fallos + " ❌");
        if (fallos > 0) System.exit(1);
    }
}
