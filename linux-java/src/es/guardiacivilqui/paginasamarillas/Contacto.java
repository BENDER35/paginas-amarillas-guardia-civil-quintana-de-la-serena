package es.guardiacivilqui.paginasamarillas;

/**
 * Una fila de datos/contactos.csv.
 * Es un "record": una clase inmutable y concisa (Java 16+).
 * Los campos vacíos del CSV llegan como "" (nunca null) gracias a Datos.cargar.
 */
public record Contacto(
        String id,
        String tipo,          // "servicio" o "persona"
        String nombre,
        String cargoArea,
        String telefono,
        String email,
        String direccion,
        String horario,
        String notas,
        String fuente) {

    /** Texto completo sobre el que se busca (se normaliza en Buscador). */
    String haystack() {
        return String.join(" ", id, tipo, nombre, cargoArea, telefono,
                email, direccion, horario, notas, fuente);
    }

    String ficha() {
        StringBuilder sb = new StringBuilder();
        sb.append("[").append(id).append("] ").append(nombre);
        if (!cargoArea.isBlank()) sb.append("\n    ").append(cargoArea);
        if (!telefono.isBlank()) sb.append("\n    ☎ ").append(telefono);
        if (!email.isBlank()) sb.append("\n    ✉ ").append(email);
        if (!direccion.isBlank()) sb.append("\n    ⌂ ").append(direccion.replace('|', ' '));
        if (!horario.isBlank()) sb.append("\n    ⏰ ").append(horario);
        if (!notas.isBlank()) sb.append("\n    ").append(notas);
        return sb.toString();
    }
}
