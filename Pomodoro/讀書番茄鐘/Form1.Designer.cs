namespace 讀書番茄鐘
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTime = new Label();
            btnStart = new Button();
            btnPause = new Button();
            btnReset = new Button();
            lbx = new ListBox();
            tbx = new TextBox();
            btnOk = new Button();
            lbl1 = new Label();
            lblTotal = new Label();
            lblMsg = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.AutoEllipsis = true;
            lblTime.BackColor = SystemColors.Menu;
            lblTime.Font = new Font("Microsoft JhengHei UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblTime.ImageAlign = ContentAlignment.MiddleRight;
            lblTime.Location = new Point(153, 9);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(233, 69);
            lblTime.TabIndex = 0;
            lblTime.Text = "25：00";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(149, 170);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 29);
            btnStart.TabIndex = 1;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(230, 170);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 29);
            btnPause.TabIndex = 2;
            btnPause.Text = "暫停";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(311, 170);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 29);
            btnReset.TabIndex = 3;
            btnReset.Text = "重設";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lbx
            // 
            lbx.FormattingEnabled = true;
            lbx.Location = new Point(219, 240);
            lbx.Name = "lbx";
            lbx.Size = new Size(198, 129);
            lbx.TabIndex = 4;
            lbx.DoubleClick += lbx_DoubleClick;
            // 
            // tbx
            // 
            tbx.Location = new Point(121, 375);
            tbx.Name = "tbx";
            tbx.Size = new Size(296, 33);
            tbx.TabIndex = 5;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(121, 340);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(92, 29);
            btnOk.TabIndex = 1;
            btnOk.Text = "確定";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(149, 202);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(152, 25);
            lbl1.TabIndex = 6;
            lbl1.Text = "今日讀書時數：";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(317, 202);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(69, 25);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "label3";
            // 
            // lblMsg
            // 
            lblMsg.Font = new Font("Microsoft JhengHei UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblMsg.Location = new Point(18, 128);
            lblMsg.Name = "lblMsg";
            lblMsg.Size = new Size(511, 35);
            lblMsg.TabIndex = 8;
            lblMsg.Text = "時間到，休息一下！";
            lblMsg.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(121, 240);
            label1.Name = "label1";
            label1.Size = new Size(92, 25);
            label1.TabIndex = 9;
            label1.Text = "學習重點";
            // 
            // label2
            // 
            label2.Font = new Font("Microsoft JhengHei UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label2.ForeColor = Color.MediumSpringGreen;
            label2.Location = new Point(102, 78);
            label2.Name = "label2";
            label2.Size = new Size(332, 45);
            label2.TabIndex = 10;
            label2.Text = "lbl2";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(535, 429);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblMsg);
            Controls.Add(lblTotal);
            Controls.Add(lbl1);
            Controls.Add(tbx);
            Controls.Add(lbx);
            Controls.Add(btnReset);
            Controls.Add(btnPause);
            Controls.Add(btnOk);
            Controls.Add(btnStart);
            Controls.Add(lblTime);
            Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "讀書番茄鐘";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTime;
        private Button btnStart;
        private Button btnPause;
        private Button btnReset;
        private ListBox lbx;
        private TextBox tbx;
        private Button btnOk;
        private Label lbl1;
        private Label lblTotal;
        private Label lblMsg;
        private System.Windows.Forms.Timer timer1;
        private Label label1;
        private Label label2;
    }
}
