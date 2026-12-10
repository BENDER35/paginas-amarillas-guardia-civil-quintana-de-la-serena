using System.Globalization;
using System.Text;

namespace BuscadorGuardiaCivilQui;

/// <summary>
/// Búsqueda insensible a mayúsculas y a acentos (equivalente a Buscador.java).
/// "quintanadelaserena" y "MÓSTOLES" encuentran a "Quintana de la Serena".
/// Todos los términos deben aparecer en la ficha (lógica AND).
/// </summary>
public static class Buscador
{
    public static string Normalizar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return "";
        string descompuesto = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().ToLowerInvariant().Trim();
    }

    public static List<Contacto> Buscar(List<Contacto> datos, string consulta, string? tipoFiltro)
    {
        string q = Normalizar(consulta);
        string tipo = Normalizar(tipoFiltro);
        var resultado = new List<Contacto>();
        foreach (var c in datos)
        {
            if (!string.IsNullOrEmpty(tipo) && Normalizar(c.Tipo) != tipo) continue;
            if (q.Length == 0) { resultado.Add(c); continue; }
            string h = Normalizar(c.Haystack());
            bool ok = true;
            foreach (string termino in q.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!h.Contains(termino)) { ok = false; break; }
            }
            if (ok) resultado.Add(c);
        }
        return resultado;
    }
}
