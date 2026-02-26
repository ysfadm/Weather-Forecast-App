namespace Weather_Forecasting_App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxCity = new System.Windows.Forms.TextBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.labelCityInfo = new System.Windows.Forms.Label();
            this.labelCurrentWeather = new System.Windows.Forms.Label();
            this.labelTemperature = new System.Windows.Forms.Label();
            this.labelHumidity = new System.Windows.Forms.Label();
            this.labelWindSpeed = new System.Windows.Forms.Label();
            this.labelSunrise = new System.Windows.Forms.Label();
            this.labelSunset = new System.Windows.Forms.Label();
            this.panelForecast = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.labelLoading = new System.Windows.Forms.Label();
            this.SuspendLayout();
            
            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search City:";
            
            // textBoxCity
            this.textBoxCity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.textBoxCity.Location = new System.Drawing.Point(118, 9);
            this.textBoxCity.Name = "textBoxCity";
            this.textBoxCity.Size = new System.Drawing.Size(220, 25);
            this.textBoxCity.TabIndex = 1;
            this.textBoxCity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextBoxCity_KeyDown);
            
            // buttonSearch
            this.buttonSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonSearch.Location = new System.Drawing.Point(344, 9);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(75, 25);
            this.buttonSearch.TabIndex = 2;
            this.buttonSearch.Text = "Search";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.ButtonSearch_Click);
            
            // labelCityInfo
            this.labelCityInfo.AutoSize = true;
            this.labelCityInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelCityInfo.Location = new System.Drawing.Point(12, 45);
            this.labelCityInfo.Name = "labelCityInfo";
            this.labelCityInfo.Size = new System.Drawing.Size(200, 25);
            this.labelCityInfo.TabIndex = 3;
            this.labelCityInfo.Text = "Current Weather in City";
            
            // labelCurrentWeather
            this.labelCurrentWeather.AutoSize = true;
            this.labelCurrentWeather.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelCurrentWeather.Location = new System.Drawing.Point(12, 75);
            this.labelCurrentWeather.Name = "labelCurrentWeather";
            this.labelCurrentWeather.Size = new System.Drawing.Size(150, 20);
            this.labelCurrentWeather.TabIndex = 4;
            this.labelCurrentWeather.Text = "Condition: -";
            
            // labelTemperature
            this.labelTemperature.AutoSize = true;
            this.labelTemperature.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelTemperature.Location = new System.Drawing.Point(12, 100);
            this.labelTemperature.Name = "labelTemperature";
            this.labelTemperature.Size = new System.Drawing.Size(150, 20);
            this.labelTemperature.TabIndex = 5;
            this.labelTemperature.Text = "Temperature: -";
            
            // labelHumidity
            this.labelHumidity.AutoSize = true;
            this.labelHumidity.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelHumidity.Location = new System.Drawing.Point(12, 125);
            this.labelHumidity.Name = "labelHumidity";
            this.labelHumidity.Size = new System.Drawing.Size(150, 20);
            this.labelHumidity.TabIndex = 6;
            this.labelHumidity.Text = "Humidity: -";
            
            // labelWindSpeed
            this.labelWindSpeed.AutoSize = true;
            this.labelWindSpeed.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelWindSpeed.Location = new System.Drawing.Point(12, 150);
            this.labelWindSpeed.Name = "labelWindSpeed";
            this.labelWindSpeed.Size = new System.Drawing.Size(150, 20);
            this.labelWindSpeed.TabIndex = 7;
            this.labelWindSpeed.Text = "Wind Speed: -";
            
            // labelSunrise
            this.labelSunrise.AutoSize = true;
            this.labelSunrise.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelSunrise.Location = new System.Drawing.Point(12, 175);
            this.labelSunrise.Name = "labelSunrise";
            this.labelSunrise.Size = new System.Drawing.Size(150, 20);
            this.labelSunrise.TabIndex = 8;
            this.labelSunrise.Text = "Sunrise: -";
            
            // labelSunset
            this.labelSunset.AutoSize = true;
            this.labelSunset.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelSunset.Location = new System.Drawing.Point(12, 200);
            this.labelSunset.Name = "labelSunset";
            this.labelSunset.Size = new System.Drawing.Size(150, 20);
            this.labelSunset.TabIndex = 9;
            this.labelSunset.Text = "Sunset: -";
            
            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(12, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 21);
            this.label2.TabIndex = 10;
            this.label2.Text = "5 Day Forecast:";
            
            // panelForecast
            this.panelForecast.AutoScroll = true;
            this.panelForecast.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelForecast.Location = new System.Drawing.Point(12, 254);
            this.panelForecast.Name = "panelForecast";
            this.panelForecast.Size = new System.Drawing.Size(407, 250);
            this.panelForecast.TabIndex = 11;
            
            // labelLoading
            this.labelLoading.AutoSize = true;
            this.labelLoading.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelLoading.ForeColor = System.Drawing.Color.Blue;
            this.labelLoading.Location = new System.Drawing.Point(12, 510);
            this.labelLoading.Name = "labelLoading";
            this.labelLoading.Size = new System.Drawing.Size(0, 19);
            this.labelLoading.TabIndex = 12;
            
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 540);
            this.Controls.Add(this.labelLoading);
            this.Controls.Add(this.panelForecast);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelSunset);
            this.Controls.Add(this.labelSunrise);
            this.Controls.Add(this.labelWindSpeed);
            this.Controls.Add(this.labelHumidity);
            this.Controls.Add(this.labelTemperature);
            this.Controls.Add(this.labelCurrentWeather);
            this.Controls.Add(this.labelCityInfo);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.textBoxCity);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Weather Forecasting Application";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxCity;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.Label labelCityInfo;
        private System.Windows.Forms.Label labelCurrentWeather;
        private System.Windows.Forms.Label labelTemperature;
        private System.Windows.Forms.Label labelHumidity;
        private System.Windows.Forms.Label labelWindSpeed;
        private System.Windows.Forms.Label labelSunrise;
        private System.Windows.Forms.Label labelSunset;
        private System.Windows.Forms.Panel panelForecast;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelLoading;
    }
}
