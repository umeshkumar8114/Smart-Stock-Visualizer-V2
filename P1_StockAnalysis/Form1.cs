using System; // Provides base types like DateTime and EventArgs
using System.Collections.Generic; // Provides List<T> collection
using System.ComponentModel; // Provides BindingList<T> and CancelEventArgs
using System.Drawing; // Provides Color and Font types
using System.Globalization; // Provides CultureInfo and NumberStyles for parsing
using System.IO; // Provides file system access (File, Path, Directory)
using System.Linq; // Provides LINQ extension methods (Where, Max, Min, Take, etc.)
using System.Windows.Forms; // Provides Windows Forms UI controls
using System.Windows.Forms.DataVisualization.Charting; // Provides charting types like Chart, Series, DataPoint

namespace P2_StockAnalysis // Namespace for the Project 2 Stock Analysis application
{
    /// <summary>
    /// Main form for Project 2.
    /// Handles loading, filtering, and displaying stock candlestick and volume charts.
    /// The first loaded stock appears in this main form, and additional stocks open in new windows.
    /// Also manages the real-time ticker simulation and pattern annotation.
    /// </summary>
    public partial class Form1 : Form // Partial class since designer code is in a separate file
    {
        // Master list containing all candlesticks loaded from the current CSV file
        private List<Candlestick> candlesticksList = new List<Candlestick>(); // Initializes master candlestick list

        // Filtered list bound to the DataGridView (or used as the current visible subset)
        private BindingList<Candlestick> boundCandlesticks = new BindingList<Candlestick>(); // Initializes list used for display and charting

        // Tracks whether the first stock has already been loaded into the main form
        private bool firstStockLoaded = false; // Indicates if initial stock has been placed on main chart

        // ============ NEW REAL-TIME TICKER FIELDS ============

        private Timer _tickerTimer; // Timer that drives the "real-time" ticker playback
        private int _currentTickerIndex = 0; // Tracks how many candlesticks are currently revealed in ticker mode
        private bool _tickerRunning = false; // Flag indicating whether ticker animation is active
        private List<SmartCandlestick> _smartCandlesticks; // List of SmartCandlestick objects for pattern detection
        private RecognizerManager _recognizerManager; // Manager that runs all pattern recognizers

        /// <summary>
        /// Initializes the form and allows multiple CSV selections.
        /// </summary>
        public Form1()
        {
            InitializeComponent(); // Initialize UI components created by the designer
            openFileDialog_stockData.Multiselect = true; // Allow selecting multiple CSV files from the dialog
        }

        /// <summary>
        /// Reads and parses candlestick data from a CSV file.
        /// Handles variations in column order and date formats.
        /// </summary>
        /// <param name="filePath">Full path of the CSV file to read.</param>
        /// <returns>List of parsed Candlestick objects sorted by date.</returns>
        private List<Candlestick> ReadCandlesticksFromFile(string filePath)
        {
            var result = new List<Candlestick>(); // Initializes empty list that will store parsed candlesticks

            try
            {
                // Read all lines from the CSV file into a string array
                var lines = File.ReadAllLines(filePath); // Load entire file into memory

                // Check if file has at least 2 lines (header + one data row)
                if (lines.Length <= 1) // If only header or empty file
                {
                    MessageBox.Show("File has no data rows."); // Inform user that there is no usable data
                    return result; // Return empty result list
                }

                // Parse header row and clean each column name (remove quotes and extra whitespace)
                string[] header = SplitCsv(lines[0]).Select(h => h.Trim().Trim('"')).ToArray(); // Extract and sanitize header fields

                // Find column indices for required fields using header search helpers
                int iDate = IndexOfHeader(header, "Date"); // Index for Date column
                int iOpen = IndexOfHeaderContains(header, "Open"); // Index for Open column
                int iHigh = IndexOfHeaderContains(header, "High"); // Index for High column
                int iLow = IndexOfHeaderContains(header, "Low"); // Index for Low column
                int iClose = IndexOfHeaderContains(header, "Close"); // Index for Close column
                int iVol = IndexOfHeaderContains(header, "Volume"); // Index for Volume column

                // Validate that all required columns were found (each index should be >= 0)
                if (new[] { iDate, iOpen, iHigh, iLow, iClose, iVol }.Any(i => i < 0)) // Check if any required column is missing
                {
                    MessageBox.Show("CSV header missing one of: Date/Open/High/Low/Close/Volume."); // Warn about missing required columns
                    return result; // Return empty list if header is invalid
                }

                // Set up culture-invariant parsing to support various decimal and numeric formats
                var nfi = CultureInfo.InvariantCulture; // Use invariant culture for consistent parsing
                var styles = NumberStyles.Any; // Allow flexible numeric styles when parsing numbers

                // Define multiple date formats to handle different CSV date conventions
                string[] dateFormats = { "yyyy-MM-dd", "M/d/yyyy", "MM/dd/yyyy" }; // Supported date formats

                // Process each data line starting from index 1 (skip header at index 0)
                for (int i = 1; i < lines.Length; i++) // Loop over each data line in the file
                {
                    var line = lines[i]; // Get current CSV line

                    // Skip empty or whitespace-only lines
                    if (string.IsNullOrWhiteSpace(line)) // If line is blank
                        continue; // Move on to next line

                    // Split CSV line into fields and clean each one (trim quotes and whitespace)
                    string[] p = SplitCsv(line).Select(s => s.Trim().Trim('"')).ToArray(); // Extract and sanitize fields

                    // Determine the largest column index we need to access for this line
                    int maxNeeded = new[] { iDate, iOpen, iHigh, iLow, iClose, iVol }.Max(); // Find highest required index

                    // Skip line if there are not enough columns present
                    if (p.Length <= maxNeeded) // If this line has fewer columns than we need
                        continue; // Skip to next line

                    // Try parsing date using any of the supported formats
                    if (!DateTime.TryParseExact(p[iDate], dateFormats, nfi, DateTimeStyles.None, out DateTime date)) // Parse date string
                        continue; // Skip line if date parsing fails

                    // Try parsing opening price as decimal
                    if (!decimal.TryParse(p[iOpen], styles, nfi, out decimal open)) // Parse open price
                        continue; // Skip line if parsing fails

                    // Try parsing high price as decimal
                    if (!decimal.TryParse(p[iHigh], styles, nfi, out decimal high)) // Parse high price
                        continue; // Skip line if parsing fails

                    // Try parsing low price as decimal
                    if (!decimal.TryParse(p[iLow], styles, nfi, out decimal low)) // Parse low price
                        continue; // Skip line if parsing fails

                    // Try parsing closing price as decimal
                    if (!decimal.TryParse(p[iClose], styles, nfi, out decimal close)) // Parse closing price
                        continue; // Skip line if parsing fails

                    // Try parsing volume as long integer
                    if (!long.TryParse(p[iVol], styles, nfi, out long volume)) // Parse volume value
                        continue; // Skip line if parsing fails

                    // Create new Candlestick object with all parsed data
                    var candle = new Candlestick
                    {
                        Date = date, // Assign parsed date
                        OpeningPrice = open, // Assign open price
                        MaximumPrice = high, // Assign high price
                        MinimumPrice = low, // Assign low price
                        ClosingPrice = close, // Assign closing price
                        Volume = volume // Assign trade volume
                    };

                    // Add successfully parsed candlestick to result list
                    result.Add(candle); // Store the new candlestick in the result list
                }

                // Sort candlesticks by date in ascending order for proper temporal display
                result.Sort((a, b) => a.Date.CompareTo(b.Date)); // Ensure chronological order

                // Warn user if no valid data rows were parsed
                if (result.Count == 0) // If nothing parsed successfully
                    MessageBox.Show("No valid data rows were parsed. Check the CSV format."); // Notify user about issue
            }
            catch (Exception ex) // Catch any unexpected errors during file read/parse
            {
                // Display error message if file reading or parsing fails
                MessageBox.Show("Error reading file: " + ex.Message); // Show exception message to user
            }

            return result; // Return the final list of parsed candlesticks (may be empty)
        }

        /// <summary>
        /// No-argument version that reads from the file selected in openFileDialog.
        /// Updates the form's candlesticksList with loaded data.
        /// </summary>
        private void ReadCandlesticksFromFile()
        {
            // Get the filename from the OpenFileDialog control
            string filePath = openFileDialog_stockData.FileName; // Use currently selected file path

            // Call the parameterized version and store result in form's master list
            candlesticksList = ReadCandlesticksFromFile(filePath); // Load and parse file into candlesticksList
        }

        /// <summary>
        /// Filters candlesticks to only include those within specified date range.
        /// </summary>
        /// <param name="unfilteredList">Complete list of candlesticks to filter.</param>
        /// <param name="startDate">Earliest date to include (inclusive).</param>
        /// <param name="endDate">Latest date to include (inclusive).</param>
        /// <returns>Filtered list containing only candlesticks in the date range.</returns>
        private List<Candlestick> FilterCandlesticks(List<Candlestick> unfilteredList, DateTime startDate, DateTime endDate)
        {
            // Swap dates if end is before start to handle user error gracefully
            if (endDate < startDate) // If user accidentally reversed start/end dates
            {
                var t = startDate; // Temporarily store startDate
                startDate = endDate; // Swap: start becomes end
                endDate = t; // Swap: end becomes original start
            }

            // Use LINQ to filter candlesticks where date falls in range (compare date-only, ignore time)
            return unfilteredList
                .Where(c => c.Date.Date >= startDate.Date && c.Date.Date <= endDate.Date) // Keep candles within inclusive range
                .ToList(); // Convert filtered sequence into a new list
        }

        /// <summary>
        /// No-argument version that filters using the form's date pickers.
        /// Updates the boundCandlesticks list that is displayed in the chart/DataGridView.
        /// </summary>
        private void FilterCandlesticks()
        {
            // Call parameterized version with form's master list and date picker values
            var filtered = FilterCandlesticks(
                candlesticksList, // Use all loaded candlesticks
                dateTimePicker_startDate.Value, // Use start date chosen by user
                dateTimePicker_endDate.Value // Use end date chosen by user
            );

            // Create new BindingList from filtered results to update UI
            boundCandlesticks = new BindingList<Candlestick>(filtered); // Wrap filtered list in a BindingList for data binding
        }

        /// <summary>
        /// Normalizes chart Y-axis to use full dynamic range of visible data.
        /// Sets min/max with 2% padding above and below data range.
        /// </summary>
        private void NormalizeChart()
        {
            // Exit if no data to normalize
            if (boundCandlesticks.Count == 0) // If there are no visible candlesticks
                return; // Nothing to do

            // Find highest maximum price in all visible candlesticks
            decimal maxPrice = boundCandlesticks.Max(c => c.MaximumPrice); // Compute max high value

            // Find lowest minimum price in all visible candlesticks
            decimal minPrice = boundCandlesticks.Min(c => c.MinimumPrice); // Compute min low value

            // Calculate 2% padding, ensuring minimum padding of 0.01 for flat price data
            decimal pad = Math.Max(0.01m, (maxPrice - minPrice) * 0.02m); // Determine padding amount

            // Set chart Y-axis maximum to highest price plus padding
            chart_data.ChartAreas["ChartArea1"].AxisY.Maximum = (double)(maxPrice + pad); // Apply max with padding

            // Set chart Y-axis minimum to lowest price minus padding
            chart_data.ChartAreas["ChartArea1"].AxisY.Minimum = (double)(minPrice - pad); // Apply min with padding
        }

        /// <summary>
        /// Displays candlestick OHLC data and volume on chart controls.
        /// Configures chart appearance and populates with data points.
        /// Also sets chart titles based on symbol and date range.
        /// </summary>
        private void DisplayChart()
        {
            chart_data.Legends.Clear(); // Remove any existing legends to avoid clutter

            // Ensure chart has at least 2 series (price and volume)
            while (chart_data.Series.Count < 2) // If there are fewer than 2 series
                chart_data.Series.Add(new Series()); // Add empty series until we have two

            // Get reference to price series (Series[0])
            var sPrice = chart_data.Series[0]; // Price (candlestick) series

            // Get reference to volume series (Series[1])
            var sVol = chart_data.Series[1]; // Volume series

            // Clear any existing data points from both series
            sPrice.Points.Clear(); // Remove previous OHLC points
            sVol.Points.Clear(); // Remove previous volume points

            // Configure price series as candlestick chart
            sPrice.ChartType = SeriesChartType.Candlestick; // Use candlestick chart type
            sPrice.Name = "OHLC"; // Name the series "OHLC"
            sPrice.ChartArea = "ChartArea1"; // Draw OHLC in first chart area
            sPrice.XValueType = ChartValueType.Date; // Use Date values on X-axis

            // Set up candlestick to show green/lime for price increases
            sPrice["PriceUpColor"] = "Lime"; // Use lime for bullish candles

            // Set down candlesticks to red for price decreases
            sPrice["PriceDownColor"] = "Red"; // Use red for bearish candles

            // Enable open and close price markers on candlesticks
            sPrice["ShowOpenClose"] = "True"; // Show markers for open and close

            // Use triangle style for open/close markers
            sPrice["OpenCloseStyle"] = "Triangle"; // Set marker style to triangle

            // Set candlestick width to 80% of available space
            sPrice["PointWidth"] = "0.8"; // Make candles slightly wide

            // Configure volume series as column chart
            sVol.ChartType = SeriesChartType.Column; // Use column chart for volume
            sVol.Name = "Volume"; // Name volume series
            sVol.ChartArea = "ChartArea2"; // Plot volume in second chart area
            sVol.XValueType = ChartValueType.Date; // Use Date values on X-axis

            // Iterate through all filtered candlesticks to add to chart
            foreach (var c in boundCandlesticks) // Loop through each visible candlestick
            {
                // Create new data point for candlestick
                var p = new DataPoint(); // Create a fresh DataPoint for OHLC

                // Set X value to date converted to OLE Automation date format
                p.XValue = c.Date.ToOADate(); // Store date as double for chart

                // Set Y values in candlestick order: High, Low, Open, Close
                p.YValues = new double[]
                {
                    (double)c.MaximumPrice, // High
                    (double)c.MinimumPrice, // Low
                    (double)c.OpeningPrice, // Open
                    (double)c.ClosingPrice  // Close
                };

                // Add candlestick point to price series
                sPrice.Points.Add(p); // Append OHLC point to price series

                // Add volume point to volume series with same date
                sVol.Points.AddXY(c.Date, (double)c.Volume); // Append volume bar at same date
            }

            // Format X-axis labels in price chart to show date as yyyy-MM-dd
            chart_data.ChartAreas["ChartArea1"].AxisX.LabelStyle.Format = "yyyy-MM-dd"; // Date format for OHLC axis

            // Format X-axis labels in volume chart to show date as yyyy-MM-dd
            chart_data.ChartAreas["ChartArea2"].AxisX.LabelStyle.Format = "yyyy-MM-dd"; // Date format for volume axis

            // Force the chart to refresh and display the latest data points
            chart_data.Invalidate(); // Redraw chart with new data

            // Clear any old titles before adding new ones
            chart_data.Titles.Clear(); // Remove previously added titles

            // Add the first title line showing the stock symbol and selected period (e.g., AAPL-Day)
            chart_data.Titles.Add(new Title(
                $"{textBox_symbol.Text.Trim().ToUpper()}-{(comboBox_period.SelectedItem ?? "Day")}", // Title text with symbol and period
                Docking.Top, // Place title at the top of the chart
                new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold), // Bold font for clarity
                System.Drawing.Color.Black // Use black color for high contrast
            ));

            // Add the second title line showing the selected date range (e.g., 03/01/2023 – 04/01/2023)
            chart_data.Titles.Add(new Title(
                $"{dateTimePicker_startDate.Value:MM/dd/yyyy} – {dateTimePicker_endDate.Value:MM/dd/yyyy}", // Title text showing date range
                Docking.Top, // Display just below the first title
                new System.Drawing.Font("Segoe UI", 9), // Slightly smaller font than main title
                System.Drawing.Color.Gray // Use gray to de-emphasize relative to the main title
            ));
        }

        /// <summary>
        /// Event handler for form load - initializes date pickers, period combo box,
        /// ticker controls, and pattern recognizer manager.
        /// </summary>
        /// <param name="sender">The Form object raising the event.</param>
        /// <param name="e">Event arguments for the load event.</param>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Set start date picker to one year ago from today
            dateTimePicker_startDate.Value = DateTime.Today.AddYears(-1); // Default start date = today minus one year

            // Set end date picker to today
            dateTimePicker_endDate.Value = DateTime.Today; // Default end date = current date

            // Find the period combo box control by name
            var cb = this.Controls.Find("comboBox_period", true).FirstOrDefault() as ComboBox; // Search for period combo box in control tree

            // If combo box exists and is empty, populate it
            if (cb != null && cb.Items.Count == 0) // Ensure we only populate once
            {
                // Add day, week, month options to combo box (month includes typo "monh" for compatibility)
                cb.Items.AddRange(new object[] { "day", "week", "monh" }); // Insert selectable periods

                // Set default selection to "day"
                cb.SelectedItem = "day"; // Default to day period

                // Wire up event handler for when user changes selection
                cb.SelectedIndexChanged += comboBox_period_SelectedIndexChanged; // Attach handler for period changes
            }

            _smartCandlesticks = new List<SmartCandlestick>(); // Initialize SmartCandlestick list
            _recognizerManager = new RecognizerManager(); // Create recognizer manager to detect patterns
            SetupTickerControls(); // Initialize ticker-related UI and timer
            SetupPatternComboBox(); // Populate pattern selection combo box
        }

        /// <summary>
        /// Event handler for period combo box selection change.
        /// Automatically loads appropriate CSV file when user selects day/week/month.
        /// </summary>
        /// <param name="sender">The ComboBox control that triggered the event.</param>
        /// <param name="e">Event arguments for selection change.</param>
        private void comboBox_period_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Resolve CSV file path based on current symbol and period selection
            string path = ResolveCsvPathFromFields(); // Try to locate matching CSV file

            // Exit if no valid path found
            if (path == null) // If file was not found
                return; // Do nothing

            // Load candlesticks from the resolved file path
            candlesticksList = ReadCandlesticksFromFile(path); // Load data specific to this period

            // Filter candlesticks based on date picker range
            FilterCandlesticks(); // Apply date range filter to loaded data

            // Update DataGridView with filtered data if needed (currently commented out)
            // dataGridView_candlesticks.DataSource = boundCandlesticks; // Bind filtered data to grid (if in use)

            // Normalize chart Y-axis to fit filtered data
            NormalizeChart(); // Adjust Y-axis to fit visible data

            // Display updated data on chart
            DisplayChart(); // Redraw chart with new period data
        }

        /// <summary>
        /// Resolves CSV file path based on symbol textbox and period combo box values.
        /// Looks for files in "Stock Data" folder with naming convention: SYMBOL-Period.csv.
        /// </summary>
        /// <returns>Full path to CSV file if found, null otherwise.</returns>
        private string ResolveCsvPathFromFields()
        {
            // Get stock symbol from textbox, trim whitespace and convert to uppercase
            string symbol = (textBox_symbol.Text ?? "").Trim().ToUpper(); // Normalize symbol input

            // Return null if symbol is empty
            if (string.IsNullOrWhiteSpace(symbol)) // If no symbol was entered
                return null; // Cannot resolve path without symbol

            // Build path to "Stock Data" folder in current working directory
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Stock Data"); // Compute folder path

            // Get period suffix (Day/Week/Month) from combo box
            string suffix = TryGetPeriodSuffix(out string sfx) ? sfx : "Day"; // Determine suffix from UI selection

            // Build list of candidate file paths to check
            var candidates = (sfx != null) // If suffix was determined from combo box
                ? new[] { Path.Combine(dir, $"{symbol}-{suffix}.csv") } // Only try that specific suffix
                : new[]
                  {
                      Path.Combine(dir, $"{symbol}-Day.csv"), // Try Day file
                      Path.Combine(dir, $"{symbol}-Week.csv"), // Try Week file
                      Path.Combine(dir, $"{symbol}-Month.csv") // Try Month file
                  };

            // Check each candidate path and return the first one that exists
            foreach (var path in candidates) // Loop over candidate file paths
                if (File.Exists(path)) // If the candidate file exists
                    return path; // Return this file path

            // Return null if no valid file found
            return null; // Indicate that resolution failed
        }

        /// <summary>
        /// Resolves CSV path by first checking form fields (symbol + period),
        /// then falling back to file dialog selection if necessary.
        /// </summary>
        /// <returns>Full path to CSV file if found, null otherwise.</returns>
        private string ResolveCsvPath()
        {
            // Try to resolve path based on symbol and period fields
            string byFields = ResolveCsvPathFromFields(); // Attempt to resolve from inputs

            // Return field-based path if found
            if (!string.IsNullOrEmpty(byFields)) // If a path was resolved
                return byFields; // Use that path

            // Fall back to file dialog selection if it exists and file is valid
            if (!string.IsNullOrWhiteSpace(openFileDialog_stockData.FileName) && // Ensure a file was selected
                File.Exists(openFileDialog_stockData.FileName)) // Ensure the file still exists
            {
                return openFileDialog_stockData.FileName; // Use previously selected file
            }

            // Return null if no valid path found
            return null; // No usable file path
        }

        /// <summary>
        /// Gets the period suffix (Day/Week/Month) from combo box selection.
        /// </summary>
        /// <param name="suffix">Output parameter containing the suffix string.</param>
        /// <returns>True if suffix was determined (suffix is always set by this method).</returns>
        private bool TryGetPeriodSuffix(out string suffix)
        {
            // Default to "Day" period in case of any failure
            suffix = "Day"; // Initialize suffix to default value

            // Find period combo box by name
            var cb = this.Controls.Find("comboBox_period", true).FirstOrDefault() as ComboBox; // Get reference to period combo box

            // Return default if combo box not found or no selection
            if (cb == null || cb.SelectedItem == null) // If combo box missing or not selected
                return true; // Suffix remains "Day" and method returns true

            // Get selected value and normalize to lowercase
            var val = cb.SelectedItem.ToString().Trim().ToLowerInvariant(); // Normalize selection string

            // Map combo box value to file suffix: handle daily/day labels
            if (val == "daily" || val == "day") // If user chose daily resolution
            {
                suffix = "Day"; // Set suffix to "Day" for SYMBOL-Day.csv
                return true; // Indicate success
            }

            // Map selection to weekly/week suffix
            if (val == "weekly" || val == "week") // If user chose weekly resolution
            {
                suffix = "Week"; // Set suffix to "Week" for SYMBOL-Week.csv
                return true; // Indicate success
            }

            // Map selection to monthly/month (also handle typo "monh")
            if (val == "monthly" || val == "month" || val == "monh") // If user chose monthly resolution or typo
            {
                suffix = "Month"; // Set suffix to "Month" for SYMBOL-Month.csv
                return true; // Indicate success
            }

            // If none of the above matched, fall back to "Day" by default
            suffix = "Day"; // Ensure suffix still has a valid value
            return true; // Always return true since suffix is assigned in all paths
        }

        /// <summary>
        /// Event handler for "Load Data" button click.
        /// Uses an OpenFileDialog to select one or more CSV files and
        /// loads the first into the main chart, opening additional charts for the rest.
        /// </summary>
        /// <param name="sender">The Button control that was clicked.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void button_loadData_Click(object sender, EventArgs e)
        {
            // Set initial directory of dialog to "Stock Data" folder in current directory
            openFileDialog_stockData.InitialDirectory = Path.Combine(
                Directory.GetCurrentDirectory(), "Stock Data"); // Start file browsing in Stock Data folder

            // Filter the dialog to only show CSV files
            openFileDialog_stockData.Filter = "CSV Files|*.csv"; // Restrict file selection to CSVs

            // Allow multiple CSVs to be selected at once
            openFileDialog_stockData.Multiselect = true; // Enable multi-select in dialog

            // Show dialog and exit handler if user cancels
            if (openFileDialog_stockData.ShowDialog() != DialogResult.OK) // If user did not click OK
                return; // Abort load operation

            // Retrieve all selected file paths
            string[] selectedFiles = openFileDialog_stockData.FileNames; // Get array of chosen CSV file paths

            // Loop through each selected file
            for (int i = 0; i < selectedFiles.Length; i++) // Iterate over selected files by index
            {
                string path = selectedFiles[i]; // Current file path

                // Read candlesticks from current file
                var newData = ReadCandlesticksFromFile(path); // Parse CSV into candlestick list

                // Extract symbol from filename (portion before first '-')
                string symbol = Path.GetFileNameWithoutExtension(path).Split('-')[0].ToUpper(); // Derive symbol from file name

                // First selected stock goes into the main chart (if main not yet populated)
                if (i == 0 && !firstStockLoaded) // If this is the first file and main hasn't loaded a stock yet
                {
                    // First selected stock → main chart
                    candlesticksList = newData; // Set main candlestick list to new data
                    textBox_symbol.Text = symbol; // Reflect symbol in text box
                    FilterCandlesticks(); // Filter using current date range
                    NormalizeChart(); // Adjust chart scaling to data
                    DisplayChart(); // Show data on main chart
                    firstStockLoaded = true; // Mark that first stock is now loaded
                }
                else // For all subsequent selections or if main was already loaded
                {
                    // Extract suffix (Day, Week, Month) from filename based on string matching
                    string period = "Day"; // Default period label
                    if (path.ToLower().Contains("-week")) period = "Week"; // If filename mentions week
                    else if (path.ToLower().Contains("-month")) period = "Month"; // If filename mentions month

                    // Create a new chart window for this additional stock
                    var chartForm = new Form_Chart($"{symbol}-{period}", newData); // Build form title and pass data

                    // Show the additional chart form
                    chartForm.Show(); // Display the new chart window
                }
            }
        }

        /// <summary>
        /// Event handler for "Update Data" button click.
        /// Reloads data from the resolved file (based on symbol and period),
        /// applies the current date range, and refreshes the chart.
        /// </summary>
        /// <param name="sender">The Button control that was clicked.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void button_updateData_Click(object sender, EventArgs e)
        {
            // Resolve CSV path from symbol and period fields on the form
            string path = ResolveCsvPathFromFields(); // Determine which file to load

            // Show error if no valid file was found
            if (path == null) // If path resolution failed
            {
                MessageBox.Show("Enter a symbol and choose a valid period. File not found in 'Stock Data'."); // Explain problem to user
                return; // Abort update operation
            }

            // Read candlesticks from resolved file path
            candlesticksList = ReadCandlesticksFromFile(path); // Load fresh data from CSV

            // Filter candlesticks using current date picker values
            var filtered = FilterCandlesticks(
                candlesticksList, // Raw loaded data
                dateTimePicker_startDate.Value, // Selected start date
                dateTimePicker_endDate.Value // Selected end date
            );

            // Create new binding list from filtered results
            boundCandlesticks = new BindingList<Candlestick>(filtered); // Replace boundCandlesticks with filtered subset

            // Convert filtered candlesticks to SmartCandlesticks for pattern detection
            ConvertToSmartCandlesticks(); // Build SmartCandlestick list and analyze patterns

            // Update DataGridView data source if needed (currently commented out)
            // dataGridView_candlesticks.DataSource = boundCandlesticks; // Bind filtered data to grid

            // Normalize chart Y-axis for filtered data
            NormalizeChart(); // Adjust Y-axis to match new visible range

            // Redraw chart with updated data
            DisplayChart(); // Render updated candlestick and volume chart
        }

        /// <summary>
        /// Event handler for start date picker value change.
        /// Can be used to auto-update display when date changes (currently optional).
        /// </summary>
        /// <param name="sender">The DateTimePicker control that changed.</param>
        /// <param name="e">Event arguments for the change event.</param>
        private void dateTimePicker_startDate_ValueChanged(object sender, EventArgs e)
        {
            // Optional: Uncomment to auto-update chart whenever start date changes
            // button_updateData_Click(sender, e); // Trigger update pipeline automatically
        }

        /// <summary>
        /// Event handler for end date picker value change.
        /// Can be used to auto-update display when date changes (currently optional).
        /// </summary>
        /// <param name="sender">The DateTimePicker control that changed.</param>
        /// <param name="e">Event arguments for the change event.</param>
        private void dateTimePicker_endDate_ValueChanged(object sender, EventArgs e)
        {
            // Optional: Uncomment to auto-update chart whenever end date changes
            // button_updateData_Click(sender, e); // Trigger update pipeline automatically
        }

        /// <summary>
        /// Event handler for file dialog OK button.
        /// Orchestrates complete data loading and display pipeline from the dialog selection.
        /// </summary>
        /// <param name="sender">The OpenFileDialog control that triggered the event.</param>
        /// <param name="e">Cancel event arguments.</param>
        private void openFileDialog_stockData_FileOk(object sender, CancelEventArgs e)
        {
            // Read candlesticks from the selected file (using no-argument helper)
            ReadCandlesticksFromFile(); // Load data from openFileDialog_stockData

            // Filter candlesticks to the current date range
            FilterCandlesticks(); // Apply date filter

            // Bind filtered data to grid if DataGridView is being used (currently commented out)
            // dataGridView_candlesticks.DataSource = boundCandlesticks; // Bind to grid view

            // Normalize chart axes to fit filtered data
            NormalizeChart(); // Adjust Y-axis for visible price range

            // Display filtered candlesticks and volume on chart
            DisplayChart(); // Render chart with new data
        }

        /// <summary>
        /// Event handler for chart click - placeholder for possible future functionality.
        /// </summary>
        /// <param name="sender">The Chart control that was clicked.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void chart_volume_Click(object sender, EventArgs e) { } // Intentionally left empty as placeholder

        /// <summary>
        /// Event handler for DataGridView cell click - placeholder for possible future functionality.
        /// </summary>
        /// <param name="sender">The DataGridView control that raised the event.</param>
        /// <param name="e">Event arguments containing cell coordinates.</param>
        private void dataGridView_candlesticks_CellContentClick(object sender, DataGridViewCellEventArgs e) { } // Placeholder

        /// <summary>
        /// Finds index of header column with exact name match (case-insensitive).
        /// </summary>
        /// <param name="header">Array of header column names.</param>
        /// <param name="name">Exact name to search for.</param>
        /// <returns>Index of matching column, or -1 if not found.</returns>
        private static int IndexOfHeader(string[] header, string name) =>
            Array.FindIndex(header, h => string.Equals(h, name, StringComparison.OrdinalIgnoreCase)); // Locate exact header match

        /// <summary>
        /// Finds index of header column containing specified text fragment (case-insensitive).
        /// </summary>
        /// <param name="header">Array of header column names.</param>
        /// <param name="fragment">Text fragment to search for within header names.</param>
        /// <returns>Index of matching column, or -1 if not found.</returns>
        private static int IndexOfHeaderContains(string[] header, string fragment) =>
            Array.FindIndex(header, h => h.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0); // Locate header that contains fragment

        /// <summary>
        /// Splits a CSV line while respecting quoted fields that may contain commas.
        /// Handles proper CSV parsing with quote tracking.
        /// </summary>
        /// <param name="line">CSV line to split.</param>
        /// <returns>Array of parsed field values.</returns>
        private static string[] SplitCsv(string line)
        {
            // List to store parsed fields as we scan the line
            var list = new List<string>(); // Accumulates fields extracted from the line

            // Track whether we are currently inside a quoted field
            bool inQ = false; // True when inside quotes

            // Track start index of the current field
            int start = 0; // Beginning index of the current token

            // Iterate through each character in the line
            for (int i = 0; i < line.Length; i++) // Scan the entire string
            {
                // Toggle quote state whenever we encounter a double quote
                if (line[i] == '"') // If current char is a quote
                    inQ = !inQ; // Flip inQ flag
                // Split on comma only when not inside quotes
                else if (line[i] == ',' && !inQ) // If we see a comma outside quotes
                {
                    // Extract the substring from 'start' up to (but not including) this comma
                    list.Add(line.Substring(start, i - start)); // Add field to list

                    // Update start to character after this comma
                    start = i + 1; // Start next field after the comma
                }
            }

            // Add final field from last comma (or start of line) to end of string
            list.Add(line.Substring(start)); // Add last token to the list

            return list.ToArray(); // Return all extracted fields as an array
        }

        /// <summary>
        /// Event handler for label click - placeholder for future functionality.
        /// </summary>
        /// <param name="sender">The Label control that was clicked.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void label4_Click(object sender, EventArgs e) { } // Placeholder event handler

        /// <summary>
        /// Event handler for label click - placeholder for future functionality.
        /// </summary>
        /// <param name="sender">The Label control that was clicked.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void label3_Click(object sender, EventArgs e) { } // Placeholder event handler

        /// <summary>
        /// Event handler for "Open Chart" button click.
        /// Opens a new Form_Chart window using the currently loaded candlesticks.
        /// </summary>
        /// <param name="sender">The Button control that was clicked.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void button_openChart_Click(object sender, EventArgs e)
        {
            // Check if any data is loaded before opening a new chart
            if (candlesticksList == null || candlesticksList.Count == 0) // If there is no loaded data
            {
                MessageBox.Show("Load data first before opening the chart."); // Prompt user to load data
                return; // Exit handler early
            }

            // Get symbol from text box and normalize, if available
            string symbol = textBox_symbol.Text.Trim().ToUpper(); // Get and normalize symbol from text box
            if (string.IsNullOrEmpty(symbol)) // If text box is blank
                symbol = "Stock"; // Use generic fallback symbol

            // Create the chart form and pass current candlestick list as data
            var chartForm = new Form_Chart($"{symbol} - Detailed Chart", candlesticksList); // Instantiate detailed chart form

            // Show the new chart form
            chartForm.Show(); // Display the secondary chart window
        }

        /// <summary>
        /// Configures the ticker timer and associates UI controls (trackbar, textBox, buttons)
        /// with their corresponding event handlers.
        /// </summary>
        private void SetupTickerControls()
        {
            _tickerTimer = new Timer(); // Create a new Timer instance for ticker updates
            _tickerTimer.Tick += TickerTimer_Tick; // Attach handler to perform work on each tick

            trackBar_tickerSpeed.ValueChanged += trackBar_tickerSpeed_ValueChanged; // Update speed when trackbar moves

            textBox_tickerSpeed.Text = "500"; // Initialize ticker speed text box to 500 ms
            textBox_tickerSpeed.TextChanged += textBox_tickerSpeed_TextChanged; // Sync text changes back to trackbar

            button_startTicker.Click += button_startTicker_Click; // Start ticker animation when start button is clicked
            button_stopTicker.Click += button_stopTicker_Click; // Stop ticker animation when stop button is clicked
        }

        /// <summary>
        /// Populates the pattern combo box with all pattern names from the RecognizerManager.
        /// Also adds a "None" option and sets up its selection changed handler.
        /// </summary>
        private void SetupPatternComboBox()
        {
            comboBox_patterns.Items.Clear(); // Clear any existing items in the combo box
            comboBox_patterns.Items.Add("None"); // First option disables pattern highlighting

            // Add each pattern name from recognizer manager as an option
            foreach (var name in _recognizerManager.GetAllPatternNames()) // Loop over all pattern names
            {
                comboBox_patterns.Items.Add(name); // Add pattern name as selectable item
            }

            comboBox_patterns.SelectedIndex = 0; // Default selection is "None" (no patterns shown)
            comboBox_patterns.SelectedIndexChanged += comboBox_patterns_SelectedIndexChanged; // Handle changes in selected pattern
        }

        /// <summary>
        /// Event handler for "Start Ticker" button click.
        /// Resets ticker index, sets timer interval, and starts playback.
        /// </summary>
        /// <param name="sender">The Button control clicked by the user.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void button_startTicker_Click(object sender, EventArgs e)
        {
            // Ensure data is loaded before starting ticker animation
            if (boundCandlesticks.Count == 0) // If no visible candlesticks
            {
                MessageBox.Show("Load data first before starting ticker."); // Inform user that they must load data
                return; // Abort start operation
            }

            _currentTickerIndex = 0; // Reset ticker index to start from first candle
            _tickerRunning = true; // Mark ticker as running
            _tickerTimer.Interval = trackBar_tickerSpeed.Value; // Set timer interval based on current trackbar value
            _tickerTimer.Start(); // Begin timer ticks to drive animation
        }

        /// <summary>
        /// Event handler for "Stop Ticker" button click.
        /// Stops the ticker timer and redraws the full chart.
        /// </summary>
        /// <param name="sender">The Button control clicked by the user.</param>
        /// <param name="e">Event arguments for the click event.</param>
        private void button_stopTicker_Click(object sender, EventArgs e)
        {
            _tickerTimer.Stop(); // Stop ticker timer so animation stops
            _tickerRunning = false; // Mark ticker as not running
            DisplayChart(); // Redraw full chart with all candlesticks visible
        }

        /// <summary>
        /// Timer tick event for the ticker animation.
        /// Reveals one more candlestick on each tick until all are visible,
        /// then runs pattern analysis once at the end.
        /// </summary>
        /// <param name="sender">The Timer that triggered the event.</param>
        /// <param name="e">Event arguments for the tick event.</param>
        private void TickerTimer_Tick(object sender, EventArgs e)
        {
            // If we've already revealed all candlesticks
            if (_currentTickerIndex >= boundCandlesticks.Count) // Check if ticker reached end
            {
                _tickerTimer.Stop(); // Stop the timer since animation is complete
                _tickerRunning = false; // Mark ticker as no longer running
                ConvertToSmartCandlesticks(); // Ensure we have SmartCandlesticks built
                _recognizerManager.AnalyzeAll(_smartCandlesticks); // Run pattern detection on full series
                return; // Exit handler
            }

            _currentTickerIndex++; // Increase number of visible candles by one
            DisplayTickerChart(); // Redraw chart showing only up to _currentTickerIndex
        }

        /// <summary>
        /// Draws the ticker chart showing only the first _currentTickerIndex candlesticks.
        /// Used to simulate real-time streaming of data.
        /// </summary>
        private void DisplayTickerChart()
        {
            chart_data.Legends.Clear(); // Remove any existing legends for a clean ticker chart

            // Ensure we have at least two series (price and volume)
            while (chart_data.Series.Count < 2) // If series count is less than 2
                chart_data.Series.Add(new Series()); // Add empty series until we have two

            var sPrice = chart_data.Series[0]; // Retrieve price (candlestick) series
            var sVol = chart_data.Series[1]; // Retrieve volume series

            sPrice.Points.Clear(); // Clear old OHLC points
            sVol.Points.Clear(); // Clear old volume points

            sPrice.ChartType = SeriesChartType.Candlestick; // Configure price series as candlesticks
            sPrice.Name = "OHLC"; // Name for OHLC series
            sPrice.ChartArea = "ChartArea1"; // Use primary chart area for price
            sPrice.XValueType = ChartValueType.Date; // Use dates on X-axis of price chart
            sPrice["PriceUpColor"] = "Lime"; // Set bullish candles to lime
            sPrice["PriceDownColor"] = "Red"; // Set bearish candles to red
            sPrice["ShowOpenClose"] = "True"; // Show open/close ticks
            sPrice["PointWidth"] = "0.8"; // Set candlestick width

            sVol.ChartType = SeriesChartType.Column; // Configure volume series as columns
            sVol.Name = "Volume"; // Name for volume series
            sVol.ChartArea = "ChartArea2"; // Use second chart area for volume
            sVol.XValueType = ChartValueType.Date; // Use dates on X-axis of volume chart

            // Take only the first _currentTickerIndex candlesticks for display
            var visibleData = boundCandlesticks.Take(_currentTickerIndex).ToList(); // Sublist representing "revealed" data

            // Add OHLC and volume points for each visible candlestick
            foreach (var c in visibleData) // Loop through visible subset
            {
                // Add OHLC candlestick point with full Y-value array (High, Low, Open, Close)
                sPrice.Points.AddXY(
                    c.Date, // X value = date
                    (double)c.MaximumPrice, // High
                    (double)c.MinimumPrice, // Low
                    (double)c.OpeningPrice, // Open
                    (double)c.ClosingPrice // Close
                );

                // Add volume bar aligned to same date
                sVol.Points.AddXY(c.Date, (double)c.Volume); // Volume at this date
            }

            chart_data.ChartAreas["ChartArea1"].AxisX.LabelStyle.Format = "yyyy-MM-dd"; // Format X-axis labels for price
            chart_data.ChartAreas["ChartArea2"].AxisX.LabelStyle.Format = "yyyy-MM-dd"; // Format X-axis labels for volume
            chart_data.Invalidate(); // Ask chart to redraw with new ticker data
        }

        /// <summary>
        /// Event handler for ticker speed trackbar value changes.
        /// Updates the text box and timer interval if ticker is running.
        /// </summary>
        /// <param name="sender">The TrackBar control that changed.</param>
        /// <param name="e">Event arguments for the change event.</param>
        private void trackBar_tickerSpeed_ValueChanged(object sender, EventArgs e)
        {
            textBox_tickerSpeed.Text = trackBar_tickerSpeed.Value.ToString(); // Reflect trackbar value in the text box

            if (_tickerRunning) // If ticker is currently active
                _tickerTimer.Interval = trackBar_tickerSpeed.Value; // Immediately update timer interval
        }

        /// <summary>
        /// Event handler for ticker speed text box changes.
        /// Parses and clamps the value, then updates the trackbar to keep them in sync.
        /// </summary>
        /// <param name="sender">The TextBox control that changed.</param>
        /// <param name="e">Event arguments for the change event.</param>
        private void textBox_tickerSpeed_TextChanged(object sender, EventArgs e)
        {
            // Try converting text into an integer representing milliseconds
            if (int.TryParse(textBox_tickerSpeed.Text, out int val)) // Validate that user entered a valid integer
            {
                // Clamp value between 100 ms and 2000 ms
                val = Math.Max(100, Math.Min(2000, val)); // Clip to allowed interval bounds

                // Update the trackbar to match the clamped value
                trackBar_tickerSpeed.Value = val; // This also triggers the trackBar's ValueChanged event
            }
        }

        /// <summary>
        /// Converts the currently bound candlesticks into SmartCandlestick objects
        /// and runs pattern analysis via RecognizerManager.
        /// </summary>
        private void ConvertToSmartCandlesticks()
        {
            _smartCandlesticks.Clear(); // Clear any previously stored SmartCandlesticks

            // Convert each basic candlestick into a SmartCandlestick with same OHLCV values
            foreach (var c in boundCandlesticks) // Loop over all visible candlesticks
            {
                var smart = new SmartCandlestick
                {
                    Date = c.Date, // Copy date
                    OpeningPrice = c.OpeningPrice, // Copy open
                    MaximumPrice = c.MaximumPrice, // Copy high
                    MinimumPrice = c.MinimumPrice, // Copy low
                    ClosingPrice = c.ClosingPrice, // Copy close
                    Volume = c.Volume // Copy volume
                };
                _smartCandlesticks.Add(smart); // Add newly created SmartCandlestick to list
            }

            _recognizerManager.AnalyzeAll(_smartCandlesticks); // Run all pattern recognizers on full SmartCandlestick list
        }

        /// <summary>
        /// Event handler for pattern combo box selection change.
        /// Clears any existing annotations and draws highlight rectangles for all
        /// candlesticks where the selected pattern occurs.
        /// </summary>
        /// <param name="sender">The ComboBox control that changed.</param>
        /// <param name="e">Event arguments for the change event.</param>
        private void comboBox_patterns_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Do nothing if no item is selected (safety check)
            if (comboBox_patterns.SelectedItem == null) return; // Guard against null selection

            string selected = comboBox_patterns.SelectedItem.ToString(); // Get pattern name selected by user
            chart_data.Annotations.Clear(); // Remove existing annotations from chart before drawing new ones

            // If user selected "None", simply refresh chart with no highlights
            if (selected == "None") // If pattern selection is disabled
            {
                chart_data.Invalidate(); // Redraw chart without any annotations
                return; // Exit handler
            }

            // Get list of indices where this pattern was detected
            var indices = _recognizerManager.GetPatternIndices(selected); // Retrieve indices for this pattern

            var sPrice = chart_data.Series[0]; // Use price series as anchor for annotations

            // Add a rectangle annotation around each matching candlestick
            foreach (var idx in indices) // Loop through all matching indices
            {
                // Guard against out-of-range indices
                if (idx < 0 || idx >= _smartCandlesticks.Count) continue; // Skip invalid indices

                var candle = _smartCandlesticks[idx]; // Get corresponding SmartCandlestick

                // Create a rectangle annotation to highlight this candle
                var ann = new RectangleAnnotation
                {
                    AnchorDataPoint = sPrice.Points[idx], // Attach rectangle to the corresponding price DataPoint
                    Width = 2, // Set annotation width in chart units
                    Height = (double)(candle.range * 1.2m), // Set height slightly larger than candle range for visibility
                    LineColor = Color.Blue, // Draw border in blue
                    LineWidth = 2, // Border thickness
                    LineDashStyle = ChartDashStyle.Dash, // Use dashed border style
                    BackColor = Color.Transparent // Transparent background inside rectangle
                };

                chart_data.Annotations.Add(ann); // Add rectangle annotation to chart
            }

            chart_data.Invalidate(); // Force chart redraw to show all annotation highlights
        }
    }
}