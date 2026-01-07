namespace 課題2._27
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.pnlWeek = new System.Windows.Forms.Panel();
            this.lblDaysResult = new System.Windows.Forms.Label();
            this.rdoMon = new System.Windows.Forms.RadioButton();
            this.rdoWed = new System.Windows.Forms.RadioButton();
            this.rdoThu = new System.Windows.Forms.RadioButton();
            this.rdoFri = new System.Windows.Forms.RadioButton();
            this.rdoSat = new System.Windows.Forms.RadioButton();
            this.rdoSun = new System.Windows.Forms.RadioButton();
            this.rdoTue = new System.Windows.Forms.RadioButton();
            this.pnlType = new System.Windows.Forms.Panel();
            this.lblValueType = new System.Windows.Forms.Label();
            this.cmbValue = new System.Windows.Forms.ComboBox();
            this.rdoYears = new System.Windows.Forms.RadioButton();
            this.rdoDays = new System.Windows.Forms.RadioButton();
            this.chkRadio = new System.Windows.Forms.CheckBox();
            this.chkCombo = new System.Windows.Forms.CheckBox();
            this.chkLabel = new System.Windows.Forms.CheckBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.pnl1 = new System.Windows.Forms.Panel();
            this.pnlImage = new System.Windows.Forms.Panel();
            this.pnl2 = new System.Windows.Forms.Panel();
            this.rdoCenter = new System.Windows.Forms.RadioButton();
            this.rdoStretch = new System.Windows.Forms.RadioButton();
            this.rdoZoom = new System.Windows.Forms.RadioButton();
            this.pnlWeek.SuspendLayout();
            this.pnlType.SuspendLayout();
            this.pnl1.SuspendLayout();
            this.pnl2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlWeek
            // 
            this.pnlWeek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlWeek.Controls.Add(this.lblDaysResult);
            this.pnlWeek.Controls.Add(this.rdoMon);
            this.pnlWeek.Controls.Add(this.rdoWed);
            this.pnlWeek.Controls.Add(this.rdoThu);
            this.pnlWeek.Controls.Add(this.rdoFri);
            this.pnlWeek.Controls.Add(this.rdoSat);
            this.pnlWeek.Controls.Add(this.rdoSun);
            this.pnlWeek.Controls.Add(this.rdoTue);
            this.pnlWeek.Location = new System.Drawing.Point(10, 12);
            this.pnlWeek.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pnlWeek.Name = "pnlWeek";
            this.pnlWeek.Size = new System.Drawing.Size(114, 136);
            this.pnlWeek.TabIndex = 0;
            // 
            // lblDaysResult
            // 
            this.lblDaysResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblDaysResult.Location = new System.Drawing.Point(76, 111);
            this.lblDaysResult.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblDaysResult.Name = "lblDaysResult";
            this.lblDaysResult.Size = new System.Drawing.Size(30, 14);
            this.lblDaysResult.TabIndex = 7;
            this.lblDaysResult.Text = "Days";
            this.lblDaysResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdoMon
            // 
            this.rdoMon.AutoSize = true;
            this.rdoMon.Location = new System.Drawing.Point(7, 9);
            this.rdoMon.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoMon.Name = "rdoMon";
            this.rdoMon.Size = new System.Drawing.Size(44, 16);
            this.rdoMon.TabIndex = 6;
            this.rdoMon.TabStop = true;
            this.rdoMon.Text = "Mon";
            this.rdoMon.UseVisualStyleBackColor = true;
            this.rdoMon.CheckedChanged += new System.EventHandler(this.rdoWeekDays_CheckedChanged);
            // 
            // rdoWed
            // 
            this.rdoWed.AutoSize = true;
            this.rdoWed.Location = new System.Drawing.Point(7, 43);
            this.rdoWed.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoWed.Name = "rdoWed";
            this.rdoWed.Size = new System.Drawing.Size(44, 16);
            this.rdoWed.TabIndex = 5;
            this.rdoWed.TabStop = true;
            this.rdoWed.Text = "Wed";
            this.rdoWed.UseVisualStyleBackColor = true;
            this.rdoWed.CheckedChanged += new System.EventHandler(this.rdoWeekDays_CheckedChanged);
            // 
            // rdoThu
            // 
            this.rdoThu.AutoSize = true;
            this.rdoThu.Location = new System.Drawing.Point(7, 60);
            this.rdoThu.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoThu.Name = "rdoThu";
            this.rdoThu.Size = new System.Drawing.Size(42, 16);
            this.rdoThu.TabIndex = 4;
            this.rdoThu.TabStop = true;
            this.rdoThu.Text = "Thu";
            this.rdoThu.UseVisualStyleBackColor = true;
            this.rdoThu.CheckedChanged += new System.EventHandler(this.rdoWeekDays_CheckedChanged);
            // 
            // rdoFri
            // 
            this.rdoFri.AutoSize = true;
            this.rdoFri.Location = new System.Drawing.Point(7, 77);
            this.rdoFri.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoFri.Name = "rdoFri";
            this.rdoFri.Size = new System.Drawing.Size(37, 16);
            this.rdoFri.TabIndex = 3;
            this.rdoFri.TabStop = true;
            this.rdoFri.Text = "Fri";
            this.rdoFri.UseVisualStyleBackColor = true;
            this.rdoFri.CheckedChanged += new System.EventHandler(this.rdoWeekDays_CheckedChanged);
            // 
            // rdoSat
            // 
            this.rdoSat.AutoSize = true;
            this.rdoSat.Location = new System.Drawing.Point(7, 94);
            this.rdoSat.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoSat.Name = "rdoSat";
            this.rdoSat.Size = new System.Drawing.Size(40, 16);
            this.rdoSat.TabIndex = 2;
            this.rdoSat.TabStop = true;
            this.rdoSat.Text = "Sat";
            this.rdoSat.UseVisualStyleBackColor = true;
            this.rdoSat.CheckedChanged += new System.EventHandler(this.rdoWeekDays_CheckedChanged);
            // 
            // rdoSun
            // 
            this.rdoSun.AutoSize = true;
            this.rdoSun.Location = new System.Drawing.Point(7, 111);
            this.rdoSun.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoSun.Name = "rdoSun";
            this.rdoSun.Size = new System.Drawing.Size(42, 16);
            this.rdoSun.TabIndex = 1;
            this.rdoSun.TabStop = true;
            this.rdoSun.Text = "Sun";
            this.rdoSun.UseVisualStyleBackColor = true;
            this.rdoSun.CheckedChanged += new System.EventHandler(this.rdoWeekDays_CheckedChanged);
            // 
            // rdoTue
            // 
            this.rdoTue.AutoSize = true;
            this.rdoTue.Location = new System.Drawing.Point(7, 26);
            this.rdoTue.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoTue.Name = "rdoTue";
            this.rdoTue.Size = new System.Drawing.Size(42, 16);
            this.rdoTue.TabIndex = 0;
            this.rdoTue.TabStop = true;
            this.rdoTue.Text = "Tue";
            this.rdoTue.UseVisualStyleBackColor = true;
            this.rdoTue.CheckedChanged += new System.EventHandler(this.rdoWeekDays_CheckedChanged);
            // 
            // pnlType
            // 
            this.pnlType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlType.Controls.Add(this.lblValueType);
            this.pnlType.Controls.Add(this.cmbValue);
            this.pnlType.Controls.Add(this.rdoYears);
            this.pnlType.Controls.Add(this.rdoDays);
            this.pnlType.Location = new System.Drawing.Point(140, 12);
            this.pnlType.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pnlType.Name = "pnlType";
            this.pnlType.Size = new System.Drawing.Size(186, 50);
            this.pnlType.TabIndex = 1;
            // 
            // lblValueType
            // 
            this.lblValueType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblValueType.Location = new System.Drawing.Point(146, 32);
            this.lblValueType.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblValueType.Name = "lblValueType";
            this.lblValueType.Size = new System.Drawing.Size(31, 14);
            this.lblValueType.TabIndex = 4;
            this.lblValueType.Text = "Days";
            this.lblValueType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbValue
            // 
            this.cmbValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbValue.FormattingEnabled = true;
            this.cmbValue.Location = new System.Drawing.Point(121, 7);
            this.cmbValue.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.cmbValue.Name = "cmbValue";
            this.cmbValue.Size = new System.Drawing.Size(58, 20);
            this.cmbValue.TabIndex = 3;
            this.cmbValue.SelectedIndexChanged += new System.EventHandler(this.cmbValue_SelectedIndexChanged);
            // 
            // rdoYears
            // 
            this.rdoYears.AutoSize = true;
            this.rdoYears.Location = new System.Drawing.Point(12, 26);
            this.rdoYears.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoYears.Name = "rdoYears";
            this.rdoYears.Size = new System.Drawing.Size(52, 16);
            this.rdoYears.TabIndex = 2;
            this.rdoYears.Text = "Years";
            this.rdoYears.UseVisualStyleBackColor = true;
            this.rdoYears.CheckedChanged += new System.EventHandler(this.rdoDaysYears_CheckedChanged);
            // 
            // rdoDays
            // 
            this.rdoDays.AutoSize = true;
            this.rdoDays.Location = new System.Drawing.Point(12, 9);
            this.rdoDays.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoDays.Name = "rdoDays";
            this.rdoDays.Size = new System.Drawing.Size(49, 16);
            this.rdoDays.TabIndex = 0;
            this.rdoDays.Text = "Days";
            this.rdoDays.UseVisualStyleBackColor = true;
            this.rdoDays.CheckedChanged += new System.EventHandler(this.rdoDaysYears_CheckedChanged);
            // 
            // chkRadio
            // 
            this.chkRadio.AutoSize = true;
            this.chkRadio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.chkRadio.Location = new System.Drawing.Point(152, 89);
            this.chkRadio.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.chkRadio.Name = "chkRadio";
            this.chkRadio.Size = new System.Drawing.Size(102, 16);
            this.chkRadio.TabIndex = 2;
            this.chkRadio.Text = "ラジオボタン確認";
            this.chkRadio.UseVisualStyleBackColor = false;
            this.chkRadio.CheckedChanged += new System.EventHandler(this.chkControl_CheckedChanged);
            // 
            // chkCombo
            // 
            this.chkCombo.AutoSize = true;
            this.chkCombo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.chkCombo.Location = new System.Drawing.Point(152, 106);
            this.chkCombo.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.chkCombo.Name = "chkCombo";
            this.chkCombo.Size = new System.Drawing.Size(109, 16);
            this.chkCombo.TabIndex = 3;
            this.chkCombo.Text = "コンボボックス確認";
            this.chkCombo.UseVisualStyleBackColor = false;
            this.chkCombo.CheckedChanged += new System.EventHandler(this.chkControl_CheckedChanged);
            // 
            // chkLabel
            // 
            this.chkLabel.AutoSize = true;
            this.chkLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.chkLabel.Location = new System.Drawing.Point(152, 124);
            this.chkLabel.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.chkLabel.Name = "chkLabel";
            this.chkLabel.Size = new System.Drawing.Size(100, 16);
            this.chkLabel.TabIndex = 4;
            this.chkLabel.Text = "ラベル表示確認";
            this.chkLabel.UseVisualStyleBackColor = false;
            this.chkLabel.CheckedChanged += new System.EventHandler(this.chkControl_CheckedChanged);
            // 
            // btnCheck
            // 
            this.btnCheck.BackColor = System.Drawing.Color.Yellow;
            this.btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheck.Location = new System.Drawing.Point(121, 32);
            this.btnCheck.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(56, 26);
            this.btnCheck.TabIndex = 5;
            this.btnCheck.Text = "button1";
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            this.btnCheck.MouseEnter += new System.EventHandler(this.btnCheck_MouseEnter);
            this.btnCheck.MouseLeave += new System.EventHandler(this.btnCheck_MouseLeave);
            // 
            // pnl1
            // 
            this.pnl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnl1.Controls.Add(this.btnCheck);
            this.pnl1.Location = new System.Drawing.Point(140, 80);
            this.pnl1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pnl1.Name = "pnl1";
            this.pnl1.Size = new System.Drawing.Size(186, 69);
            this.pnl1.TabIndex = 6;
            // 
            // pnlImage
            // 
            this.pnlImage.Location = new System.Drawing.Point(17, 166);
            this.pnlImage.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Size = new System.Drawing.Size(72, 78);
            this.pnlImage.TabIndex = 7;
            // 
            // pnl2
            // 
            this.pnl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnl2.Controls.Add(this.rdoCenter);
            this.pnl2.Controls.Add(this.rdoStretch);
            this.pnl2.Controls.Add(this.rdoZoom);
            this.pnl2.Location = new System.Drawing.Point(10, 160);
            this.pnl2.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pnl2.Name = "pnl2";
            this.pnl2.Size = new System.Drawing.Size(316, 92);
            this.pnl2.TabIndex = 8;
            // 
            // rdoCenter
            // 
            this.rdoCenter.AutoSize = true;
            this.rdoCenter.Location = new System.Drawing.Point(106, 70);
            this.rdoCenter.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoCenter.Name = "rdoCenter";
            this.rdoCenter.Size = new System.Drawing.Size(57, 16);
            this.rdoCenter.TabIndex = 2;
            this.rdoCenter.TabStop = true;
            this.rdoCenter.Text = "Center";
            this.rdoCenter.UseVisualStyleBackColor = true;
            this.rdoCenter.CheckedChanged += new System.EventHandler(this.rdoImageLayout_CheckedChanged);
            // 
            // rdoStretch
            // 
            this.rdoStretch.AutoSize = true;
            this.rdoStretch.Location = new System.Drawing.Point(106, 40);
            this.rdoStretch.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoStretch.Name = "rdoStretch";
            this.rdoStretch.Size = new System.Drawing.Size(60, 16);
            this.rdoStretch.TabIndex = 1;
            this.rdoStretch.TabStop = true;
            this.rdoStretch.Text = "Stretch";
            this.rdoStretch.UseVisualStyleBackColor = true;
            this.rdoStretch.CheckedChanged += new System.EventHandler(this.rdoImageLayout_CheckedChanged);
            // 
            // rdoZoom
            // 
            this.rdoZoom.AutoSize = true;
            this.rdoZoom.Location = new System.Drawing.Point(106, 7);
            this.rdoZoom.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.rdoZoom.Name = "rdoZoom";
            this.rdoZoom.Size = new System.Drawing.Size(51, 16);
            this.rdoZoom.TabIndex = 0;
            this.rdoZoom.TabStop = true;
            this.rdoZoom.Text = "Zoom";
            this.rdoZoom.UseVisualStyleBackColor = true;
            this.rdoZoom.CheckedChanged += new System.EventHandler(this.rdoImageLayout_CheckedChanged);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(341, 258);
            this.Controls.Add(this.pnlImage);
            this.Controls.Add(this.chkLabel);
            this.Controls.Add(this.chkCombo);
            this.Controls.Add(this.chkRadio);
            this.Controls.Add(this.pnlType);
            this.Controls.Add(this.pnlWeek);
            this.Controls.Add(this.pnl1);
            this.Controls.Add(this.pnl2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form③";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.pnlWeek.ResumeLayout(false);
            this.pnlWeek.PerformLayout();
            this.pnlType.ResumeLayout(false);
            this.pnlType.PerformLayout();
            this.pnl1.ResumeLayout(false);
            this.pnl2.ResumeLayout(false);
            this.pnl2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlWeek;
        private System.Windows.Forms.RadioButton rdoMon;
        private System.Windows.Forms.RadioButton rdoWed;
        private System.Windows.Forms.RadioButton rdoThu;
        private System.Windows.Forms.RadioButton rdoFri;
        private System.Windows.Forms.RadioButton rdoSat;
        private System.Windows.Forms.RadioButton rdoSun;
        private System.Windows.Forms.RadioButton rdoTue;
        private System.Windows.Forms.Label lblDaysResult;
        private System.Windows.Forms.Panel pnlType;
        private System.Windows.Forms.RadioButton rdoYears;
        private System.Windows.Forms.RadioButton rdoDays;
        private System.Windows.Forms.ComboBox cmbValue;
        private System.Windows.Forms.Label lblValueType;
        private System.Windows.Forms.CheckBox chkRadio;
        private System.Windows.Forms.CheckBox chkCombo;
        private System.Windows.Forms.CheckBox chkLabel;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Panel pnl1;
        private System.Windows.Forms.Panel pnlImage;
        private System.Windows.Forms.Panel pnl2;
        private System.Windows.Forms.RadioButton rdoCenter;
        private System.Windows.Forms.RadioButton rdoStretch;
        private System.Windows.Forms.RadioButton rdoZoom;
    }
}