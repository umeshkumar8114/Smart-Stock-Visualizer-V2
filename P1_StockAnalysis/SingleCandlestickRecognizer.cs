using System.Collections.Generic; // For List<T>

namespace P2_StockAnalysis // Namespace for the project
{
    // ============ DOJI RECOGNIZERS ============

    /// <summary>
    /// Recognizer for generic Doji candlesticks (indecision candles).
    /// </summary>
    public class Recognizer_Doji : Recognizer // Recognizer that checks SmartCandlestick.isDoji
    {
        /// <inheritdoc/>
        public override string PatternName => "Doji"; // Pattern name for generic Doji

        /// <inheritdoc/>
        public override int PatternSize => 1; // Only needs one candle for detection

        /// <summary>
        /// Determines whether the candle at the given index is a Doji.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks.</param>
        /// <param name="index">Index of the candlestick to inspect.</param>
        /// <returns>True if this candlestick is a Doji.</returns>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Doji detection logic
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Guard against invalid indices
            return candlesticks[index].isDoji;                          // Delegate to SmartCandlestick's isDoji property
        }
    }

    /// <summary>
    /// Recognizer for bullish Doji variations.
    /// </summary>
    public class Recognizer_BullishDoji : Recognizer // Recognizer that checks SmartCandlestick.isBullishDoji
    {
        /// <inheritdoc/>
        public override string PatternName => "Bullish Doji"; // Pattern name for bullish Doji

        /// <inheritdoc/>
        public override int PatternSize => 1; // Single-candlestick pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bullish Doji.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bullish Doji detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Validate index bounds
            return candlesticks[index].isBullishDoji;                   // Use SmartCandlestick's bullish Doji flag
        }
    }

    /// <summary>
    /// Recognizer for bearish Doji variations.
    /// </summary>
    public class Recognizer_BearishDoji : Recognizer // Recognizer using SmartCandlestick.isBearishDoji
    {
        /// <inheritdoc/>
        public override string PatternName => "Bearish Doji"; // Name of bearish Doji pattern

        /// <inheritdoc/>
        public override int PatternSize => 1; // One-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bearish Doji.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bearish Doji detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Index validation
            return candlesticks[index].isBearishDoji;                   // Use SmartCandlestick's bearish Doji flag
        }
    }

    /// <summary>
    /// Recognizer for Dragonfly Doji candles.
    /// </summary>
    public class Recognizer_DragonflyDoji : Recognizer // Recognizer for dragonfly Doji
    {
        /// <inheritdoc/>
        public override string PatternName => "Dragonfly Doji"; // Pattern name for dragonfly Doji

        /// <inheritdoc/>
        public override int PatternSize => 1; // Single-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a Dragonfly Doji.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Dragonfly Doji detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Protect list access
            return candlesticks[index].isDragonflyDoji;                 // Use SmartCandlestick's dragonfly flag
        }
    }

    /// <summary>
    /// Recognizer for Gravestone Doji candles.
    /// </summary>
    public class Recognizer_GravestoneDoji : Recognizer // Recognizer for gravestone Doji
    {
        /// <inheritdoc/>
        public override string PatternName => "Gravestone Doji"; // Pattern name for gravestone Doji

        /// <inheritdoc/>
        public override int PatternSize => 1; // One-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a Gravestone Doji.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Gravestone Doji detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Check bounds
            return candlesticks[index].isGravestoneDoji;                // Use SmartCandlestick's gravestone flag
        }
    }

    // ============ MARUBOZU RECOGNIZERS ============

    /// <summary>
    /// Recognizer for generic Marubozu candlesticks (long-body candles with tiny/no wicks).
    /// </summary>
    public class Recognizer_Marubozu : Recognizer // Recognizer for generic Marubozu
    {
        /// <inheritdoc/>
        public override string PatternName => "Marubozu"; // Name for generic Marubozu

        /// <inheritdoc/>
        public override int PatternSize => 1; // Uses a single candlestick

        /// <summary>
        /// Determines whether the candle at the given index is a Marubozu.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Marubozu detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Range check
            return candlesticks[index].isMarubozu;                      // Use SmartCandlestick's Marubozu flag
        }
    }

    /// <summary>
    /// Recognizer for bullish Marubozu candlesticks.
    /// </summary>
    public class Recognizer_BullishMarubozu : Recognizer // Recognizer for bullish Marubozu
    {
        /// <inheritdoc/>
        public override string PatternName => "Bullish Marubozu"; // Pattern name for bullish Marubozu

        /// <inheritdoc/>
        public override int PatternSize => 1; // Single-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bullish Marubozu.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bullish Marubozu detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Index range guard
            return candlesticks[index].isBullishMarubozu;               // Use SmartCandlestick's bullish Marubozu flag
        }
    }

    /// <summary>
    /// Recognizer for bearish Marubozu candlesticks.
    /// </summary>
    public class Recognizer_BearishMarubozu : Recognizer // Recognizer for bearish Marubozu
    {
        /// <inheritdoc/>
        public override string PatternName => "Bearish Marubozu"; // Pattern name for bearish Marubozu

        /// <inheritdoc/>
        public override int PatternSize => 1; // One-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bearish Marubozu.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bearish Marubozu detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Check bounds
            return candlesticks[index].isBearishMarubozu;               // Use SmartCandlestick's bearish Marubozu flag
        }
    }

    // ============ HAMMER RECOGNIZERS ============

    /// <summary>
    /// Recognizer for generic Hammer candlesticks.
    /// </summary>
    public class Recognizer_Hammer : Recognizer // Recognizer for generic Hammer
    {
        /// <inheritdoc/>
        public override string PatternName => "Hammer"; // Pattern name for generic Hammer

        /// <inheritdoc/>
        public override int PatternSize => 1; // Single-candlestick pattern

        /// <summary>
        /// Determines whether the candle at the given index is a Hammer.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Hammer detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Ensure valid index
            return candlesticks[index].isHammer;                        // Use SmartCandlestick's Hammer flag
        }
    }

    /// <summary>
    /// Recognizer for bullish Hammer candlesticks.
    /// </summary>
    public class Recognizer_BullishHammer : Recognizer // Recognizer for bullish Hammer
    {
        /// <inheritdoc/>
        public override string PatternName => "Bullish Hammer"; // Pattern name for bullish Hammer

        /// <inheritdoc/>
        public override int PatternSize => 1; // Single-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bullish Hammer.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bullish Hammer detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Index guard
            return candlesticks[index].isBullishHammer;                 // Use SmartCandlestick's bullish Hammer flag
        }
    }

    /// <summary>
    /// Recognizer for bearish Hammer candlesticks.
    /// </summary>
    public class Recognizer_BearishHammer : Recognizer // Recognizer for bearish Hammer
    {
        /// <inheritdoc/>
        public override string PatternName => "Bearish Hammer"; // Pattern name for bearish Hammer

        /// <inheritdoc/>
        public override int PatternSize => 1; // One-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bearish Hammer.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bearish Hammer detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Validate index
            return candlesticks[index].isBearishHammer;                 // Use SmartCandlestick's bearish Hammer flag
        }
    }

    // ============ INVERTED HAMMER RECOGNIZERS ============

    /// <summary>
    /// Recognizer for generic Inverted Hammer candlesticks.
    /// </summary>
    public class Recognizer_InvertedHammer : Recognizer // Recognizer for generic Inverted Hammer
    {
        /// <inheritdoc/>
        public override string PatternName => "Inverted Hammer"; // Name for generic Inverted Hammer

        /// <inheritdoc/>
        public override int PatternSize => 1; // Single-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is an Inverted Hammer.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Inverted Hammer detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Index validation
            return candlesticks[index].isInvertedHammer;                // Use SmartCandlestick's Inverted Hammer flag
        }
    }

    /// <summary>
    /// Recognizer for bullish Inverted Hammer candlesticks.
    /// </summary>
    public class Recognizer_BullishInvertedHammer : Recognizer // Recognizer for bullish Inverted Hammer
    {
        /// <inheritdoc/>
        public override string PatternName => "Bullish Inverted Hammer"; // Pattern name

        /// <inheritdoc/>
        public override int PatternSize => 1; // One-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bullish Inverted Hammer.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bullish Inverted Hammer detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Bound check
            return candlesticks[index].isBullishInvertedHammer;         // Use SmartCandlestick's bullish inverted flag
        }
    }

    /// <summary>
    /// Recognizer for bearish Inverted Hammer candlesticks.
    /// </summary>
    public class Recognizer_BearishInvertedHammer : Recognizer // Recognizer for bearish Inverted Hammer
    {
        /// <inheritdoc/>
        public override string PatternName => "Bearish Inverted Hammer"; // Pattern name

        /// <inheritdoc/>
        public override int PatternSize => 1; // Single-candle pattern

        /// <summary>
        /// Determines whether the candle at the given index is a bearish Inverted Hammer.
        /// </summary>
        public override bool recognize(List<SmartCandlestick> candlesticks, int index) // Bearish Inverted Hammer detection
        {
            if (index < 0 || index >= candlesticks.Count) return false; // Validate index
            return candlesticks[index].isBearishInvertedHammer;         // Use SmartCandlestick's bearish inverted flag
        }
    }
}