using System.Windows;

namespace BuildingFees.Services;

/// <summary>
/// Resolves localised strings from the currently active merged ResourceDictionary.
/// Swap the active language by calling <see cref="SetLanguage"/>.
/// </summary>
public static class Loc
{
    // ── supported language codes ─────────────────────────────────────────
    private const string LangEn = "en";
    private const string LangGr = "gr";

    private static readonly Dictionary<string, string> ResourcePaths = new()
    {
        [LangEn] = "Resources/Strings.en.xaml",
        [LangGr] = "Resources/Strings.gr.xaml"
    };

    private static string _current = LangEn;
    private static ResourceDictionary? _dict;

    // ── public surface ───────────────────────────────────────────────────

    /// <summary>Switch the UI language at runtime (rebuilds the window to apply).</summary>
    public static void SetLanguage(string languageCode)
    {
        if (!ResourcePaths.ContainsKey(languageCode)) return;
        _current = languageCode;

        // Remove the old strings dictionary and add the new one
        var appDicts = Application.Current.Resources.MergedDictionaries;
        var old = appDicts.FirstOrDefault(d =>
            d.Source != null && d.Source.OriginalString.Contains("Strings."));
        if (old != null) appDicts.Remove(old);

        var newDict = new ResourceDictionary
        {
            Source = new Uri(ResourcePaths[_current], UriKind.Relative)
        };
        appDicts.Add(newDict);
        _dict = newDict;
    }

    /// <summary>Returns the localised string for <paramref name="key"/>.</summary>
    public static string Get(string key)
    {
        _dict ??= Application.Current.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Strings."));

        return _dict != null && _dict.Contains(key)
            ? _dict[key]?.ToString() ?? $"[{key}]"
            : Application.Current.TryFindResource(key)?.ToString() ?? $"[{key}]";
    }

    /// <summary>Shortcut: formatted string.</summary>
    public static string GetF(string key, params object[] args)
        => string.Format(Get(key), args);

    public static string CurrentLanguage => _current;
    public static bool IsGreek => _current == LangGr;
}
