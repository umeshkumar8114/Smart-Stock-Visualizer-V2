using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;

namespace P2_StockAnalysis
{
    public partial class Form_Chart : Form
    {
        private List<Candlestick> _allData;
        private BindingList<Candlestick> _filtered;
        private List<SmartCandlestick> _smartCandlesticks;
        private RecognizerManager _recognizerManager;

        private string _symbol;
        private string _period;

        // Ticker simulation
        private Timer _tickerTimer;
        private int _currentTickerIndex = 0;
        private bool _tickerRunning = false;

        public Form_Chart(string title, List<Candlestick> data)
        {
            InitializeComponent();
            _allData = data;
            _filtered = new BindingList<Candlestick>(data);
            _smartCandlesticks = new List<SmartCandlestick>();
            _recognizerManager = new RecognizerManager();

            var parts = title.Split('-');
            _symbol = parts[0].Trim();
            _period = (parts.Length > 1 ? parts[1].Trim() : "Day");

            this.Text = $"{_symbol}-{_period}";

            // Setup period ComboBox
            comboBox_periodFC.Items.Clear();
            comboBox_periodFC.Items.AddRange(new string[] { "Day", "Week", "Month" });
            comboBox_periodFC.SelectedItem = _period;
            comboBox_periodFC.SelectedIndexChanged += comboBox_periodFC_SelectedIndexChanged;

            // Setup pattern ComboBox - ADD THIS CONTROL IN DESIGNER FIRST
            // Name it: comboBox_patterns
            SetupPatternComboBox();

            // Setup ticker controls - ADD THESE IN DESIGNER FIRST
            // trackBar_tickerSpeed (Min=100, Max=2000)
            // textBox_tickerSpeed
            // button_startTicker, button_stopTicker
            SetupTickerControls();

            dateTimePicker_start.Value = _allData.Min(c => c.Date);
            dateTimePicker_end.Value = _allData.Max(c => c.Date);

            ConvertToSmartCandlesticks();
            DisplayChart();
        }

        // ============ SETUP METHODS ============

        private void SetupPatternComboBox()
        {
            // Find or assume you've added comboBox_patterns in designer
            var cb = this.Controls.Find("comboBox_patterns", true).FirstOrDefault() as ComboBox;
            if (cb == null) return;

            cb.Items.Clear();
            cb.Items.Add("None"); // Option to clear annotations

            // Add all pattern names
            foreach (var name in _recognizerManager.GetAllPatternNames())
            {
                cb.Items.Add(name);
            }

            cb.SelectedIndex = 0;
            cb.SelectedIndexChanged += comboBox_patterns_SelectedIndexChanged;
        }

        private void SetupTickerControls()
        {
            _tickerTimer = new Timer();
            _tickerTimer.Tick += TickerTimer_Tick;

            // Find controls (you must add these in the designer)
            var trackBar = this.Controls.Find("trackBar_tickerSpeed", true).FirstOrDefault() as TrackBar;
            var textBox = this.Controls.Find("textBox_tickerSpeed", true).FirstOrDefault() as TextBox;
            var btnStart = this.Controls.Find("button_startTicker", true).FirstOrDefault() as Button;
            var btnStop = this.Controls.Find("button_stopTicker", true).FirstOrDefault() as Button;

            if (trackBar != null)
            {
                trackBar.Minimum = 100;
                trackBar.Maximum = 2000;
                trackBar.Value = 500;
                trackBar.ValueChanged += trackBar_tickerSpeed_ValueChanged;
            }

            if (textBox != null)
            {
                textBox.Text = "500";
                textBox.TextChanged += textBox_tickerSpeed_TextChanged;
            }

            if (btnStart != null)
                btnStart.Click += button_startTicker_Click;

            if (btnStop != null)
                btnStop.Click += button_stopTicker_Click;
        }

        // ============ TICKER SIMULATION ============

        private void button_startTicker_Click(object sender, EventArgs e)
        {
            if (_filtered.Count == 0) return;

            _currentTickerIndex = 0;
            _tickerRunning = true;

            var trackBar = this.Controls.Find("trackBar_tickerSpeed", true).FirstOrDefault() as TrackBar;
            int interval = trackBar?.Value ?? 500;

            _tickerTimer.Interval = interval;
            _tickerTimer.Start();
        }

        private void button_stopTicker_Click(object sender, EventArgs e)
        {
            _tickerTimer.Stop();
            _tickerRunning = false;

            // Show all data again
            DisplayChart();
        }

        private void TickerTimer_Tick(object sender, EventArgs e)
        {
            if (_currentTickerIndex >= _filtered.Count)
            {
                _tickerTimer.Stop();
                _tickerRunning = false;

                // Analysis happens AFTER all candlesticks displayed
                ConvertToSmartCandlesticks();
                _recognizerManager.AnalyzeAll(_smartCandlesticks);

                return;
            }

            // Display one more candlestick
            _currentTickerIndex++;
            DisplayTickerChart();
        }

        private void DisplayTickerChart()
        {
            chart_stockDisplay.Legends.Clear();

            var sPrice = chart_stockDisplay.Series["OHLC"];
            var sVol = chart_stockDisplay.Series["Volume"];

            sPrice.Points.Clear();
            sVol.Points.Clear();

            sPrice.ChartType = SeriesChartType.Candlestick;
            sPrice.XValueType = ChartValueType.Date;
            sPrice["PriceUpColor"] = "Lime";
            sPrice["PriceDownColor"] = "Red";
            sPrice["ShowOpenClose"] = "True";
            sPrice["PointWidth"] = "0.8";
            sPrice.ChartArea = "ChartArea_candlesticks";

            sVol.ChartType = SeriesChartType.Column;
            sVol.XValueType = ChartValueType.Date;
            sVol.ChartArea = "ChartArea_volume";

            // Only show candlesticks up to current index
            var visibleData = _filtered.Take(_currentTickerIndex).ToList();

            foreach (var c in visibleData)
            {
                sPrice.Points.AddXY(c.Date, (double)c.MaximumPrice, (double)c.MinimumPrice,
                    (double)c.OpeningPrice, (double)c.ClosingPrice);
                sVol.Points.AddXY(c.Date, (double)c.Volume);
            }

            chart_stockDisplay.ChartAreas["ChartArea_candlesticks"].AxisX.IsMarginVisible = false;
            chart_stockDisplay.ChartAreas["ChartArea_volume"].AxisX.IsMarginVisible = false;

            UpdateTitles();
            NormalizeChart();
            chart_stockDisplay.Invalidate();
        }

        private void trackBar_tickerSpeed_ValueChanged(object sender, EventArgs e)
        {
            var trackBar = sender as TrackBar;
            if (trackBar == null) return;

            var textBox = this.Controls.Find("textBox_tickerSpeed", true).FirstOrDefault() as TextBox;
            if (textBox != null)
                textBox.Text = trackBar.Value.ToString();

            if (_tickerRunning)
                _tickerTimer.Interval = trackBar.Value;
        }

        private void textBox_tickerSpeed_TextChanged(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox == null) return;

            if (int.TryParse(textBox.Text, out int val))
            {
                val = Math.Max(100, Math.Min(2000, val));

                var trackBar = this.Controls.Find("trackBar_tickerSpeed", true).FirstOrDefault() as TrackBar;
                if (trackBar != null)
                    trackBar.Value = val;
            }
        }

        // ============ PATTERN RECOGNITION ============

        private void ConvertToSmartCandlesticks()
        {
            _smartCandlesticks.Clear();
            foreach (var c in _filtered)
            {
                var smart = new SmartCandlestick
                {
                    Date = c.Date,
                    OpeningPrice = c.OpeningPrice,
                    MaximumPrice = c.MaximumPrice,
                    MinimumPrice = c.MinimumPrice,
                    ClosingPrice = c.ClosingPrice,
                    Volume = c.Volume
                };
                _smartCandlesticks.Add(smart);
            }

            // Analyze patterns
            _recognizerManager.AnalyzeAll(_smartCandlesticks);
        }

        private void comboBox_patterns_SelectedIndexChanged(object sender, EventArgs e)
        {
            var cb = sender as ComboBox;
            if (cb == null || cb.SelectedItem == null) return;

            string selected = cb.SelectedItem.ToString();

            // Clear existing annotations
            chart_stockDisplay.Annotations.Clear();

            if (selected == "None")
            {
                chart_stockDisplay.Invalidate();
                return;
            }

            // Get indices where pattern was found
            var indices = _recognizerManager.GetPatternIndices(selected);

            // Add annotations for each match
            foreach (var idx in indices)
            {
                if (idx < 0 || idx >= _smartCandlesticks.Count) continue;

                var candle = _smartCandlesticks[idx];

                // Create rectangle annotation
                var ann = new RectangleAnnotation
                {
                    AnchorDataPoint = chart_stockDisplay.Series["OHLC"].Points[idx],
                    Width = 2,
                    Height = (double)(candle.range * 1.2m),
                    LineColor = Color.Blue,
                    LineWidth = 2,
                    LineDashStyle = ChartDashStyle.Dash,
                    BackColor = Color.Transparent
                };

                chart_stockDisplay.Annotations.Add(ann);
            }

            chart_stockDisplay.Invalidate();
        }

        // ============ EXISTING METHODS (UPDATED) ============

        private void Form_Chart_Load(object sender, EventArgs e)
        {
            DisplayChart();
        }

        private void button_refresh_Click(object sender, EventArgs e)
        {
            FilterCandlesticks();
            ConvertToSmartCandlesticks();
            NormalizeChart();
            DisplayChart();
        }

        private void dateTimePicker_start_ValueChanged(object sender, EventArgs e)
        {
            FilterCandlesticks();
            ConvertToSmartCandlesticks();
            DisplayChart();
        }

        private void dateTimePicker_end_ValueChanged(object sender, EventArgs e)
        {
            FilterCandlesticks();
            ConvertToSmartCandlesticks();
            DisplayChart();
        }

        private void FilterCandlesticks()
        {
            var start = dateTimePicker_start.Value.Date;
            var end = dateTimePicker_end.Value.Date;

            if (end < start)
            {
                var t = start;
                start = end;
                end = t;
            }

            _filtered = new BindingList<Candlestick>(
                _allData.Where(c => c.Date >= start && c.Date <= end).ToList());
        }

        private void NormalizeChart()
        {
            if (_filtered.Count == 0) return;

            decimal maxPrice = _filtered.Max(c => c.MaximumPrice);
            decimal minPrice = _filtered.Min(c => c.MinimumPrice);
            decimal pad = Math.Max(0.01m, (maxPrice - minPrice) * 0.02m);

            chart_stockDisplay.ChartAreas["ChartArea_candlesticks"].AxisY.Maximum = (double)(maxPrice + pad);
            chart_stockDisplay.ChartAreas["ChartArea_candlesticks"].AxisY.Minimum = (double)(minPrice - pad);
        }

        private void DisplayChart()
        {
            chart_stockDisplay.Legends.Clear();
            chart_stockDisplay.Annotations.Clear(); // Clear annotations
            FilterCandlesticks();

            var sPrice = chart_stockDisplay.Series["OHLC"];
            var sVol = chart_stockDisplay.Series["Volume"];

            sPrice.Points.Clear();
            sVol.Points.Clear();

            sPrice.ChartType = SeriesChartType.Candlestick;
            sPrice.XValueType = ChartValueType.Date;
            sPrice["PriceUpColor"] = "Lime";
            sPrice["PriceDownColor"] = "Red";
            sPrice["ShowOpenClose"] = "True";
            sPrice["PointWidth"] = "0.8";
            sPrice.ChartArea = "ChartArea_candlesticks";

            sVol.ChartType = SeriesChartType.Column;
            sVol.XValueType = ChartValueType.Date;
            sVol.ChartArea = "ChartArea_volume";

            chart_stockDisplay.DataSource = _filtered;
            sPrice.XValueMember = "Date";
            sPrice.YValueMembers = "MaximumPrice,MinimumPrice,OpeningPrice,ClosingPrice";
            sVol.XValueMember = "Date";
            sVol.YValueMembers = "Volume";
            chart_stockDisplay.DataBind();

            chart_stockDisplay.ChartAreas["ChartArea_candlesticks"].AxisX.IsMarginVisible = false;
            chart_stockDisplay.ChartAreas["ChartArea_volume"].AxisX.IsMarginVisible = false;

            UpdateTitles();
            NormalizeChart();
            chart_stockDisplay.Invalidate();
        }

        private void UpdateTitles()
        {
            chart_stockDisplay.Titles.Clear();

            chart_stockDisplay.Titles.Add(new Title(
                $"{_symbol}-{_period}",
                Docking.Top,
                new Font("Segoe UI", 10, FontStyle.Bold),
                Color.Black
            ));

            chart_stockDisplay.Titles.Add(new Title(
                $"{dateTimePicker_start.Value:MM/dd/yyyy} – {dateTimePicker_end.Value:MM/dd/yyyy}",
                Docking.Top,
                new Font("Segoe UI", 9),
                Color.Gray
            ));
        }

        private void comboBox_periodFC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_periodFC.SelectedItem == null) return;

            _period = comboBox_periodFC.SelectedItem.ToString();
            LoadDataForPeriod(_period);
            this.Text = $"{_symbol}-{_period}";
            ConvertToSmartCandlesticks();
            DisplayChart();
        }

        private void LoadDataForPeriod(string period)
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Stock Data");
            string fileName = $"{_symbol}-{period}.csv";
            string path = Path.Combine(dir, fileName);

            if (!File.Exists(path))
            {
                MessageBox.Show($"Could not find file:\n{fileName}\ninside the 'Stock Data' folder.");
                return;
            }

            var data = ReadCandlesticksFromFile(path);
            if (data == null || data.Count == 0)
            {
                MessageBox.Show($"File {fileName} did not contain any usable data rows.");
                return;
            }

            _allData = data;
            _filtered = new BindingList<Candlestick>(_allData);

            dateTimePicker_start.Value = _allData.Min(c => c.Date);
            dateTimePicker_end.Value = _allData.Max(c => c.Date);
        }

        // CSV reading methods (from your original code)
        private List<Candlestick> ReadCandlesticksFromFile(string filePath)
        {
            var result = new List<Candlestick>();

            try
            {
                var lines = File.ReadAllLines(filePath);
                if (lines.Length <= 1)
                    return result;

                string[] header = SplitCsv(lines[0]).Select(h => h.Trim().Trim('"')).ToArray();

                int iDate = IndexOfHeader(header, "Date");
                int iOpen = IndexOfHeaderContains(header, "Open");
                int iHigh = IndexOfHeaderContains(header, "High");
                int iLow = IndexOfHeaderContains(header, "Low");
                int iClose = IndexOfHeaderContains(header, "Close");
                int iVol = IndexOfHeaderContains(header, "Volume");

                if (new[] { iDate, iOpen, iHigh, iLow, iClose, iVol }.Any(i => i < 0))
                    return result;

                var nfi = CultureInfo.InvariantCulture;
                var styles = NumberStyles.Any;
                string[] dateFormats = { "yyyy-MM-dd", "M/d/yyyy", "MM/dd/yyyy" };

                for (int i = 1; i < lines.Length; i++)
                {
                    var line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] p = SplitCsv(line).Select(s => s.Trim().Trim('"')).ToArray();
                    int maxNeeded = new[] { iDate, iOpen, iHigh, iLow, iClose, iVol }.Max();
                    if (p.Length <= maxNeeded) continue;

                    if (!DateTime.TryParseExact(p[iDate], dateFormats, nfi, DateTimeStyles.None, out DateTime date))
                        continue;
                    if (!decimal.TryParse(p[iOpen], styles, nfi, out decimal open)) continue;
                    if (!decimal.TryParse(p[iHigh], styles, nfi, out decimal high)) continue;
                    if (!decimal.TryParse(p[iLow], styles, nfi, out decimal low)) continue;
                    if (!decimal.TryParse(p[iClose], styles, nfi, out decimal close)) continue;
                    if (!long.TryParse(p[iVol], styles, nfi, out long volume)) continue;

                    result.Add(new Candlestick
                    {
                        Date = date,
                        OpeningPrice = open,
                        MaximumPrice = high,
                        MinimumPrice = low,
                        ClosingPrice = close,
                        Volume = volume
                    });
                }

                result.Sort((a, b) => a.Date.CompareTo(b.Date));
            }
            catch
            {
                // optional: MessageBox.Show($"Error reading file {filePath}: " + ex.Message);
            }

            return result;
        }

        private static string[] SplitCsv(string line)
        {
            var list = new List<string>();
            bool inQ = false;
            int start = 0;

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"')
                    inQ = !inQ;
                else if (line[i] == ',' && !inQ)
                {
                    list.Add(line.Substring(start, i - start));
                    start = i + 1;
                }
            }

            list.Add(line.Substring(start));
            return list.ToArray();
        }

        private static int IndexOfHeader(string[] header, string name) =>
            Array.FindIndex(header, h => string.Equals(h, name, StringComparison.OrdinalIgnoreCase));

        private static int IndexOfHeaderContains(string[] header, string fragment) =>
            Array.FindIndex(header, h => h.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0);

        private void chart_stockDisplay_Click(object sender, EventArgs e) { }
        private void textBox_endDateFormChart_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}