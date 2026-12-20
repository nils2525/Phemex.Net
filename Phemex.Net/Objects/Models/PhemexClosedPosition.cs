using System.Text.Json.Serialization;

namespace Phemex.Net.Objects.Models;

/// <summary>
/// A USD-margined closed position with gross and net results and separate charges.
/// </summary>
public record PhemexClosedPosition
{
    /// <summary>
    /// [<c>symbol</c>] Contract symbol.
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// [<c>currency</c>] Settlement asset.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>term</c>] Position term returned by Phemex.
    /// </summary>
    [JsonPropertyName("term")]
    public int? Term { get; set; }

    /// <summary>
    /// [<c>closedSizeRq</c>] Closed quantity.
    /// </summary>
    [JsonPropertyName("closedSizeRq")]
    public decimal ClosedQuantity { get; set; }

    /// <summary>
    /// [<c>side</c>] Position side code (1 buy, 2 sell).
    /// </summary>
    [JsonPropertyName("side")]
    public int Side { get; set; }

    /// <summary>
    /// [<c>cumEntryValueRv</c>] Cumulative entry value, when supplied.
    /// </summary>
    [JsonPropertyName("cumEntryValueRv")]
    public decimal? CumulativeEntryValue { get; set; }

    /// <summary>
    /// [<c>closedPnlRv</c>] Gross realized profit or loss before trading fees and funding.
    /// </summary>
    [JsonPropertyName("closedPnlRv")]
    public decimal? ClosedPnl { get; set; }

    /// <summary>
    /// [<c>exchangeFeeRv</c>] Total trading fees.
    /// </summary>
    [JsonPropertyName("exchangeFeeRv")]
    public decimal? ExchangeFee { get; set; }

    /// <summary>
    /// [<c>fundingFeeRv</c>] Total funding fees.
    /// </summary>
    [JsonPropertyName("fundingFeeRv")]
    public decimal? FundingFee { get; set; }

    /// <summary>
    /// [<c>realizedPnlRv</c>] Net result including fees and funding, when supplied.
    /// </summary>
    [JsonPropertyName("realizedPnlRv")]
    public decimal? RealizedPnl { get; set; }

    /// <summary>
    /// [<c>finished</c>] Native completion code.
    /// </summary>
    [JsonPropertyName("finished")]
    public int? Finished { get; set; }

    /// <summary>
    /// [<c>openedTimeNs</c>] Opening time in Unix milliseconds despite the field suffix.
    /// </summary>
    [JsonPropertyName("openedTimeNs")]
    public long OpenTime { get; set; }

    /// <summary>
    /// [<c>updatedTimeNs</c>] Last update in Unix milliseconds despite the field suffix.
    /// </summary>
    [JsonPropertyName("updatedTimeNs")]
    public long UpdateTime { get; set; }

    /// <summary>
    /// [<c>openPrice</c>] Position entry price.
    /// </summary>
    [JsonPropertyName("openPrice")]
    public decimal OpenPrice { get; set; }

    /// <summary>
    /// [<c>closePrice</c>] Position exit price.
    /// </summary>
    [JsonPropertyName("closePrice")]
    public decimal ClosePrice { get; set; }

    /// <summary>
    /// [<c>roi</c>] Return on investment.
    /// </summary>
    [JsonPropertyName("roi")]
    public decimal ReturnOnInvestment { get; set; }

    /// <summary>
    /// [<c>leverage</c>] Position leverage.
    /// </summary>
    [JsonPropertyName("leverage")]
    public decimal Leverage { get; set; }
}
