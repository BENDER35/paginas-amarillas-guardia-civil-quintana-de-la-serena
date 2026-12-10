namespace BuscadorGuardiaCivilQui;

/// <summary>
/// Buscador de contactos y personas de referencia de la
/// Guardia Civil de Quintana de la Serena — versión Windows/.NET (consola; funciona igual en
/// Linux/macOS para poder probarla y enseñarla en cualquier sitio).
///
///   BuscadorGuardiaCivilQui.exe --listar --tipo persona
///   BuscadorGuardiaCivilQui.exe --buscar ermita
///   BuscadorGuardiaCivilQui.exe --pruebas        (pruebas automáticas)
///   BuscadorGuardiaCivilQui.exe                  (modo interactivo)
///
/// Códigos de salida: 0 = correcto, 1 = error de uso/datos, 2 = sin resultados.
/// </summary>
public static class Program
{
    public static int Main(string[] args) => Ejecutar(args);

    public static int Ejecutar(string[] args)
    {
        string idiomaCod = "es";
        string? datosRuta = null, tipo = null, modo = null, exportar = null;
        var consulta = new List<string>();

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--ayuda":
                case "-h":
                case "--help":
                    modo = "ayuda"; break;
                case "--listar": modo = "listar"; break;
                case "--buscar": if (exportar == null) modo = "buscar"; break;
                case "--pruebas": modo = "pruebas"; break;
                case "--exportar":
                    modo = "exportar";
                    if (i + 1 >= args.Length) { Console.Error.WriteLine("--exportar necesita un fichero"); return 1; }
                    exportar = args[++i]; break;
                case "--idioma":
                case "--lang":
                    if (i + 1 >= args.Length) { Console.Error.WriteLine("--idioma necesita un valor"); return 1; }
                    idiomaCod = args[++i]; break;
                case "--datos":
                    if (i + 1 >= args.Length) { Console.Error.WriteLine("--datos necesita una ruta"); return 1; }
                    datosRuta = args[++i]; break;
                case "--tipo":
                    if (i + 1 >= args.Length) { Console.Error.WriteLine("--tipo necesita servicio|persona"); return 1; }
                    tipo = args[++i]; break;
                default:
                    if (args[i].StartsWith("--")) { Console.Error.WriteLine("Opción desconocida: " + args[i]); return 1; }
                    modo ??= "buscar";
                    consulta.Add(args[i]); break;
            }
        }

        Idioma idioma = Idioma.De(idiomaCod);
        if (modo == "ayuda") { Console.WriteLine(idioma.Get("uso")); return 0; }

        List<Contacto> datos;
        try { datos = Datos.Cargar(datosRuta); }
        catch (Exception e) { Console.Error.WriteLine("Error: " + e.Message); return 1; }

        if (modo == "pruebas") return Pruebas.Ejecutar(datos, datosRuta);

        try
        {
            if (modo == null) return Interactivo(datos, idioma);
            if (modo == "exportar")
            {
                var r = Buscador.Buscar(datos, string.Join(" ", consulta), tipo);
                Datos.ExportarCsv(r, exportar!);
                Console.WriteLine($"{idioma.Get("exportado")} {exportar} ({r.Count})");
                return 0;
            }
            var res = modo == "listar"
                ? Buscador.Buscar(datos, "", tipo)
                : Buscador.Buscar(datos, string.Join(" ", consulta), tipo);
            Imprimir(res, idioma);
            return res.Count == 0 ? 2 : 0;
        }
        catch (Exception e) { Console.Error.WriteLine("Error: " + e.Message); return 1; }
    }

    private static void Imprimir(List<Contacto> r, Idioma idioma)
    {
        Console.WriteLine(idioma.Get("titulo"));
        Console.WriteLine(new string('=', 60));
        if (r.Count == 0)
        {
            Console.WriteLine(idioma.Get("sinResultados"));
        }
        else
        {
            Console.WriteLine($"{r.Count} {idioma.Get("resultados")}:");
            foreach (var c in r) Console.WriteLine(c.Ficha() + "\n");
        }
        Console.WriteLine(idioma.Get("fuente"));
    }

    private static int Interactivo(List<Contacto> datos, Idioma idioma)
    {
        Console.WriteLine(idioma.Get("titulo"));
        Console.WriteLine($"{datos.Count} {idioma.Get("cargados")}. {idioma.Get("ayudaInter")}");
        while (true)
        {
            Console.Write(idioma.Get("prompt"));
            string? linea = Console.ReadLine();
            if (linea == null) return 0;
            string baja = Buscador.Normalizar(linea);
            if (baja.Length == 0) continue;
            if (baja is "salir" or "exit") return 0;
            else if (baja is "ayuda" or "help") Console.WriteLine(idioma.Get("uso"));
            else if (baja is "listar" or "list") Imprimir(Buscador.Buscar(datos, "", null), idioma);
            else if (baja == "servicios") Imprimir(Buscador.Buscar(datos, "", "servicio"), idioma);
            else if (baja == "personas") Imprimir(Buscador.Buscar(datos, "", "persona"), idioma);
            else Imprimir(Buscador.Buscar(datos, linea, null), idioma);
        }
    }
}
