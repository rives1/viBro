using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ViBro.Settings;
using ViBro.Util;

namespace ViBro;

/// <summary>Small modal dialogs built in code (delete confirmation, rename, name conflict, transfer progress, join).</summary>
internal static class DialogStyle
{
    public static void Apply(Window w, Window owner, string title)
    {
        w.Owner = owner;
        w.Title = title;
        w.SizeToContent = SizeToContent.Height;
        w.Width = 520;
        w.ResizeMode = ResizeMode.NoResize;
        w.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        w.ShowInTaskbar = false;
        ThemeManager.AttachWindow(w);
    }

    public static StackPanel Buttons(params Button[] buttons)
    {
        var p = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        foreach (var b in buttons)
        {
            b.MinWidth = 90;
            b.Margin = new Thickness(6, 0, 0, 0);
            b.Padding = new Thickness(10, 3, 10, 3);
            p.Children.Add(b);
        }
        return p;
    }
}

/// <summary>F2: edits the name only; the extension is kept. The caret starts at the beginning of the name, nothing selected. Enter confirms, Esc cancels.</summary>
internal sealed class RenameDialog : Window
{
    private readonly TextBox _box;
    private readonly TextBlock _error;
    private readonly string _extension;

    public string? ResultName { get; private set; }

    public RenameDialog(Window owner, string currentName, string? proposedStem = null, string? error = null)
    {
        DialogStyle.Apply(this, owner, "Rename");
        _extension = Path.GetExtension(currentName);

        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(new TextBlock { Text = "New name:", Margin = new Thickness(0, 0, 0, 4) });

        var row = new DockPanel();
        var ext = new TextBlock { Text = _extension, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0) };
        DockPanel.SetDock(ext, Dock.Right);
        row.Children.Add(ext);
        _box = new TextBox { Text = proposedStem ?? Path.GetFileNameWithoutExtension(currentName), Padding = new Thickness(2) };
        row.Children.Add(_box);
        panel.Children.Add(row);

        _error = new TextBlock
        {
            Foreground = Brushes.Firebrick,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 8, 0, 0),
            Text = error ?? "",
            Visibility = error == null ? Visibility.Collapsed : Visibility.Visible,
        };
        panel.Children.Add(_error);

        var ok = new Button { Content = "Rename", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        ok.Click += (_, _) => Confirm();
        panel.Children.Add(DialogStyle.Buttons(ok, cancel));
        Content = panel;

        Loaded += (_, _) =>
        {
            _box.Focus();
            _box.CaretIndex = 0; // at the beginning of the name, nothing selected (user's choice, 1.1.0)
        };
    }

    private void Confirm()
    {
        string stem = _box.Text;
        string? problem = FileOps.ValidateBaseName(stem, _extension);
        if (problem != null)
        {
            _error.Text = problem;
            _error.Visibility = Visibility.Visible;
            _box.Focus();
            return;
        }
        ResultName = stem + _extension;
        DialogResult = true;
    }
}

/// <summary>
/// Delete confirmation (replaces the MessageBox, which cannot be positioned): opens next to the mouse
/// pointer, inside the work area of that monitor. Enter = delete, Esc = keep the file.
/// </summary>
internal sealed class DeleteConfirmDialog : Window
{
    private DeleteConfirmDialog(Window owner, string title, string text, bool warning)
    {
        DialogStyle.Apply(this, owner, title);
        Width = 440;
        WindowStartupLocation = WindowStartupLocation.Manual;
        var panel = new StackPanel { Margin = new Thickness(12) };
        var message = new TextBlock { TextWrapping = TextWrapping.Wrap, Text = text };
        if (warning) message.Foreground = Brushes.DarkOrange; // permanent deletion (network)
        panel.Children.Add(message);
        var yes = new Button { Content = "Delete", IsDefault = true };
        var no = new Button { Content = "Cancel", IsCancel = true };
        yes.Click += (_, _) => DialogResult = true;
        panel.Children.Add(DialogStyle.Buttons(yes, no));
        Content = panel;
        Loaded += (_, _) =>
        {
            PlaceNearPointer();
            yes.Focus();
        };
    }

    public static bool Ask(Window owner, string title, string text, bool warning)
        => new DeleteConfirmDialog(owner, title, text, warning).ShowDialog() == true;

    /// <summary>Top-left corner just below-right of the pointer; moved inside the monitor's work area.</summary>
    private void PlaceNearPointer()
    {
        var source = PresentationSource.FromVisual(Owner);
        if (source?.CompositionTarget == null || !NativeMethods.GetCursorPos(out var cursor))
        {
            Left = Owner.Left + (Owner.ActualWidth - ActualWidth) / 2;
            Top = Owner.Top + (Owner.ActualHeight - ActualHeight) / 2;
            return;
        }
        var toDip = source.CompositionTarget.TransformFromDevice;
        Point p = toDip.Transform(new Point(cursor.X + 12, cursor.Y + 12));
        double left = p.X, top = p.Y;
        var area = NativeMethods.WorkAreaAt(cursor.X, cursor.Y);
        if (area is var (l, t, r, b))
        {
            Point min = toDip.Transform(new Point(l, t));
            Point max = toDip.Transform(new Point(r, b));
            left = Math.Max(min.X, Math.Min(left, max.X - ActualWidth));
            top = Math.Max(min.Y, Math.Min(top, max.Y - ActualHeight));
        }
        Left = left;
        Top = top;
    }
}

/// <summary>Name conflict at the move/copy destination. Overwrite is offered only as an explicit choice.</summary>
internal sealed class ConflictDialog : Window
{
    private ConflictChoice _choice = ConflictChoice.Cancel;

    private readonly CheckBox? _applyToAll;

    private ConflictDialog(Window owner, string fileName, string destFolder, string keepBothName, bool copy,
        bool multiple = false, int remaining = 0)
    {
        DialogStyle.Apply(this, owner, "File already exists");
        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Text = $"A file named \"{fileName}\" already exists in:\n{destFolder}\n\n" +
                   $"Keep both: the {(copy ? "copied" : "moved")} file is saved as \"{keepBothName}\".\n" +
                   "Overwrite: the existing file in the destination is replaced and cannot be recovered." +
                   (multiple ? "\nSkip: this file is left where it is; the others go on.\nCancel: nothing is " +
                               (copy ? "copied." : "moved.") : ""),
        });
        // Several files (1.7.0): the same choice can be used for the next conflicts.
        if (multiple && remaining > 0)
        {
            _applyToAll = new CheckBox
            {
                Content = $"Do the same for the next {(remaining == 1 ? "conflict" : remaining + " conflicts")}",
                Margin = new Thickness(0, 10, 0, 0),
            };
            panel.Children.Add(_applyToAll);
        }

        var keep = new Button { Content = "Keep both", IsDefault = true };
        var overwrite = new Button { Content = "Overwrite" };
        var skip = new Button { Content = "Skip" };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        keep.Click += (_, _) => { _choice = ConflictChoice.KeepBoth; DialogResult = true; };
        overwrite.Click += (_, _) => { _choice = ConflictChoice.Overwrite; DialogResult = true; };
        skip.Click += (_, _) => { _choice = ConflictChoice.Skip; DialogResult = true; };
        panel.Children.Add(multiple ? DialogStyle.Buttons(keep, overwrite, skip, cancel) : DialogStyle.Buttons(keep, overwrite, cancel));
        Content = panel;
        Loaded += (_, _) => keep.Focus();
    }

    public static ConflictChoice Ask(Window owner, string fileName, string destFolder, string keepBothName, bool copy = false)
        => Ask(owner, fileName, destFolder, keepBothName, copy, false, 0, out _);

    /// <summary>Several files: adds Skip and, if more conflicts follow, "Do the same for the next ones".</summary>
    public static ConflictChoice Ask(Window owner, string fileName, string destFolder, string keepBothName, bool copy,
        bool multiple, int remaining, out bool applyToAll)
    {
        var d = new ConflictDialog(owner, fileName, destFolder, keepBothName, copy, multiple, remaining);
        bool ok = d.ShowDialog() == true;
        applyToAll = ok && d._applyToAll?.IsChecked == true;
        return ok ? d._choice : ConflictChoice.Cancel;
    }
}

/// <summary>Progress of a long transfer, with cancellation. Closing the window also cancels.</summary>
internal sealed class ProgressDialog : Window
{
    private readonly ProgressBar _bar;
    private readonly TextBlock _percent;
    private readonly TextBlock _text;
    private readonly string _verb, _destFolder;
    private readonly CancellationTokenSource _cts;
    private bool _finished;

    public ProgressDialog(Window owner, string fileName, string destFolder, CancellationTokenSource cts, bool copy = false,
        string? verb = null, int files = 1)
    {
        verb ??= copy ? "Copying" : "Moving";
        _verb = verb;
        _destFolder = destFolder;
        DialogStyle.Apply(this, owner, verb + (files > 1 ? $" {files} files" : " file"));
        _cts = cts;
        var panel = new StackPanel { Margin = new Thickness(12) };
        _text = new TextBlock { TextWrapping = TextWrapping.Wrap, Text = $"{verb} \"{fileName}\"\nto {destFolder}" };
        panel.Children.Add(_text);
        _bar = new ProgressBar { Minimum = 0, Maximum = 1, Height = 18, Margin = new Thickness(0, 10, 0, 4) };
        panel.Children.Add(_bar);
        _percent = new TextBlock { Text = "0 %" };
        panel.Children.Add(_percent);
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        cancel.Click += (_, _) => RequestCancel();
        panel.Children.Add(DialogStyle.Buttons(cancel));
        Content = panel;
        Closing += (_, e) =>
        {
            if (_finished) return;
            e.Cancel = true; // stay open until the operation has really stopped
            RequestCancel();
        };
    }

    /// <summary>Several files: "file 3 of 12: \"name\"". The bar shows the whole transfer.</summary>
    public void SetFile(string fileLine) => _text.Text = $"{_verb} {fileLine}\nto {_destFolder}";

    public void Report(double fraction)
    {
        _bar.Value = Math.Clamp(fraction, 0, 1);
        _percent.Text = $"{_bar.Value * 100:0} %";
    }

    private void RequestCancel()
    {
        _percent.Text = "Cancelling...";
        _cts.Cancel();
    }

    public void Finish()
    {
        _finished = true;
        Close();
    }
}

/// <summary>
/// F8 (1.19.0): confirms the join, showing the videos in the order they will be joined, and asks the
/// name of the new file (proposed: first video + "+new-yyyyMMdd"; the extension is the first video's).
/// Enter joins, Esc cancels.
/// </summary>
internal sealed class JoinDialog : Window
{
    private const int MaxNames = 8;
    private readonly TextBox _box;
    private readonly TextBlock _error;
    private readonly string _extension, _folder;

    public string? ResultName { get; private set; }

    public JoinDialog(Window owner, System.Collections.Generic.IReadOnlyList<string> names, string proposedStem, string extension,
        string folder, string summary)
    {
        DialogStyle.Apply(this, owner, "Join videos");
        _extension = extension;
        _folder = folder;

        var panel = new StackPanel { Margin = new Thickness(12) };
        var list = new System.Text.StringBuilder();
        for (int i = 0; i < names.Count && i < MaxNames; i++) list.AppendLine($"{i + 1}. {names[i]}");
        if (names.Count > MaxNames) list.AppendLine($"... and {names.Count - MaxNames} more");
        panel.Children.Add(new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Text = $"Join these {names.Count} videos into a new file, in this order (the order they were selected), " +
                   $"without re-encoding:\n\n{list.ToString().TrimEnd()}\n\n{summary}\nThe original files are not changed.",
        });
        panel.Children.Add(new TextBlock { Text = "New file name (same folder):", Margin = new Thickness(0, 12, 0, 4) });

        var row = new DockPanel();
        var ext = new TextBlock { Text = _extension, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0) };
        DockPanel.SetDock(ext, Dock.Right);
        row.Children.Add(ext);
        _box = new TextBox { Text = proposedStem, Padding = new Thickness(2) };
        row.Children.Add(_box);
        panel.Children.Add(row);

        _error = new TextBlock
        {
            Foreground = Brushes.Firebrick,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 8, 0, 0),
            Visibility = Visibility.Collapsed,
        };
        panel.Children.Add(_error);

        var ok = new Button { Content = "Join", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        ok.Click += (_, _) => Confirm();
        panel.Children.Add(DialogStyle.Buttons(ok, cancel));
        Content = panel;

        Loaded += (_, _) =>
        {
            _box.Focus();
            _box.CaretIndex = _box.Text.Length; // at the end of the proposed name, nothing selected
        };
    }

    private void Confirm()
    {
        string stem = _box.Text;
        string? problem = FileOps.ValidateBaseName(stem, _extension);
        if (problem == null)
        {
            string path = Path.Combine(_folder, stem + _extension);
            if (File.Exists(path) || Directory.Exists(path)) problem = "A file with this name already exists in the folder.";
        }
        if (problem != null)
        {
            _error.Text = problem;
            _error.Visibility = Visibility.Visible;
            _box.Focus();
            return;
        }
        ResultName = stem + _extension;
        DialogResult = true;
    }
}

/// <summary>
/// 1.20.0: font and size of the file list and the folder tree. The installed fonts (filter box above),
/// "(Default)" = the theme's font; size from the list or typed (6 – 48), "Default" = the theme's size.
/// Every change is shown at once in the lists; Cancel / Esc restores the previous font.
/// </summary>
internal sealed class FontDialog : Window
{
    private const string DefaultEntry = "(Default)";
    private const string DefaultSize = "Default";
    private static readonly double[] Sizes = { 9, 10, 11, 12, 13, 14, 15, 16, 18, 20, 22, 24 };

    private readonly ListBox _fonts;
    private readonly TextBox _filter;
    private readonly ComboBox _size;
    private readonly TextBlock _preview, _error;
    private readonly Action<string?, double?> _onChange;
    private readonly System.Collections.Generic.List<string> _all;
    private bool _ready;

    public string? ResultFamily { get; private set; }
    public double? ResultSize { get; private set; }

    public FontDialog(Window owner, string? family, double? size, Action<string?, double?> onChange)
    {
        DialogStyle.Apply(this, owner, "Font of the lists");
        _onChange = onChange;
        _all = Fonts.SystemFontFamilies.Select(f => f.Source).Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).ToList();

        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(new TextBlock { Text = "Font of the file list and the folder tree:", Margin = new Thickness(0, 0, 0, 4) });
        _filter = new TextBox { Padding = new Thickness(2), ToolTip = "Type to filter the fonts" };
        panel.Children.Add(_filter);
        _fonts = new ListBox { Height = 220, Margin = new Thickness(0, 4, 0, 0) };
        VirtualizingPanel.SetIsVirtualizing(_fonts, true);
        panel.Children.Add(_fonts);

        var sizeRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 0) };
        sizeRow.Children.Add(new TextBlock { Text = "Size:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
        _size = new ComboBox { IsEditable = true, Width = 110 };
        _size.Items.Add(DefaultSize);
        foreach (double s in Sizes) _size.Items.Add(s.ToString("0.#", CultureInfo.CurrentCulture));
        sizeRow.Children.Add(_size);
        panel.Children.Add(sizeRow);

        _preview = new TextBlock
        {
            Text = "Holiday 2026 - part 1.mp4    1.2 GB    10/12/2026 14:05",
            Margin = new Thickness(0, 12, 0, 0),
            TextTrimming = TextTrimming.CharacterEllipsis,
        };
        panel.Children.Add(_preview);
        _error = new TextBlock { Foreground = Brushes.Firebrick, Margin = new Thickness(0, 6, 0, 0), Visibility = Visibility.Collapsed };
        panel.Children.Add(_error);

        var ok = new Button { Content = "OK", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        ok.Click += (_, _) => Confirm();
        panel.Children.Add(DialogStyle.Buttons(ok, cancel));
        Content = panel;

        Fill(null);
        _fonts.SelectedItem = family != null ? _all.FirstOrDefault(n => string.Equals(n, family, StringComparison.OrdinalIgnoreCase)) ?? DefaultEntry : DefaultEntry;
        _size.Text = size is double v ? v.ToString("0.#", CultureInfo.CurrentCulture) : DefaultSize;

        _filter.TextChanged += (_, _) => Fill(_filter.Text);
        _fonts.SelectionChanged += (_, _) => Changed();
        _size.SelectionChanged += (_, _) => Dispatcher.BeginInvoke(new Action(Changed)); // Text is updated after the event
        _size.AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent, new TextChangedEventHandler((_, _) => Changed()));
        Loaded += (_, _) =>
        {
            _ready = true;
            _fonts.ScrollIntoView(_fonts.SelectedItem);
            Changed();
            _filter.Focus();
        };
    }

    /// <summary>The fonts whose name contains the filter; "(Default)" always first; the selection is kept when still listed.</summary>
    private void Fill(string? filter)
    {
        object? selected = _fonts.SelectedItem;
        _fonts.Items.Clear();
        _fonts.Items.Add(DefaultEntry);
        foreach (string n in _all)
            if (string.IsNullOrWhiteSpace(filter) || n.Contains(filter.Trim(), StringComparison.CurrentCultureIgnoreCase))
                _fonts.Items.Add(n);
        if (selected != null && _fonts.Items.Contains(selected)) _fonts.SelectedItem = selected;
    }

    private string? SelectedFamily => _fonts.SelectedItem is string n && n != DefaultEntry ? n : null;

    /// <summary>Default, or a size from 6 to 48 (current culture or invariant); false if the text is not valid.</summary>
    private bool TryReadSize(out double? size)
    {
        size = null;
        string t = (_size.Text ?? "").Trim();
        if (t.Length == 0 || string.Equals(t, DefaultSize, StringComparison.OrdinalIgnoreCase)) return true;
        if ((double.TryParse(t, NumberStyles.Float, CultureInfo.CurrentCulture, out double v)
             || double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
            && v >= AppSettings.MinListFontSize && v <= AppSettings.MaxListFontSize)
        {
            size = Math.Round(v, 1);
            return true;
        }
        return false;
    }

    private void Changed()
    {
        if (!_ready) return;
        string? family = SelectedFamily;
        _preview.FontFamily = family != null ? new FontFamily(family) : Owner?.FontFamily ?? SystemFonts.MessageFontFamily;
        if (!TryReadSize(out double? size))
        {
            _error.Text = $"Size: a number from {AppSettings.MinListFontSize:0} to {AppSettings.MaxListFontSize:0}, or Default.";
            _error.Visibility = Visibility.Visible;
            return;
        }
        _error.Visibility = Visibility.Collapsed;
        if (size is double s) _preview.FontSize = s;
        else _preview.ClearValue(FontSizeProperty);
        _onChange(family, size); // live in the lists
    }

    private void Confirm()
    {
        if (!TryReadSize(out double? size))
        {
            Changed();
            _size.Focus();
            return;
        }
        ResultFamily = SelectedFamily;
        ResultSize = size;
        DialogResult = true;
    }
}

/// <summary>Ctrl+F2: keyboard and mouse commands in one window. Esc or Enter closes it.</summary>
internal sealed class CommandsDialog : Window
{
    /// <summary>The seek rows show the steps read from [Seek] in viBro.ini (1.4.0).</summary>
    private static (string Section, (string Keys, string Action)[] Rows)[] Commands(AppSettings s) => new[]
    {
        ("Keyboard", new[]
        {
            // Keys from [Keys] in viBro.ini (1.10.0).
            (s.Keys.DisplayPair(Command.SeekBackShort, Command.SeekForwardShort), "Back / forward " + AppSettings.FormatSeconds(s.SeekLeftRightSeconds)),
            (s.Keys.DisplayPair(Command.SeekBackMedium, Command.SeekForwardMedium), "Back / forward " + AppSettings.FormatSeconds(s.SeekUpDownSeconds)),
            (s.Keys.DisplayPair(Command.SeekBackLong, Command.SeekForwardLong), "Back / forward " + AppSettings.FormatSeconds(s.SeekPageSeconds)),
            (s.Keys.DisplayPair(Command.SeekBackVeryLong, Command.SeekForwardVeryLong), "Back / forward " + AppSettings.FormatSeconds(s.SeekAltPageSeconds)),
            (s.Keys.Display(Command.PlayPause), "Play / Pause"),
            (s.Keys.DisplayPair(Command.PreviousVideo, Command.NextVideo), "Previous / next video (play state kept)"),
            (s.Keys.Display(Command.Mute), "Mute on / off"),
            (s.Keys.DisplayPair(Command.VolumeUp, Command.VolumeDown), "Volume up / down by 5 % (value shown over the video)"),
            (s.Keys.DisplayPair(Command.Fullscreen, Command.ExitFullscreen), "Enter / leave fullscreen"),
            (s.Keys.Display(Command.FocusPath), "Edit the path (Enter opens, Esc cancels); a click on a folder of the path opens it"),
            (s.Keys.Display(Command.Filter), "Filter the list: words (all required), .mp4, >1000 / >1G / <500M (size, MB by default); Enter / Down: to the list, Esc: clear"),
            (s.Keys.Display(Command.ParentFolder), "Parent folder (the folder just left is selected)"),
            (s.Keys.Display(Command.OpenFolder), "Open the selected folder (\"..\" = parent folder)"),
            (s.Keys.Display(Command.OpenWithDefaultApp), "Open the video with the Windows default application (one file selected)"),
            (s.Keys.Display(Command.Delete), "Delete the selected file(s) (confirmation)"),
            (s.Keys.Display(Command.Refresh), "Refresh the folder tree and the file list"),
            (s.Keys.Display(Command.Rename), "Rename the file (one file selected)"),
            (s.Keys.DisplayPair(Command.Move, Command.MoveToLast), "Move the selected file(s) to a folder / to the last move folder"),
            (s.Keys.DisplayPair(Command.Copy, Command.CopyToLast), "Copy the selected file(s) to a folder / to the last copy folder"),
            (s.Keys.Display(Command.ToggleMark), "Mark the loaded video for deletion and load the next one, or unmark it (as the middle click)"),
            (s.Keys.Display(Command.SelectAll), "Select all the videos of the folder"),
            (s.Keys.DisplayPair(Command.MarkIn, Command.MarkOut), "Start / end marker for the extract (one file selected)"),
            (s.Keys.Display(Command.Extract), FfmpegExtractor.IsAvailable
                ? "Extract the marked part to a new file in the same folder (no re-encoding: starts at the keyframe before I)"
                : "Extract: not available, " + FfmpegExtractor.ExeName + " not found in the viBro folder"),
            (s.Keys.Display(Command.Join), FfmpegExtractor.IsAvailable
                ? "Join the selected videos into a new file, in the order they were selected (same format, no re-encoding; name confirmed first)"
                : "Join: not available, " + FfmpegExtractor.ExeName + " not found in the viBro folder"),
            (s.Keys.Display(Command.Gallery), FfmpegExtractor.IsAvailable
                ? $"Gallery of the folder: {s.GalleryPercents.Length} images per video (click a row: load it; click an image: load it at that time; Esc closes)"
                : "Gallery: not available, " + FfmpegExtractor.ExeName + " not found in the viBro folder"),
            (s.Keys.Display(Command.SelectionGallery), FfmpegExtractor.IsAvailable
                ? $"Gallery of the selected videos: {s.SelectionGalleryPercents.Length} images per video in compact strips (name in the tooltip; same clicks and menu as the gallery)"
                : "Selection gallery: not available, " + FfmpegExtractor.ExeName + " not found in the viBro folder"),
            (s.Keys.Display(Command.Commands), "This window"),
            (s.Keys.Display(Command.Close), "Close viBro (also while editing a text)"),
        }),
        ("File list", new[]
        {
            ("Click", "Load the video (play state kept)"),
            ("Ctrl + click / Shift + click", "Add or remove a file / select a range; the clicked video is loaded"),
            ("Double click on a folder", "Open it (\"..\" = parent folder)"),
        }),
        ("Mouse on the video", new[]
        {
            ("Click", "Play / Pause"),
            ("Double click", "Enter / leave fullscreen"),
            ("Middle click", "Mark the loaded video for deletion and load the next one, or unmark it"),
            ("Right click", s.ConfirmDeleteFromVideoMenu
                ? "Menu: Delete, Delete marked files, Move, Copy"
                : "Menu: Delete (one file: no confirmation), Delete marked files (always confirm), Move, Copy"),
            ("Right button + drag", "Move in the video (full width = full length)"),
            ("Wheel", "Back / forward " + AppSettings.FormatSeconds(s.SeekWheelSeconds) + " (also when viBro is not in front)"),
            ("Right button + wheel", "Next (up) / previous (down) video, no menu"),
        }),
        ("Galleries (F10, F12)", new[]
        {
            ("Click / click on an image", "Load the video / load it at that time"),
            ("Right click", "Menu: Delete, Move, Copy"),
            (s.Keys.Display(Command.Delete) + ", " + s.Keys.Display(Command.Rename) + ", " +
             s.Keys.DisplayPair(Command.Move, Command.MoveToLast) + ", " + s.Keys.DisplayPair(Command.Copy, Command.CopyToLast),
                "Delete (confirmation), rename, move, copy the selected row's video"),
            (s.Keys.Display(Command.PlayPause) + ", " + s.Keys.Display(Command.Mute) + ", " +
             s.Keys.DisplayPair(Command.VolumeUp, Command.VolumeDown), "Play / Pause, mute, volume"),
            ("↑ / ↓, Esc", "Previous / next row, close the gallery"),
        }),
        ("Timeline", new[]
        {
            ("Click and drag", "Move in the video"),
            ("Wheel", "Next (up) / previous (down) video"),
            ("Pointer", "Time under the pointer"),
        }),
    };

    private CommandsDialog(Window owner, AppSettings settings)
    {
        DialogStyle.Apply(this, owner, "Commands");
        Width = 560;
        var grid = new Grid { Margin = new Thickness(12) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        int row = 0;
        foreach (var (section, rows) in Commands(settings))
        {
            AddRow(grid, row++, new TextBlock
            {
                Text = section,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, row == 1 ? 0 : 10, 0, 4),
            }, span: true);
            foreach (var (keys, action) in rows)
            {
                AddRow(grid, row, new TextBlock { Text = keys, Margin = new Thickness(0, 1, 8, 1) });
                var text = new TextBlock { Text = action, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 1, 0, 1) };
                Grid.SetColumn(text, 1);
                Grid.SetRow(text, row++);
                grid.Children.Add(text);
            }
        }
        var close = new Button { Content = "Close", IsDefault = true, IsCancel = true };
        var panel = new StackPanel();
        panel.Children.Add(new ScrollViewer
        {
            Content = grid,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            MaxHeight = SystemParameters.WorkArea.Height * 0.8,
        });
        var buttons = DialogStyle.Buttons(close);
        buttons.Margin = new Thickness(12, 0, 12, 12);
        panel.Children.Add(buttons);
        Content = panel;
        Loaded += (_, _) => close.Focus();
    }

    private static void AddRow(Grid grid, int row, UIElement element, bool span = false)
    {
        while (grid.RowDefinitions.Count <= row) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(element, row);
        if (span) Grid.SetColumnSpan(element, 2);
        grid.Children.Add(element);
    }

    public static void Open(Window owner, AppSettings settings) => new CommandsDialog(owner, settings).ShowDialog();
}
