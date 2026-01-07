namespace 課題2._27
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblFileSelect = new System.Windows.Forms.Label();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.lblFileContentTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFileContent = new System.Windows.Forms.Label();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.btnShowContent = new System.Windows.Forms.Button();
            this.btnPushToForm2 = new System.Windows.Forms.Button();
            this.grpReturnValue = new System.Windows.Forms.GroupBox();
            this.lblReturnValue = new System.Windows.Forms.Label();
            this.btnYellow = new System.Windows.Forms.Button();
            this.btnGreen = new System.Windows.Forms.Button();
            this.btnBlue = new System.Windows.Forms.Button();
            this.btnUpdateFile = new System.Windows.Forms.Button();
            this.btnPushToForm3 = new System.Windows.Forms.Button();
            this.lblTime = new System.Windows.Forms.Label();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpReturnValue.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFileSelect
            // 
            this.lblFileSelect.AutoSize = true;
            this.lblFileSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblFileSelect.Location = new System.Drawing.Point(14, 25);
            this.lblFileSelect.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblFileSelect.Name = "lblFileSelect";
            this.lblFileSelect.Size = new System.Drawing.Size(69, 12);
            this.lblFileSelect.TabIndex = 0;
            this.lblFileSelect.Text = "ファイル選択：";
            this.lblFileSelect.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(84, 22);
            this.txtFilePath.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.ReadOnly = true;
            this.txtFilePath.Size = new System.Drawing.Size(141, 19);
            this.txtFilePath.TabIndex = 1;
            // 
            // lblFileContentTitle
            // 
            this.lblFileContentTitle.AutoSize = true;
            this.lblFileContentTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblFileContentTitle.Location = new System.Drawing.Point(14, 52);
            this.lblFileContentTitle.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblFileContentTitle.Name = "lblFileContentTitle";
            this.lblFileContentTitle.Size = new System.Drawing.Size(69, 12);
            this.lblFileContentTitle.TabIndex = 2;
            this.lblFileContentTitle.Text = "ファイル内容：";
            // 
            // label1
            // 
            this.label1.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label1.Location = new System.Drawing.Point(72, 41);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 12);
            this.label1.TabIndex = 3;
            // 
            // lblFileContent
            // 
            this.lblFileContent.AutoSize = true;
            this.lblFileContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblFileContent.Location = new System.Drawing.Point(84, 52);
            this.lblFileContent.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblFileContent.Name = "lblFileContent";
            this.lblFileContent.Size = new System.Drawing.Size(0, 12);
            this.lblFileContent.TabIndex = 4;
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.BackColor = System.Drawing.Color.Yellow;
            this.btnSelectFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSelectFile.Location = new System.Drawing.Point(243, 22);
            this.btnSelectFile.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(83, 22);
            this.btnSelectFile.TabIndex = 5;
            this.btnSelectFile.Text = "ファイル選択";
            this.btnSelectFile.UseVisualStyleBackColor = false;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnShowContent
            // 
            this.btnShowContent.BackColor = System.Drawing.Color.Yellow;
            this.btnShowContent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnShowContent.Location = new System.Drawing.Point(243, 48);
            this.btnShowContent.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnShowContent.Name = "btnShowContent";
            this.btnShowContent.Size = new System.Drawing.Size(83, 22);
            this.btnShowContent.TabIndex = 6;
            this.btnShowContent.Text = "表示";
            this.btnShowContent.UseVisualStyleBackColor = false;
            this.btnShowContent.Click += new System.EventHandler(this.btnShowContent_Click);
            // 
            // btnPushToForm2
            // 
            this.btnPushToForm2.BackColor = System.Drawing.Color.Gray;
            this.btnPushToForm2.ForeColor = System.Drawing.Color.White;
            this.btnPushToForm2.Location = new System.Drawing.Point(243, 75);
            this.btnPushToForm2.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnPushToForm2.Name = "btnPushToForm2";
            this.btnPushToForm2.Size = new System.Drawing.Size(83, 22);
            this.btnPushToForm2.TabIndex = 7;
            this.btnPushToForm2.Text = "PUSH";
            this.btnPushToForm2.UseVisualStyleBackColor = false;
            this.btnPushToForm2.Click += new System.EventHandler(this.btnPushToForm2_Click);
            // 
            // grpReturnValue
            // 
            this.grpReturnValue.Controls.Add(this.lblReturnValue);
            this.grpReturnValue.Location = new System.Drawing.Point(12, 105);
            this.grpReturnValue.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.grpReturnValue.Name = "grpReturnValue";
            this.grpReturnValue.Padding = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.grpReturnValue.Size = new System.Drawing.Size(187, 79);
            this.grpReturnValue.TabIndex = 8;
            this.grpReturnValue.TabStop = false;
            this.grpReturnValue.Text = "返却値";
            // 
            // lblReturnValue
            // 
            this.lblReturnValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReturnValue.Location = new System.Drawing.Point(7, 14);
            this.lblReturnValue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblReturnValue.Name = "lblReturnValue";
            this.lblReturnValue.Size = new System.Drawing.Size(175, 58);
            this.lblReturnValue.TabIndex = 0;
            // 
            // btnYellow
            // 
            this.btnYellow.BackColor = System.Drawing.Color.Yellow;
            this.btnYellow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnYellow.Location = new System.Drawing.Point(243, 110);
            this.btnYellow.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnYellow.Name = "btnYellow";
            this.btnYellow.Size = new System.Drawing.Size(83, 22);
            this.btnYellow.TabIndex = 9;
            this.btnYellow.Text = "Yellow";
            this.btnYellow.UseVisualStyleBackColor = false;
            this.btnYellow.Click += new System.EventHandler(this.btnYellow_Click);
            // 
            // btnGreen
            // 
            this.btnGreen.BackColor = System.Drawing.Color.Yellow;
            this.btnGreen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnGreen.Location = new System.Drawing.Point(243, 135);
            this.btnGreen.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnGreen.Name = "btnGreen";
            this.btnGreen.Size = new System.Drawing.Size(83, 22);
            this.btnGreen.TabIndex = 10;
            this.btnGreen.Text = "Green";
            this.btnGreen.UseVisualStyleBackColor = false;
            this.btnGreen.Click += new System.EventHandler(this.btnGreen_Click);
            // 
            // btnBlue
            // 
            this.btnBlue.BackColor = System.Drawing.Color.Yellow;
            this.btnBlue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnBlue.Location = new System.Drawing.Point(243, 160);
            this.btnBlue.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnBlue.Name = "btnBlue";
            this.btnBlue.Size = new System.Drawing.Size(83, 22);
            this.btnBlue.TabIndex = 11;
            this.btnBlue.Text = "Blue";
            this.btnBlue.UseVisualStyleBackColor = false;
            this.btnBlue.Click += new System.EventHandler(this.btnBlue_Click);
            // 
            // btnUpdateFile
            // 
            this.btnUpdateFile.BackColor = System.Drawing.Color.Yellow;
            this.btnUpdateFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnUpdateFile.Location = new System.Drawing.Point(243, 186);
            this.btnUpdateFile.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnUpdateFile.Name = "btnUpdateFile";
            this.btnUpdateFile.Size = new System.Drawing.Size(83, 22);
            this.btnUpdateFile.TabIndex = 12;
            this.btnUpdateFile.Text = "ファイル更新";
            this.btnUpdateFile.UseVisualStyleBackColor = false;
            this.btnUpdateFile.Click += new System.EventHandler(this.btnUpdateFile_Click);
            // 
            // btnPushToForm3
            // 
            this.btnPushToForm3.BackColor = System.Drawing.Color.Gray;
            this.btnPushToForm3.ForeColor = System.Drawing.Color.White;
            this.btnPushToForm3.Location = new System.Drawing.Point(243, 224);
            this.btnPushToForm3.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnPushToForm3.Name = "btnPushToForm3";
            this.btnPushToForm3.Size = new System.Drawing.Size(83, 22);
            this.btnPushToForm3.TabIndex = 13;
            this.btnPushToForm3.Text = "PUSH";
            this.btnPushToForm3.UseVisualStyleBackColor = false;
            this.btnPushToForm3.Click += new System.EventHandler(this.btnPushToForm3_Click);
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTime.Font = new System.Drawing.Font("MS UI Gothic", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblTime.Location = new System.Drawing.Point(19, 206);
            this.lblTime.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(141, 41);
            this.lblTime.TabIndex = 14;
            this.lblTime.Text = "00:00:00";
            this.lblTime.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            // 
            // timerClock
            // 
            this.timerClock.Enabled = true;
            this.timerClock.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 11);
            this.panel1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(320, 91);
            this.panel1.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(362, 272);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.btnPushToForm3);
            this.Controls.Add(this.btnUpdateFile);
            this.Controls.Add(this.btnBlue);
            this.Controls.Add(this.btnGreen);
            this.Controls.Add(this.btnYellow);
            this.Controls.Add(this.grpReturnValue);
            this.Controls.Add(this.btnPushToForm2);
            this.Controls.Add(this.btnShowContent);
            this.Controls.Add(this.btnSelectFile);
            this.Controls.Add(this.lblFileContent);
            this.Controls.Add(this.lblFileContentTitle);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.lblFileSelect);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form①";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.grpReturnValue.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFileSelect;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Label lblFileContentTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFileContent;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.Button btnShowContent;
        private System.Windows.Forms.Button btnPushToForm2;
        private System.Windows.Forms.GroupBox grpReturnValue;
        private System.Windows.Forms.Label lblReturnValue;
        private System.Windows.Forms.Button btnYellow;
        private System.Windows.Forms.Button btnGreen;
        private System.Windows.Forms.Button btnBlue;
        private System.Windows.Forms.Button btnUpdateFile;
        private System.Windows.Forms.Button btnPushToForm3;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Panel panel1;
    }
}

