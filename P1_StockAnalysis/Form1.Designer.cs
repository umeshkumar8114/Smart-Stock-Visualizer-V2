namespace P2_StockAnalysis
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dateTimePicker_startDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_endDate = new System.Windows.Forms.DateTimePicker();
            this.openFileDialog_stockData = new System.Windows.Forms.OpenFileDialog();
            this.button_loadData = new System.Windows.Forms.Button();
            this.button_updateData = new System.Windows.Forms.Button();
            this.chart_data = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.textBox_symbol = new System.Windows.Forms.TextBox();
            this.comboBox_period = new System.Windows.Forms.ComboBox();
            this.label_startDate = new System.Windows.Forms.Label();
            this.label_endDate = new System.Windows.Forms.Label();
            this.label_stockSymbol = new System.Windows.Forms.Label();
            this.label_period = new System.Windows.Forms.Label();
            this.label_tickerSpeed = new System.Windows.Forms.Label();
            this.textBox_tickerSpeed = new System.Windows.Forms.TextBox();
            this.trackBar_tickerSpeed = new System.Windows.Forms.TrackBar();
            this.button_startTicker = new System.Windows.Forms.Button();
            this.button_stopTicker = new System.Windows.Forms.Button();
            this.label_pattern = new System.Windows.Forms.Label();
            this.comboBox_patterns = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.chart_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_tickerSpeed)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePicker_startDate
            // 
            this.dateTimePicker_startDate.Location = new System.Drawing.Point(146, 42);
            this.dateTimePicker_startDate.Name = "dateTimePicker_startDate";
            this.dateTimePicker_startDate.Size = new System.Drawing.Size(280, 26);
            this.dateTimePicker_startDate.TabIndex = 5;
            this.dateTimePicker_startDate.Value = new System.DateTime(2023, 3, 23, 0, 0, 0, 0);
            this.dateTimePicker_startDate.ValueChanged += new System.EventHandler(this.dateTimePicker_startDate_ValueChanged);
            // 
            // dateTimePicker_endDate
            // 
            this.dateTimePicker_endDate.Location = new System.Drawing.Point(146, 124);
            this.dateTimePicker_endDate.Name = "dateTimePicker_endDate";
            this.dateTimePicker_endDate.Size = new System.Drawing.Size(280, 26);
            this.dateTimePicker_endDate.TabIndex = 7;
            this.dateTimePicker_endDate.Value = new System.DateTime(2025, 8, 8, 0, 0, 0, 0);
            this.dateTimePicker_endDate.ValueChanged += new System.EventHandler(this.dateTimePicker_endDate_ValueChanged);
            // 
            // openFileDialog_stockData
            // 
            this.openFileDialog_stockData.FileName = "AAPL-Day.csv";
            this.openFileDialog_stockData.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog_stockData_FileOk);
            // 
            // button_loadData
            // 
            this.button_loadData.Location = new System.Drawing.Point(146, 366);
            this.button_loadData.Name = "button_loadData";
            this.button_loadData.Size = new System.Drawing.Size(134, 49);
            this.button_loadData.TabIndex = 8;
            this.button_loadData.Text = "Load Data";
            this.button_loadData.UseVisualStyleBackColor = true;
            this.button_loadData.Click += new System.EventHandler(this.button_loadData_Click);
            // 
            // button_updateData
            // 
            this.button_updateData.Location = new System.Drawing.Point(293, 366);
            this.button_updateData.Name = "button_updateData";
            this.button_updateData.Size = new System.Drawing.Size(133, 49);
            this.button_updateData.TabIndex = 9;
            this.button_updateData.Text = "Update Data";
            this.button_updateData.UseVisualStyleBackColor = true;
            this.button_updateData.Click += new System.EventHandler(this.button_updateData_Click);
            // 
            // chart_data
            // 
            this.chart_data.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            chartArea2.Name = "ChartArea2";
            this.chart_data.ChartAreas.Add(chartArea1);
            this.chart_data.ChartAreas.Add(chartArea2);
            this.chart_data.Location = new System.Drawing.Point(480, 25);
            this.chart_data.Name = "chart_data";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.Name = "OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series1.YValueMembers = "MaximumPrice, MinimumPrice, OpeningPrice, ClosingPrice";
            series1.YValuesPerPoint = 4;
            series2.ChartArea = "ChartArea2";
            series2.IsXValueIndexed = true;
            series2.Legend = "Legend1";
            series2.Name = "Volume";
            series2.XValueMember = "Date";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series2.YValueMembers = "Volume";
            series2.YValuesPerPoint = 4;
            series2.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.UInt64;
            this.chart_data.Series.Add(series1);
            this.chart_data.Series.Add(series2);
            this.chart_data.Size = new System.Drawing.Size(771, 428);
            this.chart_data.TabIndex = 17;
            this.chart_data.Text = "chart1";
            this.chart_data.Click += new System.EventHandler(this.chart_volume_Click);
            // 
            // textBox_symbol
            // 
            this.textBox_symbol.Location = new System.Drawing.Point(282, 218);
            this.textBox_symbol.Name = "textBox_symbol";
            this.textBox_symbol.Size = new System.Drawing.Size(134, 26);
            this.textBox_symbol.TabIndex = 18;
            this.textBox_symbol.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // comboBox_period
            // 
            this.comboBox_period.FormattingEnabled = true;
            this.comboBox_period.Items.AddRange(new object[] {
            "Day",
            "Week",
            "Month"});
            this.comboBox_period.Location = new System.Drawing.Point(282, 289);
            this.comboBox_period.Name = "comboBox_period";
            this.comboBox_period.Size = new System.Drawing.Size(134, 28);
            this.comboBox_period.TabIndex = 19;
            // 
            // label_startDate
            // 
            this.label_startDate.AutoSize = true;
            this.label_startDate.Location = new System.Drawing.Point(25, 48);
            this.label_startDate.Name = "label_startDate";
            this.label_startDate.Size = new System.Drawing.Size(83, 20);
            this.label_startDate.TabIndex = 20;
            this.label_startDate.Text = "Start Date";
            // 
            // label_endDate
            // 
            this.label_endDate.AutoSize = true;
            this.label_endDate.Location = new System.Drawing.Point(35, 124);
            this.label_endDate.Name = "label_endDate";
            this.label_endDate.Size = new System.Drawing.Size(77, 20);
            this.label_endDate.TabIndex = 21;
            this.label_endDate.Text = "End Date";
            // 
            // label_stockSymbol
            // 
            this.label_stockSymbol.AutoSize = true;
            this.label_stockSymbol.Location = new System.Drawing.Point(142, 218);
            this.label_stockSymbol.Name = "label_stockSymbol";
            this.label_stockSymbol.Size = new System.Drawing.Size(106, 20);
            this.label_stockSymbol.TabIndex = 22;
            this.label_stockSymbol.Text = "Stock Symbol";
            this.label_stockSymbol.Click += new System.EventHandler(this.label3_Click);
            // 
            // label_period
            // 
            this.label_period.AutoSize = true;
            this.label_period.Location = new System.Drawing.Point(162, 292);
            this.label_period.Name = "label_period";
            this.label_period.Size = new System.Drawing.Size(54, 20);
            this.label_period.TabIndex = 23;
            this.label_period.Text = "Period";
            // 
            // label_tickerSpeed
            // 
            this.label_tickerSpeed.AutoSize = true;
            this.label_tickerSpeed.Location = new System.Drawing.Point(35, 465);
            this.label_tickerSpeed.Name = "label_tickerSpeed";
            this.label_tickerSpeed.Size = new System.Drawing.Size(106, 20);
            this.label_tickerSpeed.TabIndex = 24;
            this.label_tickerSpeed.Text = "Ticker Speed:";
            // 
            // textBox_tickerSpeed
            // 
            this.textBox_tickerSpeed.Location = new System.Drawing.Point(180, 459);
            this.textBox_tickerSpeed.Name = "textBox_tickerSpeed";
            this.textBox_tickerSpeed.Size = new System.Drawing.Size(100, 26);
            this.textBox_tickerSpeed.TabIndex = 25;
            this.textBox_tickerSpeed.Text = "500";
            // 
            // trackBar_tickerSpeed
            // 
            this.trackBar_tickerSpeed.Location = new System.Drawing.Point(293, 446);
            this.trackBar_tickerSpeed.Maximum = 2000;
            this.trackBar_tickerSpeed.Minimum = 100;
            this.trackBar_tickerSpeed.Name = "trackBar_tickerSpeed";
            this.trackBar_tickerSpeed.Size = new System.Drawing.Size(133, 69);
            this.trackBar_tickerSpeed.TabIndex = 26;
            this.trackBar_tickerSpeed.Value = 500;
            // 
            // button_startTicker
            // 
            this.button_startTicker.Location = new System.Drawing.Point(71, 514);
            this.button_startTicker.Name = "button_startTicker";
            this.button_startTicker.Size = new System.Drawing.Size(157, 77);
            this.button_startTicker.TabIndex = 27;
            this.button_startTicker.Text = "Start Ticker";
            this.button_startTicker.UseVisualStyleBackColor = true;
            // 
            // button_stopTicker
            // 
            this.button_stopTicker.Location = new System.Drawing.Point(269, 514);
            this.button_stopTicker.Name = "button_stopTicker";
            this.button_stopTicker.Size = new System.Drawing.Size(157, 75);
            this.button_stopTicker.TabIndex = 28;
            this.button_stopTicker.Text = "Stop Ticker";
            this.button_stopTicker.UseVisualStyleBackColor = true;
            // 
            // label_pattern
            // 
            this.label_pattern.AutoSize = true;
            this.label_pattern.Location = new System.Drawing.Point(476, 474);
            this.label_pattern.Name = "label_pattern";
            this.label_pattern.Size = new System.Drawing.Size(65, 20);
            this.label_pattern.TabIndex = 29;
            this.label_pattern.Text = "Pattern:";
            // 
            // comboBox_patterns
            // 
            this.comboBox_patterns.FormattingEnabled = true;
            this.comboBox_patterns.Location = new System.Drawing.Point(547, 471);
            this.comboBox_patterns.Name = "comboBox_patterns";
            this.comboBox_patterns.Size = new System.Drawing.Size(121, 28);
            this.comboBox_patterns.TabIndex = 30;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1170);
            this.Controls.Add(this.comboBox_patterns);
            this.Controls.Add(this.label_pattern);
            this.Controls.Add(this.button_stopTicker);
            this.Controls.Add(this.button_startTicker);
            this.Controls.Add(this.trackBar_tickerSpeed);
            this.Controls.Add(this.textBox_tickerSpeed);
            this.Controls.Add(this.label_tickerSpeed);
            this.Controls.Add(this.label_period);
            this.Controls.Add(this.label_stockSymbol);
            this.Controls.Add(this.label_endDate);
            this.Controls.Add(this.label_startDate);
            this.Controls.Add(this.comboBox_period);
            this.Controls.Add(this.textBox_symbol);
            this.Controls.Add(this.chart_data);
            this.Controls.Add(this.button_updateData);
            this.Controls.Add(this.button_loadData);
            this.Controls.Add(this.dateTimePicker_endDate);
            this.Controls.Add(this.dateTimePicker_startDate);
            this.Name = "Form1";
            this.Text = "Stock Data";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_tickerSpeed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dateTimePicker_startDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_endDate;
        private System.Windows.Forms.OpenFileDialog openFileDialog_stockData;
        private System.Windows.Forms.Button button_loadData;
        private System.Windows.Forms.Button button_updateData;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_data;
        private System.Windows.Forms.TextBox textBox_symbol;
        private System.Windows.Forms.ComboBox comboBox_period;
        private System.Windows.Forms.Label label_startDate;
        private System.Windows.Forms.Label label_endDate;
        private System.Windows.Forms.Label label_stockSymbol;
        private System.Windows.Forms.Label label_period;
        private System.Windows.Forms.Label label_tickerSpeed;
        private System.Windows.Forms.TextBox textBox_tickerSpeed;
        private System.Windows.Forms.TrackBar trackBar_tickerSpeed;
        private System.Windows.Forms.Button button_startTicker;
        private System.Windows.Forms.Button button_stopTicker;
        private System.Windows.Forms.Label label_pattern;
        private System.Windows.Forms.ComboBox comboBox_patterns;
    }
}

