using System.Text.Json;
using System.Text.RegularExpressions;

namespace ForgeScope.Workbench;

/// <summary>First input line and total group count when no source file matched.</summary>
public sealed record LogReference(string Name, int Line, int Count)
{
    public string Label => $"Log {Name}:{Line} (x{Count})";

    public static LogReference? From(JsonElement finding)
    {
        if (finding.ValueKind != JsonValueKind.Object ||
            (finding.TryGetProperty("path", out var path) && !string.IsNullOrWhiteSpace(path.ToString())) ||
            !finding.TryGetProperty("log", out var log) || log.ValueKind != JsonValueKind.String ||
            !finding.TryGetProperty("log_line", out var line) || line.ValueKind != JsonValueKind.Number ||
            !line.TryGetInt32(out int first) || first < 1 ||
            !finding.TryGetProperty("count", out var count) || count.ValueKind != JsonValueKind.Number ||
            !count.TryGetInt32(out int total) || total < 1) return null;

        string raw = log.GetString()!.Replace('\\', '/');
        string name = Regex.Replace(raw[(raw.LastIndexOf('/') + 1)..], @"[\p{Cc}\p{Cf}\u2028\u2029]", " ");
        return string.IsNullOrWhiteSpace(name) || name is "." or ".." ? null : new(name, first, total);
    }
}
