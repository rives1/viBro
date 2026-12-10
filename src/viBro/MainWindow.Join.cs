using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ViBro.Util;

namespace ViBro;

// Join (F8, 1.19.0): the selected videos, in the order they were selected, become one new file in the
// same folder ("first+new-yyyyMMdd.ext", name editable in the confirmation), with the ffmpeg.exe of the
// extract. Stream copy only: the files are checked first and must have the same streams.
public partial class MainWindow
{
    /// <summary>
    /// Selected videos in the order they were selected (user's choice for the join): WPF keeps
    /// SelectedItems in selection order (Ctrl + click adds at the end; Shift + click and Ctrl+A add
    /// in list order). Only rows shown, as SelectedVideos.
    /// </summary>
    private List<VideoItem> SelectedVideosInSelectionOrder =>
        FileList.SelectedItems.OfType<VideoItem>().Where(v => v.IsVideo && IsShown(v)).Distinct().ToList();

    private async void JoinSelected()
    {
        if (_fileOpBusy) return;
        if (!FfmpegExtractor.IsAvailable)
        {
            SetStatus($"Join not available: put {FfmpegExtractor.ExeName} in the viBro folder ({AppInfo.ExeDirectory}).", StatusKind.Error);
            return;
        }
        var items = SelectedVideosInSelectionOrder;
        if (items.Count < 2)
        {
            SetStatus("Join: select at least two videos with Ctrl + click, in the order to join them.", StatusKind.Error);
            return;
        }

        string folder = Path.GetDirectoryName(items[0].FullPath) ?? "";
        string extension = Path.GetExtension(items[0].Name);
        _fileOpBusy = true;
        using var cts = new CancellationTokenSource();
        ProgressDialog? progressDialog = null;
        var progress = new Progress<double>(p => progressDialog?.Report(p));
        try
        {
            // 1. Same streams in every file, or stream copy would give a broken file.
            SetStatus($"Join: checking {FilesText(items.Count)} ...");
            var probes = new List<JoinProbe>();
            foreach (var item in items)
            {
                try
                {
                    probes.Add(await FfmpegJoiner.ProbeAsync(item.FullPath, cts.Token));
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    throw new IOException($"{item.Name} could not be read: {ex.Message}", ex);
                }
            }
            var names = items.Select(i => i.Name).ToList();
            if (FfmpegJoiner.Mismatch(names, probes) is string mismatch)
            {
                SetStatus("Join not possible: the videos have different formats.", StatusKind.Error);
                MessageBox.Show(this, "The videos cannot be joined without re-encoding.\n\n" + mismatch,
                    "Join videos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Confirmation with the name of the new file.
            double total = probes.Sum(p => p.Duration);
            long size = items.Sum(i => i.Size);
            string stem = await Task.Run(() => FfmpegJoiner.OutputStem(folder, items[0].Name, DateTime.Now));
            string summary = $"Total: {FormatTime(total)}  ·  about {VideoItem.FormatSize(size)}  ·  {probes[0].Describe()}";
            var dialog = new JoinDialog(this, names, stem, extension, folder, summary);
            if (dialog.ShowDialog() != true || dialog.ResultName is not string name)
            {
                SetStatus("Join cancelled.");
                return;
            }

            // 3. The join, with the progress window when it takes more than a moment.
            string target = Path.Combine(folder, name);
            SetStatus($"Joining {FilesText(items.Count)} into {name} ...");
            var join = FfmpegJoiner.JoinAsync(items.Select(i => i.FullPath).ToList(), target, total, progress, cts.Token);
            if (await Task.WhenAny(join, Task.Delay(400)) != join)
            {
                progressDialog = new ProgressDialog(this, name, folder, cts, verb: "Joining", files: items.Count);
                IsEnabled = false;
                progressDialog.Show();
            }
            string finalPath = await join;
            AddExtractToList(finalPath, folder, items[0].Storage);
            SetStatus($"Joined {FilesText(items.Count)} into {Path.GetFileName(finalPath)}", StatusKind.Success);
            progressDialog = CloseProgress(progressDialog);
            long written = await Task.Run(() => new FileInfo(finalPath).Length);
            MessageBox.Show(this,
                $"The videos were joined successfully.\n\n{Path.GetFileName(finalPath)}\n{VideoItem.FormatSize(written)}  ·  " +
                $"{FormatTime(total)}\nin {folder}\n\nNo re-encoding; the original files are unchanged.",
                "Join videos", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (OperationCanceledException)
        {
            SetStatus("Join cancelled: no file was written.");
        }
        catch (Exception ex)
        {
            ErrorLog.Write("join", $"Join of {FilesText(items.Count)} starting with {items[0].Name} failed", ex);
            progressDialog = CloseProgress(progressDialog);
            MessageBox.Show(this, "The videos were not joined.\n\n" + ex.Message, "Join videos", MessageBoxButton.OK, MessageBoxImage.Warning);
            SetStatus("Join failed: " + ex.Message.Split('\n')[0].Trim(), StatusKind.Error);
        }
        finally
        {
            progressDialog = CloseProgress(progressDialog);
            _fileOpBusy = false;
        }
    }
}
