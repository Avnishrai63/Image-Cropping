using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
//using java.util;
//using java.util.zip;


namespace Image_Cropping
{
    public partial class ZipUnzip : Form
    {
        String[] folderList;
        String[] ZipList;
        String fldrpath = "";
        //Boolean ravi = false;
        public ZipUnzip()
        {
            InitializeComponent();
        }
        //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
//@@@@@@@@@@@@@@@@@@@
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            progressBar3.Visible = false;
            folderList = null;
            DialogResult result = folderBrowserDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                progressBar3.Visible = false;
                folderList = Directory.GetDirectories(folderBrowserDialog1.SelectedPath);
                //-----------------------------
                if (radioButton1.Checked== true)
                {
                    checkedListBox1.Items.Clear();
                    String[] filelst = Directory.GetFiles(folderBrowserDialog1.SelectedPath);
                    System.Collections.ArrayList ziplst = new System.Collections.ArrayList();
                    ziplst.Clear();
                    for (int i = 0; i < filelst.Length; i++)
                    {
                        if (filelst[i].Substring(filelst[i].LastIndexOf('.') + 1).ToUpper() == "ZIP")
                        {
                            ziplst.Add(filelst[i]);
                        }
                    }
                    ZipList = (string[])ziplst.ToArray(typeof(string));
                    for (int i = 0; i < ZipList.Length; i++)
                    {
                        checkedListBox1.Items.Add(ZipList[i].Substring(ZipList[i].LastIndexOf('\\') + 1));
                    }
                }
                
            }
            if (radioButton2.Checked == true)
            {
                checkedListBox1.Items.Clear();
                if (folderBrowserDialog1.SelectedPath != "")
                {
                    for (int i = 0; i < folderList.Length; i++)
                    {
                        if (folderList[i].Substring(folderList[i].LastIndexOf('.') + 1).ToUpper() != "ZIP")
                        {
                            checkedListBox1.Items.Add(folderList[i].Substring(folderList[i].LastIndexOf('\\') + 1));
                        }

                    }
                }   
            }
            fldrpath = folderBrowserDialog1.SelectedPath;
        }

        private void btnZip_Click(object sender, EventArgs e)
        {
            
            this.Cursor = Cursors.WaitCursor;
            progressBar3.Visible = true;
            progressBar3.Value = 0;
            int lenChckedItemsUnzip = checkedListBox1.CheckedItems.Count;
            for (int i = 0; i < lenChckedItemsUnzip; i++)
            {
                String zipName = fldrpath + "\\" + checkedListBox1.CheckedItems[i].ToString() + ".zip";
                String[] fileList = Directory.GetFiles(fldrpath + "\\" + checkedListBox1.CheckedItems[i].ToString());
                System.Collections.ArrayList flelst = new System.Collections.ArrayList();
                flelst.Clear();
                for (int j = 0; j < fileList.Length; j++)
                {
                    if (fileList[j].Substring(fileList[j].LastIndexOf('.') + 1).ToUpper() != "DB")
                    {
                        flelst.Add(fileList[j]);
                    }
                }
                fileList = null;
                fileList = (string[])flelst.ToArray(typeof(string));
                //-------------------------------------
                if (flelst.Count > 0)
                {
                    progressBar3.Value = progressBar3.Value + (100 / lenChckedItemsUnzip);
                      
                }

            }
            progressBar3.Value = progressBar3.Maximum;
            progressBar3.Visible = false;
            this.Cursor = Cursors.Default;
            MessageBox.Show("Selected folder has Zipped Successfully.");
        }

        private void btnUnZip_Click(object sender, EventArgs e)
        {            
            String[] ZipListList = new String[checkedListBox1.CheckedItems.Count];
            for (int j = 0; j < checkedListBox1.CheckedItems.Count; j++)
            {
                ZipListList[j] = ZipList[checkedListBox1.Items.IndexOf(checkedListBox1.CheckedItems[j])];
            }
            this.Cursor = Cursors.WaitCursor;
            progressBar3.Visible = true;
            progressBar3.Value = 0;
            for (int i = 0; i < ZipListList.Length; i++)
            {
                String zipName = ZipListList[i];
                String outputPath = ZipListList[i].Remove(ZipListList[i].LastIndexOf('.'));
                progressBar3.Value = progressBar3.Value + (100 / checkedListBox1.CheckedItems.Count);
                 
            }
               progressBar3.Value = progressBar3.Maximum;
               progressBar3.Visible = false;
               this.Cursor = Cursors.Default;            
               MessageBox.Show("Selected folder has UnZipped Successfully.");      
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            progressBar3.Visible = false;
            //if (ravi == true)
            //{
            //    ravi = false;
            //    return;
            //}
            if (checkBox1.Checked == false)
            {  
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i, false);  
                }
                btnZip.Enabled = false;
                btnUnZip.Enabled = false;
            }
            else
            {
                if ((radioButton1.Checked == false && radioButton2.Checked == false) || checkedListBox1.Items.Count == 0)
                {
                    MessageBox.Show("Please Select an option or Select Folders/Zip files.");
                    checkBox1.Checked = false;
                    return;
                }
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i, true);
                }
                if (checkedListBox1.CheckedItems.Count > 0)
                {
                       btnZip.Enabled = true;
                       btnUnZip.Enabled = true;
                }  
            }
            
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                checkBox1.Checked = false;
            }
            progressBar3.Visible =false;
            progressBar3.Value = 0;
            checkedListBox1.Items.Clear();
            btnUnZip.Visible = true;
            btnUnZip.Enabled = false;
            btnZip.Visible = false;
            if (fldrpath != "")
            {
                checkedListBox1.Items.Clear();
                String[] filelst = Directory.GetFiles(folderBrowserDialog1.SelectedPath);
                System.Collections.ArrayList ziplst = new System.Collections.ArrayList();
                ziplst.Clear();
                for (int i = 0; i < filelst.Length; i++)
                {
                    if (filelst[i].Substring(filelst[i].LastIndexOf('.') + 1).ToUpper() == "ZIP")
                    {
                        ziplst.Add(filelst[i]);
                    }
                }
                ZipList = (string[])ziplst.ToArray(typeof(string));
                for (int i = 0; i < ZipList.Length; i++)
                {
                    checkedListBox1.Items.Add(ZipList[i].Substring(ZipList[i].LastIndexOf('\\') + 1));
                }
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                checkBox1.Checked = false;
            }
            progressBar3.Value = 0;
            progressBar3.Visible = false;
            checkedListBox1.Items.Clear();
            btnZip.Visible = true;
            btnZip.Enabled = false;
            btnUnZip.Visible = false;
            if (fldrpath != "")
            {
                for (int i = 0; i < folderList.Length; i++)
                {
                    if (folderList[i].Substring(folderList[i].LastIndexOf('.') + 1).ToUpper() != "ZIP")
                    {
                        checkedListBox1.Items.Add(folderList[i].Substring(folderList[i].LastIndexOf('\\') + 1));
                    }
                }
            }
        }

        private void ZipUnzip_Load(object sender, EventArgs e)
        {
            progressBar3.Visible = false;
            btnUnZip.Visible = false;
            btnZip.Visible = false;
            //ravi = false;
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.CheckedItems.Count != 0)
            {
                    btnZip.Enabled = true;
                    btnUnZip.Enabled = true;   
            }
            else if (checkedListBox1.CheckedItems.Count == 0)
            {
                   btnZip.Enabled = false;
                   btnUnZip.Enabled = false;  
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
