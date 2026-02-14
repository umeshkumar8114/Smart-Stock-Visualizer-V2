namespace P2_StockAnalysis
{
    partial class Form_Chart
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart_stockDisplay = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button_refresh = new System.Windows.Forms.Button();
            this.dateTimePicker_start = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_end = new System.Windows.Forms.DateTimePicker();
            this.label_startDateFormChart = new System.Windows.Forms.Label();
            this.label_endDateFormChart = new System.Windows.Forms.Label();
            this.label_periodFC = new System.Windows.Forms.Label();
            this.comboBox_periodFC = new System.Windows.Forms.ComboBox();
            this.comboBox_patterns = new System.Windows.Forms.ComboBox();
            this.trackBar_tickerSpeed = new System.Windows.Forms.TrackBar();
            this.textBox_tickerSpeed = new System.Windows.Forms.TextBox();
            this.button_startTicker = new System.Windows.Forms.Button();
            this.button_stopTicker = new System.Windows.Forms.Button();
            this.label_Pattern = new System.Windows.Forms.Label();
            this.label_TickerSpeed = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chart_stockDisplay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_tickerSpeed)).BeginInit();
            this.SuspendLayout();
            // 
            // chart_stockDisplay
            // 
            chartArea3.Name = "ChartArea_candlesticks";
            chartArea4.Name = "ChartArea_volume";
            this.chart_stockDisplay.ChartAreas.Add(chartArea3);
            this.chart_stockDisplay.ChartAreas.Add(chartArea4);
            this.chart_stockDisplay.Location = new System.Drawing.Point(24, 66);
            this.chart_stockDisplay.Name = "chart_stockDisplay";
            series3.ChartArea = "ChartArea_candlesticks";
            series3.Legend = "Legend1";
            series3.Name = "OHLC";
            series4.ChartArea = "ChartArea_candlesticks";
            series4.Legend = "Legend1";
            series4.Name = "Volume";
            this.chart_stockDisplay.Series.Add(series3);
            this.chart_stockDisplay.Series.Add(series4);
            this.chart_stockDisplay.Size = new System.Drawing.Size(1748, 537);
            this.chart_stockDisplay.TabIndex = 0;
            this.chart_stockDisplay.Text = "chart1";
            this.chart_stockDisplay.Click += new System.EventHandler(this.chart_stockDisplay_Click);
            // 
            // button_refresh
            // 
            this.button_refresh.Location = new System.Drawing.Point(471, 651);
            this.button_refresh.Name = "button_refresh";
            this.button_refresh.Size = new System.Drawing.Size(181, 85);
            this.button_refresh.TabIndex = 1;
            this.button_refresh.Text = "Refresh";
            this.button_refresh.UseVisualStyleBackColor = true;
            this.button_refresh.Click += new System.EventHandler(this.button_refresh_Click);
            // 
            // dateTimePicker_start
            // 
            this.dateTimePicker_start.Location = new System.Drawing.Point(135, 633);
            this.dateTimePicker_start.Name = "dateTimePicker_start";
            this.dateTimePicker_start.Size = new System.Drawing.Size(314, 26);
            this.dateTimePicker_start.TabIndex = 2;
            this.dateTimePicker_start.Value = new System.DateTime(2025, 8, 8, 0, 0, 0, 0);
            this.dateTimePicker_start.ValueChanged += new System.EventHandler(this.dateTimePicker_start_ValueChanged);
            // 
            // dateTimePicker_end
            // 
            this.dateTimePicker_end.Location = new System.Drawing.Point(135, 685);
            this.dateTimePicker_end.Name = "dateTimePicker_end";
            this.dateTimePicker_end.Size = new System.Drawing.Size(314, 26);
            this.dateTimePicker_end.TabIndex = 3;
            this.dateTimePicker_end.Value = new System.DateTime(2023, 3, 23, 0, 0, 0, 0);
            this.dateTimePicker_end.ValueChanged += new System.EventHandler(this.dateTimePicker_end_ValueChanged);
            // 
            // label_startDateFormChart
            // 
            this.label_startDateFormChart.AutoSize = true;
            this.label_startDateFormChart.Location = new System.Drawing.Point(31, 633);
            this.label_startDateFormChart.Name = "label_startDateFormChart";
            this.label_startDateFormChart.Size = new System.Drawing.Size(83, 20);
            this.label_startDateFormChart.TabIndex = 6;
            this.label_startDateFormChart.Text = "Start Date";
            // 
            // label_endDateFormChart
            // 
            this.label_endDateFormChart.AutoSize = true;
            this.label_endDateFormChart.Location = new System.Drawing.Point(31, 691);
            this.label_endDateFormChart.Name = "label_endDateFormChart";
            this.label_endDateFormChart.Size = new System.Drawing.Size(77, 20);
            this.label_endDateFormChart.TabIndex = 7;
            this.label_endDateFormChart.Text = "End Date";
            // 
            // label_periodFC
            // 
            this.label_periodFC.AutoSize = true;
            this.label_periodFC.Location = new System.Drawing.Point(467, 618);
            this.label_periodFC.Name = "label_periodFC";
            this.label_periodFC.Size = new System.Drawing.Size(54, 20);
            this.label_periodFC.TabIndex = 8;
            this.label_periodFC.Text = "Period";
            this.label_periodFC.Click += new System.EventHandler(this.label1_Click);
            // 
            // comboBox_periodFC
            // 
            this.comboBox_periodFC.FormattingEnabled = true;
            this.comboBox_periodFC.Items.AddRange(new object[] {
            "Day",
            "Week",
            "Month"});
            this.comboBox_periodFC.Location = new System.Drawing.Point(527, 615);
            this.comboBox_periodFC.Name = "comboBox_periodFC";
            this.comboBox_periodFC.Size = new System.Drawing.Size(121, 28);
            this.comboBox_periodFC.TabIndex = 9;
            // 
            // comboBox_patterns
            // 
            this.comboBox_patterns.FormattingEnabled = true;
            this.comboBox_patterns.Location = new System.Drawing.Point(1218, 651);
            this.comboBox_patterns.Name = "comboBox_patterns";
            this.comboBox_patterns.Size = new System.Drawing.Size(121, 28);
            this.comboBox_patterns.TabIndex = 10;
            this.comboBox_patterns.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // trackBar_tickerSpeed
            // 
            this.trackBar_tickerSpeed.Location = new System.Drawing.Point(667, 667);
            this.trackBar_tickerSpeed.Maximum = 2000;
            this.trackBar_tickerSpeed.Minimum = 100;
            this.trackBar_tickerSpeed.Name = "trackBar_tickerSpeed";
            this.trackBar_tickerSpeed.Size = new System.Drawing.Size(200, 69);
            this.trackBar_tickerSpeed.TabIndex = 11;
            this.trackBar_tickerSpeed.Value = 500;
            // 
            // textBox_tickerSpeed
            // 
            this.textBox_tickerSpeed.Location = new System.Drawing.Point(771, 622);
            this.textBox_tickerSpeed.Name = "textBox_tickerSpeed";
            this.textBox_tickerSpeed.Size = new System.Drawing.Size(100, 26);
            this.textBox_tickerSpeed.TabIndex = 12;
            this.textBox_tickerSpeed.Text = "500";
            // 
            // button_startTicker
            // 
            this.button_startTicker.Location = new System.Drawing.Point(894, 613);
            this.button_startTicker.Name = "button_startTicker";
            this.button_startTicker.Size = new System.Drawing.Size(216, 60);
            this.button_startTicker.TabIndex = 13;
            this.button_startTicker.Text = "Start Ticker";
            this.button_startTicker.UseVisualStyleBackColor = true;
            // 
            // button_stopTicker
            // 
            this.button_stopTicker.Location = new System.Drawing.Point(882, 685);
            this.button_stopTicker.Name = "button_stopTicker";
            this.button_stopTicker.Size = new System.Drawing.Size(238, 60);
            this.button_stopTicker.TabIndex = 14;
            this.button_stopTicker.Text = "Stop Ticker";
            this.button_stopTicker.UseVisualStyleBackColor = true;
            // 
            // label_Pattern
            // 
            this.label_Pattern.AutoSize = true;
            this.label_Pattern.Location = new System.Drawing.Point(1147, 654);
            this.label_Pattern.Name = "label_Pattern";
            this.label_Pattern.Size = new System.Drawing.Size(65, 20);
            this.label_Pattern.TabIndex = 15;
            this.label_Pattern.Text = "Pattern:";
            // 
            // label_TickerSpeed
            // 
            this.label_TickerSpeed.AutoSize = true;
            this.label_TickerSpeed.Location = new System.Drawing.Point(663, 625);
            this.label_TickerSpeed.Name = "label_TickerSpeed";
            this.label_TickerSpeed.Size = new System.Drawing.Size(102, 20);
            this.label_TickerSpeed.TabIndex = 16;
            this.label_TickerSpeed.Text = "Ticker Speed";
            // 
            // Form_Chart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1826, 748);
            this.Controls.Add(this.label_TickerSpeed);
            this.Controls.Add(this.label_Pattern);
            this.Controls.Add(this.button_stopTicker);
            this.Controls.Add(this.button_startTicker);
            this.Controls.Add(this.textBox_tickerSpeed);
            this.Controls.Add(this.trackBar_tickerSpeed);
            this.Controls.Add(this.comboBox_patterns);
            this.Controls.Add(this.comboBox_periodFC);
            this.Controls.Add(this.label_periodFC);
            this.Controls.Add(this.label_endDateFormChart);
            this.Controls.Add(this.label_startDateFormChart);
            this.Controls.Add(this.dateTimePicker_end);
            this.Controls.Add(this.dateTimePicker_start);
            this.Controls.Add(this.button_refresh);
            this.Controls.Add(this.chart_stockDisplay);
            this.Name = "Form_Chart";
            this.Text = "Form_Chart";
            this.Load += new System.EventHandler(this.Form_Chart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart_stockDisplay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_tickerSpeed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart_stockDisplay;
        private System.Windows.Forms.Button button_refresh;
        private System.Windows.Forms.DateTimePicker dateTimePicker_start;
        private System.Windows.Forms.DateTimePicker dateTimePicker_end;
        private System.Windows.Forms.Label label_startDateFormChart;
        private System.Windows.Forms.Label label_endDateFormChart;
        private System.Windows.Forms.Label label_periodFC;
        private System.Windows.Forms.ComboBox comboBox_periodFC;
        private System.Windows.Forms.ComboBox comboBox_patterns;
        private System.Windows.Forms.TrackBar trackBar_tickerSpeed;
        private System.Windows.Forms.TextBox textBox_tickerSpeed;
        private System.Windows.Forms.Button button_startTicker;
        private System.Windows.Forms.Button button_stopTicker;
        private System.Windows.Forms.Label label_Pattern;
        private System.Windows.Forms.Label label_TickerSpeed;
    }
}