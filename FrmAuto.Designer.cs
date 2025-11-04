namespace 球杆雕铣机
{
    partial class FrmAuto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.选择加工文件的路径 = new Sunny.UI.UITextBox();
            this.选择文件 = new Sunny.UI.UIButton();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.rdoPleatAuto = new Sunny.UI.UIRadioButton();
            this.rdoPleatManul = new Sunny.UI.UIRadioButton();
            this.uiGroupBox2 = new Sunny.UI.UIGroupBox();
            this.labTime = new Sunny.UI.UILabel();
            this.lblHomedStatus = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiGroupBox3 = new Sunny.UI.UIGroupBox();
            this.btnStop = new Sunny.UI.UIButton();
            this.btnBackHome = new Sunny.UI.UIButton();
            this.btnPause = new Sunny.UI.UIButton();
            this.btnAutoStart = new Sunny.UI.UIButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.num_Dist = new System.Windows.Forms.NumericUpDown();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.uiGroupBox1.SuspendLayout();
            this.uiGroupBox2.SuspendLayout();
            this.uiGroupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_Dist)).BeginInit();
            this.SuspendLayout();
            // 
            // 选择加工文件的路径
            // 
            this.选择加工文件的路径.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.选择加工文件的路径.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.选择加工文件的路径.Location = new System.Drawing.Point(51, 51);
            this.选择加工文件的路径.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.选择加工文件的路径.MinimumSize = new System.Drawing.Size(1, 16);
            this.选择加工文件的路径.Name = "选择加工文件的路径";
            this.选择加工文件的路径.Padding = new System.Windows.Forms.Padding(5);
            this.选择加工文件的路径.ShowText = false;
            this.选择加工文件的路径.Size = new System.Drawing.Size(527, 35);
            this.选择加工文件的路径.TabIndex = 3;
            this.选择加工文件的路径.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.选择加工文件的路径.Watermark = "请选择加工文件的路径";
            // 
            // 选择文件
            // 
            this.选择文件.Cursor = System.Windows.Forms.Cursors.Hand;
            this.选择文件.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.选择文件.Location = new System.Drawing.Point(619, 51);
            this.选择文件.MinimumSize = new System.Drawing.Size(1, 1);
            this.选择文件.Name = "选择文件";
            this.选择文件.Size = new System.Drawing.Size(115, 35);
            this.选择文件.TabIndex = 2;
            this.选择文件.Text = "选择文件";
            this.选择文件.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.选择文件.Click += new System.EventHandler(this.选择文件_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.rdoPleatAuto);
            this.uiGroupBox1.Controls.Add(this.rdoPleatManul);
            this.uiGroupBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.Location = new System.Drawing.Point(51, 120);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.Size = new System.Drawing.Size(173, 182);
            this.uiGroupBox1.TabIndex = 4;
            this.uiGroupBox1.Text = "模式选择";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rdoPleatAuto
            // 
            this.rdoPleatAuto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPleatAuto.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdoPleatAuto.Location = new System.Drawing.Point(39, 87);
            this.rdoPleatAuto.MinimumSize = new System.Drawing.Size(1, 1);
            this.rdoPleatAuto.Name = "rdoPleatAuto";
            this.rdoPleatAuto.Size = new System.Drawing.Size(105, 29);
            this.rdoPleatAuto.TabIndex = 2;
            this.rdoPleatAuto.Text = "自动";
            this.rdoPleatAuto.CheckedChanged += new System.EventHandler(this.RunMode_CheckChanged);
            // 
            // rdoPleatManul
            // 
            this.rdoPleatManul.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPleatManul.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdoPleatManul.Location = new System.Drawing.Point(39, 53);
            this.rdoPleatManul.MinimumSize = new System.Drawing.Size(1, 1);
            this.rdoPleatManul.Name = "rdoPleatManul";
            this.rdoPleatManul.Size = new System.Drawing.Size(105, 29);
            this.rdoPleatManul.TabIndex = 0;
            this.rdoPleatManul.Text = "手动";
            this.rdoPleatManul.CheckedChanged += new System.EventHandler(this.RunMode_CheckChanged);
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Controls.Add(this.labTime);
            this.uiGroupBox2.Controls.Add(this.lblHomedStatus);
            this.uiGroupBox2.Controls.Add(this.uiLabel3);
            this.uiGroupBox2.Controls.Add(this.uiLabel2);
            this.uiGroupBox2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox2.Location = new System.Drawing.Point(281, 120);
            this.uiGroupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox2.Size = new System.Drawing.Size(453, 182);
            this.uiGroupBox2.TabIndex = 5;
            this.uiGroupBox2.Text = "设备状态";
            this.uiGroupBox2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labTime
            // 
            this.labTime.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.labTime.Location = new System.Drawing.Point(124, 93);
            this.labTime.Name = "labTime";
            this.labTime.Size = new System.Drawing.Size(141, 23);
            this.labTime.TabIndex = 3;
            this.labTime.Text = "0.00";
            this.labTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHomedStatus
            // 
            this.lblHomedStatus.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHomedStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lblHomedStatus.Location = new System.Drawing.Point(124, 53);
            this.lblHomedStatus.Name = "lblHomedStatus";
            this.lblHomedStatus.Size = new System.Drawing.Size(304, 23);
            this.lblHomedStatus.TabIndex = 2;
            this.lblHomedStatus.Text = "未回安全位置";
            this.lblHomedStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(24, 93);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(89, 23);
            this.uiLabel3.TabIndex = 1;
            this.uiLabel3.Text = "运行时间：";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(24, 53);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(89, 23);
            this.uiLabel2.TabIndex = 0;
            this.uiLabel2.Text = "设备状态：";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiGroupBox3
            // 
            this.uiGroupBox3.Controls.Add(this.btnStop);
            this.uiGroupBox3.Controls.Add(this.btnBackHome);
            this.uiGroupBox3.Controls.Add(this.btnPause);
            this.uiGroupBox3.Controls.Add(this.btnAutoStart);
            this.uiGroupBox3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox3.Location = new System.Drawing.Point(51, 334);
            this.uiGroupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox3.Name = "uiGroupBox3";
            this.uiGroupBox3.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox3.Size = new System.Drawing.Size(683, 119);
            this.uiGroupBox3.TabIndex = 6;
            this.uiGroupBox3.Text = "自动控制";
            this.uiGroupBox3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnStop
            // 
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStop.Location = new System.Drawing.Point(376, 55);
            this.btnStop.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(100, 35);
            this.btnStop.TabIndex = 8;
            this.btnStop.Text = "停止";
            this.btnStop.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click_1);
            // 
            // btnBackHome
            // 
            this.btnBackHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackHome.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBackHome.Location = new System.Drawing.Point(556, 55);
            this.btnBackHome.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnBackHome.Name = "btnBackHome";
            this.btnBackHome.Size = new System.Drawing.Size(100, 35);
            this.btnBackHome.TabIndex = 2;
            this.btnBackHome.Text = "回安全位置";
            this.btnBackHome.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBackHome.Click += new System.EventHandler(this.btnBackHome_Click);
            // 
            // btnPause
            // 
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPause.Location = new System.Drawing.Point(196, 55);
            this.btnPause.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(100, 35);
            this.btnPause.TabIndex = 1;
            this.btnPause.Text = "暂停";
            this.btnPause.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // btnAutoStart
            // 
            this.btnAutoStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAutoStart.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAutoStart.Location = new System.Drawing.Point(16, 55);
            this.btnAutoStart.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnAutoStart.Name = "btnAutoStart";
            this.btnAutoStart.Size = new System.Drawing.Size(100, 35);
            this.btnAutoStart.TabIndex = 0;
            this.btnAutoStart.Text = "启动";
            this.btnAutoStart.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAutoStart.Click += new System.EventHandler(this.btnAutoStart_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // num_Dist
            // 
            this.num_Dist.Location = new System.Drawing.Point(170, 491);
            this.num_Dist.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.num_Dist.Name = "num_Dist";
            this.num_Dist.Size = new System.Drawing.Size(145, 26);
            this.num_Dist.TabIndex = 20;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(48, 555);
            this.progressBar1.Maximum = 100000;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(683, 46);
            this.progressBar1.TabIndex = 21;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(405, 529);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(119, 23);
            this.uiLabel1.TabIndex = 4;
            this.uiLabel1.Text = "当前运行行数：";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(45, 529);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(119, 23);
            this.uiLabel4.TabIndex = 22;
            this.uiLabel4.Text = "当前运行进度：";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(48, 493);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(119, 23);
            this.uiLabel5.TabIndex = 23;
            this.uiLabel5.Text = "断点继续行数：";
            this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(515, 529);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 24;
            this.label1.Text = "0000000";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(671, 529);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 16);
            this.label2.TabIndex = 25;
            this.label2.Text = "0000000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(602, 529);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 16);
            this.label4.TabIndex = 27;
            this.label4.Text = "总行数:";
            // 
            // FrmAuto
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 663);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.uiLabel5);
            this.Controls.Add(this.uiLabel4);
            this.Controls.Add(this.uiLabel1);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.num_Dist);
            this.Controls.Add(this.uiGroupBox3);
            this.Controls.Add(this.uiGroupBox2);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.选择加工文件的路径);
            this.Controls.Add(this.选择文件);
            this.Name = "FrmAuto";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "自动页面";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmAuto_FormClosing);
            this.Load += new System.EventHandler(this.FrmAuto_Load);
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox2.ResumeLayout(false);
            this.uiGroupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.num_Dist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Sunny.UI.UIButton 选择文件;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UIRadioButton rdoPleatAuto;
        private Sunny.UI.UIRadioButton rdoPleatManul;
        private Sunny.UI.UIGroupBox uiGroupBox2;
        private Sunny.UI.UILabel lblHomedStatus;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UIGroupBox uiGroupBox3;
        private Sunny.UI.UIButton btnBackHome;
        private Sunny.UI.UIButton btnPause;
        private Sunny.UI.UIButton btnAutoStart;
        private Sunny.UI.UILabel labTime;
        private System.Windows.Forms.Timer timer1;
        private Sunny.UI.UIButton btnStop;
        private System.Windows.Forms.NumericUpDown num_Dist;
        private System.Windows.Forms.ProgressBar progressBar1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Sunny.UI.UITextBox 选择加工文件的路径;
        private System.Windows.Forms.Label label4;
    }
}