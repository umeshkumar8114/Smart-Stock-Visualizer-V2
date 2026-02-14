using System; // For Math functions

namespace P2_StockAnalysis // Project namespace
{
    /// <summary>
    /// SmartCandlestick extends Candlestick with computed anatomy and pattern detection.
    /// Properties compute candlestick anatomy (range, bodyRange, tails) and identify
    /// 1-candlestick patterns (Doji, Marubozu, Hammer, Inverted Hammer).
    /// </summary>
    public class SmartCandlestick : Candlestick // Derived class that adds logic on top of basic Candlestick data
    {
        // ============ ANATOMY PROPERTIES ============

        /// <summary>
        /// Total price range from high to low (MaximumPrice - MinimumPrice).
        /// </summary>
        public decimal range => MaximumPrice - MinimumPrice; // Overall high-to-low range of the candlestick

        /// <summary>
        /// Body size (absolute difference between open and close).
        /// </summary>
        public decimal bodyRange => Math.Abs(ClosingPrice - OpeningPrice); // Height of the body between open and close

        /// <summary>
        /// Upper tail/wick length (from top of body to high).
        /// </summary>
        public decimal upperTailRange
        {
            get
            {
                decimal topBody = Math.Max(OpeningPrice, ClosingPrice); // Determine the higher of open/close
                return MaximumPrice - topBody;                          // Distance from body top to high (upper wick)
            }
        }

        /// <summary>
        /// Lower tail/wick length (from low to bottom of body).
        /// </summary>
        public decimal lowerTailRange
        {
            get
            {
                decimal bottomBody = Math.Min(OpeningPrice, ClosingPrice); // Determine the lower of open/close
                return bottomBody - MinimumPrice;                          // Distance from low to body bottom (lower wick)
            }
        }

        // ============ BULLISH/BEARISH INDICATORS ============

        /// <summary>
        /// True if close &gt; open (price went up in this period).
        /// </summary>
        public bool isBullish => ClosingPrice > OpeningPrice; // Indicates a green/up candle

        /// <summary>
        /// True if close &lt; open (price went down in this period).
        /// </summary>
        public bool isBearish => ClosingPrice < OpeningPrice; // Indicates a red/down candle

        /// <summary>
        /// True if close == open (no net price change).
        /// </summary>
        public bool isNeutral => ClosingPrice == OpeningPrice; // Flat candle with no body

        // ============ PATTERN DETECTION THRESHOLDS ============

        private const decimal DojiBodyRatio = 0.05m;        // 5% body-to-range threshold for identifying Doji
        private const decimal DojiTailRatio = 0.6m;         // 60% tail-to-range threshold for dragonfly/gravestone Doji
        private const decimal HammerBodyRatio = 0.25m;      // Max 25% body-to-range ratio for hammer patterns
        private const decimal HammerTailRatio = 0.6m;       // Min 60% tail-to-range ratio for hammer patterns
        private const decimal MarubozuBodyRatio = 0.95m;    // Min 95% body-to-range ratio for marubozu patterns

        // ============ DOJI PATTERNS ============

        /// <summary>
        /// Doji: Very small body (close ≈ open), indicating indecision.
        /// Body is less than 5% of total range.
        /// </summary>
        public bool isDoji
        {
            get
            {
                if (range == 0) return false;             // Avoid division by zero when there is no range
                return (bodyRange / range) < DojiBodyRatio; // Check if body is small compared to total range
            }
        }

        /// <summary>
        /// Dragonfly Doji: Doji with long lower tail and minimal upper tail.
        /// Indicates potential bullish reversal.
        /// </summary>
        public bool isDragonflyDoji
        {
            get
            {
                if (!isDoji || range == 0) return false;        // Must first qualify as a Doji and have non-zero range
                return (lowerTailRange / range) >= DojiTailRatio && // Long lower tail relative to range
                       (upperTailRange / range) < DojiBodyRatio;    // Very small upper tail
            }
        }

        /// <summary>
        /// Gravestone Doji: Doji with long upper tail and minimal lower tail.
        /// Indicates potential bearish reversal.
        /// </summary>
        public bool isGravestoneDoji
        {
            get
            {
                if (!isDoji || range == 0) return false;        // Must be a Doji with a defined range
                return (upperTailRange / range) >= DojiTailRatio && // Long upper tail relative to range
                       (lowerTailRange / range) < DojiBodyRatio;    // Very small lower tail
            }
        }

        /// <summary>
        /// Bullish Doji: Doji with slightly bullish bias or dragonfly structure.
        /// </summary>
        public bool isBullishDoji => isDoji && (isBullish || isDragonflyDoji); // Doji that leans bullish

        /// <summary>
        /// Bearish Doji: Doji with slightly bearish bias or gravestone structure.
        /// </summary>
        public bool isBearishDoji => isDoji && (isBearish || isGravestoneDoji); // Doji that leans bearish

        // ============ MARUBOZU PATTERNS ============

        /// <summary>
        /// Marubozu: Large body with little to no tails (body is 95%+ of range).
        /// Indicates strong directional movement.
        /// </summary>
        public bool isMarubozu
        {
            get
            {
                if (range == 0) return false;                // Avoid division by zero for zero-range candles
                return (bodyRange / range) >= MarubozuBodyRatio; // Check if body dominates the full range
            }
        }

        /// <summary>
        /// True if this is a bullish Marubozu (strong upward movement).
        /// </summary>
        public bool isBullishMarubozu => isMarubozu && isBullish; // Combine marubozu shape with bullish close

        /// <summary>
        /// True if this is a bearish Marubozu (strong downward movement).
        /// </summary>
        public bool isBearishMarubozu => isMarubozu && isBearish; // Combine marubozu shape with bearish close

        // ============ HAMMER PATTERNS ============

        /// <summary>
        /// Hammer: Small body near the top, long lower tail, small upper tail.
        /// Often appears at bottoms and suggests bullish reversal.
        /// </summary>
        public bool isHammer
        {
            get
            {
                if (range == 0) return false;                        // Ensure valid range
                return (bodyRange / range) <= HammerBodyRatio &&     // Body must be relatively small
                       (lowerTailRange / range) >= HammerTailRatio && // Lower tail must be long
                       (upperTailRange / range) < HammerBodyRatio;   // Upper tail should be short
            }
        }

        /// <summary>
        /// Bullish Hammer: Hammer with a bullish close.
        /// </summary>
        public bool isBullishHammer => isHammer && isBullish; // Hammer shape with close above open

        /// <summary>
        /// Bearish Hammer: Hammer with a bearish close (less common but tracked).
        /// </summary>
        public bool isBearishHammer => isHammer && isBearish; // Hammer shape with close below open

        // ============ INVERTED HAMMER PATTERNS ============

        /// <summary>
        /// Inverted Hammer: Small body near the bottom, long upper tail, small lower tail.
        /// Can indicate bullish reversal or bearish continuation depending on context.
        /// </summary>
        public bool isInvertedHammer
        {
            get
            {
                if (range == 0) return false;                         // Ensure we can safely divide by range
                return (bodyRange / range) <= HammerBodyRatio &&      // Body should be small
                       (upperTailRange / range) >= HammerTailRatio && // Long upper tail
                       (lowerTailRange / range) < HammerBodyRatio;    // Short lower tail
            }
        }

        /// <summary>
        /// Bullish Inverted Hammer: Inverted Hammer with bullish close.
        /// </summary>
        public bool isBullishInvertedHammer => isInvertedHammer && isBullish; // Inverted hammer shape with bullish close

        /// <summary>
        /// Bearish Inverted Hammer: Inverted Hammer with bearish close.
        /// </summary>
        public bool isBearishInvertedHammer => isInvertedHammer && isBearish; // Inverted hammer shape with bearish close
    }
}