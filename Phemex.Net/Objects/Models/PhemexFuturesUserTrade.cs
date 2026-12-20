using System.Text.Json.Serialization;

namespace Phemex.Net.Objects.Models;

/// <summary>
/// A USD-margined execution from the account trade list, which uses numeric codes and shortened execution identifiers.
/// </summary>
public record PhemexFuturesUserTrade
{
    /// <summary>
    /// [<c>createdAt</c>] Execution time in Unix milliseconds.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public long CreateTime { get; set; }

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
    /// [<c>action</c>] Order action code.
    /// </summary>
    [JsonPropertyName("action")]
    public int Action { get; set; }

    /// <summary>
    /// [<c>tradeType</c>] Native trade type code.
    /// </summary>
    [JsonPropertyName("tradeType")]
    public int TradeType { get; set; }

    /// <summary>
    /// [<c>execQtyRq</c>] Executed quantity.
    /// </summary>
    [JsonPropertyName("execQtyRq")]
    public decimal Quantity { get; set; }

    /// <summary>
    /// [<c>execPriceRp</c>] Execution price.
    /// </summary>
    [JsonPropertyName("execPriceRp")]
    public decimal Price { get; set; }

    /// <summary>
    /// [<c>side</c>] Trade side code (1 buy, 2 sell).
    /// </summary>
    [JsonPropertyName("side")]
    public int Side { get; set; }

    /// <summary>
    /// [<c>orderQtyRq</c>] Original order quantity.
    /// </summary>
    [JsonPropertyName("orderQtyRq")]
    public decimal OrderQuantity { get; set; }

    /// <summary>
    /// [<c>priceRp</c>] Order price.
    /// </summary>
    [JsonPropertyName("priceRp")]
    public decimal OrderPrice { get; set; }

    /// <summary>
    /// [<c>execValueRv</c>] Execution value in the settlement currency.
    /// </summary>
    [JsonPropertyName("execValueRv")]
    public decimal? Value { get; set; }

    /// <summary>
    /// [<c>feeRateRr</c>] Rate applied to the execution value.
    /// </summary>
    [JsonPropertyName("feeRateRr")]
    public decimal? FeeRate { get; set; }

    /// <summary>
    /// [<c>execFeeRv</c>] Reported trading fee, rounded to the published precision.
    /// </summary>
    [JsonPropertyName("execFeeRv")]
    public decimal? Fee { get; set; }

    /// <summary>
    /// [<c>ordType</c>] Order type code.
    /// </summary>
    [JsonPropertyName("ordType")]
    public int OrderType { get; set; }

    /// <summary>
    /// [<c>execId</c>] Abbreviated execution identifier, which can repeat.
    /// </summary>
    [JsonPropertyName("execId")]
    public string ExecutionId { get; set; } = string.Empty;

    /// <summary>
    /// [<c>execStatus</c>] Execution status code (6 maker fill, 7 taker fill).
    /// </summary>
    [JsonPropertyName("execStatus")]
    public int ExecutionStatus { get; set; }

    /// <summary>
    /// [<c>posSide</c>] Native position side code.
    /// </summary>
    [JsonPropertyName("posSide")]
    public int PositionSide { get; set; }

    /// <summary>
    /// [<c>ptFeeRv</c>] PT-denominated fee.
    /// </summary>
    [JsonPropertyName("ptFeeRv")]
    public decimal? PtFee { get; set; }

    /// <summary>
    /// [<c>ptPriceRp</c>] PT conversion price.
    /// </summary>
    [JsonPropertyName("ptPriceRp")]
    public decimal? PtPrice { get; set; }

    /// <summary>
    /// [<c>pegPriceType</c>] Peg reference code.
    /// </summary>
    [JsonPropertyName("pegPriceType")]
    public int? PegPriceType { get; set; }

    /// <summary>
    /// [<c>pegOffsetValueRp</c>] Offset from the peg reference.
    /// </summary>
    [JsonPropertyName("pegOffsetValueRp")]
    public decimal? PegOffset { get; set; }
}
