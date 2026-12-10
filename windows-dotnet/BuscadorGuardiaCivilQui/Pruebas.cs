namespace BuscadorGuardiaCivilQui;

/// <summary>
/// Pruebas automáticas sin dependencias (se ejecutan con: --pruebas).
/// Mismos casos que Pruebas.java: si algo cambia en una versión,
/// la otra lo detecta. Código de salida 1 si hay fallos.
/// </summary>
public static class Pruebas
{
    private static int _fallos;
    private static void Ok(string nombre, bool cond)
    {
        Console.WriteLine((cond ? "  OK   " : "  FALLO") + " " + nombre);
        if (!cond) _fallos++;
    }

    public static int Ejecutar(List<Contacto> d, string? datosRuta)
    {
        _fallos = 0;
        Console.WriteLine("Contactos cargados: " + d.Count);
        Ok("carga >=24 contactos (servicios + personas)", d.Count >= 24);
        Ok("hay personas de referencia (por cargo)", d.Any(c => c.Tipo == "persona"));
        Ok("hay servicios", d.Any(c => c.Tipo == "servicio"));
        Ok("todos con id y nombre", d.All(c => !string.IsNullOrWhiteSpace(c.Id) && !string.IsNullOrWhiteSpace(c.Nombre)));
        Ok("todos con fuente verificada", d.All(c =>
            c.Fuente.StartsWith("https://web.guardiacivil.es")
            || c.Fuente.StartsWith("https://sede.guardiacivil.gob.es")
            || c.Fuente.StartsWith("https://administracion.gob.es")));
        Ok("ninguna persona inventa un nombre propio (todas por cargo)",
            d.Where(c => c.Tipo == "persona").All(c => c.Notas.Contains("no publicado") || c.Notas.Contains("sin nombre publicado")));

        var calle = Buscador.Buscar(d, "ermita", null);
        Ok("buscar 'ermita' encuentra la unidad local (S01)", calle.Count > 0 && calle.Any(c => c.Id == "S01"));
        Ok("'ERMITA' en mayúsculas también encuentra", Buscador.Buscar(d, "ERMITA", null).Count > 0);

        var trafico = Buscador.Buscar(d, "trafico", "persona");
        Ok("'trafico' sin acento encuentra la referencia de tráfico (P03)", trafico.Count > 0 && trafico.Any(c => c.Id == "P03"));
        Ok("'tráfico' con acento también encuentra servicios", Buscador.Buscar(d, "tráfico", "servicio").Count > 0);

        Ok("buscar por teléfono 924786001 (unidad local) trae >=3", Buscador.Buscar(d, "924786001", null).Count >= 3);
        var armas = Buscador.Buscar(d, "armas", "servicio");
        Ok("'armas' solo servicios", armas.Count > 0 && armas.All(c => c.Tipo == "servicio"));
        var jefatura = Buscador.Buscar(d, "jefatura", "persona");
        Ok("'jefatura' encuentra P01 (solo personas)", jefatura.Count == 1 && jefatura[0].Id == "P01");
        Ok("consulta imposible -> lista vacía (no excepción)", Buscador.Buscar(d, "xyzzy-inexistente-123", null).Count == 0);
        var dos = Buscador.Buscar(d, "atencion victimas", null);
        Ok("búsqueda con dos términos (AND)", dos.Count > 0 && dos.All(c => Buscador.Normalizar(c.Haystack()).Contains("victim")));

        string[] extra = datosRuta != null ? new[] { "--datos", datosRuta } : Array.Empty<string>();
        int Salir(string[] a) => Program.Ejecutar(a.Concat(extra).ToArray());
        Ok("Main --buscar ermita sale 0", Salir(new[] { "--buscar", "ermita" }) == 0);
        Ok("Main sin resultados sale 2", Salir(new[] { "--buscar", "xyzzy-inexistente-123" }) == 2);
        Ok("Main --ayuda sale 0", Salir(new[] { "--ayuda" }) == 0);
        Ok("Main --listar --tipo persona sale 0", Salir(new[] { "--listar", "--tipo", "persona" }) == 0);
        Ok("Main --idioma en --buscar sale 0", Salir(new[] { "--buscar", "ermita", "--idioma", "en" }) == 0);
        Ok("Main --idioma eu --buscar sale 0", Salir(new[] { "--buscar", "ermita", "--idioma", "eu" }) == 0);
        Ok("Main --idioma ast --buscar sale 0", Salir(new[] { "--buscar", "ermita", "--idioma", "ast" }) == 0);
        Ok("Main --exportar crea el fichero", Salir(new[] { "--exportar", "prueba-export.csv", "--buscar", "trafico" }) == 0
                && File.ReadAllLines("prueba-export.csv").Length >= 2);
        try { File.Delete("prueba-export.csv"); } catch { /* sin importancia */ }
        Ok("Main opción desconocida sale 1", Salir(new[] { "--opcion-rara" }) == 1);

        Console.WriteLine(_fallos == 0 ? "\nTODAS LAS PRUEBAS PASAN ✅" : "\nFALLOS: " + _fallos + " ❌");
        return _fallos == 0 ? 0 : 1;
    }
}
