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
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.BackColor = SystemColors.Menu;
            lblTime.Font = new Font("Microsoft JhengHei UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblTime.ImageAlign = ContentAlignment.MiddleRight;
            lblTime.Location = new Point(336, 50);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(192, 64);
            lblTime.TabIndex = 0;
            lblTime.Text = "25：00";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(311, 151);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 29);
            btnStart.TabIndex = 1;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(401, 151);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 29);
            btnPause.TabIndex = 2;
            btnPause.Text = "暫停";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(494, 151);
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
            lbx.Location = new Point(12, 36);
            lbx.Name = "lbx";
            lbx.Size = new Size(198, 144);
            lbx.TabIndex = 4;
            // 
            // tbx
            // 
            tbx.Location = new Point(12, 189);
            tbx.Name = "tbx";
            tbx.Size = new Size(279, 28);
            tbx.TabIndex = 5;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(216, 151);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 29);
            btnOk.TabIndex = 1;
            btnOk.Text = "確定";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(332, 197);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(121, 20);
            lbl1.TabIndex = 6;
            lbl1.Text = "今日讀書時數：";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(459, 197);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(54, 20);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "label3";
            // 
            // lblMsg
            // 
            lblMsg.AutoSize = true;
            lblMsg.Font = new Font("Microsoft JhengHei UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblMsg.Location = new Point(332, 113);
            lblMsg.Name = "lblMsg";
            lblMsg.Size = new Size(201, 26);
            lblMsg.TabIndex = 8;
            lblMsg.Text = "時間到，休息一下！";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 9;
            label1.Text = "學習重點";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(581, 259);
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
    }
}
