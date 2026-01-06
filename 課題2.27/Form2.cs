using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 課題2._27
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public string ReceiveText = "";
        private void Form2_Load(object sender, EventArgs e)
        {
            lblFormForm1.Text = ReceiveText;
        }

        private void btnSplit_Click(object sender, EventArgs e)
        {
            string source = lblFormForm1.Text;

            string[] parts = source.Split(',');

            if (parts.Length > 0) txtPart1.Text = parts[0].Trim();
            if (parts.Length > 1) txtPart2.Text = parts[1].Trim();
            if (parts.Length > 2) txtPart3.Text = parts[2].Trim();
            if (parts.Length > 3) txtPart4.Text = parts[3].Trim();

        }

        private void TrimTextBox(TextBox txt)
        {
            if (txt.Text != null)
            {
                txt.Text = txt.Text.Trim();
            }
        }

        private void btnTrimA_Click(object sender, EventArgs e)
        {
            TrimTextBox(txtPart1);
            TrimTextBox(txtPart2);
            TrimTextBox(txtPart3);
            TrimTextBox(txtPart4);
        }

        private void RemoveAllSpaces(TextBox txt)
        {
            if (txt.Text != null)
            {
                txt.Text = txt.Text.Replace(" ", "");
            }
        }

        private void btnTrimB_Click(object sender, EventArgs e)
        {
            RemoveAllSpaces(txtPart1);
            RemoveAllSpaces(txtPart2);
            RemoveAllSpaces(txtPart3);
            RemoveAllSpaces(txtPart4);
        }
       
        public string ReturnValue { get; set; } = "";

        private void btnMake_Click(object sender, EventArgs e)
        {
            string[] parts =
            {
                txtPart1.Text,
                txtPart2.Text,
                txtPart3.Text,
                txtPart4.Text
            };

            string result = string.Join(".", parts);

            txtReturn.Text = result;
            ReturnValue = result;
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {
            rtbStair.Clear();

            int count = (int)numericUpDown1.Value;

            for (int i = 1; i <= count; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    rtbStair.AppendText(j.ToString());
                }
                rtbStair.AppendText(Environment.NewLine);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            ReturnValue = txtReturn.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
