namespace 讀書番茄鐘
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int mTry;
        int rTry;
        string m;
        string r;
        int totalSecond;
        int totalSecondRest;
        int min = 0;
        int second = 0;
        int allTime = 0;
        int get = 1;
        int porgress = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            m = Microsoft.VisualBasic.Interaction.InputBox("輸入學習時長(不超過半小時，輸入零分鐘預設為二十五分鐘)    (單位：分鐘)", "設定時間", "25");
            r = Microsoft.VisualBasic.Interaction.InputBox("輸入休息時長(不超過十五分鐘，輸入零分鐘預設為十分鐘)       (單位：分鐘)", "設定時間", "10");
            min = totalSecond / 60;
            second = totalSecond % 60;
            lblTotal.Text = "00：00";
            label2.Text = "----------";
            lblMsg.Text = "開始吧!";
            lblTime.BackColor = SystemColors.Menu;
            lbx.Text = null;
            timer1.Interval = 1000;
            timer1.Enabled = false;
            btnPause.Enabled = false;
            if (int.TryParse(m, out mTry) && mTry > 0)
            {
                if (int.Parse(m) > 30) m = "30";
            }
            else m = "25";
            if (int.TryParse(r, out rTry) && rTry > 0)
            {
                if (int.Parse(r) > 15) r = "15";
            }
            else r = "10";
            totalSecond = int.Parse(m) * 60;
            porgress = int.Parse(m) * 60;
            totalSecondRest = int.Parse(r) * 60;
            lblTime.Text = $"{int.Parse(m):D2}：00";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            tbx.Enabled = true;
            btnOk.Enabled = true;
            btnPause.Enabled = false;
            btnStart.Enabled = true;
            tbx.Text = null;
            label2.Text = "----------";
            lblMsg.Text = "開始吧!";
            lblTime.ForeColor = Color.Black;
            lblMsg.ForeColor = Color.Black;
            timer1.Enabled = false;
            m = Microsoft.VisualBasic.Interaction.InputBox("輸入學習時長(不超過半小時)(單位：分鐘)", "設定時間", "25");
            r = Microsoft.VisualBasic.Interaction.InputBox("輸入休息時長(不超過十五分鐘)(單位：分鐘)", "設定時間", "10");
            if (int.TryParse(m, out mTry) && mTry > 0)
            {
                if (int.Parse(m) > 30) m = "30";
            }
            else m = "25";
            if (int.TryParse(r, out rTry) && rTry > 0)
            {
                if (int.Parse(r) > 15) r = "15";
            }
            else r = "10";
            totalSecond = int.Parse(m) * 60;
            porgress = int.Parse(m) * 60;
            totalSecondRest = int.Parse(r) * 60;
            lblTime.Text = $"{int.Parse(m):D2}：00";

        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            tbx.Text = null;
            tbx.Enabled = true;
            btnOk.Enabled = true;
            timer1.Enabled = false;
            lblMsg.Text = "時間還沒到!繼續!!";
            lblMsg.ForeColor = Color.Red;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            tbx.Text = null;//清空裡面的文字，因為在讀書時不想讓使用者分心
            btnPause.Enabled = true;//開始後才能有暫停的功能
            btnOk.Enabled = false;//在讀書時把無關的按鍵功能關掉
            tbx.Enabled = false;//在讀書時把無關的按鍵功能關掉
            timer1.Enabled = true;//因為暫停時要把倒數計時的功能暫停，但這裡要重新開啟
            lblMsg.Text = "加油!! 堅持!!!";//其他按鍵會把提示自改變這裡要改回來
            lblMsg.ForeColor = Color.SkyBlue;//改變字體顏色
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (lbx.Items.Contains(tbx.Text) == false && tbx.Text != null && tbx.Text != "")
            {
                lbx.Items.Add(tbx.Text);
            }
            tbx.Clear();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (totalSecond > 0)//totalSecond是使用者輸入讀書時間後轉成秒數，如果大於0代表現在是讀書時間
            {
                allTime++;//計算讀書讀多久
                totalSecond--;//總秒數每秒減一
                min = totalSecond / 60;//讀書時間幾分鐘
                second = totalSecond % 60;//讀書時間幾秒鐘
                lblTime.Text = $"{min:D2}:{second:D2}";//轉成時間的格式
                label2.Text = new string('-', totalSecond * 10 / porgress) + new string(' ', 10 - totalSecond * 10 / porgress);//進度條，porgress是全部的固定總秒數 totalSecond除以porgress算出比例換成10個
                if (totalSecond <= 180)//小於三分鐘計時器閃爍
                {
                    if (totalSecond % 2 == 0)//一秒閃一下
                        lblTime.ForeColor = Color.Red;
                    else
                        lblTime.ForeColor = Color.Black;

                }
                if (totalSecond == 0)//上面totalSecond--剛好到0執行這裡發出聲音
                {
                    System.Media.SystemSounds.Beep.Play();
                }
            }
            else//讀書時間到了
            {
                
                btnPause.Enabled = false;//休息時間不用暫停
                btnStart.Enabled = false;//休息時間不用開始
                totalSecondRest--;//總休息時間，每秒減一
                lblTime.ForeColor = Color.Red;
                lblMsg.Text = $"時間到！休息{int.Parse(r):D2}分鐘吧！考試進步{get}分";//提示字
                if (totalSecondRest > 0)//休息時間還沒到
                {
                    porgress = int.Parse(r) * 60;//固定的總休息時間
                    label2.Text = new string('-', totalSecondRest * 10 / porgress) + new string(' ', 10 - totalSecondRest * 10 / porgress);//進度條，porgress是全部的固定總秒數 totalSecondRest除以porgress算出比例換成10個
                    btnOk.Enabled = true;//讀書時間結束時原本還鎖著，這裡打開
                    tbx.Enabled = true;//讀書時間結束時原本還鎖著，這裡打開
                    min = totalSecondRest / 60;//休息時間幾分鐘
                    second = totalSecondRest % 60;//休息時間幾秒鐘
                    lblTime.Text = $"{min:D2}:{second:D2}";//轉成時間的格式
                    lblTime.ForeColor = Color.Green;
                }
                else//休息時間到
                {
                    if (totalSecondRest == 0)//時間到發出聲音
                    {
                        System.Media.SystemSounds.Beep.Play();
                    }
                    porgress = int.Parse(m) * 60;//接下來是讀書時間，換讀書時間的總秒數
                    label2.Text = "----------";//重置進度條
                    get++;//讀完一輪加一 給使用者紀錄讀幾輪
                    btnPause.Enabled = false;//還沒開始讀不用暫停
                    btnStart.Enabled = true;//讀書時間功能打開
                    lblTime.ForeColor = Color.Black;//重置自體顏色
                    totalSecond = int.Parse(m) * 60;//先前把總秒數減完了，使用者要再使用就重置總秒數
                    totalSecondRest = int.Parse(r) * 60;//先前把總秒數減完了，使用者要再使用就重置總秒數
                    min = totalSecond / 60;//讀書時間幾分鐘
                    second = totalSecond % 60;//讀書時間幾秒鐘
                    lblTime.Text = $"{min:D2}:{second:D2}";//轉成時間的格式
                    timer1.Enabled = false;//計時功能先關閉等使用者按開始
                    lblMsg.Text = "繼續讀?";
                }
            }
            lblTotal.Text = $"{allTime / 60:D2}：{allTime % 60:D2}";//使用者總讀書時數
        }
        private void lbx_DoubleClick(object sender, EventArgs e)
        {
            if(lbx.SelectedIndex != -1 ) lbx.Items.RemoveAt(lbx.SelectedIndex);
        }
    }
}
