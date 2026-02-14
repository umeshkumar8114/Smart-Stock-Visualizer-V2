using System; // Import System for DateTime type

/// <summary>
/// Basic candlestick data structure representing OHLCV data for a single trading day.
/// This acts as the raw data container that SmartCandlestick builds on.
/// </summary>
public class Candlestick // Simple POCO (plain old C# object) to store price and volume data
{
    /// <summary>
    /// Date associated with this candlestick's trading data.
    /// </summary>
    public DateTime Date { get; set; } // Date when this candlestick's data was recorded

    /// <summary>
    /// Opening price of the trading period.
    /// </summary>
    public decimal OpeningPrice { get; set; } // Price at market open

    /// <summary>
    /// Highest price reached during the trading period.
    /// </summary>
    public decimal MaximumPrice { get; set; } // Intraday maximum price

    /// <summary>
    /// Lowest price reached during the trading period.
    /// </summary>
    public decimal MinimumPrice { get; set; } // Intraday minimum price

    /// <summary>
    /// Closing price of the trading period.
    /// </summary>
    public decimal ClosingPrice { get; set; } // Price at market close

    /// <summary>
    /// Trading volume (number of shares traded) for the period.
    /// </summary>
    public long Volume { get; set; } // Volume of shares traded during the period
}