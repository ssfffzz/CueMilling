namespace 球杆雕铣机
{
    partial class FrmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelBtn = new Sunny.UI.UIPanel();
            this.btnRetry = new Sunny.UI.UIButton();
            this.ComSuccess = new System.Windows.Forms.TextBox();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.btnEditUser = new System.Windows.Forms.Button();
            this.btnFrmAlm = new System.Windows.Forms.Button();
            this.btnFrmIo = new System.Windows.Forms.Button();
            this.btnOperation = new System.Windows.Forms.Button();
            this.btnParamas = new System.Windows.Forms.Button();
            this.btnFrmAuto = new System.Windows.Forms.Button();
            this.btnFrmMain = new System.Windows.Forms.Button();
            this.panelForm = new Sunny.UI.UIPanel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelBtn.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panelBtn
            // 
            this.panelBtn.Controls.Add(this.btnRetry);
            this.panelBtn.Controls.Add(this.ComSuccess);
            this.panelBtn.Controls.Add(this.uiLabel1);
            this.panelBtn.Controls.Add(this.btnEditUser);
            this.panelBtn.Controls.Add(this.btnFrmAlm);
            this.panelBtn.Controls.Add(this.btnFrmIo);
            this.panelBtn.Controls.Add(this.btnOperation);
            this.panelBtn.Controls.Add(this.btnParamas);
            this.panelBtn.Controls.Add(this.btnFrmAuto);
            this.panelBtn.Controls.Add(this.btnFrmMain);
            this.panelBtn.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelBtn.Location = new System.Drawing.Point(14, 51);
            this.panelBtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.panelBtn.Name = "panelBtn";
            this.panelBtn.Size = new System.Drawing.Size(196, 663);
            this.panelBtn.TabIndex = 4;
            this.panelBtn.Text = null;
            this.panelBtn.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRetry
            // 
            this.btnRetry.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetry.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRetry.Location = new System.Drawing.Point(86, 625);
            this.btnRetry.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(100, 35);
            this.btnRetry.TabIndex = 17;
            this.btnRetry.Text = "重试";
            this.btnRetry.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // ComSuccess
            // 
            this.ComSuccess.Location = new System.Drawing.Point(86, 589);
            this.ComSuccess.Name = "ComSuccess";
            this.ComSuccess.ReadOnly = true;
            this.ComSuccess.Size = new System.Drawing.Size(100, 26);
            this.ComSuccess.TabIndex = 16;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiLabel1.Location = new System.Drawing.Point(3, 589);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(82, 26);
            this.uiLabel1.TabIndex = 15;
            this.uiLabel1.Text = "主轴通讯";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEditUser
            // 
            this.btnEditUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.btnEditUser.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnEditUser.ForeColor = System.Drawing.Color.White;
            this.btnEditUser.Image = ((System.Drawing.Image)(resources.GetObject("btnEditUser.Image")));
            this.btnEditUser.Location = new System.Drawing.Point(26, 489);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(151, 57);
            this.btnEditUser.TabIndex = 14;
            this.btnEditUser.Text = "用户设置";
            this.btnEditUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEditUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEditUser.UseVisualStyleBackColor = false;
            this.btnEditUser.Visible = false;
            this.btnEditUser.Click += new System.EventHandler(this.btnEditUser_Click);
            // 
            // btnFrmAlm
            // 
            this.btnFrmAlm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.btnFrmAlm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFrmAlm.ForeColor = System.Drawing.Color.White;
            this.btnFrmAlm.Image = ((System.Drawing.Image)(resources.GetObject("btnFrmAlm.Image")));
            this.btnFrmAlm.Location = new System.Drawing.Point(26, 412);
            this.btnFrmAlm.Name = "btnFrmAlm";
            this.btnFrmAlm.Size = new System.Drawing.Size(151, 57);
            this.btnFrmAlm.TabIndex = 13;
            this.btnFrmAlm.Text = "报警记录";
            this.btnFrmAlm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFrmAlm.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFrmAlm.UseVisualStyleBackColor = false;
            this.btnFrmAlm.Click += new System.EventHandler(this.btnFrmAlm_Click);
            // 
            // btnFrmIo
            // 
            this.btnFrmIo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.btnFrmIo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFrmIo.ForeColor = System.Drawing.Color.White;
            this.btnFrmIo.Image = ((System.Drawing.Image)(resources.GetObject("btnFrmIo.Image")));
            this.btnFrmIo.Location = new System.Drawing.Point(26, 335);
            this.btnFrmIo.Name = "btnFrmIo";
            this.btnFrmIo.Size = new System.Drawing.Size(151, 57);
            this.btnFrmIo.TabIndex = 12;
            this.btnFrmIo.Text = "IO监控";
            this.btnFrmIo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFrmIo.UseVisualStyleBackColor = false;
            this.btnFrmIo.Click += new System.EventHandler(this.btnFrmIo_Click);
            // 
            // btnOperation
            // 
            this.btnOperation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.btnOperation.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOperation.ForeColor = System.Drawing.Color.White;
            this.btnOperation.Image = ((System.Drawing.Image)(resources.GetObject("btnOperation.Image")));
            this.btnOperation.Location = new System.Drawing.Point(26, 181);
            this.btnOperation.Name = "btnOperation";
            this.btnOperation.Size = new System.Drawing.Size(151, 57);
            this.btnOperation.TabIndex = 11;
            this.btnOperation.Text = "手动页面";
            this.btnOperation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOperation.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOperation.UseVisualStyleBackColor = false;
            this.btnOperation.Click += new System.EventHandler(this.btnOperation_Click);
            // 
            // btnParamas
            // 
            this.btnParamas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.btnParamas.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnParamas.ForeColor = System.Drawing.Color.White;
            this.btnParamas.Image = ((System.Drawing.Image)(resources.GetObject("btnParamas.Image")));
            this.btnParamas.Location = new System.Drawing.Point(26, 258);
            this.btnParamas.Name = "btnParamas";
            this.btnParamas.Size = new System.Drawing.Size(151, 57);
            this.btnParamas.TabIndex = 10;
            this.btnParamas.Text = "参数设置";
            this.btnParamas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnParamas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnParamas.UseVisualStyleBackColor = false;
            this.btnParamas.Click += new System.EventHandler(this.btnParamas_Click);
            // 
            // btnFrmAuto
            // 
            this.btnFrmAuto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.btnFrmAuto.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFrmAuto.ForeColor = System.Drawing.Color.White;
            this.btnFrmAuto.Image = ((System.Drawing.Image)(resources.GetObject("btnFrmAuto.Image")));
            this.btnFrmAuto.Location = new System.Drawing.Point(26, 104);
            this.btnFrmAuto.Name = "btnFrmAuto";
            this.btnFrmAuto.Size = new System.Drawing.Size(151, 57);
            this.btnFrmAuto.TabIndex = 9;
            this.btnFrmAuto.Text = "自动页面";
            this.btnFrmAuto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFrmAuto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFrmAuto.UseVisualStyleBackColor = false;
            this.btnFrmAuto.Click += new System.EventHandler(this.btnFrmAuto_Click);
            // 
            // btnFrmMain
            // 
            this.btnFrmMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.btnFrmMain.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFrmMain.ForeColor = System.Drawing.Color.White;
            this.btnFrmMain.Image = ((System.Drawing.Image)(resources.GetObject("btnFrmMain.Image")));
            this.btnFrmMain.Location = new System.Drawing.Point(26, 27);
            this.btnFrmMain.Name = "btnFrmMain";
            this.btnFrmMain.Size = new System.Drawing.Size(151, 57);
            this.btnFrmMain.TabIndex = 8;
            this.btnFrmMain.Text = "主界面";
            this.btnFrmMain.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFrmMain.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFrmMain.UseVisualStyleBackColor = false;
            this.btnFrmMain.Click += new System.EventHandler(this.btnFrmMain_Click);
            // 
            // panelForm
            // 
            this.panelForm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelForm.Location = new System.Drawing.Point(218, 51);
            this.panelForm.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelForm.MinimumSize = new System.Drawing.Size(1, 1);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(800, 663);
            this.panelForm.TabIndex = 5;
            this.panelForm.Text = null;
            this.panelForm.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // statusStrip1
            // 
            this.statusStrip1.AutoSize = false;
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 730);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1024, 38);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.statusStrip1_ItemClicked);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.White;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(84, 33);
            this.toolStripStatusLabel1.Text = "指令位置：";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripStatusLabel2.ForeColor = System.Drawing.Color.White;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(316, 33);
            this.toolStripStatusLabel2.Text = "X：000.00 Y：000.00 Z：000.00 U：000.00";
            // 
            // FrmMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelBtn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMain";
            this.Text = "主界面";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
            this.Load += new System.EventHandler(this.主界面_Load);
            this.panelBtn.ResumeLayout(false);
            this.panelBtn.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private Sunny.UI.UIPanel panelBtn;
        private System.Windows.Forms.Button btnFrmMain;
        private System.Windows.Forms.Button btnParamas;
        private System.Windows.Forms.Button btnFrmAuto;
        private System.Windows.Forms.Button btnOperation;
        private System.Windows.Forms.Button btnFrmAlm;
        private System.Windows.Forms.Button btnFrmIo;
        private System.Windows.Forms.Button btnEditUser;
        private Sunny.UI.UIPanel panelForm;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private System.Windows.Forms.TextBox ComSuccess;
        private Sunny.UI.UIButton btnRetry;
    }
}

