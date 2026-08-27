using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace Image_Cropping
{
    public partial class Form1 : Form
    {
        //@@@@@@@@@@@@@@@@@@@@@@@@
        public bool mIsClick = false;
        public bool mMove = false;
        public int sizeNodeRect = 4;
        public PosSizableRect nodeSelected = PosSizableRect.None;
        public int oldX;
        public int oldY;
        public Rectangle UpMid;
        public Rectangle BottomMid;
        public Rectangle RightMid;
        public Rectangle LeftMid;
        public Rectangle LeftBot;
        public Rectangle LeftU;
        public Rectangle RightU;
        public Rectangle RightBot;
        public Boolean abc = false;
        List<string> lst = new List<string>();
        List<string> Imglsst = new List<string>();
        List<List<string>> data2Dlist = new List<List<string>>();
        string cordi = "";
        string cordinw = "";
        public Boolean dblclk = false;
        public Boolean rectremv = false;
        public Boolean msgupdt= false;
        public Boolean Nxtpge = false;
        public enum PosSizableRect
        {
            UpMiddle,
            BottomMiddle,
            RightMiddle,
            LeftMiddle,
            LeftBottom,
            LeftUp,
            RightUp,
            RightBottom,
            None
        };
        //@@@@@@@@@@@@@@@@@@@@@@@@
        //----------------------------
        int inc = 0;
        Rectangle _selection;        
        Boolean selClear = false;
        Boolean next = false;
        int imgWidth = 0;
        int imgHeight = 0;
        String errorImgName;
        String errorImgPath;
        private bool _selecting;
        public int FixHeight = 1280, FixWidth = 960;
        public int tempHeight = 0, tempWidth = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void txtFolderPath_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 || e.KeyChar == 8 || e.KeyChar == 3 || e.KeyChar == 22)
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 1)
            {
                txtFolderPath.SelectionStart = 0;
                txtFolderPath.SelectionLength = txtFolderPath.TextLength;
                txtFolderPath.Focus();
            }
            else
            {
                e.Handled = true;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            lst.Clear();
            ImageFunction.ImgMove = false;
            ImageFunction.ImgUp = false;
            ImageFunction.ZoomOn = false;
            ImageFunction.ImgResize = false;
            imgWidth = 0;
            imgHeight = 0;
            btnClearSelection.Enabled = false;
            btnQzmout.Enabled = false;
            btnQzmin.Enabled = false;
            rdbCurrent.Enabled = false;
            rdbAllPages.Enabled = false;
            btnSetDimension.Enabled = false;
            txtFolderPath.Text = "";
            chklstImage.Items.Clear();
            lstCount.Items.Clear();
            chkSelectOrDeselectAll.Checked = false;
            chkEven.Checked = false;
            chkOdd.Checked = false;
            chkEven.Enabled = false;
            chkOdd.Enabled = false;
            btnCrop.Enabled = false;
            btnPrevious.Enabled = false;
            btnNext.Enabled = false;
            imageBox.Image = null;
            lblImage.Text = "";
            //------------------------------------
            DialogResult result =  fldBrowser.ShowDialog();
            if (result == DialogResult.OK)
            {
               
                this.Cursor = Cursors.WaitCursor;
                txtFolderPath.Text = fldBrowser.SelectedPath;
                String[] fileLst = Directory.GetFiles(fldBrowser.SelectedPath);
                chklstImage.Items.Clear();
                for (int i = 0; i < fileLst.Length; i++)
                {
                    String type = fileLst[i].Substring(fileLst[i].LastIndexOf('.') + 1).ToUpper();
                    if (type == "TIF" || type == "TIFF" || type == "JPG" || type == "JPEG" || type == "BMP" || type == "PNG" || type == "GIF")
                    {
                    chklstImage.Items.Add(fileLst[i].Substring(fileLst[i].LastIndexOf('\\') + 1));
                    }
                }
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {
                    lstCount.Items.Add(i + 1);
                }
                int NoOfItems = lstCount.ClientSize.Height / lstCount.ItemHeight;
                if (lstCount.Items.Count > NoOfItems)
                {
                    //disable scroll bars
                }
                if (chklstImage.Items.Count > 0)
                {              
                    ImageFunction.ImageDim = new String[chklstImage.Items.Count,4];
                    for (int k = 0; k < chklstImage.Items.Count; k++)
                    {
                        ImageFunction.ImageDim[k, 0] = chklstImage.Items[k].ToString();
                        ImageFunction.ImageDim[k, 1] = "0,0";
                        ImageFunction.ImageDim[k, 2] = "0,0";
                        ImageFunction.ImageDim[k, 3] = "0,0";                       
                    }
                    chkSelectOrDeselectAll.Enabled = true;
                    chkEven.Enabled = true;
                    chkOdd.Enabled = true;
                    //---------------------
                    btnClearSelection_Click(sender, e);
                }
            }
            this.Cursor = Cursors.Default;
        }

        private void Form1_Load(object sender, EventArgs e)
        {           
            cboRectangleColor.Text = "Red";
            ImageFunction.LineColor = cboRectangleColor.Text.Trim();          
            ImageFunction.ImgUp = false;
            ImageFunction.ZoomOn = false;
            ImageFunction.ImgResize = false;
            btnQzmout.Enabled = false;
            btnQzmin.Enabled = false;
            btnClearSelection.Enabled = false;
            //-------------------------------------
            Screen thisscreen = Screen.PrimaryScreen;
            tempWidth = thisscreen.Bounds.Width;
            tempHeight = thisscreen.Bounds.Height;           
            this.WindowState = FormWindowState.Maximized;
            rdbCurrent.Enabled = false;
            rdbAllPages.Enabled = false;
            btnSetDimension.Enabled = false;
            ImageFunction.EditDim = false;
            lblImage.Text = "";
            txtFolderPath.Text = "";
            chklstImage.Items.Clear();
            chkSelectOrDeselectAll.Checked = false;
            chkSelectOrDeselectAll.Enabled = false;
            chkEven.Checked = false;
            chkOdd.Checked = false;
            chkEven.Enabled = false;
            chkOdd.Enabled = false;
            btnPrevious.Enabled = false;
            btnNext.Enabled = false;
            btnCrop.Enabled = false;
            imageBox.Image = null;
        }

        private void chkSelectOrDeselectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (Nxtpge != true)
            {
                lst.Clear();
                Nxtpge = false;
            }
            this.Cursor = Cursors.WaitCursor;
            if (chkSelectOrDeselectAll.Checked == true || chkEven.Checked == true || chkOdd.Checked == true)
            {
                btnPrevious.Enabled = true;
                btnNext.Enabled = true;
            }
            else
            {
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
            }
            if (chkSelectOrDeselectAll.Checked == false)
            {
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {
                    chklstImage.SetItemChecked(i, false);
                }
                imageBox.Image = null;
                btnCrop.Enabled = false;
                btnQzmout.Enabled = false;
                btnQzmin.Enabled = false;
                lblImage.Text = "";
            }
            else
            {
                //------------------------------
                lstCount.Items.Clear();
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {
                    lstCount.Items.Add(i + 1);
                }
                int NoOfItems = lstCount.ClientSize.Height / lstCount.ItemHeight;
                if (lstCount.Items.Count > NoOfItems)
                {
                    //disable scroll bars
                }
                //------------------------------
                chkEven.Checked = false;
                chkOdd.Checked = false;
                //Image img = null;
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {               
                    chklstImage.SetItemChecked(i, true);                
                }             
                String tempPath = txtFolderPath.Text + @"\" + chklstImage.Items[0];
                lblImage.Text = chklstImage.Items[0].ToString();
                lstCount.SelectionMode = SelectionMode.One;
                chklstImage.SelectedIndex = 0;
                lstCount.SelectedIndex = 0;
                Image img = null;
                img = Image.FromFile(tempPath);
                imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
             
                if (int.Parse(ImageFunction.ImageDim[0, 3].Substring(0, ImageFunction.ImageDim[0, 3].IndexOf(','))) > 0 && int.Parse(ImageFunction.ImageDim[0, 3].Substring(ImageFunction.ImageDim[0, 3].IndexOf(',') + 1)) > 0)
                {
                    imageBox.Width = int.Parse(ImageFunction.ImageDim[0, 3].Substring(0, ImageFunction.ImageDim[0, 3].IndexOf(',')));
                    imageBox.Height = int.Parse(ImageFunction.ImageDim[0, 3].Substring(ImageFunction.ImageDim[0, 3].IndexOf(',') + 1));
                }
                else
                {
                    int newwidth = 0;
                    int newheight = 0;
                    if (img.Width > img.Height && img.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img.Width / (double)img.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img.Height > img.Width && img.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img.Height / (double)img.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    else if (img.Height == img.Width && img.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img.Width / (double)img.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img.Height == img.Width && img.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img.Height / (double)img.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    imageBox.Width = newwidth;
                    imageBox.Height = newheight;
                    ImageFunction.ImageDim[0, 3] = newwidth + "," + newheight;
                }
                Bitmap newImage = new Bitmap(imageBox.Width, imageBox.Height);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gr.DrawImage(img, new Rectangle(0, 0, imageBox.Width, imageBox.Height));
                }
                imageBox.Image = newImage;
                ImageFunction.EditDim = true;
                imageBox.Refresh();
                //---------------------------------
                btnPrevious.Enabled = false;
                btnNext.Enabled = true;
                btnCrop.Enabled = true;
                btnQzmout.Enabled = true;
                btnQzmin.Enabled = true;
            }
            this.Cursor = Cursors.Default;
        }

        private void chklstImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Nxtpge == false)
            {
                lst.Clear();
            }
            Nxtpge = false;
            if (chklstImage.CheckedItems.Count > 0)
            {
                btnQzmout.Enabled = true;
                btnQzmin.Enabled = true;
                btnCrop.Enabled = true;
                Boolean check = false;
                int i = chklstImage.Items.IndexOf(chklstImage.SelectedItem);
                lstCount.SelectionMode = SelectionMode.One;
                lstCount.SelectedIndex = i;
                check = chklstImage.GetItemChecked(i);
                if (check == true)
                {
                    if (i == chklstImage.Items.Count)
                    {
                        btnNext.Enabled = false;
                        btnPrevious.Enabled = true;
                    }
                    else if (i == 0)
                    {
                        btnNext.Enabled = true;
                        btnPrevious.Enabled = false;
                    }
                    else
                    {
                        btnNext.Enabled = true;
                        btnPrevious.Enabled = true;
                    }
                    //-----------------
                    if (next == false)
                    {
                        String tempPath = txtFolderPath.Text + @"\" + chklstImage.Items[i];
                        Image img = Image.FromFile(tempPath);
                        imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                       
                        if (int.Parse(ImageFunction.ImageDim[i, 3].Substring(0, ImageFunction.ImageDim[i, 3].IndexOf(','))) > 0 && int.Parse(ImageFunction.ImageDim[i, 3].Substring(ImageFunction.ImageDim[i, 3].IndexOf(',') + 1)) > 0)
                        {
                            imageBox.Width = int.Parse(ImageFunction.ImageDim[i, 3].Substring(0, ImageFunction.ImageDim[i, 3].IndexOf(',')));
                            imageBox.Height = int.Parse(ImageFunction.ImageDim[i, 3].Substring(ImageFunction.ImageDim[i, 3].IndexOf(',') + 1));
                        }
                        else
                        {
                            int newwidth = 0;
                            int newheight = 0;
                            if (img.Width > img.Height && img.Width > 962)
                            {
                                ImageFunction.ZoomOn = true;
                                newwidth = 960;
                                double factor = (double)img.Width / (double)img.Height;
                                double height = (double)newwidth / (double)factor;
                                newheight = (int)height;
                            }
                            else if (img.Height > img.Width && img.Height > 848)
                            {
                                ImageFunction.ZoomOn = true;
                                newheight = 846;
                                double factor = (double)img.Height / (double)img.Width;
                                double width = (double)newheight / (double)factor;
                                newwidth = (int)width;
                            }
                            else if (img.Height == img.Width && img.Width > 962)
                            {
                                ImageFunction.ZoomOn = true;
                                newwidth = 960;
                                double factor = (double)img.Width / (double)img.Height;
                                double height = (double)newwidth / (double)factor;
                                newheight = (int)height;
                            }
                            else if (img.Height == img.Width && img.Height > 848)
                            {
                                ImageFunction.ZoomOn = true;
                                newheight = 846;
                                double factor = (double)img.Height / (double)img.Width;
                                double width = (double)newheight / (double)factor;
                                newwidth = (int)width;
                            }
                            imageBox.Width = newwidth;
                            imageBox.Height = newheight;
                            ImageFunction.ImageDim[chklstImage.SelectedIndex, 3] = newwidth + "," + newheight;
                        }
                        ////-----------------
                        Bitmap newImage = new Bitmap(imageBox.Width, imageBox.Height);
                        using (Graphics gr = Graphics.FromImage(newImage))
                        {
                            gr.SmoothingMode = SmoothingMode.HighQuality;
                            gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            gr.DrawImage(img, new Rectangle(0, 0, imageBox.Width, imageBox.Height));
                        }                       
                        imageBox.Image = newImage;
                        lblImage.Text = chklstImage.Items[i].ToString();
                        //-----------------
                        ImageFunction.EditDim = true;
                        imageBox.Refresh();
                        //-----------------
                        btnClearSelection_Click(sender, e);
                    }
                }
                else
                {                    
                }
            }
            else
            {
                btnCrop.Enabled = false;
                btnNext.Enabled = false;
                btnPrevious.Enabled = false;
                btnQzmout.Enabled = false;
                btnQzmin.Enabled = false;
                lblImage.Text = "";
                chkSelectOrDeselectAll.Checked = false;
                imageBox.Image = null;
                btnCrop.Enabled = false;
                btnClearSelection_Click(sender, e);
            }
        }

        private void imageBox_MouseDown(object sender, MouseEventArgs e)
        {
            mIsClick = true;
            nodeSelected = PosSizableRect.None;
            nodeSelected = GetNodeSelectable(e.Location);
           
            if (_selection.Contains(new Point(e.X, e.Y)))
            {
                mMove = true;
            }
            oldX = e.X;
            oldY = e.Y;
            // Starting point of the selection:
            if (e.Button == MouseButtons.Left)
            {
                if (ImageFunction.ImgResize == true && _selection.Contains(new Point(e.X, e.Y)) == true)
                {
                    ImageFunction.ImgResize = false;
                }
                else if (ImageFunction.ImgResize == true && _selection.Contains(new Point(e.X, e.Y)) == false)
                {
                    ImageFunction.ImgResize = true;
                }
                else if (ImageFunction.ImgResize == false && _selection.Contains(new Point(e.X, e.Y)) == false)
                {
                    _selecting = true;
                    _selection = new Rectangle(new Point(e.X, e.Y), new Size());
                    _selection = _selection;
                    ImageFunction.ImgResize = false; 
                }
                else if (ImageFunction.ImgResize == false && _selection.Contains(new Point(e.X, e.Y)) == true)
                {
                    ImageFunction.ImgResize = true;
                }
                else
                {
                    ImageFunction.ImgResize = true;
                }
            }
        }

        private void imageBox_MouseMove(object sender, MouseEventArgs e)
        {
            ChangeCursor(e.Location);
            if (mIsClick == false)
            {
                return;
            }
            Rectangle backupRect = _selection;

            switch (nodeSelected)
            {
                case PosSizableRect.LeftUp:
                    _selection.X += e.X - oldX;
                    _selection.Width -= e.X - oldX;
                    _selection.Y += e.Y - oldY;
                    _selection.Height -= e.Y - oldY;
                    LeftU = _selection;
                    break;
                case PosSizableRect.LeftMiddle:
                    _selection.X += e.X - oldX;
                    _selection.Width -= e.X - oldX;
                    LeftMid = _selection;
                    break;
                case PosSizableRect.LeftBottom:
                    _selection.Width -= e.X - oldX;
                    _selection.X += e.X - oldX;
                    _selection.Height += e.Y - oldY;
                    LeftBot = _selection;
                    break;
                case PosSizableRect.BottomMiddle:
                    _selection.Height += e.Y - oldY;
                    BottomMid = _selection;
                    break;
                case PosSizableRect.RightUp:
                    _selection.Width += e.X - oldX;
                    _selection.Y += e.Y - oldY;
                    _selection.Height -= e.Y - oldY;
                    RightU = _selection;
                    break;
                case PosSizableRect.RightBottom:
                    _selection.Width += e.X - oldX;
                    _selection.Height += e.Y - oldY;
                    RightBot = _selection;
                    break;
                case PosSizableRect.RightMiddle:
                    _selection.Width += e.X - oldX;
                    RightMid = _selection;
                    break;

                case PosSizableRect.UpMiddle:
                    _selection.Y += e.Y - oldY;
                    _selection.Height -= e.Y - oldY;
                    UpMid = _selection;
                    break;

                default:
                    if (mMove)
                    {
                        _selection.X = _selection.X + e.X - oldX;
                        _selection.Y = _selection.Y + e.Y - oldY;
                    }
                    break;
            }
            oldX = e.X;
            oldY = e.Y;

            if (_selection.Width < 5 || _selection.Height < 5)
            {
                _selection = backupRect;
            }

            TestIfRectInsideArea();

            imageBox.Invalidate();

            if (ImageFunction.ImgResize == false)
            {
                if (_selecting == true)
                {
                    _selection.Width = e.X - _selection.X;
                    _selection.Height = e.Y - _selection.Y;
                    _selection = _selection;
                    // Redraw the picturebox:
                    imageBox.Refresh();
                }
            }
        }

        private void imageBox_MouseUp(object sender, MouseEventArgs e)
        {
            mIsClick = false;
            mMove = false; 
            // Redraw the picturebox:
            if (ImageFunction.ImgResize == false)
            {
                _selecting = false;
                ImageFunction.ImgUp = true;
                if (_selection.Width != 0 || _selection.Height != 0)
                {
                    imageBox.Refresh();
                }
                ImageFunction.ImgUp = false;
                ImageFunction.ImgResize = true;
                btnClearSelection.Enabled = true;
                if (_selection.Width > 0 && _selection.Height > 0)
                {
                    rdbCurrent.Enabled = true;
                    rdbAllPages.Enabled = true;
                    rdbAllPages.Checked = true;
                    btnSetDimension.Enabled = true;
                    //btnCrop.Enabled = true;                   
                }

                else
                {
                    rdbCurrent.Enabled = false;
                    rdbAllPages.Enabled = false;
                    btnSetDimension.Enabled = false;
                    //btnCrop.Enabled = false;
                }
            }
            btnSetDimension_Click(null, null);
            btnClearSelection.Enabled = true;
        }

        private void imageBox_Paint(object sender, PaintEventArgs e)
        {
            if (dblclk == true && cordinw!= "" && rectremv == true)
            {
                if (cordinw.IndexOf(';') != -1)
                {
                    string[] adel = cordinw.Split(';');
                    _selection.X = Convert.ToInt32(adel[0]);
                    _selection.Y = Convert.ToInt32(adel[1]);
                    _selection.Width = Convert.ToInt32(adel[2]);
                    _selection.Height = Convert.ToInt32(adel[3]);
                    //cordi = "";
                    dblclk = false;
                    rectremv = false;
                }
            }
            if (_selecting)
            {               
           
            }
            else if (ImageFunction.LineColor == "Red")
            {
                e.Graphics.DrawRectangle(new Pen(Color.Red, 1), _selection);               
                
            }
            else if (ImageFunction.LineColor == "Green")
            {
                e.Graphics.DrawRectangle(new Pen(Color.Green, 1), _selection);
            }
            else if (ImageFunction.LineColor == "Blue")
            {
                e.Graphics.DrawRectangle(new Pen(Color.Blue, 1), _selection);
            }
            else
            {
                e.Graphics.DrawRectangle(new Pen(Color.Red, 1), _selection);
            }
           
            if (ImageFunction.EditDim)
            {
                Rectangle tempRec = new Rectangle();
                for (int i = 0; i <= ImageFunction.ImageDim.GetUpperBound(0); i++)
                {
                    if (ImageFunction.ImageDim[i, 0] == lblImage.Text)
                    {
                        tempRec.X = int.Parse(ImageFunction.ImageDim[i, 1].Substring(0, ImageFunction.ImageDim[i, 1].IndexOf(',')));
                        tempRec.Y = int.Parse(ImageFunction.ImageDim[i, 1].Substring(ImageFunction.ImageDim[i, 1].IndexOf(',') + 1));
                        tempRec.Width = int.Parse(ImageFunction.ImageDim[i, 2].Substring(0, ImageFunction.ImageDim[i, 2].IndexOf(',')));
                        tempRec.Height = int.Parse(ImageFunction.ImageDim[i, 2].Substring(ImageFunction.ImageDim[i, 2].IndexOf(',') + 1));
                        break;
                    }
                }
                if (tempRec.X == 0 && tempRec.Y == 0 && tempRec.Height == 0 && tempRec.Width == 0)
                {
                    ImageFunction.ImgUp = false;
                    ImageFunction.ImgResize = false;
                    btnClearSelection.Enabled = false;
                }
                else
                {
                    ImageFunction.ImgResize = true;
                    btnClearSelection.Enabled = true;
                }
          
                if (ImageFunction.LineColor == "Red")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Red, 1), tempRec);
                }
                else if (ImageFunction.LineColor == "Green")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Green, 1), tempRec);
                }
                else if (ImageFunction.LineColor == "Blue")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Blue, 1), tempRec);
                }
                else
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Red, 1), tempRec);
                }
                //}
                //---------------------------------------
                _selection = tempRec;              
                ImageFunction.EditDim = false;
            }
            else if (ImageFunction.ImgUp)
            {              
                if (ImageFunction.LineColor == "Red")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Red, 1), _selection);
                }
                else if (ImageFunction.LineColor == "Green")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Green, 1), _selection);
                }
                else if (ImageFunction.LineColor == "Blue")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Blue, 1), _selection);
                }
                else
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Red, 1), _selection);
                }               
                ImageFunction.ImgResize = true;
            }
            else
            {            
                if (ImageFunction.LineColor == "Red")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Red, 1), _selection);
                }
                else if (ImageFunction.LineColor == "Green")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Green, 1), _selection);
                }
                else if (ImageFunction.LineColor == "Blue")
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Blue, 1), _selection);
                }
                else
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Red, 1), _selection);
                }
               
            }
            //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
            foreach (PosSizableRect pos in Enum.GetValues(typeof(PosSizableRect)))
            {
                e.Graphics.DrawRectangle(new Pen(Color.Black, 3), GetRect(pos));
            }
            //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        }

        private void btnCrop_Click(object sender, EventArgs e)
        {
            for (int l1 = 0; l1 < data2Dlist.Count; l1++)
            {
                //Imglsst.Clear();
                progressBar1.Value = 0;
                //for (int l1 = 0; l1 < chklstImage.CheckedItems.Count; l1++)
                //{
                //    Imglsst.Add(chklstImage.CheckedItems[l1].ToString());
                //}
                int ar = chklstImage.CheckedItems.Count;
                progressBar1.Maximum = Convert.ToInt32(lst.Count) * ar;
                lst = data2Dlist[l1];
                progressBar1.Visible = true;
                for (int k1 = 1; k1 < lst.Count; k1++)
                {
                    string[] adel = lst[k1].Split(';');
                    _selection.X = Convert.ToInt32(adel[0]);
                    _selection.Y = Convert.ToInt32(adel[1]);
                    _selection.Width = Convert.ToInt32(adel[2]);
                    _selection.Height = Convert.ToInt32(adel[3]);

                    this.Cursor = Cursors.WaitCursor;
                    //------------save previous dimensions--------------
                    if (btnClearSelection.Enabled == true && (_selection.Width > 0 || _selection.Height > 0))
                    {
                        rdbCurrent.Checked = true;
                        btnSetDimension_Click(sender, e);
                    }
                    //--------------------------------------------------
                    String imageNames = "";
                    for (int i = 0; i <= chklstImage.Items.Count - 1; i++)
                    {
                        if (chklstImage.CheckedItems.Contains(ImageFunction.ImageDim[i, 0]))
                        {
                            if (ImageFunction.ImageDim[i, 1] == "0,0" && ImageFunction.ImageDim[i, 2] == "0,0")
                            {
                                imageNames = imageNames + ImageFunction.ImageDim[i, 0] + " , ";
                            }
                        }
                    }
                    if (chklstImage.CheckedItems.Count > 0)
                    {
                        if (imageNames != "")
                        {
                            //------------save last dimensions--------------
                            if (btnClearSelection.Enabled == true && (_selection.Width > 0 || _selection.Height > 0))
                            {
                                rdbCurrent.Checked = true;
                                btnSetDimension_Click(sender, e);
                            }
                            //--------------------------------------------------
                            if (chklstImage.SelectedIndex >= 0)
                            {
                                if (Directory.Exists(txtFolderPath.Text + @"\Cropped") == false)
                                {
                                    Directory.CreateDirectory(txtFolderPath.Text + @"\Cropped");
                                }

                                try
                                {
                                    if ((100 / chklstImage.CheckedItems.Count) < 1)
                                    {
                                        inc = (int)(1.0 / (double)(100.0 / (double)chklstImage.CheckedItems.Count));
                                    }

                                    //for (int j = 0; j < chklstImage.CheckedItems.Count; j++)
                                    //{
                                        Image temp = Image.FromFile(txtFolderPath.Text + @"\" + lst[0].ToString());
                                        Image temp1 = Image.FromFile(txtFolderPath.Text + @"\" + lst[0].ToString());
                                        int chkIndex = chklstImage.Items.IndexOf(lst[0]);
                                        Rectangle tempDim = new Rectangle();
                                        tempDim.X = _selection.X;
                                        tempDim.Y = _selection.Y;
                                        tempDim.Width = _selection.Width;
                                        tempDim.Height = _selection.Height;
                                        errorImgName = lst[0].ToString();
                                        string kk = errorImgName;
                                        string ss = kk.Substring(0, kk.LastIndexOf('.')) + "_" + k1 + kk.Substring(kk.LastIndexOf('.'));
                                        errorImgPath = txtFolderPath.Text + @"\" + ss;
                                        double OriginalW = temp.Width;
                                        double OriginalH = temp.Height;
                                        double xFactor = 0;
                                        double yFactor = 0;
                                        if (ImageFunction.ZoomOn == true)
                                        {
                                            if (imageBox.Width < OriginalW && imageBox.Height < OriginalH)
                                            {
                                                xFactor = OriginalW / int.Parse(ImageFunction.ImageDim[chkIndex, 3].Substring(0, ImageFunction.ImageDim[chkIndex, 3].IndexOf(',')));
                                                yFactor = OriginalH / int.Parse(ImageFunction.ImageDim[chkIndex, 3].Substring(ImageFunction.ImageDim[chkIndex, 3].IndexOf(',') + 1));

                                                double tX = double.Parse(tempDim.X.ToString());
                                                double tY = double.Parse(tempDim.Y.ToString());

                                                tempDim.X = (int)(tX * xFactor);
                                                tempDim.Y = (int)(tY * yFactor);

                                                tempDim.Width = (int)((double)tempDim.Width * xFactor);
                                                tempDim.Height = (int)((double)tempDim.Height * yFactor);
                                            }
                                            else if (imageBox.Width > OriginalW && imageBox.Height > OriginalH)
                                            {
                                                xFactor = int.Parse(ImageFunction.ImageDim[chkIndex, 3].Substring(0, ImageFunction.ImageDim[chkIndex, 3].IndexOf(','))) / OriginalW;
                                                yFactor = int.Parse(ImageFunction.ImageDim[chkIndex, 3].Substring(ImageFunction.ImageDim[chkIndex, 3].IndexOf(',') + 1)) / OriginalH;

                                                double tX = double.Parse(tempDim.X.ToString());
                                                double tY = double.Parse(tempDim.Y.ToString());

                                                tempDim.X = (int)(tX / xFactor);
                                                tempDim.Y = (int)(tY / yFactor);

                                                tempDim.Width = (int)((double)tempDim.Width / xFactor);
                                                tempDim.Height = (int)((double)tempDim.Height / yFactor);
                                            }
                                        }
                                        //---------------
                                        int ctype = GetCompressionType((Image)temp);
                                        Image cropimg = ImageFunction.Crop(temp, tempDim);
                                        int d = cropimg.GetFrameCount(FrameDimension.Page);

                                        String type = lst[0].ToString().Substring(lst[0].ToString().LastIndexOf('.') + 1).ToUpper();

                                        Encoder saveEncoder;
                                        Encoder compressionEncoder;
                                        EncoderParameter SaveEncodeParam;
                                        EncoderParameter CompressionEncodeParam;
                                        EncoderParameters EncoderParams = new EncoderParameters(2);
                                        saveEncoder = Encoder.SaveFlag;
                                        compressionEncoder = Encoder.Compression;
                                        //----------------------------------------
                                        ImageCodecInfo codecInfo = getCodecForstring(type);
                                        //----------------------------------------
                                        if (ctype == 1)
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.CompressionNone);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                        }
                                        else if (ctype == 2)
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.CompressionCCITT3);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                        }
                                        else if (ctype == 3)
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.CompressionCCITT3);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                        }
                                        else if (ctype == 4)
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.CompressionCCITT4);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                        }
                                        else if (ctype == 5)
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.CompressionLZW);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                        }
                                        else
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.Flush);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                        }
                                        //----------------------------------------                                    
                                        Image Multitemp = Image.FromFile(txtFolderPath.Text + @"\" + lst[0].ToString());
                                        int count = Multitemp.GetFrameCount(FrameDimension.Page);
                                        if (count == 2)
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.MultiFrame);
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                            cropimg.Save(txtFolderPath.Text + @"\Cropped\" + ss, codecInfo, EncoderParams);

                                            Multitemp.SelectActiveFrame(FrameDimension.Page, 1);
                                            Rectangle crop2dim = new Rectangle();
                                            crop2dim.X = 0;
                                            crop2dim.Y = 0;
                                            crop2dim.Width = Multitemp.Width - 1;
                                            crop2dim.Height = Multitemp.Height - 1;
                                            Image crop2 = ImageFunction.Crop(Multitemp, crop2dim);
                                            int s1 = crop2.GetFrameCount(FrameDimension.Page);
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                            crop2.SelectActiveFrame(FrameDimension.Page, 1);
                                            cropimg.SaveAdd(crop2, EncoderParams);

                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.Flush);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.Flush);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                            cropimg.SaveAdd(EncoderParams);
                                            progressBar1.Value = progressBar1.Value + 1;
                                        }
                                        if (count == 1)
                                        {
                                            cropimg.Save(txtFolderPath.Text + @"\Cropped\" + ss, codecInfo, EncoderParams);
                                            progressBar1.Value = progressBar1.Value + 1;
                                        }
                                        else if (count > 2)
                                        {
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.MultiFrame);
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                            cropimg.Save(txtFolderPath.Text + @"\Cropped\" + ss, codecInfo, EncoderParams);
                                            for (int k = 1; k < count; k++)
                                            {
                                                Multitemp = null;
                                                Multitemp = temp1;
                                                SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.FrameDimensionPage);
                                                EncoderParams.Param[1] = SaveEncodeParam;
                                                Multitemp.SelectActiveFrame(FrameDimension.Page, k);
                                                cropimg.SaveAdd(Multitemp, EncoderParams);
                                            }
                                            SaveEncodeParam = new EncoderParameter(saveEncoder, (long)EncoderValue.Flush);
                                            CompressionEncodeParam = new EncoderParameter(compressionEncoder, (long)EncoderValue.Flush);
                                            EncoderParams.Param[0] = CompressionEncodeParam;
                                            EncoderParams.Param[1] = SaveEncodeParam;
                                            cropimg.SaveAdd(EncoderParams);
                                            progressBar1.Value = progressBar1.Value + 1;
                                        }
                                        btnCrop.Enabled = false;
                                    //}
                                }
                                catch (Exception exp)
                                {
                                    if (MessageBox.Show("Please select proper crop area for image '" + errorImgName + "' . Error: " + exp.Message) == System.Windows.Forms.DialogResult.OK)
                                    {
                                        progressBar1.Visible = false;
                                        Image img = Image.FromFile(txtFolderPath.Text + "\\" + errorImgName);
                                        //imageBox.SizeMode = PictureBoxSizeMode.StretchImage;

                                        imageBox.Image = img;
                                        lblImage.Text = errorImgName;
                                        //-----------------
                                        ImageFunction.EditDim = true;
                                        imageBox.Refresh();
                                        //-----------------
                                    }
                                }
                            }
                        }
                        else
                        {
                            if ((imageNames != "") && imageNames.LastIndexOf(',') != -1)
                            {
                                MessageBox.Show("Dimension Blocks are not set for images: " + imageNames.Remove(imageNames.LastIndexOf(',')) + ".");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please Select Images From List.");
                    }
                    this.Cursor = Cursors.Default;

                }
                if (lst.Count == 0)
                {
                    MessageBox.Show("First set dimension");
                    progressBar1.Visible = false;
                    return;
                }
                MessageBox.Show("Images Cropped Successfully in path '" + txtFolderPath.Text + @"\Cropped\'.");

                btnCrop.Enabled = true;
                Process pro1 = new Process();
                pro1.StartInfo.FileName = txtFolderPath.Text + @"\Cropped\";
                pro1.Start();
                progressBar1.Visible = false;
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSetDimension_Click(object sender, EventArgs e)
        {
            if (_selection.Width == 0 && _selection.Height == 0)
            {
                return;
            }
             if (rdbAllPages.Checked == true)
            {
                if (msgupdt == false)
                {

                    if (MessageBox.Show("Do you want to set Dimension blocks for all selected Images? Yes/No", "Message", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                    {
                        /////////////////////////////////////////shelly/////////////////
                        try
                        {
                            //pictureBox1.Image = Image.FromFile(textBox1.Text);
                            Image bitmap = imageBox.Image;
                            Graphics gg = Graphics.FromImage(bitmap);

                            gg.CompositingQuality = CompositingQuality.GammaCorrected;
                            Pen semiTransPen  ;
                            if (ImageFunction.LineColor == "Red")
                            {
                                 semiTransPen = new Pen(Color.Red, 1);
                            }
                            else if (ImageFunction.LineColor == "Green")
                            {
                                semiTransPen = new Pen(Color.Green, 1);
                            }
                            else if (ImageFunction.LineColor == "Blue")
                            {
                                 semiTransPen = new Pen(Color.Blue, 1);
                            }
                            else
                            {
                                 semiTransPen = new Pen(Color.Red, 1);
                            }
                            SolidBrush br = new SolidBrush(Color.FromArgb(20, 255, 123, 134));

                            gg.DrawRectangle(semiTransPen, _selection.X, _selection.Y, _selection.Width, _selection.Height);
                            gg.FillRectangle(br, _selection.X, _selection.Y, _selection.Width, _selection.Height);
                            imageBox.Refresh();

                            string cordi = _selection.X + ";" + _selection.Y + ";" + _selection.Width + ";" + _selection.Height;
                            if (lst.Count == 0)
                            {
                                lst.Add(lblImage.Text);
                                Imglsst.Add(lblImage.Text);
                            }
                            
                            if (cordi != "0;0;0;0")
                            {
                                if (lst[0] == lblImage.Text)
                                {
                                    lst.Add(cordi);
                                }
                                
                                Imglsst.Add(cordi);
                            }
                            btnClearSelection_Click(null, null);

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("fill all coordinates and color");
                            msgupdt = true;
                        }

                        ///////////////////////////////////////////shelly///////////////

                        btnCrop.Enabled = true;
                        //MessageBox.Show("Dimension Block for all selected Images have been saved.");
                    }
                }
                msgupdt = false;
            }
            else if (rdbCurrent.Checked == true)
            {
                for (int i = 0; i <= ImageFunction.ImageDim.GetUpperBound(0); i++)
                {
                    if (ImageFunction.ImageDim[i, 0] == lblImage.Text)
                    {
                        ImageFunction.ImageDim[i, 1] = _selection.X.ToString() + "," + _selection.Y.ToString();
                        ImageFunction.ImageDim[i, 2] = _selection.Width.ToString() + "," + _selection.Height.ToString();
                        //MessageBox.Show("Dimension Block for current page has been saved.");
                        break;
                    }
                }
                btnCrop.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please select an option between Current and All page.");
                rdbCurrent.Focus();
            }
        }

        private void btnQzmin_Click(object sender, EventArgs e)
        {
            double h1, h2, h3, totalh;
            double w1, w2, w3, totalw;
            if (imageBox.Height < 10000 && imageBox.Width < 10000)
            {
                ImageFunction.ZoomOn = true;
                imgWidth = (imageBox.Width + (int)(Math.Round(imageBox.Width * 0.05, 2)));
                imgHeight = (imageBox.Height + (int)(Math.Round(imageBox.Height * 0.05, 2)));
                imageBox.Height = imgHeight;
                imageBox.Width = imgWidth;
                ImageFunction.ImageDim[chklstImage.SelectedIndex, 3] = imgWidth + "," + imgHeight;
                if (_selection.Width != 0 || _selection.Height != 0)
                {
                    _selecting = true;
                    //-----------------------
                     _selection.X = _selection.X;
                     _selection.Y = _selection.Y;
                     _selection.Width = _selection.Width;
                     _selection.Height = _selection.Height;
                    //-----------------------
                    w1 = _selection.X;
                    w2 = _selection.Width;
                    w3 = imageBox.Width - (_selection.X + _selection.Width);
                    totalw = w1 + w2 + w3;
                    _selection.X = ((int)(Math.Round(Math.Round(w1 * (double)imgWidth * 0.05, 2) / totalw, 1))) + (int)w1;
                    _selection.Width = ((int)(Math.Round(Math.Round(w2 * (double)imgWidth * 0.05, 2) / totalw, 1))) + (int)w2;
                    //-----------------------
                    h1 = _selection.Y;
                    h2 = _selection.Height;
                    h3 = imageBox.Height - (_selection.Y + _selection.Height);
                    totalh = h1 + h2 + h3;
                    _selection.Y = ((int)(Math.Round(Math.Round(h1 * (double)imgHeight * 0.05, 2) / totalh, 2))) + (int)h1;
                    _selection.Height = ((int)(Math.Round(Math.Round(h2 * (double)imgHeight * 0.05, 2) / totalh, 2))) + (int)h2;
                    next = true;
                    chklstImage.SelectedIndex = chklstImage.Items.IndexOf(chklstImage.SelectedItem);
                    chklstImage_SelectedIndexChanged(new object(), new EventArgs());
                    next = false;
                    //-----------------------
                    _selection.X = _selection.X;
                    _selection.Y = _selection.Y;
                    _selection.Width = _selection.Width;
                    _selection.Height = _selection.Height;
                    //-----------------------
                    //------------save dimensions--------------
                    if (btnClearSelection.Enabled == true && (_selection.Width > 0 || _selection.Height > 0))
                    {
                        rdbCurrent.Checked = true;
                        btnSetDimension_Click(sender, e);
                    }
                    //--------------------------------------------------
                    imageBox.Refresh();
                    _selecting = false;
                }
                else
                {
                    chklstImage.SelectedIndex = chklstImage.Items.IndexOf(chklstImage.SelectedItem);
                    chklstImage_SelectedIndexChanged(new object(), new EventArgs());
                }
            }
        }

        private void btnQzmout_Click(object sender, EventArgs e)
        {
            double h1, h2, h3, totalh;
            double w1, w2, w3, totalw;
            if (imageBox.Height > 100 && imageBox.Width > 100)
            {
                ImageFunction.ZoomOn = true;
                imgWidth = (imageBox.Width - (int)(Math.Round(imageBox.Width * 0.05, 2)));
                imgHeight = (imageBox.Height - (int)(Math.Round(imageBox.Height * 0.05, 2)));
                imageBox.Height = imgHeight;
                imageBox.Width = imgWidth;
                ImageFunction.ImageDim[chklstImage.SelectedIndex, 3] = imgWidth + "," + imgHeight;
                if (_selection.Width != 0 || _selection.Height != 0)
                {
                    _selecting = true;
                    //-----------------------
                    _selection.X = _selection.X;
                    _selection.Y = _selection.Y;
                    _selection.Width = _selection.Width;
                    _selection.Height = _selection.Height;
                    //-----------------------
                    w1 = _selection.X;
                    w2 = _selection.Width;
                    w3 = imageBox.Width - (_selection.X + _selection.Width);
                    totalw = w1 + w2 + w3;
                    _selection.X = (int)w1 - ((int)(Math.Round(Math.Round(w1 * (double)imgWidth * 0.05, 2) / totalw, 2)));
                    _selection.Width = (int)w2 - ((int)(Math.Round(Math.Round(w2 * (double)imgWidth * 0.05, 2) / totalw, 2)));
                    //-----------------------
                    h1 = _selection.Y;
                    h2 = _selection.Height;
                    h3 = imageBox.Height - (_selection.Y + _selection.Height);
                    totalh = h1 + h2 + h3;
                    _selection.Y = (int)h1 - ((int)(Math.Round(Math.Round(h1 * (double)imgHeight * 0.05, 2) / totalh, 2)));
                    _selection.Height = (int)h2 - ((int)(Math.Round(Math.Round(h2 * (double)imgHeight * 0.05, 2) / totalh, 2)));
                    //-----------------------
                    _selection.X = _selection.X;
                    _selection.Y = _selection.Y;
                    _selection.Width = _selection.Width;
                    _selection.Height = _selection.Height;
                    //-----------------------
                    //------------save previous dimensions--------------
                    if (btnClearSelection.Enabled == true && (_selection.Width > 0 || _selection.Height > 0))
                    {
                        rdbCurrent.Checked = true;
                        btnSetDimension_Click(sender, e);
                    }
                    //--------------------------------------------------
                    next = true;
                    chklstImage.SelectedIndex = chklstImage.Items.IndexOf(chklstImage.SelectedItem);
                    chklstImage_SelectedIndexChanged(new object(), new EventArgs());
                    next = false;
                    imageBox.Refresh();
                    _selecting = false;
                }
                else
                {
                    chklstImage.SelectedIndex = chklstImage.Items.IndexOf(chklstImage.SelectedItem);
                    chklstImage_SelectedIndexChanged(new object(), new EventArgs());
                }
            }
        }

        private void chkEven_CheckedChanged(object sender, EventArgs e)
        {
            lst.Clear();
            this.Cursor = Cursors.WaitCursor;
            if (chkSelectOrDeselectAll.Checked == true || chkEven.Checked == true || chkOdd.Checked == true)
            {
                btnPrevious.Enabled = true;
                btnNext.Enabled = true;
            }
            else
            {
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
            }
            if (chkEven.Checked == true)
            {
                //------------------------------
                lstCount.Items.Clear();
                //for (int i = 0; i < chklstImage.Items.Count; i++)
                //{
                //    lstCount.Items.Add(i + 1);
                //}
                int NoOfItems = lstCount.ClientSize.Height / lstCount.ItemHeight;
                if (lstCount.Items.Count > NoOfItems)
                {
                    //disable scroll bars
                }
                //------------------------------
                chkSelectOrDeselectAll.Checked = false;
                chkOdd.Checked = false;
                //Image img = null;
                int k = 1;
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {
                    if ((((double)i + 1.0) % 2.0) == 0.0)
                    {
                        lblImage.Text = chklstImage.Items[i].ToString();
                        chklstImage.SetItemChecked(i, true);
                        lstCount.Items.Add(k);
                        k = k + 1;
                        //String tempPath = txtFolderPath.Text + @"\" + chklstImage.Items[i];
                        //img = null;
                        //img = Image.FromFile(tempPath);
                        //imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                        //if (imgWidth > 0 && imgHeight > 0)
                        //{
                        //    imageBox.Width = imgWidth;
                        //    imageBox.Height = imgHeight;
                        //}
                        //else
                        //{
                        //    imageBox.Width = img.Width;
                        //    imageBox.Height = img.Height;
                        //}
                        //imageBox.Image = img;
                        //lblImage.Text = chklstImage.Items[i].ToString();
                        ////-----------------
                        //ImageFunction.EditDim = true;
                        //imageBox.Refresh();
                        ////-----------------
                    }
                    else
                    {
                        lstCount.Items.Add(" ");
                    }
                }
                //---------------------------------
                //int j = chklstImage.Items.Count;
                //String tempPath1 = "";
                //if (((double)j % 2.0) == 0.0)
                //{
                //     tempPath1 = txtFolderPath.Text + @"\" + chklstImage.Items[chklstImage.Items.Count - 1];
                //     lblImage.Text = chklstImage.Items[chklstImage.Items.Count - 1].ToString();
                //}
                //else
                //{
                //     tempPath1 = txtFolderPath.Text + @"\" + chklstImage.Items[chklstImage.Items.Count - 2];
                //     lblImage.Text = chklstImage.Items[chklstImage.Items.Count - 2].ToString();
                //}
                //j = 0;
                String tempPath1 = txtFolderPath.Text + @"\" + chklstImage.Items[1];
                lblImage.Text = chklstImage.Items[1].ToString();
                lstCount.SelectionMode = SelectionMode.One;
                chklstImage.SelectedIndex = 1;
                lstCount.SelectedIndex = 1;
                Image img1 = null;
                img1 = Image.FromFile(tempPath1);
                imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                //if (imgWidth > 0 && imgHeight > 0)
                //{
                //    imageBox.Width = imgWidth;
                //    imageBox.Height = imgHeight;
                //}
                if (int.Parse(ImageFunction.ImageDim[1, 3].Substring(0, ImageFunction.ImageDim[1, 3].IndexOf(','))) > 0 && int.Parse(ImageFunction.ImageDim[1, 3].Substring(ImageFunction.ImageDim[1, 3].IndexOf(',') + 1)) > 0)
                {
                    imageBox.Width = int.Parse(ImageFunction.ImageDim[1, 3].Substring(0, ImageFunction.ImageDim[1, 3].IndexOf(',')));
                    imageBox.Height = int.Parse(ImageFunction.ImageDim[1, 3].Substring(ImageFunction.ImageDim[1, 3].IndexOf(',') + 1));
                }
                else
                {
                    int newwidth = 0;
                    int newheight = 0;
                    if (img1.Width > img1.Height && img1.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img1.Width / (double)img1.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img1.Height > img1.Width && img1.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img1.Height / (double)img1.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    else if (img1.Height == img1.Width && img1.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img1.Width / (double)img1.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img1.Height == img1.Width && img1.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img1.Height / (double)img1.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    imageBox.Width = newwidth;
                    imageBox.Height = newheight;
                    ImageFunction.ImageDim[1, 3] = newwidth + "," + newheight;
                }

                //imageBox.Image = img1;
                Bitmap newImage = new Bitmap(imageBox.Width, imageBox.Height);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gr.DrawImage(img1, new Rectangle(0, 0, imageBox.Width, imageBox.Height));
                }
                imageBox.Image = newImage;
                ImageFunction.EditDim = true;
                imageBox.Refresh();
                //---------------------------------
                btnPrevious.Enabled = false;
                btnNext.Enabled = true;
                btnCrop.Enabled = true;
                btnQzmout.Enabled = true;
                btnQzmin.Enabled = true;
            }
            else
            {
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {
                    chklstImage.SetItemChecked(i, false);
                }
                imageBox.Image = null;
                btnCrop.Enabled = false;
                btnQzmout.Enabled = false;
                btnQzmin.Enabled = false;
                lblImage.Text = "";
            }
            this.Cursor = Cursors.Default;
        }

        private void chkOdd_CheckedChanged(object sender, EventArgs e)
        {
            lst.Clear();
            this.Cursor = Cursors.WaitCursor;
            if (chkSelectOrDeselectAll.Checked == true || chkEven.Checked == true || chkOdd.Checked == true)
            {
                btnPrevious.Enabled = true;
                btnNext.Enabled = true;
            }
            else
            {
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
            }
            if (chkOdd.Checked == true)
            {
                //------------------------------
                lstCount.Items.Clear();
                //for (int i = 0; i < chklstImage.Items.Count; i++)
                //{
                //    lstCount.Items.Add(i + 1);
                //}
                int NoOfItems = lstCount.ClientSize.Height / lstCount.ItemHeight;
                if (lstCount.Items.Count > NoOfItems)
                {
                    //disable scroll bars
                }
                //------------------------------
                chkSelectOrDeselectAll.Checked = false;
                chkEven.Checked = false;
                //Image img = null;
                int k = 1;
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {
                    if ((((double)i + 1.0) % 2.0) != 0.0)
                    {
                        lblImage.Text = chklstImage.Items[i].ToString();
                        chklstImage.SetItemChecked(i, true);
                        lstCount.Items.Add(k);
                        k = k + 1;
                        //String tempPath = txtFolderPath.Text + @"\" + chklstImage.Items[i];
                        //img = null;
                        //img = Image.FromFile(tempPath);
                        //imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                        //if (imgWidth > 0 && imgHeight > 0)
                        //{
                        //    imageBox.Width = imgWidth;
                        //    imageBox.Height = imgHeight;
                        //}
                        //else
                        //{
                        //    imageBox.Width = img.Width;
                        //    imageBox.Height = img.Height;
                        //}
                        //imageBox.Image = img;
                        //lblImage.Text = chklstImage.Items[i].ToString();
                        ////-----------------
                        //ImageFunction.EditDim = true;
                        //imageBox.Refresh();
                        ////-----------------
                    }
                    else
                    {
                        lstCount.Items.Add(" ");
                    }
                }
                //---------------------------------
                //int j = chklstImage.Items.Count;
                //String tempPath1 = "";
                //if (((double)j % 2.0) == 0.0)
                //{
                //    tempPath1 = txtFolderPath.Text + @"\" + chklstImage.Items[chklstImage.Items.Count - 2];
                //    lblImage.Text = chklstImage.Items[chklstImage.Items.Count - 2].ToString();
                //}
                //else
                //{
                //    tempPath1 = txtFolderPath.Text + @"\" + chklstImage.Items[chklstImage.Items.Count - 1];
                //    lblImage.Text = chklstImage.Items[chklstImage.Items.Count - 1].ToString();
                //}
                //j = 0;
                String tempPath1 = txtFolderPath.Text + @"\" + chklstImage.Items[0];
                lblImage.Text = chklstImage.Items[0].ToString();
                lstCount.SelectionMode = SelectionMode.One;
                chklstImage.SelectedIndex = 0;
                lstCount.SelectedIndex = 0;
                Image img1 = null;
                img1 = Image.FromFile(tempPath1);
                imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                //if (imgWidth > 0 && imgHeight > 0)
                //{
                //    imageBox.Width = imgWidth;
                //    imageBox.Height = imgHeight;
                //}
                if (int.Parse(ImageFunction.ImageDim[0, 3].Substring(0, ImageFunction.ImageDim[0, 3].IndexOf(','))) > 0 && int.Parse(ImageFunction.ImageDim[0, 3].Substring(ImageFunction.ImageDim[0, 3].IndexOf(',') + 1)) > 0)
                {
                    imageBox.Width = int.Parse(ImageFunction.ImageDim[0, 3].Substring(0, ImageFunction.ImageDim[0, 3].IndexOf(',')));
                    imageBox.Height = int.Parse(ImageFunction.ImageDim[0, 3].Substring(ImageFunction.ImageDim[0, 3].IndexOf(',') + 1));
                }
                else
                {
                    int newwidth = 0;
                    int newheight = 0;
                    if (img1.Width > img1.Height && img1.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img1.Width / (double)img1.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img1.Height > img1.Width && img1.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img1.Height / (double)img1.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    else if (img1.Height == img1.Width && img1.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img1.Width / (double)img1.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img1.Height == img1.Width && img1.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img1.Height / (double)img1.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    imageBox.Width = newwidth;
                    imageBox.Height = newheight;
                    ImageFunction.ImageDim[1, 3] = newwidth + "," + newheight;
                }
                //imageBox.Image = img1;
                Bitmap newImage = new Bitmap(imageBox.Width, imageBox.Height);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gr.DrawImage(img1, new Rectangle(0, 0, imageBox.Width, imageBox.Height));
                }
                imageBox.Image = newImage;
                ImageFunction.EditDim = true;
                imageBox.Refresh();
                //---------------------------------
                btnPrevious.Enabled = false;
                btnNext.Enabled = true;
                btnCrop.Enabled = true;
                btnQzmout.Enabled = true;
                btnQzmin.Enabled = true;
            }
            else
            {
                for (int i = 0; i < chklstImage.Items.Count; i++)
                {
                    chklstImage.SetItemChecked(i, false);
                }
                imageBox.Image = null;
                btnCrop.Enabled = false;
                btnQzmout.Enabled = false;
                btnQzmin.Enabled = false;
                lblImage.Text = "";
            }
            this.Cursor = Cursors.Default;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {           

            btnNext.Enabled = true;
           
            int index = -1;
            for (int i = 0; i < chklstImage.CheckedItems.Count; i++)
            {
                if (chklstImage.CheckedItems[i].ToString() == lblImage.Text)
                {
                    index = chklstImage.CheckedItems.IndexOf(chklstImage.CheckedItems[i]);
                    break;
                }
            }
            index = index - 1;
            next = true;
            if (index >= 0)
            {
                Nxtpge = true;
                chklstImage.SelectedIndex = chklstImage.Items.IndexOf(chklstImage.CheckedItems[index]);
                next = false; Nxtpge = false;
                String tempPath = txtFolderPath.Text + @"\" + chklstImage.CheckedItems[index];
                Image img = Image.FromFile(tempPath);
                imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                
                if (int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(0, ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(','))) > 0 && int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(',') + 1)) > 0)
                {
                    imageBox.Width = int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(0, ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(',')));
                    imageBox.Height = int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(',') + 1));
                }
                else
                {
                    int newwidth = 0;
                    int newheight = 0;
                    if (img.Width > img.Height && img.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img.Width / (double)img.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img.Height > img.Width && img.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img.Height / (double)img.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    else if (img.Height == img.Width && img.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img.Width / (double)img.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img.Height == img.Width && img.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img.Height / (double)img.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    imageBox.Width = newwidth;
                    imageBox.Height = newheight;
                    ImageFunction.ImageDim[chklstImage.SelectedIndex, 3] = newwidth + "," + newheight;
                }
                Bitmap newImage = new Bitmap(imageBox.Width, imageBox.Height);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gr.DrawImage(img, new Rectangle(0, 0, imageBox.Width, imageBox.Height));
                }
                imageBox.Image = newImage;
                lblImage.Text = chklstImage.Items[chklstImage.SelectedIndex].ToString();
                //-----------------
                ImageFunction.EditDim = true;
                imageBox.Refresh();
                //-----------------
                int NoOfItems = chklstImage.ClientSize.Height / chklstImage.GetItemHeight(0);

                    chklstImage.TopIndex = index;
                    lstCount.SelectionMode = SelectionMode.One;
                    lstCount.TopIndex = index;

            }
            else
            {
                btnPrevious.Enabled = false;
            }
            Image bitmap = imageBox.Image;
            Graphics gg = Graphics.FromImage(bitmap);
            gg.CompositingQuality = CompositingQuality.GammaCorrected;
            Pen semiTransPen = new Pen(Color.Red, 1);
             SolidBrush br = new SolidBrush(Color.FromArgb(20, 255, 123, 134));
            if (Imglsst.Count > 0)
            {
                for (int m = 0; m < data2Dlist.Count; m++)
                {
                    if (data2Dlist[m].Contains(Imglsst[0]) == true)
                    {
                        data2Dlist.RemoveAt(m);
                        //data2Dlist.Insert(m, Imglsst.ToList());
                        break;
                    }
                }
                data2Dlist.Add(Imglsst.ToList());
                Boolean fndta = false;
                for (int m = 0; m < data2Dlist.Count; m++)
                {
                    if (data2Dlist[m].Contains(lblImage.Text) == true)
                    {
                        fndta = true;
                        //Imglsst.Clear();
                        Imglsst = data2Dlist[m];
                        break;
                    }
                }
                if (fndta == false)
                {
                    //Imglsst.Clear();
                    Imglsst = lst;
                }
                fndta = false;


                for (int h = 1; h < Imglsst.Count; h++)
                {
                    try
                    {
                        string[] adel = Imglsst[h].Split(';');
                        int xx = Convert.ToInt32(adel[0]);
                        int yy = Convert.ToInt32(adel[1]);
                        int ww = Convert.ToInt32(adel[2]);
                        int hh = Convert.ToInt32(adel[3]);
                        gg.DrawRectangle(semiTransPen, xx, yy, ww, hh);
                        gg.FillRectangle(br, xx, yy, ww, hh);
                        imageBox.Refresh();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("fill all coordinates and color");
                    }
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            btnPrevious.Enabled = true;
            //Imglsst.Clear();
            //Imglsst = lst;
            string Ltstimg= lblImage.Text;
            if (Imglsst.Count > 0)
            {
                Imglsst.RemoveAt(0);
                Imglsst.Insert(0, Ltstimg);
            }
            
            int index = -1;
            for (int i = 0; i < chklstImage.CheckedItems.Count; i++)
            {
                if (chklstImage.CheckedItems[i].ToString() == lblImage.Text)
                {
                    index = chklstImage.CheckedItems.IndexOf(chklstImage.CheckedItems[i]);
                    break;
                }
            }      
            index = index + 1;
            next = true;
            if (index < chklstImage.CheckedItems.Count)
            {
                Nxtpge = true;
                chklstImage.SelectedIndex = chklstImage.Items.IndexOf(chklstImage.CheckedItems[index]);                
                next = false;
                String tempPath = txtFolderPath.Text + @"\" + chklstImage.CheckedItems[index];
                Image img = Image.FromFile(tempPath);               
                imageBox.Image = img;                
                if (int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(0, ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(','))) > 0 && int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(',') + 1)) > 0)
                {
                    imageBox.Width = int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(0, ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(',')));
                    imageBox.Height = int.Parse(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].Substring(ImageFunction.ImageDim[chklstImage.SelectedIndex, 3].IndexOf(',') + 1));
                }
                else
                {
                    int newwidth = 0;
                    int newheight = 0;
                    if (img.Width > img.Height && img.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img.Width / (double)img.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img.Height > img.Width && img.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img.Height / (double)img.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    else if (img.Height == img.Width && img.Width > 962)
                    {
                        ImageFunction.ZoomOn = true;
                        newwidth = 960;
                        double factor = (double)img.Width / (double)img.Height;
                        double height = (double)newwidth / (double)factor;
                        newheight = (int)height;
                    }
                    else if (img.Height == img.Width && img.Height > 848)
                    {
                        ImageFunction.ZoomOn = true;
                        newheight = 846;
                        double factor = (double)img.Height / (double)img.Width;
                        double width = (double)newheight / (double)factor;
                        newwidth = (int)width;
                    }
                    imageBox.Width = newwidth;
                    imageBox.Height = newheight;
                    ImageFunction.ImageDim[chklstImage.SelectedIndex, 3] = newwidth + "," + newheight;
                }
                Bitmap newImage = new Bitmap(imageBox.Width, imageBox.Height);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gr.DrawImage(img, new Rectangle(0, 0, imageBox.Width, imageBox.Height));
                }
                imageBox.Image = newImage;
                lblImage.Text = chklstImage.CheckedItems[index].ToString();
                //-----------------
                ImageFunction.EditDim = true;
                imageBox.Refresh();
                //-----------------
                btnClearSelection_Click(sender, e);
                int NoOfItems = chklstImage.ClientSize.Height / chklstImage.GetItemHeight(0);
                if (index >= NoOfItems)
                {
                    chklstImage.TopIndex = index;
                    lstCount.SelectionMode = SelectionMode.One;
                    lstCount.TopIndex = index;
                }
                //chklstImage.SelectedIndex = chklstImage.Items.IndexOf(chklstImage.CheckedItems[index]);
                //chklstImage.SelectedItem = chklstImage.CheckedItems[index];
            }
            else
            {
                btnNext.Enabled = false;
            }

            Image bitmap = imageBox.Image;
            Graphics gg = Graphics.FromImage(bitmap);
            gg.CompositingQuality = CompositingQuality.GammaCorrected;
            Pen semiTransPen = new Pen(Color.Red, 1);
            SolidBrush br = new SolidBrush(Color.FromArgb(20, 255, 123, 134));
            if (Imglsst.Count > 0)
            {
                if (data2Dlist.Count == 0)
                {
                    data2Dlist.Add(lst.ToList());
                }
                else
                {
                    for (int m = 0; m < data2Dlist.Count; m++)
                    {
                        if (data2Dlist[m].Contains(Imglsst[0]) == true)
                        {
                            data2Dlist.RemoveAt(m);
                            //data2Dlist.Insert(m, Imglsst.ToList());
                            break;
                        }
                    }
                    data2Dlist.Add(Imglsst.ToList());
                    Boolean fndta = false;
                    for (int m = 0; m < data2Dlist.Count; m++)
                    {
                        if (data2Dlist[m].Contains(lblImage.Text) == true)
                        {
                            fndta = true;
                            //Imglsst.Clear();
                            Imglsst = data2Dlist[m];
                            break;
                        }
                    }
                    if (fndta == false)
                    {
                        //Imglsst.Clear();
                        Imglsst = data2Dlist[0];
                    }
                    fndta = false;
                }
                for (int h = 1; h < Imglsst.Count; h++)
                {
                    try
                    {
                        string[] adel = Imglsst[h].Split(';');
                        int xx = Convert.ToInt32(adel[0]);
                        int yy = Convert.ToInt32(adel[1]);
                        int ww = Convert.ToInt32(adel[2]);
                        int hh = Convert.ToInt32(adel[3]);
                        gg.DrawRectangle(semiTransPen, xx, yy, ww, hh);
                        gg.FillRectangle(br, xx, yy, ww, hh);
                        imageBox.Refresh();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("fill all coordinates and color");
                    }
                }
            }
        }
        //---------------------------------------------------------------------------
        private string GetMimeType(string fileName)
        {
            string mimeType = "application/unknown";
            string ext = System.IO.Path.GetExtension(fileName).ToLower();
            Microsoft.Win32.RegistryKey regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext);
            if (regKey != null && regKey.GetValue("Content Type") != null)
                mimeType = regKey.GetValue("Content Type").ToString();
            return mimeType;
        }
        private ImageCodecInfo getCodecForstring(string type)
        {
            if (type.Trim().Equals("TIF", StringComparison.OrdinalIgnoreCase))
            {
                type = "TIFF";
            }
            if (type.Trim().Equals("JPG", StringComparison.OrdinalIgnoreCase))
            {
                type = "JPEG";
            }
            ImageCodecInfo[] info = ImageCodecInfo.GetImageEncoders();

            for (int i = 0; i < info.Length; i++)
            {
                string EnumName = type.ToString();
                if (info[i].FormatDescription.Equals(EnumName))
                {
                    return info[i];
                }
            }
            return null;
        }
        private int GetCompressionType(Image image)
        {
            int compressionTagIndex = Array.IndexOf(image.PropertyIdList, 0x103);
            if (compressionTagIndex >= 0 && compressionTagIndex < 6)
            {
                PropertyItem compressionTag = image.PropertyItems[compressionTagIndex];
                return BitConverter.ToInt16(compressionTag.Value, 0);
            }
            else
            {
                return compressionTagIndex;
            }
        }
        //---------------------------------------------------------------------------
        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            selClear = true;
            _selection.X = 0;
            _selection.Y = 0;
            _selection.Width = 0;
            _selection.Height = 0;
            _selection = _selection;
            ImageFunction.ImgUp = true;
            imageBox.Refresh();
            selClear = false;
            ImageFunction.ImgUp = false;
            ImageFunction.ImgResize = false;
            btnClearSelection.Enabled = false;
        }

        private void txtFolderPath_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                ImageFunction.ImgUp = false;
                ImageFunction.ZoomOn = false;
                ImageFunction.ImgResize = false;
                imgWidth = 0;
                imgHeight = 0;
                btnClearSelection.Enabled = false;
                btnQzmout.Enabled = false;
                btnQzmin.Enabled = false;
                rdbCurrent.Enabled = false;
                rdbAllPages.Enabled = false;
                btnSetDimension.Enabled = false;
                chklstImage.Items.Clear();
                chkSelectOrDeselectAll.Checked = false;
                chkEven.Checked = false;
                chkOdd.Checked = false;
                chkEven.Enabled = false;
                chkOdd.Enabled = false;
                btnCrop.Enabled = false;
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
                imageBox.Image = null;
                lblImage.Text = "";
               
                if (Directory.Exists(txtFolderPath.Text) == true)
                {                  
                    this.Cursor = Cursors.WaitCursor;
                    //-----
                    String[] fileLst = Directory.GetFiles(txtFolderPath.Text);
                    chklstImage.Items.Clear();
                    for (int i = 0; i < fileLst.Length; i++)
                    {
                        String type = fileLst[i].Substring(fileLst[i].LastIndexOf('.') + 1).ToUpper();
                        if (type == "TIF" || type == "TIFF" || type == "JPG" || type == "JPEG" || type == "BMP" || type == "PNG" || type == "GIF")
                        {
                            chklstImage.Items.Add(fileLst[i].Substring(fileLst[i].LastIndexOf('\\') + 1));
                        }
                    }
                    if (chklstImage.Items.Count == 0)
                    {
                        MessageBox.Show("Folder doesnot contain image files. Please select proper image folder.");
                        return;
                    }
                    if (chklstImage.Items.Count > 0)
                    {
                        int oddWidth = 0;
                        int oddHeight = 0;
                        int evenWidth = 0;
                        int evenHeight = 0;
                        //---------------------
                        String tempPath1 = txtFolderPath.Text + @"\" + chklstImage.Items[0];
                        Image img1 = null;
                        img1 = Image.FromFile(tempPath1);
                        imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                        if (img1.Width > img1.Height && img1.Width > 962)
                        {
                            ImageFunction.ZoomOn = true;
                            oddWidth = 960;
                            double factor = (double)img1.Width / (double)img1.Height;
                            double height = (double)oddWidth / (double)factor;
                            oddHeight = (int)height;
                        }
                        else if (img1.Height > img1.Width && img1.Height > 848)
                        {
                            ImageFunction.ZoomOn = true;
                            oddHeight = 846;
                            double factor = (double)img1.Height / (double)img1.Width;
                            double width = (double)oddHeight / (double)factor;
                            oddWidth = (int)width;
                        }
                        else if (img1.Height == img1.Width && img1.Width > 962)
                        {
                            ImageFunction.ZoomOn = true;
                            oddWidth = 960;
                            double factor = (double)img1.Width / (double)img1.Height;
                            double height = (double)oddWidth / (double)factor;
                            oddHeight = (int)height;
                        }
                        else if (img1.Height == img1.Width && img1.Height > 848)
                        {
                            ImageFunction.ZoomOn = true;
                            oddHeight = 846;
                            double factor = (double)img1.Height / (double)img1.Width;
                            double width = (double)oddHeight / (double)factor;
                            oddWidth = (int)width;
                        }
                        //@@@@@@@@@@@@@@@@@@@@@
                        String tempPath2 = txtFolderPath.Text + @"\" + chklstImage.Items[1];
                        Image img2 = null;
                        img2 = Image.FromFile(tempPath2);
                        imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
                        if (img2.Width > img2.Height && img2.Width > 962)
                        {
                            ImageFunction.ZoomOn = true;
                            evenWidth = 960;
                            double factor = (double)img1.Width / (double)img1.Height;
                            double height = (double)evenWidth / (double)factor;
                            evenHeight = (int)height;
                        }
                        else if (img2.Height > img2.Width && img2.Height > 848)
                        {
                            ImageFunction.ZoomOn = true;
                            evenHeight = 846;
                            double factor = (double)img1.Height / (double)img1.Width;
                            double width = (double)evenHeight / (double)factor;
                            evenWidth = (int)width;
                        }
                        else if (img2.Height == img2.Width && img2.Width > 962)
                        {
                            ImageFunction.ZoomOn = true;
                            evenWidth = 960;
                            double factor = (double)img1.Width / (double)img1.Height;
                            double height = (double)evenWidth / (double)factor;
                            evenHeight = (int)height;
                        }
                        else if (img2.Height == img2.Width && img2.Height > 848)
                        {
                            ImageFunction.ZoomOn = true;
                            evenHeight = 846;
                            double factor = (double)img1.Height / (double)img1.Width;
                            double width = (double)evenHeight / (double)factor;
                            evenWidth = (int)width;
                        }
                        //---------------------
                        ImageFunction.ImageDim = new String[chklstImage.Items.Count, 4];
                        for (int k = 0; k < chklstImage.Items.Count; k++)
                        {
                            if ((double)k % 2 == 0.0)
                            {
                                ImageFunction.ImageDim[k, 0] = chklstImage.Items[k].ToString();
                                ImageFunction.ImageDim[k, 1] = "0,0";
                                ImageFunction.ImageDim[k, 2] = "0,0";
                                ImageFunction.ImageDim[k, 3] = oddWidth + "," + oddHeight;
                            }
                            else
                            {
                                ImageFunction.ImageDim[k, 0] = chklstImage.Items[k].ToString();
                                ImageFunction.ImageDim[k, 1] = "0,0";
                                ImageFunction.ImageDim[k, 2] = "0,0";
                                ImageFunction.ImageDim[k, 3] = evenWidth + "," + evenHeight;
                            }                           
                        }
                        chkSelectOrDeselectAll.Enabled = true;
                        chkEven.Enabled = true;
                        chkOdd.Enabled = true;                        
                        btnClearSelection_Click(sender, e);
                    }
                }
                this.Cursor = Cursors.Default;
            }
        }

        private void pnlImage_Scroll(object sender, ScrollEventArgs e)
        {
            ImageFunction.EditDim = false;
            ImageFunction.ImgUp = true;
            imageBox.Refresh();
            //ImageFunction.EditDim = true;
            ImageFunction.ImgUp = false;
        }

        private void lstCount_MouseClick(object sender, MouseEventArgs e)
        {
            lstCount.SelectionMode = SelectionMode.None;
        }

        private void btnZipUnzip_Click(object sender, EventArgs e)
        {
            ZipUnzip zu = new ZipUnzip();
            zu.ShowDialog();
        }

        private void cboRectangleColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ImageFunction.LineColor = cboRectangleColor.Text.Trim();
        }


        //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
        public Rectangle CreateRectSizableNode(int x, int y)
        {
            return new Rectangle(x - sizeNodeRect / 2, y - sizeNodeRect / 2, sizeNodeRect, sizeNodeRect);
        }

        public Rectangle GetRect(PosSizableRect p)
        {
            switch (p)
            {
                case PosSizableRect.LeftUp:
                    return CreateRectSizableNode(_selection.X, _selection.Y);

                case PosSizableRect.LeftMiddle:
                    return CreateRectSizableNode(_selection.X, _selection.Y + +_selection.Height / 2);

                case PosSizableRect.LeftBottom:
                    return CreateRectSizableNode(_selection.X, _selection.Y + _selection.Height);

                case PosSizableRect.BottomMiddle:
                    return CreateRectSizableNode(_selection.X + _selection.Width / 2, _selection.Y + _selection.Height);

                case PosSizableRect.RightUp:
                    return CreateRectSizableNode(_selection.X + _selection.Width, _selection.Y);

                case PosSizableRect.RightBottom:
                    return CreateRectSizableNode(_selection.X + _selection.Width, _selection.Y + _selection.Height);

                case PosSizableRect.RightMiddle:
                    return CreateRectSizableNode(_selection.X + _selection.Width, _selection.Y + _selection.Height / 2);

                case PosSizableRect.UpMiddle:
                    return CreateRectSizableNode(_selection.X + _selection.Width / 2, _selection.Y);
                default:
                    return new Rectangle();
            }
        }

        public PosSizableRect GetNodeSelectable(Point p)
        {
            foreach (PosSizableRect r in Enum.GetValues(typeof(PosSizableRect)))
            {
                if (GetRect(r).Contains(p))
                {
                    return r;
                }
            }
            return PosSizableRect.None;
        }

        public void ChangeCursor(Point p)
        {
            imageBox.Cursor = GetCursor(GetNodeSelectable(p));
        }

        public Cursor GetCursor(PosSizableRect p)
        {
            switch (p)
            {
                case PosSizableRect.LeftUp:
                    return Cursors.SizeNWSE;

                case PosSizableRect.LeftMiddle:
                    return Cursors.SizeWE;

                case PosSizableRect.LeftBottom:
                    return Cursors.SizeNESW;

                case PosSizableRect.BottomMiddle:
                    return Cursors.SizeNS;

                case PosSizableRect.RightUp:
                    return Cursors.SizeNESW;

                case PosSizableRect.RightBottom:
                    return Cursors.SizeNWSE;

                case PosSizableRect.RightMiddle:
                    return Cursors.SizeWE;

                case PosSizableRect.UpMiddle:
                    return Cursors.SizeNS;
                default:
                    return Cursors.Default;
            }
        }

        public void TestIfRectInsideArea()
        {
            // Test if rectangle still inside the area.
            if (_selection.X < 0) _selection.X = 0;
            if (_selection.Y < 0) _selection.Y = 0;
            if (_selection.Width <= 0) _selection.Width = 1;
            if (_selection.Height <= 0) _selection.Height = 1;

            if (_selection.X + _selection.Width > imageBox.Width)
            {
                _selection.Width = imageBox.Width - _selection.X - 1; // -1 to be still show 
                //if (allowDeformingDuringMovement == false)
                //{
                //    mIsClick = false;
                //}
            }
            if (_selection.Y + _selection.Height > imageBox.Height)
            {
                _selection.Height = imageBox.Height - _selection.Y - 1;// -1 to be still show 
                //if (allowDeformingDuringMovement == false)
                //{
                //    mIsClick = false;
                //}
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cordi == "")
            {
                MessageBox.Show("Please select correct location on top-left corner on rectangle");
                return;
            }
            String tempPath = txtFolderPath.Text + "\\" + lblImage.Text;
                        Image img = Image.FromFile(tempPath);
                        imageBox.SizeMode = PictureBoxSizeMode.StretchImage;                       
                       
                        if(tempPath!="")
                        {

                        }
                        else
                        {
                            int newwidth = 0;
                            int newheight = 0;
                            if (img.Width > img.Height && img.Width > 962)
                            {
                                ImageFunction.ZoomOn = true;
                                newwidth = 960;
                                double factor = (double)img.Width / (double)img.Height;
                                double height = (double)newwidth / (double)factor;
                                newheight = (int)height;
                            }
                            else if (img.Height > img.Width && img.Height > 848)
                            {
                                ImageFunction.ZoomOn = true;
                                newheight = 846;
                                double factor = (double)img.Height / (double)img.Width;
                                double width = (double)newheight / (double)factor;
                                newwidth = (int)width;
                            }
                            else if (img.Height == img.Width && img.Width > 962)
                            {
                                ImageFunction.ZoomOn = true;
                                newwidth = 960;
                                double factor = (double)img.Width / (double)img.Height;
                                double height = (double)newwidth / (double)factor;
                                newheight = (int)height;
                            }
                            else if (img.Height == img.Width && img.Height > 848)
                            {
                                ImageFunction.ZoomOn = true;
                                newheight = 846;
                                double factor = (double)img.Height / (double)img.Width;
                                double width = (double)newheight / (double)factor;
                                newwidth = (int)width;
                            }
                            imageBox.Width = newwidth;
                            imageBox.Height = newheight;
                            ImageFunction.ImageDim[chklstImage.SelectedIndex, 3] = newwidth + "," + newheight;
                        }
                        ////-----------------
                        Bitmap newImage = new Bitmap(imageBox.Width, imageBox.Height);
                        using (Graphics gr = Graphics.FromImage(newImage))
                        {
                            gr.SmoothingMode = SmoothingMode.HighQuality;
                            gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            gr.DrawImage(img, new Rectangle(0, 0, imageBox.Width, imageBox.Height));
                        }                       
                        imageBox.Image = newImage;
                        //lblImage.Text = chklstImage.Items[i].ToString();
                        //-----------------
                        ImageFunction.EditDim = true;
                        imageBox.Refresh();
                        //-----------------
                        btnClearSelection_Click(sender, e);


            if (Imglsst.Contains(cordi) == true)
            {
                Imglsst.Remove(cordi);

            }
            cordi = "";
            Image bitmap = imageBox.Image;
            Graphics gg = Graphics.FromImage(bitmap);

            gg.CompositingQuality = CompositingQuality.GammaCorrected;
            Pen semiTransPen = new Pen(Color.Red, 1);
            SolidBrush br = new SolidBrush(Color.FromArgb(20, 255, 123, 134));
            rectremv = true;
            for (int h = 1; h < Imglsst.Count; h++)
            {
                try
                {
                    string[] adel = Imglsst[h].Split(';');
                    int xx = Convert.ToInt32(adel[0]);
                   int yy = Convert.ToInt32(adel[1]);
                    int ww = Convert.ToInt32(adel[2]);
                    int hh = Convert.ToInt32(adel[3]);
                    gg.DrawRectangle(semiTransPen, xx, yy, ww,hh);                    
                    gg.FillRectangle(br,xx, yy, ww, hh);
                    imageBox.Refresh();
                   
                }
                catch (Exception ex)
                {
                    MessageBox.Show("fill all coordinates and color");
                }
            }
        }

        private void imageBox_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //dblclk = true;
            int cx = e.X;
            int cy = e.Y;
            int cx5p=cx +5;
            int cx5m = cx - 5;
            int cy5p = cy + 5;
            int cy5m = cy - 5;
            cordi = "";
            for (int h = 1; h < Imglsst.Count; h++)
            {
                
                    string[] adel =Imglsst[h].Split(';');
                    int xx = Convert.ToInt32(adel[0]);
                    int yy = Convert.ToInt32(adel[1]);
                    int ww = Convert.ToInt32(adel[2]);
                    int hh = Convert.ToInt32(adel[3]);
                    if ((xx < cx5p && xx > cx5m) && (yy<cy5p && yy>cy5m))
                    {
                        cordi = Imglsst[h];
                        //MessageBox.Show("right selecttion");
                        //button1_Click(null, null);
                        cordinw = cordi;
                        dblclk = true;
                        msgupdt = true;
                       button1_Click(null, null);
                        break;
                    }
                
            }
        }

         
    }
}
