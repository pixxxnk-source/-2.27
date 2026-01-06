using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 課題2._27
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = lblTime.Bounds;
            //グラデーション
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.LightBlue,
                Color.Blue,
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = Message_manage.Title1;

            ofd.Filter = "すべてのファイル|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = ofd.FileName;
            }

        }

        private void btnShowContent_Click(object sender, EventArgs e)
        {
            try
            {
                string path = txtFilePath.Text;

                if (!File.Exists(path))
                {
                    MessageBox.Show(
                        Message_manage.Msg2,   
                        Message_manage.Title4, 
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                string text = File.ReadAllText(path);
                label1.Text = text;
            }
            catch
            {
                MessageBox.Show(
                    Message_manage.Msg2,
                    Message_manage.Title4,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnPushToForm2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                Message_manage.Msg1,      
                Message_manage.Title3,    
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.OK)
            {
                return;
            }

            Form2 f2 = new Form2();

            // Form① → Form②
            f2.ReceiveText = label1.Text;

            if (f2.ShowDialog() == DialogResult.OK)
            {
                // Form② → Form①
                lblReturnValue.Text = f2.ReturnValue;
            }
        }

        private void btnYellow_Click(object sender, EventArgs e)
        {
            lblReturnValue.BackColor = Color.Yellow;
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            lblReturnValue.BackColor = Color.Green;
        }

        private void btnBlue_Click(object sender, EventArgs e)
        {
            lblReturnValue.BackColor = Color.Blue;
        }

        private void btnUpdateFile_Click(object sender, EventArgs e)
        {
            try
            {
                string path = txtFilePath.Text;

                if (!File.Exists(path))
                {
                    MessageBox.Show(
                        Message_manage.Msg2,    
                        Message_manage.Title4, 
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                string newText = lblReturnValue.Text;

                File.WriteAllText(path, newText);

                MessageBox.Show(
                    Message_manage.Msg3,    
                    Message_manage.Title2,  
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch
            {
                MessageBox.Show(
                    Message_manage.Msg2,    
                    Message_manage.Title4,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnPushToForm3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                Message_manage.Msg1,      
                Message_manage.Title3,    
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.OK)
            {
                return;
            }

            Form3 f3 = new Form3();
            f3.ShowDialog();
        }
    }
}

