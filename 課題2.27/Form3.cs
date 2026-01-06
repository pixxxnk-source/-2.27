using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 課題2._27
{
    public partial class Form3 : Form
    {
        private string[] days =
        {
            "", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"
        };

        private string[] months =
        {
            "", "Jan.", "Feb.", "Mar.", "Apr.", "May", "Jun.",
            "Jul.", "Aug.", "Sep.", "Oct.", "Nov.", "Dec."
        };

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // ラジオ初期
            rdoDays.Checked = true;
            rdoZoom.Checked = true;

            // ラベル初期
            lblDaysResult.Text = "Days";
            lblValueType.Text = "Days";

            // チェックボックス初期
            chkRadio.Checked = false;
            chkCombo.Checked = false;
            chkLabel.Checked = false;

            // ボタン無効
            btnCheck.Enabled = false;

            // 曜日ラジオボタン
            rdoMon.Text = days[1];
            rdoTue.Text = days[2];
            rdoWed.Text = days[3];
            rdoThu.Text = days[4];
            rdoFri.Text = days[5];
            rdoSat.Text = days[6];
            rdoSun.Text = days[7];

            //コンボボックス初期（Days）
            SetComboItems(days);

            // 画像
            pnlImage.BackgroundImage = Image.FromFile("IMG_6685.jpg");
            pnlImage.BackgroundImageLayout = ImageLayout.Zoom;
        }

        private void SetComboItems(string[] source)
        {
            cmbValue.Items.Clear();

            for (int i = 1; i < source.Length; i++)
            {
                cmbValue.Items.Add(source[i]);
            }

            cmbValue.SelectedIndex = -1;
        }

        private void rdoWeekDays_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdo = sender as RadioButton;
            if (rdo == null || !rdo.Checked) return;

            lblDaysResult.Text = rdo.Text;
        }

        private void rdoDaysYears_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdo = sender as RadioButton;
            if (rdo == null || !rdo.Checked) return;

            if (rdo == rdoDays)
            {
                lblValueType.Text = "Days";
                SetComboItems(days);
            }
            else
            {
                lblValueType.Text = "Years";
                SetComboItems(months);
            }
        }

        private void cmbValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbValue.SelectedItem == null) return;

            lblValueType.Text = cmbValue.SelectedItem.ToString();
        }

        private void chkControl_CheckedChanged(object sender, EventArgs e)
        {
            bool radioEnabled = chkRadio.Checked;

            rdoMon.Enabled = radioEnabled;
            rdoTue.Enabled = radioEnabled;
            rdoWed.Enabled = radioEnabled;
            rdoThu.Enabled = radioEnabled;
            rdoFri.Enabled = radioEnabled;
            rdoSat.Enabled = radioEnabled;
            rdoSun.Enabled = radioEnabled;
            rdoDays.Enabled = radioEnabled;
            rdoYears.Enabled = radioEnabled;

            cmbValue.Enabled = chkCombo.Checked;
            lblValueType.Enabled = chkLabel.Checked;

            btnCheck.Enabled =
                chkRadio.Checked &&
                chkCombo.Checked &&
                chkLabel.Checked;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                Message_manage.Msg4,
                Message_manage.Title3
            );
        }

        private void btnCheck_MouseEnter(object sender, EventArgs e)
        {
            btnCheck.BackColor = Color.Black;
            btnCheck.ForeColor = Color.Yellow;
            this.Cursor = Cursors.Hand;
        }

        private void btnCheck_MouseLeave(object sender, EventArgs e)
        {
            btnCheck.BackColor = Color.Yellow;
            btnCheck.ForeColor = Color.Black;
            this.Cursor = Cursors.Default;
        }

        private void rdoImageLayout_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdo = sender as RadioButton;
            if (rdo == null || !rdo.Checked) return;

            if (rdo == rdoZoom)
                pnlImage.BackgroundImageLayout = ImageLayout.Zoom;
            else if (rdo == rdoStretch)
                pnlImage.BackgroundImageLayout = ImageLayout.Stretch;
            else if (rdo == rdoCenter)
                pnlImage.BackgroundImageLayout = ImageLayout.Center;
        }
    }
}

