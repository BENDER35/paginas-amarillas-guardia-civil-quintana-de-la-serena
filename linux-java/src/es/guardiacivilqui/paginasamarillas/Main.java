package es.guardiacivilqui.paginasamarillas;

import java.io.IOException;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;
import java.util.Scanner;

/**
 * Buscador de contactos y personas de referencia de la
 * Guardia Civil de Quintana de la Serena — versión Linux/Java.
 *
 * Ejemplos:
 *   java -jar buscador.jar --listar --tipo persona
 *   java -jar buscador.jar --buscar ermita
 *   java -jar buscador.jar --buscar trafico --idioma es
 *   java -jar buscador.jar            (modo interactivo)
 *
 * Códigos de salida: 0 = correcto / con resultados, 1 = error de uso o de
 * datos, 2 = sin resultados. Así los scripts pueden distinguir los casos.
 */
public final class Main {
    private Main() {}

    public static void main(String[] args) {
        int codigo = ejecutar(args);
        if (codigo != 0) System.exit(codigo);
    }

    public static int ejecutar(String[] args) {
        String idiomaCod = "es", datosRuta = null, tipo = null, modo = null;
        List<String> consulta = new ArrayList<>();
        String exportar = null;

        for (int i = 0; i < args.length; i++) {
            switch (args[i]) {
                case "--ayuda", "-h", "--help" -> modo = "ayuda";
                case "--listar" -> modo = "listar";
                case "--buscar" -> { if (exportar == null) modo = "buscar"; }
                case "--exportar" -> {
                    modo = "exportar";
                    if (i + 1 >= args.length) { System.err.println("--exportar necesita un fichero"); return 1; }
                    exportar = args[++i];
                }
                case "--idioma", "--lang" -> {
                    if (i + 1 >= args.length) { System.err.println("--idioma necesita un valor"); return 1; }
                    idiomaCod = args[++i];
                }
                case "--datos" -> {
                    if (i + 1 >= args.length) { System.err.println("--datos necesita una ruta"); return 1; }
                    datosRuta = args[++i];
                }
                case "--tipo" -> {
                    if (i + 1 >= args.length) { System.err.println("--tipo necesita servicio|persona"); return 1; }
                    tipo = args[++i];
                }
                default -> {
                    if (args[i].startsWith("--")) { System.err.println("Opción desconocida: " + args[i]); return 1; }
                    if (modo == null) modo = "buscar";
                    consulta.add(args[i]);
                }
            }
        }

        Idioma idioma = Idioma.de(idiomaCod);
        if ("ayuda".equals(modo)) { System.out.println(idioma.get("uso")); return 0; }

        List<Contacto> datos;
        try {
            datos = Datos.cargar(datosRuta);
        } catch (IOException e) {
            System.err.println("Error: " + e.getMessage());
            return 1;
        }

        try {
            if (modo == null) return interactivo(datos, idioma);
            if ("exportar".equals(modo)) {
                var r = Buscador.buscar(datos, String.join(" ", consulta), tipo);
                Datos.exportarCsv(r, Path.of(exportar));
                System.out.println(idioma.get("exportado") + " " + exportar + " (" + r.size() + ")");
                return 0;
            }
            var r = "listar".equals(modo)
                    ? Buscador.buscar(datos, "", tipo)
                    : Buscador.buscar(datos, String.join(" ", consulta), tipo);
            imprimir(r, idioma);
            return r.isEmpty() ? 2 : 0;
        } catch (IOException e) {
            System.err.println("Error: " + e.getMessage());
            return 1;
        }
    }

    static void imprimir(List<Contacto> r, Idioma idioma) {
        System.out.println(idioma.get("titulo"));
        System.out.println("=".repeat(60));
        if (r.isEmpty()) {
            System.out.println(idioma.get("sinResultados"));
        } else {
            System.out.println(r.size() + " " + idioma.get("resultados") + ":");
            for (Contacto c : r) System.out.println(c.ficha() + "\n");
        }
        System.out.println(idioma.get("fuente"));
    }

    static int interactivo(List<Contacto> datos, Idioma idioma) {
        System.out.println(idioma.get("titulo"));
        System.out.println(datos.size() + " " + idioma.get("cargados") + ". "
                + idioma.get("ayudaInter"));
        Scanner sc = new Scanner(System.in, "UTF-8");
        while (true) {
            System.out.print(idioma.get("prompt"));
            if (!sc.hasNextLine()) return 0;
            String linea = sc.nextLine().trim();
            String baja = Buscador.normalizar(linea);
            if (baja.isEmpty()) continue;
            if (baja.equals(idioma.get("salir")) || baja.equals("exit") || baja.equals("salir")) {
                return 0;
            } else if (baja.equals("ayuda") || baja.equals("help")) {
                System.out.println(idioma.get("uso"));
            } else if (baja.equals("listar") || baja.equals("list")) {
                imprimir(Buscador.buscar(datos, "", null), idioma);
            } else if (baja.equals("servicios")) {
                imprimir(Buscador.buscar(datos, "", "servicio"), idioma);
            } else if (baja.equals("personas")) {
                imprimir(Buscador.buscar(datos, "", "persona"), idioma);
            } else {
                imprimir(Buscador.buscar(datos, linea, null), idioma);
            }
        }
    }
}
