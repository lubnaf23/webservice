namespace A1q4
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
            this.urlText = new System.Windows.Forms.TextBox();
            this.search = new System.Windows.Forms.Button();
            this.urlText1 = new System.Windows.Forms.TextBox();
            this.search2 = new System.Windows.Forms.Button();
            this.textContent = new System.Windows.Forms.WebBrowser();
            this.title = new System.Windows.Forms.Label();
            this.grpCalculator = new System.Windows.Forms.GroupBox();
            this.grpTemperature = new System.Windows.Forms.GroupBox();
            this.txtCalc1 = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.lblTemp = new System.Windows.Forms.Label();
            this.lblCalcResult = new System.Windows.Forms.Label();
            this.txtCalc2 = new System.Windows.Forms.TextBox();
            this.grpCalculator.SuspendLayout();
            this.grpTemperature.SuspendLayout();
            this.SuspendLayout();
            // 
            // urlText
            // 
            this.urlText.Location = new System.Drawing.Point(13, 13);
            this.urlText.Name = "urlText";
            this.urlText.Size = new System.Drawing.Size(614, 26);
            this.urlText.TabIndex = 0;
            this.urlText.Text = "google.com";
            // 
            // search
            // 
            this.search.Location = new System.Drawing.Point(652, 13);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(136, 26);
            this.search.TabIndex = 1;
            this.search.Text = "Search";
            this.search.UseVisualStyleBackColor = true;
            this.search.Click += new System.EventHandler(this.search_Click);
            // 
            // urlText1
            // 
            this.urlText1.Location = new System.Drawing.Point(77, 235);
            this.urlText1.Name = "urlText1";
            this.urlText1.Size = new System.Drawing.Size(614, 26);
            this.urlText1.TabIndex = 3;
            this.urlText1.Text = "search";
            this.urlText1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // search2
            // 
            this.search2.Location = new System.Drawing.Point(706, 235);
            this.search2.Name = "search2";
            this.search2.Size = new System.Drawing.Size(40, 26);
            this.search2.TabIndex = 4;
            this.search2.Text = "Go";
            this.search2.UseVisualStyleBackColor = true;
            this.search2.Click += new System.EventHandler(this.search2_Click);
            // 
            // textContent
            // 
            this.textContent.Location = new System.Drawing.Point(12, -164);
            this.textContent.MinimumSize = new System.Drawing.Size(20, 20);
            this.textContent.Name = "textContent";
            this.textContent.Size = new System.Drawing.Size(759, 393);
            this.textContent.TabIndex = 6;
            // 
            // title
            // 
            this.title.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.title.Location = new System.Drawing.Point(195, 125);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(386, 85);
            this.title.TabIndex = 7;
            this.title.Text = "MY BROWSER";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCalculator
            // 
            this.grpCalculator.Controls.Add(this.lblCalcResult);
            this.grpCalculator.Controls.Add(this.btnDivide);
            this.grpCalculator.Controls.Add(this.btnMultiply);
            this.grpCalculator.Controls.Add(this.btnSubtract);
            this.grpCalculator.Controls.Add(this.btnAdd);
            this.grpCalculator.Controls.Add(this.txtCalc2);
            this.grpCalculator.Controls.Add(this.txtCalc1);
            this.grpCalculator.Location = new System.Drawing.Point(39, 288);
            this.grpCalculator.Name = "grpCalculator";
            this.grpCalculator.Size = new System.Drawing.Size(215, 150);
            this.grpCalculator.TabIndex = 8;
            this.grpCalculator.TabStop = false;
            this.grpCalculator.Text = "calculator";
            // 
            // grpTemperature
            // 
            this.grpTemperature.Controls.Add(this.lblTemp);
            this.grpTemperature.Location = new System.Drawing.Point(546, 318);
            this.grpTemperature.Name = "grpTemperature";
            this.grpTemperature.Size = new System.Drawing.Size(200, 100);
            this.grpTemperature.TabIndex = 9;
            this.grpTemperature.TabStop = false;
            this.grpTemperature.Text = "temparature";
            // 
            // txtCalc1
            // 
            this.txtCalc1.Location = new System.Drawing.Point(20, 35);
            this.txtCalc1.Name = "txtCalc1";
            this.txtCalc1.Size = new System.Drawing.Size(100, 26);
            this.txtCalc1.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(137, 37);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(28, 24);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "+";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSubtract
            // 
            this.btnSubtract.Location = new System.Drawing.Point(171, 37);
            this.btnSubtract.Name = "btnSubtract";
            this.btnSubtract.Size = new System.Drawing.Size(28, 24);
            this.btnSubtract.TabIndex = 3;
            this.btnSubtract.Text = "-";
            this.btnSubtract.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSubtract.UseVisualStyleBackColor = true;
            // 
            // btnMultiply
            // 
            this.btnMultiply.Location = new System.Drawing.Point(137, 84);
            this.btnMultiply.Name = "btnMultiply";
            this.btnMultiply.Size = new System.Drawing.Size(28, 24);
            this.btnMultiply.TabIndex = 4;
            this.btnMultiply.Text = "*";
            this.btnMultiply.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMultiply.UseVisualStyleBackColor = true;
            // 
            // btnDivide
            // 
            this.btnDivide.Location = new System.Drawing.Point(171, 84);
            this.btnDivide.Name = "btnDivide";
            this.btnDivide.Size = new System.Drawing.Size(28, 24);
            this.btnDivide.TabIndex = 5;
            this.btnDivide.Text = "/";
            this.btnDivide.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDivide.UseVisualStyleBackColor = true;
            // 
            // lblTemp
            // 
            this.lblTemp.AutoSize = true;
            this.lblTemp.Location = new System.Drawing.Point(29, 27);
            this.lblTemp.Name = "lblTemp";
            this.lblTemp.Size = new System.Drawing.Size(96, 20);
            this.lblTemp.TabIndex = 0;
            this.lblTemp.Text = "temperature";
            this.lblTemp.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lblCalcResult
            // 
            this.lblCalcResult.AutoSize = true;
            this.lblCalcResult.Location = new System.Drawing.Point(86, 127);
            this.lblCalcResult.Name = "lblCalcResult";
            this.lblCalcResult.Size = new System.Drawing.Size(48, 20);
            this.lblCalcResult.TabIndex = 6;
            this.lblCalcResult.Text = "result";
            this.lblCalcResult.Click += new System.EventHandler(this.lblCalcResult_Click);
            // 
            // txtCalc2
            // 
            this.txtCalc2.Location = new System.Drawing.Point(20, 84);
            this.txtCalc2.Name = "txtCalc2";
            this.txtCalc2.Size = new System.Drawing.Size(51, 26);
            this.txtCalc2.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grpTemperature);
            this.Controls.Add(this.grpCalculator);
            this.Controls.Add(this.textContent);
            this.Controls.Add(this.search2);
            this.Controls.Add(this.urlText1);
            this.Controls.Add(this.search);
            this.Controls.Add(this.urlText);
            this.Controls.Add(this.title);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpCalculator.ResumeLayout(false);
            this.grpCalculator.PerformLayout();
            this.grpTemperature.ResumeLayout(false);
            this.grpTemperature.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox urlText;
        private System.Windows.Forms.Button search;
        private System.Windows.Forms.TextBox urlText1;
        private System.Windows.Forms.Button search2;
        private System.Windows.Forms.WebBrowser textContent;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.GroupBox grpCalculator;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtCalc1;
        private System.Windows.Forms.GroupBox grpTemperature;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label lblCalcResult;
        private System.Windows.Forms.TextBox txtCalc2;
    }
}

