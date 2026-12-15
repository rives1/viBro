using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using ViBro.Util;

namespace ViBro;

// Columns of the file list (1.22.0): Size and Date modified as wide as their widest text (all the rows of
// the folder, not only those on screen: the list is virtualised), against the right edge; Name takes the
// rest and follows the window. Size and Date can still be dragged until viBro restarts: Name then fills
// the space left; a new folder, F5 or another font measure them again. The widths saved in viBro.ini
// by earlier versions are no longer used.
public partial class MainWindow
{
    private const double MinNameWidth = 120;
    private const double CellExtra = 16;   // cell margins of the GridView row (6 + 6) plus a little air
    private const double HeaderExtra = 24; // header padding and the gripper
    private bool _fittingColumns;
    private Visibility _lastVerticalBar = Visibility.Collapsed;

    private void InitColumns()
    {
        FileList.SizeChanged += (_, _) => FitNameColumn();
        // A dragged Size or Date column: Name gives or takes the difference.
        foreach (var c in new[] { SizeColumn, DateColumn })
            ((INotifyPropertyChanged)c).PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(GridViewColumn.ActualWidth)) FitNameColumn();
            };
        // The vertical scroll bar appears or disappears: the space for Name changes.
        FileList.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler((_, _) =>
        {
            var bar = FindDescendant<ScrollViewer>(FileList)?.ComputedVerticalScrollBarVisibility ?? Visibility.Collapsed;
            if (bar == _lastVerticalBar) return;
            _lastVerticalBar = bar;
            FitNameColumn();
        }));
    }

    /// <summary>Size and Date as wide as their widest text (rows and header), then Name fills the rest.</summary>
    private void AutoSizeColumns()
    {
        var typeface = new Typeface(FileList.FontFamily, FileList.FontStyle, FileList.FontWeight, FileList.FontStretch);
        double size = FileList.FontSize;
        double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        double Measure(string text) => string.IsNullOrEmpty(text) ? 0
            : new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, size, Brushes.Black, dpi)
                .WidthIncludingTrailingWhitespace;
        // Widest of the distinct texts (sizes and dates repeat a lot).
        double Widest(Func<VideoItem, string> text) =>
            _items.Select(text).Distinct().Select(Measure).DefaultIfEmpty(0).Max();

        SizeColumn.Width = Math.Ceiling(Math.Max(Widest(i => i.SizeText) + CellExtra, Measure("Size") + HeaderExtra));
        DateColumn.Width = Math.Ceiling(Math.Max(Widest(i => i.ModifiedText) + CellExtra, Measure("Date modified") + HeaderExtra));
        FitNameColumn();
    }

    /// <summary>Name = the visible width of the list minus the other columns (no horizontal scroll bar).</summary>
    private void FitNameColumn()
    {
        if (_fittingColumns) return;
        var scroller = FindDescendant<ScrollViewer>(FileList);
        double viewport = scroller?.ViewportWidth ?? 0;
        if (viewport <= 0 || double.IsNaN(viewport)) return; // not laid out yet: the next SizeChanged comes
        // A row can be a little wider than its columns (padding of the row style): measured on a row on screen.
        double rowExtra = 0;
        if (FindDescendant<ListViewItem>(FileList) is ListViewItem row
            && FindDescendant<GridViewRowPresenter>(row) is GridViewRowPresenter cells && row.ActualWidth > 0)
            rowExtra = Math.Max(0, row.ActualWidth - cells.ActualWidth);
        double width = Math.Floor(viewport - rowExtra - SizeColumn.ActualWidth - DateColumn.ActualWidth - 1);
        width = Math.Max(MinNameWidth, width);
        if (Math.Abs(width - NameColumn.ActualWidth) < 0.5) return;
        _fittingColumns = true;
        try
        {
            NameColumn.Width = width;
        }
        finally
        {
            _fittingColumns = false;
        }
    }

    /// <summary>After fullscreen (1.22.0): the loaded video becomes the first row on screen (as high as the list allows).</summary>
    private void ScrollCurrentToTop()
    {
        var item = _currentItem;
        if (item == null) return;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            int index = FileList.Items.IndexOf(item); // in the view: -1 if the filter hides it
            if (index < 0) return;
            var scroller = FindDescendant<ScrollViewer>(FileList);
            if (scroller == null) return;
            FileList.UpdateLayout();
            if (scroller.CanContentScroll && VirtualizingPanel.GetScrollUnit(FileList) == ScrollUnit.Item)
            {
                scroller.ScrollToVerticalOffset(index); // scrolling by rows: the offset is the row index
                return;
            }
            // Scrolling by pixels: bring the row on screen, then move it to the top.
            FileList.ScrollIntoView(item);
            FileList.UpdateLayout();
            if (FileList.ItemContainerGenerator.ContainerFromItem(item) is FrameworkElement row
                && FindDescendant<ScrollContentPresenter>(scroller) is ScrollContentPresenter content)
                scroller.ScrollToVerticalOffset(scroller.VerticalOffset + row.TranslatePoint(new Point(0, 0), content).Y);
        });
    }
}
