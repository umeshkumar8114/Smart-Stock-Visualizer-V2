using System.Collections.Generic; // For Dictionary<T,T> and List<T>
using System.Linq;                // For LINQ methods like Select

namespace P2_StockAnalysis // Project namespace
{
    /// <summary>
    /// Top-level manager that coordinates all pattern recognizers.
    /// It analyzes all candlesticks using each recognizer and stores where each pattern occurs.
    /// </summary>
    public class RecognizerManager // Manager that owns and runs all pattern recognizers
    {
        // Dictionary: PatternName -> List of indices where pattern was found
        private Dictionary<string, List<int>> patternResults; // Stores indices of candles where each pattern occurs

        // All recognizers
        private List<Recognizer> recognizers; // Collection of all pattern recognizers used by the manager

        /// <summary>
        /// Initializes the RecognizerManager and registers all pattern recognizers.
        /// </summary>
        public RecognizerManager() // Constructor sets up recognizer list and result dictionary
        {
            patternResults = new Dictionary<string, List<int>>(); // Initialize the map from pattern name to indices
            recognizers = new List<Recognizer>();                 // Initialize the list of recognizers

            // Register all 1-candlestick recognizers
            recognizers.Add(new Recognizer_Doji());                // Generic Doji recognizer
            recognizers.Add(new Recognizer_BullishDoji());         // Bullish Doji recognizer
            recognizers.Add(new Recognizer_BearishDoji());         // Bearish Doji recognizer
            recognizers.Add(new Recognizer_DragonflyDoji());       // Dragonfly Doji recognizer
            recognizers.Add(new Recognizer_GravestoneDoji());      // Gravestone Doji recognizer

            recognizers.Add(new Recognizer_Marubozu());            // Generic Marubozu recognizer
            recognizers.Add(new Recognizer_BullishMarubozu());     // Bullish Marubozu recognizer
            recognizers.Add(new Recognizer_BearishMarubozu());     // Bearish Marubozu recognizer

            recognizers.Add(new Recognizer_Hammer());              // Generic Hammer recognizer
            recognizers.Add(new Recognizer_BullishHammer());       // Bullish Hammer recognizer
            recognizers.Add(new Recognizer_BearishHammer());       // Bearish Hammer recognizer

            recognizers.Add(new Recognizer_InvertedHammer());      // Generic Inverted Hammer recognizer
            recognizers.Add(new Recognizer_BullishInvertedHammer()); // Bullish Inverted Hammer recognizer
            recognizers.Add(new Recognizer_BearishInvertedHammer()); // Bearish Inverted Hammer recognizer

            // Register all 2-candlestick recognizers
            recognizers.Add(new Recognizer_Engulfing());           // Generic Engulfing recognizer
            recognizers.Add(new Recognizer_BullishEngulfing());    // Bullish Engulfing recognizer
            recognizers.Add(new Recognizer_BearishEngulfing());    // Bearish Engulfing recognizer

            recognizers.Add(new Recognizer_Harami());              // Generic Harami recognizer
            recognizers.Add(new Recognizer_BullishHarami());       // Bullish Harami recognizer
            recognizers.Add(new Recognizer_BearishHarami());       // Bearish Harami recognizer
        }

        /// <summary>
        /// Analyzes the provided candlesticks with all registered recognizers
        /// and records the indices of all detected patterns.
        /// </summary>
        /// <param name="candlesticks">List of smart candlesticks to analyze.</param>
        public void AnalyzeAll(List<SmartCandlestick> candlesticks) // Runs all recognizers on the full data set
        {
            patternResults.Clear(); // Clear previous pattern results before re-analyzing

            // Initialize result lists for each pattern
            foreach (var rec in recognizers) // Loop through all registered recognizers
            {
                patternResults[rec.PatternName] = new List<int>(); // Create a new list of indices for this pattern name
            }

            // For each candlestick, test all recognizers
            for (int i = 0; i < candlesticks.Count; i++) // Loop over every candlestick index
            {
                foreach (var rec in recognizers) // For each recognizer, check whether its pattern occurs at index i
                {
                    if (rec.recognize(candlesticks, i)) // Call recognizer's detection logic
                    {
                        patternResults[rec.PatternName].Add(i); // If a pattern is found, store this index for that pattern
                    }
                }
            }
        }

        /// <summary>
        /// Gets a list of indices where the specified pattern was found.
        /// </summary>
        /// <param name="patternName">The name of the pattern to look up.</param>
        /// <returns>List of indices where the pattern occurs; empty if not found.</returns>
        public List<int> GetPatternIndices(string patternName) // Helper to retrieve indices for a pattern
        {
            if (patternResults.ContainsKey(patternName)) // Check if we tracked this pattern
                return patternResults[patternName];      // Return the stored list if present

            return new List<int>(); // If pattern is unknown, return an empty list
        }

        /// <summary>
        /// Gets all available pattern names for populating UI controls such as ComboBox.
        /// </summary>
        /// <returns>List of pattern names recognized by this manager.</returns>
        public List<string> GetAllPatternNames() // Returns names of all patterns handled
        {
            return recognizers.Select(r => r.PatternName).ToList(); // Use LINQ to project recognizer pattern names into a list
        }

        /// <summary>
        /// Checks if a specific pattern exists at the given index.
        /// </summary>
        /// <param name="patternName">Name of the pattern to check.</param>
        /// <param name="index">Candlestick index to inspect.</param>
        /// <returns>True if the pattern occurs at this index; otherwise false.</returns>
        public bool HasPattern(string patternName, int index) // Helper to query if pattern exists at a particular index
        {
            if (!patternResults.ContainsKey(patternName)) // If pattern isn't tracked, return false immediately
                return false;

            return patternResults[patternName].Contains(index); // True if this index is in the list for that pattern
        }
    }
}