namespace BuscadorGuardiaCivilQui;

/// <summary>
/// Carga datos/contactos.csv (';' como separador, UTF-8, fila 1 = cabecera).
/// Busca el CSV junto al ejecutable, en la raíz del repo o en la carpeta
/// superior, para que el .exe de Windows funcione desde cualquier sitio.
/// </summary>
public static class Datos
{
    public static IEnumerable<string> RutasCandidatas(string? rutaExplicita)
    {
        if (!string.IsNullOrWhiteSpace(rutaExplicita)) yield return rutaExplicita;
        string? env = Environment.GetEnvironmentVariable("GUARDIACIVILQUINTANADELASERENA_DATOS");
        if (!string.IsNullOrWhiteSpace(env)) yield return env;
        string exe = AppContext.BaseDirectory;
        yield return Path.Combine(exe, "datos", "contactos.csv");
        yield return Path.Combine(exe, "..", "datos", "contactos.csv");
        yield return Path.Combine(exe, "..", "..", "..", "datos", "contactos.csv");
        yield return Path.Combine(exe, "..", "..", "..", "..", "..", "datos", "contactos.csv");
        yield return Path.Combine(Directory.GetCurrentDirectory(), "datos", "contactos.csv");
        yield return Path.Combine(Directory.GetCurrentDirectory(), "..", "datos", "contactos.csv");
        yield return Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "datos", "contactos.csv");
        yield return "contactos.csv";
    }

    public static List<Contacto> Cargar(string? rutaExplicita)
    {
        foreach (string p in RutasCandidatas(rutaExplicita))
        {
            if (File.Exists(p)) return CargarArchivo(new FileInfo(p).FullName);
        }
        throw new FileNotFoundException(
            "No se encuentra contactos.csv. Pruébalo con --datos <ruta> o ejecuta desde la raíz del proyecto.");
    }

    public static List<Contacto> CargarArchivo(string ruta)
    {
        string[] lineas = File.ReadAllLines(ruta, System.Text.Encoding.UTF8);
        var salida = new List<Contacto>();
        for (int i = 1; i < lineas.Length; i++)   // i=1: salta la cabecera
        {
            string linea = lineas[i].Trim();
            if (linea.Length == 0 || linea.StartsWith("#")) continue;
            string[] f = linea.Split(';');
            if (f.Length < 10)
                throw new InvalidDataException($"Fila {i + 1} con {f.Length} campos (se esperaban 10): {linea}");
            for (int j = 0; j < f.Length; j++) f[j] = f[j].Trim();
            salida.Add(new Contacto(f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7], f[8], f[9]));
        }
        return salida;
    }

    public static void ExportarCsv(List<Contacto> datos, string destino)
    {
        var sb = new System.Text.StringBuilder("id;tipo;nombre;cargo_area;telefono;email;direccion;horario;notas;fuente\n");
        foreach (var c in datos)
        {
            sb.Append(string.Join(";", c.Id, c.Tipo, c.Nombre, c.CargoArea, c.Telefono,
                c.Email, c.Direccion, c.Horario, c.Notas, c.Fuente)).Append('\n');
        }
        File.WriteAllText(destino, sb.ToString(), System.Text.Encoding.UTF8);
    }
}
