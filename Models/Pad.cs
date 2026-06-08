namespace GPads.Models;

/// <summary>
/// Representa un pad de fondo (background pad) con su tonalidad mayor/menor relativa,
/// el archivo .mp3 asociado y el color neón usado en la interfaz.
/// </summary>
public sealed record Pad(
    string Id,
    string MajorKey,
    string MinorKey,
    string FileName,
    string NeonColor,
    string Image)
{
    /// <summary>Etiqueta corta mostrada en el pad, p. ej. "A / F#m".</summary>
    public string ShortLabel => $"{MajorKey} / {MinorKey}";
}

/// <summary>
/// Catálogo estático de los 12 pads. El orden sigue el círculo cromático
/// empezando en A para que la cuadrícula sea predecible para el pianista.
///
/// Nota: los nombres de archivo deben coincidir EXACTAMENTE con los .mp3 en
/// Resources/Raw/Pads/ (algunos incluyen un espacio antes de ".mp3"). El prefijo
/// "Pads/" corresponde al LogicalName generado por el MauiAsset (RecursiveDir).
/// </summary>
public static class PadCatalog
{
    public static readonly IReadOnlyList<Pad> All = new[]
    {
        // El campo Image apunta a un botón neón recortado de Buttons_Neon.png
        // (wwwroot/img/buttons/), elegido por cercanía de color con NeonColor.
        new Pad("A",  "A",  "F#m", "Pads/PAD OMNISPHERE A Y F#m .mp3",  "#00E5FF", "img/buttons/btn-04.png"), // cian
        new Pad("A#", "A#", "Gm",  "Pads/PAD OMNISPHERE A# Y Gm .mp3",  "#FF00E5", "img/buttons/btn-01.png"), // magenta
        new Pad("B",  "B",  "G#m", "Pads/PAD OMNISPHERE B Y G#m.mp3",   "#A6FF00", "img/buttons/btn-02.png"), // verde lima
        new Pad("C",  "C",  "Am",  "Pads/PAD OMNISPHERE C Y Am.mp3",    "#FF2D78", "img/buttons/btn-11.png"), // rosa
        new Pad("C#", "C#", "A#m", "Pads/PAD OMNISPHERE C# Y A#m.mp3",  "#FFE600", "img/buttons/btn-03.png"), // amarillo
        new Pad("D",  "D",  "Bm",  "Pads/PAD OMNISPHERE D Y Bm.mp3",    "#2D7BFF", "img/buttons/btn-05.png"), // azul eléctrico
        new Pad("D#", "D#", "Cm",  "Pads/PAD OMNISPHERE D# Y Cm.mp3",   "#FF7A00", "img/buttons/btn-06.png"), // naranja
        new Pad("E",  "E",  "C#m", "Pads/PAD OMNISPHERE E Y C#m .mp3",  "#9D00FF", "img/buttons/btn-09.png"), // violeta
        new Pad("F",  "F",  "Dm",  "Pads/PAD OMNISPHERE F Y Dm .mp3",   "#00FF94", "img/buttons/btn-08.png"), // verde menta
        new Pad("F#", "F#", "D#m", "Pads/PAD OMNISPHERE F# Y D#m .mp3", "#FF0040", "img/buttons/btn-10.png"), // rojo neón
        new Pad("G",  "G",  "Em",  "Pads/PAD OMNISPHERE G Y Em .mp3",   "#00FFD1", "img/buttons/btn-07.png"), // turquesa
        new Pad("G#", "G#", "Fm",  "Pads/PAD OMNISPHERE G# Y Fm.mp3",   "#C8FF00", "img/buttons/btn-12.png"), // chartreuse
    };
}
