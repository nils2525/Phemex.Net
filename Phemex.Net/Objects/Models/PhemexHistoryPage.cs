using System.Text.Json.Serialization;

namespace Phemex.Net.Objects.Models;

/// <summary>
/// A page of Phemex history with an optional count across all pages.
/// </summary>
public record PhemexHistoryPage<T>
{
    /// <summary>
    /// [<c>total</c>] Total number of rows when requested.
    /// </summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>
    /// [<c>rows</c>] Rows at the requested offset.
    /// </summary>
    [JsonPropertyName("rows")]
    public T[]? Rows { get; set; }
}
