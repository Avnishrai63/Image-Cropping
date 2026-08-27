using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;



namespace Image_Cropping
{
    public partial class ZipUnzip1 : Form
    {
        String[] folderList;
        String[] ZipList;
        public ZipUnzip1()
        {
            InitializeComponent();
        }
        //@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@

  
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            folderList = null;
            DialogResult result = folderBrowserDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                if (rdBtnZip.Checked == true)
                {
                    folderList = Directory.GetDirectories(folderBrowserDialog1.SelectedPath);
                    //-----------------------------
                    chkList.Items.Clear();
                    for (int i = 0; i < folderList.Length; i++)
                    {
                        chkList.Items.Add(folderList[i].Substring(folderList[i].LastIndexOf('\\') + 1));
                    }
                }
                else if (rdBtnUnzip.Checked == true)
                {
                    String[] filelst = Directory.GetFiles(folderBrowserDialog1.SelectedPath);
                    System.Collections.ArrayList ziplst = new System.Collections.ArrayList();
                    ziplst.Clear();
                    chkList.Items.Clear();
                    for (int i = 0; i < filelst.Length; i++)
                    {
                        if (filelst[i].Substring(filelst[i].LastIndexOf('.') + 1).ToUpper() == "ZIP")
                        {
                            ziplst.Add(filelst[i]);
                            chkList.Items.Add(filelst[i].Substring(filelst[i].LastIndexOf('\\') + 1));
                        }
                    }
                    ZipList = (string[])ziplst.ToArray(typeof(string));
                }
            }
            textBox1.Text = folderBrowserDialog1.SelectedPath;
        }

        private void btnZip_Click(object sender, EventArgs e)
        {
            String[] folderListList = new String[chkList.CheckedItems.Count];
            for (int j = 0; j < chkList.CheckedItems.Count; j++)
            {
                folderListList[j] = folderList[chkList.Items.IndexOf(chkList.CheckedItems[j])] ;
            }
            for (int i = 0; i < folderListList.Length; i++)
            {
                String zipName = folderListList[i] + ".zip";
                //-------------------------------------
                String[] fileList = Directory.GetFiles(folderListList[i]);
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
              
            }
        }

        private void btnUnZip_Click(object sender, EventArgs e)
        {
            String[] ZipListList = new String[chkList.CheckedItems.Count];
            for (int j = 0; j < chkList.CheckedItems.Count; j++)
            {
                ZipListList[j] = ZipList[chkList.Items.IndexOf(chkList.CheckedItems[j])];
            }
            for (int i = 0; i < ZipListList.Length; i++)
            {
                String zipName = ZipListList[i];
                String outputPath = ZipListList[i].Remove(ZipListList[i].LastIndexOf('.'));
            }
        }

        private void ZipUnzip1_Load(object sender, EventArgs e)
        {

        }
    }
}
