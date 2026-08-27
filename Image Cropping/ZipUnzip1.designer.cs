namespace Image_Cropping
{
    partial class ZipUnzip1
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
            this.btnBrowse = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btnZip = new System.Windows.Forms.Button();
            this.btnUnZip = new System.Windows.Forms.Button();
            this.btnZipExit = new System.Windows.Forms.Button();
            this.rdBtnZip = new System.Windows.Forms.RadioButton();
            this.rdBtnUnzip = new System.Windows.Forms.RadioButton();
            this.chkList = new System.Windows.Forms.CheckedListBox();
            this.SuspendLayout();
            // 
            // btnBrowse
            // 
            this.btnBrowse.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(85, 31);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(100, 23);
            this.btnBrowse.TabIndex = 0;
            this.btnBrowse.Text = "Folder Browse";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(200, 34);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(178, 20);
            this.textBox1.TabIndex = 1;
            // 
            // btnZip
            // 
            this.btnZip.Location = new System.Drawing.Point(22, 389);
            this.btnZip.Name = "btnZip";
            this.btnZip.Size = new System.Drawing.Size(155, 23);
            this.btnZip.TabIndex = 2;
            this.btnZip.Text = "Zip";
            this.btnZip.UseVisualStyleBackColor = true;
            this.btnZip.Click += new System.EventHandler(this.btnZip_Click);
            // 
            // btnUnZip
            // 
            this.btnUnZip.Location = new System.Drawing.Point(214, 389);
            this.btnUnZip.Name = "btnUnZip";
            this.btnUnZip.Size = new System.Drawing.Size(174, 23);
            this.btnUnZip.TabIndex = 3;
            this.btnUnZip.Text = "UnZip";
            this.btnUnZip.UseVisualStyleBackColor = true;
            this.btnUnZip.Click += new System.EventHandler(this.btnUnZip_Click);
            // 
            // btnZipExit
            // 
            this.btnZipExit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnZipExit.Location = new System.Drawing.Point(446, 389);
            this.btnZipExit.Name = "btnZipExit";
            this.btnZipExit.Size = new System.Drawing.Size(75, 23);
            this.btnZipExit.TabIndex = 4;
            this.btnZipExit.Text = "Exit";
            this.btnZipExit.UseVisualStyleBackColor = true;
            // 
            // rdBtnZip
            // 
            this.rdBtnZip.AutoSize = true;
            this.rdBtnZip.Location = new System.Drawing.Point(22, 17);
            this.rdBtnZip.Name = "rdBtnZip";
            this.rdBtnZip.Size = new System.Drawing.Size(40, 17);
            this.rdBtnZip.TabIndex = 5;
            this.rdBtnZip.TabStop = true;
            this.rdBtnZip.Text = "Zip";
            this.rdBtnZip.UseVisualStyleBackColor = true;
            // 
            // rdBtnUnzip
            // 
            this.rdBtnUnzip.AutoSize = true;
            this.rdBtnUnzip.Location = new System.Drawing.Point(22, 40);
            this.rdBtnUnzip.Name = "rdBtnUnzip";
            this.rdBtnUnzip.Size = new System.Drawing.Size(57, 17);
            this.rdBtnUnzip.TabIndex = 6;
            this.rdBtnUnzip.TabStop = true;
            this.rdBtnUnzip.Text = "Un Zip";
            this.rdBtnUnzip.UseVisualStyleBackColor = true;
            // 
            // chkList
            // 
            this.chkList.CheckOnClick = true;
            this.chkList.FormattingEnabled = true;
            this.chkList.Location = new System.Drawing.Point(153, 80);
            this.chkList.Name = "chkList";
            this.chkList.Size = new System.Drawing.Size(199, 259);
            this.chkList.TabIndex = 7;
            // 
            // ZipUnzip1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 445);
            this.Controls.Add(this.chkList);
            this.Controls.Add(this.rdBtnUnzip);
            this.Controls.Add(this.rdBtnZip);
            this.Controls.Add(this.btnZipExit);
            this.Controls.Add(this.btnUnZip);
            this.Controls.Add(this.btnZip);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnBrowse);
            this.Name = "ZipUnzip1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zip and Unzip Folders";
            this.Load += new System.EventHandler(this.ZipUnzip1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Button btnZip;
        private System.Windows.Forms.Button btnUnZip;
        private System.Windows.Forms.Button btnZipExit;
        private System.Windows.Forms.RadioButton rdBtnZip;
        private System.Windows.Forms.RadioButton rdBtnUnzip;
        private System.Windows.Forms.CheckedListBox chkList;
    }
}

