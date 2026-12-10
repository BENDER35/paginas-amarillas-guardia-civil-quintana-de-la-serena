package es.guardiacivilqui.paginasamarillas;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;

/**
 * Carga datos/contactos.csv (separador ';', UTF-8, primera fila = cabecera).
 * Sin dependencias externas: compila y funciona sin Maven ni internet.
 * Busca el CSV en rutas habituales para que el mismo .jar sirva desde
 * la raíz del repo, desde linux-java/ o desde la carpeta Documentos.
 */
public final class Datos {
    private Datos() {}

    public static List<Path> rutasCandidatas(String rutaExplicita) {
        List<Path> r = new ArrayList<>();
        if (rutaExplicita != null && !rutaExplicita.isBlank()) r.add(Path.of(rutaExplicita));
        String prop = System.getProperty("datos.ruta");
        if (prop != null && !prop.isBlank()) r.add(Path.of(prop));
        String env = System.getenv("GUARDIACIVILQUINTANADELASERENA_DATOS");
        if (env != null && !env.isBlank()) r.add(Path.of(env));
        r.add(Path.of("datos/contactos.csv"));
        r.add(Path.of("../datos/contactos.csv"));
        r.add(Path.of("../../datos/contactos.csv"));
        r.add(Path.of("contactos.csv"));
        return r;
    }

    public static List<Contacto> cargar(String rutaExplicita) throws IOException {
        for (Path p : rutasCandidatas(rutaExplicita)) {
            if (Files.isRegularFile(p)) return cargar(p);
        }
        throw new IOException("No se encuentra contactos.csv. Pruébalo con --datos <ruta> "
                + "o ejecuta desde la raíz del proyecto (ver GUIA DIDACTICA).");
    }

    public static List<Contacto> cargar(Path ruta) throws IOException {
        List<String> lineas = Files.readAllLines(ruta, StandardCharsets.UTF_8);
        List<Contacto> out = new ArrayList<>();
        for (int i = 1; i < lineas.size(); i++) {           // i=1: salta la cabecera
            String linea = lineas.get(i).trim();
            if (linea.isEmpty() || linea.startsWith("#")) continue;
            String[] f = linea.split(";", -1);              // -1 conserva campos vacíos
            if (f.length < 10) throw new IOException(
                    "Fila " + (i + 1) + " con " + f.length + " campos (se esperaban 10): " + linea);
            for (int j = 0; j < f.length; j++) f[j] = f[j].trim();
            out.add(new Contacto(f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7], f[8], f[9]));
        }
        return out;
    }

    public static void exportarCsv(List<Contacto> datos, Path destino) throws IOException {
        StringBuilder sb = new StringBuilder(
                "id;tipo;nombre;cargo_area;telefono;email;direccion;horario;notas;fuente\n");
        for (Contacto c : datos) {
            sb.append(String.join(";", c.id(), c.tipo(), c.nombre(), c.cargoArea(),
                    c.telefono(), c.email(), c.direccion(), c.horario(), c.notas(), c.fuente()))
              .append('\n');
        }
        Files.writeString(destino, sb.toString(), StandardCharsets.UTF_8);
    }
}
