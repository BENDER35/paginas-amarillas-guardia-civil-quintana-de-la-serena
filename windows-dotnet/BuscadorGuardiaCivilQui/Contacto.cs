namespace BuscadorGuardiaCivilQui;

/// <summary>Una fila de datos/contactos.csv. En C# es un "record" inmutable y conciso.</summary>
public record Contacto(
    string Id,
    string Tipo,          // "servicio" o "persona"
    string Nombre,
    string CargoArea,
    string Telefono,
    string Email,
    string Direccion,
    string Horario,
    string Notas,
    string Fuente)
{
    /// <summary>Texto completo sobre el que se busca (se normaliza en Buscador).</summary>
    public string Haystack() =>
        string.Join(" ", Id, Tipo, Nombre, CargoArea, Telefono, Email, Direccion, Horario, Notas, Fuente);

    public string Ficha()
    {
        var sb = new System.Text.StringBuilder();
        sb.Append('[').Append(Id).Append("] ").Append(Nombre);
        if (!string.IsNullOrWhiteSpace(CargoArea)) sb.Append("\n    ").Append(CargoArea);
        if (!string.IsNullOrWhiteSpace(Telefono)) sb.Append("\n    ☎ ").Append(Telefono);
        if (!string.IsNullOrWhiteSpace(Email)) sb.Append("\n    ✉ ").Append(Email);
        if (!string.IsNullOrWhiteSpace(Direccion)) sb.Append("\n    ⌂ ").Append(Direccion.Replace('|', ' '));
        if (!string.IsNullOrWhiteSpace(Horario)) sb.Append("\n    ⏰ ").Append(Horario);
        if (!string.IsNullOrWhiteSpace(Notas)) sb.Append("\n    ").Append(Notas);
        return sb.ToString();
    }
}
