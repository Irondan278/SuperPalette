using Microsoft.CommandPalette.Extensions.Toolkit;

namespace TaskImporterExtension;

/// <summary>
/// Segoe Fluent glyphs, named once so the pages read in words rather than in
/// code points.
/// </summary>
internal static class Icons
{
    public static IconInfo Add { get; } = new("");

    public static IconInfo Clipboard { get; } = new("");

    public static IconInfo Timer { get; } = new("");

    public static IconInfo Play { get; } = new("");

    public static IconInfo Stop { get; } = new("");

    public static IconInfo Pause { get; } = new("\uE769");

    public static IconInfo Done { get; } = new("");

    public static IconInfo Warning { get; } = new("");

    public static IconInfo Link { get; } = new("");

    public static IconInfo Hint { get; } = new("");
}
