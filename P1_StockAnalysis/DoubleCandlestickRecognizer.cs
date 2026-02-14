using System.Collections.Generic; // Import generic List<T> support

namespace P2_StockAnalysis // Namespace for Project 2 Stock Analysis code
{
    // ============ ENGULFING PATTERN RECOGNIZERS ============

    /// <summary>
    /// General Engulfing Pattern:
    /// Second candle's body completely engulfs the first candle's body,
    /// regardless of bullish or bearish direction.
    /// </summary>
    public class Recognizer_Engulfing : Recognizer // Recognizer for generic engulfing patterns
    {
        /// <inheritdoc/>
        public override string PatternName => "Engulfing"; // Pattern name used by the manager and UI

        /// <inheritdoc/>
        public override int PatternSize => 2; // Uses 2 consecutive candlesticks

        /// <summary>
        /// Determines whether the generic engulfing pattern exists at the given index.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks to analyze.</param>
        /// <param name="index">Current index of the list to check.</param>
        /// <returns>True if the current and previous candles form an engulfing pattern.</returns>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Implementation of pattern detection
        {
            // Need at least 2 candles (current and previous)
            if (index < 1 || index >= candlesticks.Count) return false; // Protect against out-of-range access

            var prev = candlesticks[index - 1]; // Reference to the previous candlestick
            var curr = candlesticks[index];     // Reference to the current candlestick

            // Compute top and bottom of both candle bodies
            decimal prevTop = System.Math.Max(prev.OpeningPrice, prev.ClosingPrice);   // Higher price of previous body
            decimal prevBottom = System.Math.Min(prev.OpeningPrice, prev.ClosingPrice); // Lower price of previous body
            decimal currTop = System.Math.Max(curr.OpeningPrice, curr.ClosingPrice);   // Higher price of current body
            decimal currBottom = System.Math.Min(curr.OpeningPrice, curr.ClosingPrice); // Lower price of current body

            // Current body must completely contain previous body
            return currTop > prevTop && currBottom < prevBottom; // True if current candle engulfs previous body
        }
    }

    /// <summary>
    /// Bullish Engulfing Pattern:
    /// A small bearish candle followed by a larger bullish candle
    /// whose body completely engulfs the previous body.
    /// </summary>
    public class Recognizer_BullishEngulfing : Recognizer // Recognizer for bullish engulfing pattern
    {
        /// <inheritdoc/>
        public override string PatternName => "Bullish Engulfing"; // Name used in selection UI and result dictionary

        /// <inheritdoc/>
        public override int PatternSize => 2; // Pattern depends on 2 candles

        /// <summary>
        /// Checks for a bullish engulfing pattern ending at the given index.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks.</param>
        /// <param name="index">Index of the current candlestick.</param>
        /// <returns>True if previous is bearish, current is bullish, and the body is engulfing.</returns>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Actual bullish engulfing detection
        {
            if (index < 1 || index >= candlesticks.Count) return false; // Require a previous candle and valid index

            var prev = candlesticks[index - 1]; // Previous candlestick
            var curr = candlesticks[index];     // Current candlestick

            // Previous should be bearish, current should be bullish
            if (!prev.isBearish || !curr.isBullish) return false; // If sentiment does not match, pattern fails

            // Check engulfing condition: current body fully exceeds previous body bounds
            return curr.ClosingPrice > prev.OpeningPrice && // Current close must be above previous open
                   curr.OpeningPrice < prev.ClosingPrice;   // Current open must be below previous close
        }
    }

    /// <summary>
    /// Bearish Engulfing Pattern:
    /// A small bullish candle followed by a larger bearish candle
    /// whose body completely engulfs the previous body.
    /// </summary>
    public class Recognizer_BearishEngulfing : Recognizer // Recognizer for bearish engulfing pattern
    {
        /// <inheritdoc/>
        public override string PatternName => "Bearish Engulfing"; // String name of the pattern

        /// <inheritdoc/>
        public override int PatternSize => 2; // Uses two candles

        /// <summary>
        /// Checks for a bearish engulfing pattern ending at the given index.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks.</param>
        /// <param name="index">Index of the current candlestick.</param>
        /// <returns>True if a bearish engulfing pattern is found at this index.</returns>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Detects bearish engulfing
        {
            if (index < 1 || index >= candlesticks.Count) return false; // Validate index boundaries

            var prev = candlesticks[index - 1]; // Previous candlestick
            var curr = candlesticks[index];     // Current candlestick

            // Previous should be bullish, current should be bearish
            if (!prev.isBullish || !curr.isBearish) return false; // Require correct sentiment order

            // Check engulfing condition
            return curr.OpeningPrice > prev.ClosingPrice && // Current open above previous close
                   curr.ClosingPrice < prev.OpeningPrice;   // Current close below previous open
        }
    }

    // ============ HARAMI PATTERN RECOGNIZERS ============

    /// <summary>
    /// General Harami Pattern:
    /// Second candle's body is contained completely within the first candle's body.
    /// Represents loss of momentum and potential reversal.
    /// </summary>
    public class Recognizer_Harami : Recognizer // Recognizer for generic harami patterns
    {
        /// <inheritdoc/>
        public override string PatternName => "Harami"; // Name of generic harami pattern

        /// <inheritdoc/>
        public override int PatternSize => 2; // Pattern uses 2 candles

        /// <summary>
        /// Checks whether a generic harami pattern exists at the given index.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks.</param>
        /// <param name="index">Index to check for the pattern.</param>
        /// <returns>True if a harami pattern is found at this index.</returns>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Generic harami detection
        {
            if (index < 1 || index >= candlesticks.Count) return false; // Ensure previous candle exists

            var prev = candlesticks[index - 1]; // First (larger) candle
            var curr = candlesticks[index];     // Second (smaller) candle

            // First candle must be larger
            if (prev.bodyRange <= curr.bodyRange) return false; // If first body is not bigger, pattern fails

            // Second body must be inside first body
            decimal prevTop = System.Math.Max(prev.OpeningPrice, prev.ClosingPrice);   // Top of first body
            decimal prevBottom = System.Math.Min(prev.OpeningPrice, prev.ClosingPrice); // Bottom of first body
            decimal currTop = System.Math.Max(curr.OpeningPrice, curr.ClosingPrice);   // Top of second body
            decimal currBottom = System.Math.Min(curr.OpeningPrice, curr.ClosingPrice); // Bottom of second body

            return currTop < prevTop && currBottom > prevBottom; // True if current body is fully inside previous body
        }
    }

    /// <summary>
    /// Bullish Harami:
    /// Large bearish candle followed by a small bullish candle
    /// contained completely within the previous body.
    /// </summary>
    public class Recognizer_BullishHarami : Recognizer // Recognizer for bullish harami pattern
    {
        /// <inheritdoc/>
        public override string PatternName => "Bullish Harami"; // Name of the bullish harami pattern

        /// <inheritdoc/>
        public override int PatternSize => 2; // Uses 2 candles

        /// <summary>
        /// Checks for a bullish harami pattern at the given index.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks.</param>
        /// <param name="index">The current index being analyzed.</param>
        /// <returns>True if a bullish harami is identified at this index.</returns>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bullish harami detection logic
        {
            if (index < 1 || index >= candlesticks.Count) return false; // Out-of-range check

            var prev = candlesticks[index - 1]; // Previous (larger) candle
            var curr = candlesticks[index];     // Current (smaller) candle

            // Previous should be bearish (large), current bullish (small)
            if (!prev.isBearish || !curr.isBullish) return false; // Require bearish then bullish

            // Check containment: current body is inside previous body, and previous body larger
            return curr.ClosingPrice < prev.OpeningPrice && // Current close lower than previous open
                   curr.OpeningPrice > prev.ClosingPrice && // Current open higher than previous close
                   prev.bodyRange > curr.bodyRange;         // Previous body must be larger than current body
        }
    }

    /// <summary>
    /// Bearish Harami:
    /// Large bullish candle followed by a small bearish candle
    /// contained completely within the previous body.
    /// </summary>
    public class Recognizer_BearishHarami : Recognizer // Recognizer for bearish harami pattern
    {
        /// <inheritdoc/>
        public override string PatternName => "Bearish Harami"; // Name of the bearish harami pattern

        /// <inheritdoc/>
        public override int PatternSize => 2; // Pattern uses 2 candles

        /// <summary>
        /// Checks for a bearish harami pattern at the given index.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks.</param>
        /// <param name="index">Index of the current candlestick.</param>
        /// <returns>True if a bearish harami is detected.</returns>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bearish harami detection logic
        {
            if (index < 1 || index >= candlesticks.Count) return false; // Guard for valid index

            var prev = candlesticks[index - 1]; // Previous (larger) candle
            var curr = candlesticks[index];     // Current (smaller) candle

            // Previous should be bullish (large), current bearish (small)
            if (!prev.isBullish || !curr.isBearish) return false; // Ensure bullish-then-bearish pattern

            // Check containment: current body inside previous body, previous body larger
            return curr.OpeningPrice < prev.ClosingPrice && // Current open lower than previous close
                   curr.ClosingPrice > prev.OpeningPrice && // Current close higher than previous open
                   prev.bodyRange > curr.bodyRange;         // Previous body must be larger
        }
    }
}