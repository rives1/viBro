using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ViBro.Util;

/// <summary>What the join needs to know about one file: its duration and its streams as ffmpeg reports them.</summary>
internal sealed record JoinProbe(double Duration, IReadOnlyList<string> Streams)
{
    /// <summary>"h264 High yuv420p 1920x1080 · aac LC 48000 Hz stereo fltp", for the messages.</summary>
    public string Describe() => Streams.Count == 0 ? "no video or audio stream" : string.Join(" · ", Streams.Select(s => s[(s.IndexOf(' ') + 1)..]));
}

/// <summary>
/// Join (F8, 1.19.0): several videos into one new file with the ffmpeg.exe of the extract, using the
/// concat demuxer and stream copy (no re-encoding: fast and lossless). Stream copy only works when every
/// file has the same streams (codec, profile, pixel format, size; audio codec, rate, layout, sample
/// format), so the files are checked first and the join is refused when they differ.
/// </summary>
internal static class FfmpegJoiner
{
    public const string NameTag = "+new";

    // "Stream #0:0[0x1](und): Video: h264 (High) (avc1 / 0x31637661), yuv420p(tv, bt709), 1920x1080 [SAR 1:1 DAR 16:9], ..."
    private static readonly Regex StreamRx = new(@"Stream #\d+:\d+[^\r\n]*?: (Video|Audio): ([^\r\n]*)", RegexOptions.CultureInvariant);
    private static readonly Regex SizeRx = new(@"^(\d{2,5})x(\d{2,5})\b", RegexOptions.CultureInvariant);

    /// <summary>"clip.mp4" → "clip+new-20261210" (yyyyMMdd, user's choice); "-2", "-3" ... if that name already exists. Without the extension.</summary>
    public static string OutputStem(string folder, string firstName, DateTime now)
    {
        string ext = Path.GetExtension(firstName);
        string baseStem = Path.GetFileNameWithoutExtension(firstName) + NameTag + "-" + now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        string stem = baseStem;
        for (int i = 2; File.Exists(Path.Combine(folder, stem + ext)) || Directory.Exists(Path.Combine(folder, stem + ext)); i++)
            stem = $"{baseStem}-{i}";
        return stem;
    }

    /// <summary>
    /// Video and audio streams of ffmpeg's banner, one signature each ("Video h264 High yuv420p 1920x1080",
    /// "Audio aac LC 48000 Hz stereo fltp"); cover pictures are left out (they are not joined).
    /// </summary>
    public static List<string> ParseStreams(string stderr)
    {
        var list = new List<string>();
        foreach (Match m in StreamRx.Matches(stderr))
        {
            string kind = m.Groups[1].Value;
            string rest = m.Groups[2].Value;
            if (rest.Contains("(attached pic)", StringComparison.Ordinal)) continue;
            List<string> parts = SplitTopLevel(rest);
            if (parts.Count == 0) continue;
            var sig = new List<string> { kind, CodecAndProfile(parts[0]) };
            if (kind == "Video")
            {
                if (parts.Count > 1) sig.Add(BeforeParen(parts[1])); // pixel format
                foreach (string p in parts.Skip(1))
                {
                    var size = SizeRx.Match(p);
                    if (size.Success) { sig.Add(size.Groups[1].Value + "x" + size.Groups[2].Value); break; }
                }
            }
            else
            {
                // sample rate, channel layout, sample format
                foreach (string p in parts.Skip(1).Take(3)) if (!p.EndsWith("kb/s", StringComparison.Ordinal)) sig.Add(BeforeParen(p));
            }
            list.Add(string.Join(" ", sig.Where(s => s.Length > 0)));
        }
        return list;
    }

    /// <summary>"h264 (High) (avc1 / 0x31637661)" → "h264 High"; the codec tag (" / 0x...") is not part of it.</summary>
    private static string CodecAndProfile(string part)
    {
        string codec = BeforeParen(part);
        foreach (Match p in Regex.Matches(part, @"\(([^()]*)\)"))
        {
            string inner = p.Groups[1].Value.Trim();
            if (inner.Contains(" / 0x", StringComparison.Ordinal)) continue;
            return codec + " " + inner;
        }
        return codec;
    }

    private static string BeforeParen(string s)
    {
        int i = s.IndexOf('(');
        return (i >= 0 ? s[..i] : s).Trim();
    }

    /// <summary>Splits at the commas that are not inside parentheses or brackets.</summary>
    private static List<string> SplitTopLevel(string s)
    {
        var parts = new List<string>();
        int depth = 0, start = 0;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c is '(' or '[') depth++;
            else if (c is ')' or ']') depth = Math.Max(0, depth - 1);
            else if (c == ',' && depth == 0)
            {
                parts.Add(s[start..i].Trim());
                start = i + 1;
            }
        }
        parts.Add(s[start..].Trim());
        parts.RemoveAll(p => p.Length == 0);
        return parts;
    }

    public static async Task<JoinProbe> ProbeAsync(string source, CancellationToken ct)
    {
        string stderr = await ThumbnailExtractor.ProbeTextAsync(source, ct);
        var probe = ThumbnailExtractor.ParseProbe(stderr) ?? throw new IOException("duration unknown");
        var streams = ParseStreams(stderr);
        if (!streams.Any(s => s.StartsWith("Video ", StringComparison.Ordinal))) throw new IOException("no video stream");
        return new JoinProbe(probe.Duration, streams);
    }

    /// <summary>Null when every file has the streams of the first; otherwise the reason, naming the first file that differs.</summary>
    public static string? Mismatch(IReadOnlyList<string> names, IReadOnlyList<JoinProbe> probes)
    {
        for (int i = 1; i < probes.Count; i++)
        {
            if (probes[i].Streams.SequenceEqual(probes[0].Streams)) continue;
            return $"{names[i]} has a different format from {names[0]}:\n\n" +
                   $"{names[0]}:\n{probes[0].Describe()}\n\n{names[i]}:\n{probes[i].Describe()}";
        }
        return null;
    }

    /// <summary>The concat demuxer's list: one "file '...'" line per video; a quote in a path becomes '\''.</summary>
    public static string ListText(IEnumerable<string> paths)
    {
        var sb = new StringBuilder("ffconcat version 1.0\n");
        foreach (string p in paths) sb.Append("file '").Append(p.Replace("'", "'\\''")).Append("'\n");
        return sb.ToString();
    }

    /// <summary>Command-line arguments (exposed for documentation and tests).</summary>
    public static List<string> BuildArguments(string listFile, string target)
    {
        var a = new List<string>
        {
            "-hide_banner", "-nostdin", "-nostats", "-loglevel", "error",
            "-progress", "pipe:1",
            "-f", "concat", "-safe", "0", // absolute paths, also UNC
            "-i", listFile,
            "-map", "0:V", "-map", "0:a?", // video without cover pictures, audio if any; no subtitles
        };
        if (string.Equals(Path.GetExtension(target), ".m4v", StringComparison.OrdinalIgnoreCase))
            a.AddRange(new[] { "-f", "mp4" });
        a.AddRange(new[] { "-c", "copy", "-n", target });
        return a;
    }

    /// <summary>
    /// Joins the files in the given order into target. On error or cancellation the partial output is
    /// deleted and the exception is rethrown. Returns the final path.
    /// </summary>
    public static async Task<string> JoinAsync(IReadOnlyList<string> sources, string target, double totalSeconds,
        IProgress<double>? progress, CancellationToken ct)
    {
        string listFile = Path.Combine(Path.GetTempPath(), "viBro-join-" + Guid.NewGuid().ToString("N") + ".txt");
        await File.WriteAllTextAsync(listFile, ListText(sources), new UTF8Encoding(false), ct);
        try
        {
            return await FfmpegExtractor.RunToFileAsync(BuildArguments(listFile, target), target, totalSeconds, progress, ct);
        }
        finally
        {
            try { File.Delete(listFile); } catch (Exception ex) { ErrorLog.Write("join", "List file not deleted: " + listFile, ex); }
        }
    }
}
