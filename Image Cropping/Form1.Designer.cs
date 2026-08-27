namespace Image_Cropping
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnBrowse = new System.Windows.Forms.Button();
            this.chklstImage = new System.Windows.Forms.CheckedListBox();
            this.chkSelectOrDeselectAll = new System.Windows.Forms.CheckBox();
            this.txtFolderPath = new System.Windows.Forms.TextBox();
            this.fldBrowser = new System.Windows.Forms.FolderBrowserDialog();
            this.pnlImage = new System.Windows.Forms.Panel();
            this.imageBox = new System.Windows.Forms.PictureBox();
            this.btnCrop = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblImage = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSetDimension = new System.Windows.Forms.Button();
            this.rdbCurrent = new System.Windows.Forms.RadioButton();
            this.rdbAllPages = new System.Windows.Forms.RadioButton();
            this.btnQzmout = new System.Windows.Forms.Button();
            this.btnQzmin = new System.Windows.Forms.Button();
            this.chkEven = new System.Windows.Forms.CheckBox();
            this.chkOdd = new System.Windows.Forms.CheckBox();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnZipUnzip = new System.Windows.Forms.Button();
            this.lstCount = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cboRectangleColor = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBrowse
            // 
            this.btnBrowse.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(12, 19);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(82, 23);
            this.btnBrowse.TabIndex = 0;
            this.btnBrowse.Text = "&Browse Folder";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // chklstImage
            // 
            this.chklstImage.CheckOnClick = true;
            this.chklstImage.FormattingEnabled = true;
            this.chklstImage.Location = new System.Drawing.Point(42, 103);
            this.chklstImage.Name = "chklstImage";
            this.chklstImage.Size = new System.Drawing.Size(259, 754);
            this.chklstImage.TabIndex = 2;
            this.chklstImage.SelectedIndexChanged += new System.EventHandler(this.chklstImage_SelectedIndexChanged);
            // 
            // chkSelectOrDeselectAll
            // 
            this.chkSelectOrDeselectAll.AutoSize = true;
            this.chkSelectOrDeselectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSelectOrDeselectAll.Location = new System.Drawing.Point(12, 51);
            this.chkSelectOrDeselectAll.Name = "chkSelectOrDeselectAll";
            this.chkSelectOrDeselectAll.Size = new System.Drawing.Size(136, 17);
            this.chkSelectOrDeselectAll.TabIndex = 67;
            this.chkSelectOrDeselectAll.Text = "&Select/Unselect All";
            this.chkSelectOrDeselectAll.UseVisualStyleBackColor = true;
            this.chkSelectOrDeselectAll.CheckedChanged += new System.EventHandler(this.chkSelectOrDeselectAll_CheckedChanged);
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.Location = new System.Drawing.Point(100, 21);
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.Size = new System.Drawing.Size(201, 20);
            this.txtFolderPath.TabIndex = 68;
            this.txtFolderPath.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFolderPath_KeyDown);
            this.txtFolderPath.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFolderPath_KeyPress);
            // 
            // pnlImage
            // 
            this.pnlImage.AutoScroll = true;
            this.pnlImage.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pnlImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlImage.Controls.Add(this.imageBox);
            this.pnlImage.Location = new System.Drawing.Point(307, 51);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Size = new System.Drawing.Size(962, 848);
            this.pnlImage.TabIndex = 69;
            this.pnlImage.Scroll += new System.Windows.Forms.ScrollEventHandler(this.pnlImage_Scroll);
            // 
            // imageBox
            // 
            this.imageBox.Location = new System.Drawing.Point(3, 3);
            this.imageBox.Name = "imageBox";
            this.imageBox.Size = new System.Drawing.Size(153, 81);
            this.imageBox.TabIndex = 0;
            this.imageBox.TabStop = false;
            this.imageBox.Paint += new System.Windows.Forms.PaintEventHandler(this.imageBox_Paint);
            this.imageBox.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.imageBox_MouseDoubleClick);
            this.imageBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.imageBox_MouseDown);
            this.imageBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.imageBox_MouseMove);
            this.imageBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.imageBox_MouseUp);
            // 
            // btnCrop
            // 
            this.btnCrop.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrop.Location = new System.Drawing.Point(806, 20);
            this.btnCrop.Name = "btnCrop";
            this.btnCrop.Size = new System.Drawing.Size(72, 23);
            this.btnCrop.TabIndex = 70;
            this.btnCrop.Text = "Crop";
            this.btnCrop.UseVisualStyleBackColor = true;
            this.btnCrop.Click += new System.EventHandler(this.btnCrop_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnExit.BackgroundImage")));
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Transparent;
            this.btnExit.Location = new System.Drawing.Point(1197, 1);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(67, 50);
            this.btnExit.TabIndex = 71;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblImage
            // 
            this.lblImage.AutoSize = true;
            this.lblImage.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImage.ForeColor = System.Drawing.Color.Blue;
            this.lblImage.Location = new System.Drawing.Point(427, 6);
            this.lblImage.Name = "lblImage";
            this.lblImage.Size = new System.Drawing.Size(65, 19);
            this.lblImage.TabIndex = 73;
            this.lblImage.Text = "              ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(308, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 19);
            this.label2.TabIndex = 74;
            this.label2.Text = "Image Name: ";
            // 
            // btnSetDimension
            // 
            this.btnSetDimension.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetDimension.Location = new System.Drawing.Point(613, 23);
            this.btnSetDimension.Name = "btnSetDimension";
            this.btnSetDimension.Size = new System.Drawing.Size(108, 23);
            this.btnSetDimension.TabIndex = 75;
            this.btnSetDimension.Text = "Set &Dimension";
            this.btnSetDimension.UseVisualStyleBackColor = true;
            this.btnSetDimension.Click += new System.EventHandler(this.btnSetDimension_Click);
            // 
            // rdbCurrent
            // 
            this.rdbCurrent.AutoSize = true;
            this.rdbCurrent.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCurrent.Location = new System.Drawing.Point(460, 26);
            this.rdbCurrent.Name = "rdbCurrent";
            this.rdbCurrent.Size = new System.Drawing.Size(68, 19);
            this.rdbCurrent.TabIndex = 76;
            this.rdbCurrent.TabStop = true;
            this.rdbCurrent.Text = "c&Urrent";
            this.rdbCurrent.UseVisualStyleBackColor = true;
            // 
            // rdbAllPages
            // 
            this.rdbAllPages.AutoSize = true;
            this.rdbAllPages.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbAllPages.Location = new System.Drawing.Point(535, 26);
            this.rdbAllPages.Name = "rdbAllPages";
            this.rdbAllPages.Size = new System.Drawing.Size(71, 19);
            this.rdbAllPages.TabIndex = 77;
            this.rdbAllPages.TabStop = true;
            this.rdbAllPages.Text = "&All Page";
            this.rdbAllPages.UseVisualStyleBackColor = true;
            // 
            // btnQzmout
            // 
            this.btnQzmout.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQzmout.ForeColor = System.Drawing.Color.Black;
            this.btnQzmout.Location = new System.Drawing.Point(1121, 11);
            this.btnQzmout.Name = "btnQzmout";
            this.btnQzmout.Size = new System.Drawing.Size(69, 34);
            this.btnQzmout.TabIndex = 79;
            this.btnQzmout.Text = "zoom &Out";
            this.btnQzmout.UseVisualStyleBackColor = true;
            this.btnQzmout.Click += new System.EventHandler(this.btnQzmout_Click);
            // 
            // btnQzmin
            // 
            this.btnQzmin.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQzmin.ForeColor = System.Drawing.Color.Black;
            this.btnQzmin.Location = new System.Drawing.Point(1046, 10);
            this.btnQzmin.Name = "btnQzmin";
            this.btnQzmin.Size = new System.Drawing.Size(69, 35);
            this.btnQzmin.TabIndex = 78;
            this.btnQzmin.Text = "zoom &In";
            this.btnQzmin.UseVisualStyleBackColor = true;
            this.btnQzmin.Click += new System.EventHandler(this.btnQzmin_Click);
            // 
            // chkEven
            // 
            this.chkEven.AutoSize = true;
            this.chkEven.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEven.Location = new System.Drawing.Point(162, 50);
            this.chkEven.Name = "chkEven";
            this.chkEven.Size = new System.Drawing.Size(53, 19);
            this.chkEven.TabIndex = 80;
            this.chkEven.Text = "&Even";
            this.chkEven.UseVisualStyleBackColor = true;
            this.chkEven.CheckedChanged += new System.EventHandler(this.chkEven_CheckedChanged);
            // 
            // chkOdd
            // 
            this.chkOdd.AutoSize = true;
            this.chkOdd.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOdd.Location = new System.Drawing.Point(233, 50);
            this.chkOdd.Name = "chkOdd";
            this.chkOdd.Size = new System.Drawing.Size(51, 19);
            this.chkOdd.TabIndex = 81;
            this.chkOdd.Text = "O&DD";
            this.chkOdd.UseVisualStyleBackColor = true;
            this.chkOdd.CheckedChanged += new System.EventHandler(this.chkOdd_CheckedChanged);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrevious.Location = new System.Drawing.Point(12, 76);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(142, 21);
            this.btnPrevious.TabIndex = 82;
            this.btnPrevious.Text = "<=& Previous";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Location = new System.Drawing.Point(159, 75);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(142, 21);
            this.btnNext.TabIndex = 83;
            this.btnNext.Text = "Ne&Xt =>";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnClearSelection
            // 
            this.btnClearSelection.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSelection.Location = new System.Drawing.Point(310, 29);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.Size = new System.Drawing.Size(119, 21);
            this.btnClearSelection.TabIndex = 84;
            this.btnClearSelection.Text = "C&Lear Selection";
            this.btnClearSelection.UseVisualStyleBackColor = true;
            this.btnClearSelection.Click += new System.EventHandler(this.btnClearSelection_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(307, 903);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(962, 17);
            this.progressBar1.TabIndex = 1;
            this.progressBar1.Visible = false;
            // 
            // btnZipUnzip
            // 
            this.btnZipUnzip.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnZipUnzip.BackgroundImage")));
            this.btnZipUnzip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnZipUnzip.Location = new System.Drawing.Point(28, 857);
            this.btnZipUnzip.Name = "btnZipUnzip";
            this.btnZipUnzip.Size = new System.Drawing.Size(246, 42);
            this.btnZipUnzip.TabIndex = 85;
            this.btnZipUnzip.UseVisualStyleBackColor = true;
            this.btnZipUnzip.Click += new System.EventHandler(this.btnZipUnzip_Click);
            // 
            // lstCount
            // 
            this.lstCount.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCount.FormattingEnabled = true;
            this.lstCount.ItemHeight = 15;
            this.lstCount.Location = new System.Drawing.Point(2, 103);
            this.lstCount.Name = "lstCount";
            this.lstCount.Size = new System.Drawing.Size(181, 754);
            this.lstCount.TabIndex = 86;
            this.lstCount.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstCount_MouseClick);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(12, 903);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(112, 23);
            this.panel1.TabIndex = 87;
            // 
            // cboRectangleColor
            // 
            this.cboRectangleColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRectangleColor.FormattingEnabled = true;
            this.cboRectangleColor.Items.AddRange(new object[] {
            "Red",
            "Green",
            "Blue"});
            this.cboRectangleColor.Location = new System.Drawing.Point(899, 20);
            this.cboRectangleColor.Name = "cboRectangleColor";
            this.cboRectangleColor.Size = new System.Drawing.Size(83, 21);
            this.cboRectangleColor.TabIndex = 88;
            this.cboRectangleColor.SelectedIndexChanged += new System.EventHandler(this.cboRectangleColor_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(896, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 16);
            this.label1.TabIndex = 89;
            this.label1.Text = "Select Color Of Line :";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(727, 22);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(56, 23);
            this.button1.TabIndex = 90;
            this.button1.Text = "&zbutton1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1272, 926);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.rdbAllPages);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.rdbCurrent);
            this.Controls.Add(this.btnSetDimension);
            this.Controls.Add(this.cboRectangleColor);
            this.Controls.Add(this.btnCrop);
            this.Controls.Add(this.chklstImage);
            this.Controls.Add(this.btnZipUnzip);
            this.Controls.Add(this.lstCount);
            this.Controls.Add(this.btnQzmout);
            this.Controls.Add(this.btnQzmin);
            this.Controls.Add(this.btnClearSelection);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.chkOdd);
            this.Controls.Add(this.chkEven);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblImage);
            this.Controls.Add(this.pnlImage);
            this.Controls.Add(this.txtFolderPath);
            this.Controls.Add(this.chkSelectOrDeselectAll);
            this.Controls.Add(this.btnBrowse);
            this.Name = "Form1";
            this.Text = "Image Cropping 1 By 1 - PBL Data Processing Managment System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imageBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.CheckedListBox chklstImage;
        private System.Windows.Forms.CheckBox chkSelectOrDeselectAll;
        private System.Windows.Forms.TextBox txtFolderPath;
        private System.Windows.Forms.FolderBrowserDialog fldBrowser;
        private System.Windows.Forms.Panel pnlImage;
        private System.Windows.Forms.PictureBox imageBox;
        private System.Windows.Forms.Button btnCrop;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblImage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSetDimension;
        private System.Windows.Forms.RadioButton rdbCurrent;
        private System.Windows.Forms.RadioButton rdbAllPages;
        private System.Windows.Forms.Button btnQzmout;
        private System.Windows.Forms.Button btnQzmin;
        private System.Windows.Forms.CheckBox chkEven;
        private System.Windows.Forms.CheckBox chkOdd;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnZipUnzip;
        private System.Windows.Forms.ListBox lstCount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cboRectangleColor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}

