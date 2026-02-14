using System.Collections.Generic; // Import generic collections for List<T>

namespace P2_StockAnalysis // Namespace for the Project 2 Stock Analysis app
{
    /// <summary>
    /// Abstract base class for all pattern recognizers.
    /// Each derived recognizer implements recognize() to detect a specific pattern.
    /// </summary>
    public abstract class Recognizer // Base class that defines the interface for pattern recognizers
    {
        /// <summary>
        /// Pattern name (e.g., "Doji", "Bullish Engulfing").
        /// Used as a key in the RecognizerManager for pattern lookups.
        /// </summary>
        public abstract string PatternName { get; } // Read-only property returning the recognizer's pattern name

        /// <summary>
        /// Pattern size (number of candlesticks needed: 1, 2, or 3).
        /// Tells the manager how many candles this pattern needs to analyze.
        /// </summary>
        public abstract int PatternSize { get; } // Read-only property returning how many candles are needed

        /// <summary>
        /// Recognizes the pattern at the given index in the candlestick list.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks to analyze.</param>
        /// <param name="index">Current index to analyze in the list.</param>
        /// <returns>True if the pattern is detected at this index; otherwise false.</returns>
        public abstract bool recognize(List<SmartCandlestick> candlesticks, int index); // Abstract method that derived classes must implement to perform pattern detection
    }
}
