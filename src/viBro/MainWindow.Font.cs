using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using ViBro.Settings;

namespace ViBro;

// Font of the file list and the folder tree (1.20.0, [Appearance] ListFont / ListFontSize): one font and
// one size for both, chosen with the button next to Theme. Unset = the theme's font and size. The value
// is set on the lists (headers included) and in the item styles, because the Fluent item styles set
// their own font size, which would otherwise win over the inherited one.
public partial class MainWindow
{
    /// <summary>Drops a font that is not installed (warning) and applies the saved one.</summary>
    private void InitListFont()
    {
        if (_settings.ListFont is string name && !IsFontInstalled(name))
        {
            _warnings.Add($"{AppSettings.FileName}: [Appearance] ListFont={name}: font not installed; default used.");
            _settings.ListFont = null;
        }
        ApplyListFontToLists(_settings.ListFont, _settings.ListFontSize);
    }

    internal static bool IsFontInstalled(string name) =>
        Fonts.SystemFontFamilies.Any(f => string.Equals(f.Source, name, StringComparison.OrdinalIgnoreCase));

    private void AddListFontSetters(Style style)
    {
        if (_settings.ListFont is string f) style.Setters.Add(new Setter(FontFamilyProperty, new FontFamily(f)));
        if (_settings.ListFontSize is double s) style.Setters.Add(new Setter(FontSizeProperty, s));
    }

    private void ApplyListFontToLists(string? family, double? size)
    {
        foreach (var c in new System.Windows.Controls.Control[] { FileList, FolderTree })
        {
            if (family != null) c.FontFamily = new FontFamily(family);
            else c.ClearValue(FontFamilyProperty);
            if (size is double s) c.FontSize = s;
            else c.ClearValue(FontSizeProperty);
        }
    }

    /// <summary>Applies a font to the lists now (also the live preview of the dialog).</summary>
    private void ApplyListFont(string? family, double? size)
    {
        _settings.ListFont = family;
        _settings.ListFontSize = size;
        ApplyListFontToLists(family, size);
        ApplyItemStyles(); // the item styles carry the font too
        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, AutoSizeColumns); // 1.22.0: wider or narrower text
    }

    private void FontButton_Click(object sender, RoutedEventArgs e)
    {
        string? oldFamily = _settings.ListFont;
        double? oldSize = _settings.ListFontSize;
        var dialog = new FontDialog(this, oldFamily, oldSize, ApplyListFont);
        if (dialog.ShowDialog() == true)
        {
            ApplyListFont(dialog.ResultFamily, dialog.ResultSize);
            SetStatus($"List font: {dialog.ResultFamily ?? "default"}, {(dialog.ResultSize is double s ? s.ToString("0.#") + " pt" : "default size")}");
        }
        else
        {
            ApplyListFont(oldFamily, oldSize); // the preview is undone
        }
    }
}
