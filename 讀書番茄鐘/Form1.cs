namespace 讀書番茄鐘
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string time;
        int totalSecond;
        int min = 0;
        int second = 0;
        int allTime = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            time = Microsoft.VisualBasic.Interaction.InputBox("輸入學習時長(不超過半小時)(單位：分鐘)", "設定時間", "25");
            min = totalSecond / 60;
            second = totalSecond % 60;
            lblTotal.Text = null;
            lblMsg.Text = null;
            lblTime.BackColor = SystemColors.Menu;
            lbx.Text = null;
            timer1.Interval = 1000;
            timer1.Enabled = false;
            if (int.Parse(time) > 30) time = "30";
            totalSecond = int.Parse(time) * 60;
            lblTime.Text = $"{time}：00";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            tbx.Enabled = true;
            btnOk.Enabled = true;
            tbx.Text = null;
            lblMsg.Text = null;
            lblMsg.BackColor = SystemColors.Menu;
            timer1.Enabled = false;
            time = Microsoft.VisualBasic.Interaction.InputBox("輸入學習時長(不超過半小時)(單位：分鐘)", "設定時間", "25");
            if (int.Parse(time) > 30) time = "30";
            totalSecond = int.Parse(time) * 60;
            lblTime.Text = $"{time}：00";
            
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            tbx.Text = null;
            tbx.Enabled = true;
            btnOk.Enabled = true;
            timer1.Enabled = false;
            lblMsg.Text = "時間還沒到!繼續!!";
            lblMsg.ForeColor =Color.Red;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            tbx.Text = null;
            btnOk.Enabled = false;
            tbx.Enabled = false;
            timer1.Enabled = true;
            lblMsg.Text = "加油!! 堅持!!!";
            lblMsg.ForeColor = Color.SkyBlue;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            lbx.Items.Add(tbx.Text);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            allTime++;
            if (totalSecond > 0)
            {
                totalSecond--;
                min = totalSecond / 60;
                second = totalSecond % 60;
                lblTime.Text = $"{min:D2}:{second:D2}";
            }
            else
            {
                lblTime.ForeColor = Color.Red;
                timer1.Enabled = false;
                lblMsg.Text = "時間到！休息一下吧！";
                MessageBox.Show("時間到！");
            }
            lblTotal.Text = $"{allTime / 60:D2}：{allTime % 60:D2}";
            if(totalSecond <= 180)
            {
                if (totalSecond % 2 == 0)
                    lblTime.ForeColor = Color.Red;
                else
                    lblTime.ForeColor = Color.Black;

            }
        }
    }
}
