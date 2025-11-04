namespace 球杆雕铣机
{
    partial class FrmMainTwo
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
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiLabel6 = new Sunny.UI.UILabel();
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.txtUStateMachine = new System.Windows.Forms.TextBox();
            this.txtECatStateMachine = new System.Windows.Forms.TextBox();
            this.txtZStateMachine = new System.Windows.Forms.TextBox();
            this.RichTextState = new Sunny.UI.UIRichTextBox();
            this.txtYStateMachine = new System.Windows.Forms.TextBox();
            this.UStateReset = new Sunny.UI.UIButton();
            this.txtXStateMachine = new System.Windows.Forms.TextBox();
            this.ZStateReset = new Sunny.UI.UIButton();
            this.YStateReset = new Sunny.UI.UIButton();
            this.XStateReset = new Sunny.UI.UIButton();
            this.btnECatSoftRe = new Sunny.UI.UIButton();
            this.btnECatHardware = new Sunny.UI.UIButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(18, 72);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(79, 23);
            this.uiLabel2.TabIndex = 2;
            this.uiLabel2.Text = "X轴状态";
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(18, 104);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(79, 23);
            this.uiLabel3.TabIndex = 4;
            this.uiLabel3.Text = "Y轴状态";
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(18, 136);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(79, 23);
            this.uiLabel4.TabIndex = 6;
            this.uiLabel4.Text = "Z轴状态";
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel5.Location = new System.Drawing.Point(18, 168);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(79, 23);
            this.uiLabel5.TabIndex = 8;
            this.uiLabel5.Text = "U轴状态";
            // 
            // uiLabel6
            // 
            this.uiLabel6.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel6.Location = new System.Drawing.Point(18, 40);
            this.uiLabel6.Name = "uiLabel6";
            this.uiLabel6.Size = new System.Drawing.Size(79, 23);
            this.uiLabel6.TabIndex = 10;
            this.uiLabel6.Text = "总线状态";
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.txtUStateMachine);
            this.uiGroupBox1.Controls.Add(this.txtECatStateMachine);
            this.uiGroupBox1.Controls.Add(this.txtZStateMachine);
            this.uiGroupBox1.Controls.Add(this.RichTextState);
            this.uiGroupBox1.Controls.Add(this.txtYStateMachine);
            this.uiGroupBox1.Controls.Add(this.UStateReset);
            this.uiGroupBox1.Controls.Add(this.txtXStateMachine);
            this.uiGroupBox1.Controls.Add(this.ZStateReset);
            this.uiGroupBox1.Controls.Add(this.YStateReset);
            this.uiGroupBox1.Controls.Add(this.XStateReset);
            this.uiGroupBox1.Controls.Add(this.btnECatSoftRe);
            this.uiGroupBox1.Controls.Add(this.btnECatHardware);
            this.uiGroupBox1.Controls.Add(this.uiLabel6);
            this.uiGroupBox1.Controls.Add(this.uiLabel2);
            this.uiGroupBox1.Controls.Add(this.uiLabel5);
            this.uiGroupBox1.Controls.Add(this.uiLabel3);
            this.uiGroupBox1.Controls.Add(this.uiLabel4);
            this.uiGroupBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.Location = new System.Drawing.Point(19, 47);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.Size = new System.Drawing.Size(753, 307);
            this.uiGroupBox1.TabIndex = 11;
            this.uiGroupBox1.Text = "设备状态显示";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUStateMachine
            // 
            this.txtUStateMachine.Location = new System.Drawing.Point(98, 166);
            this.txtUStateMachine.Name = "txtUStateMachine";
            this.txtUStateMachine.ReadOnly = true;
            this.txtUStateMachine.Size = new System.Drawing.Size(265, 26);
            this.txtUStateMachine.TabIndex = 15;
            // 
            // txtECatStateMachine
            // 
            this.txtECatStateMachine.Location = new System.Drawing.Point(98, 35);
            this.txtECatStateMachine.Name = "txtECatStateMachine";
            this.txtECatStateMachine.ReadOnly = true;
            this.txtECatStateMachine.Size = new System.Drawing.Size(265, 26);
            this.txtECatStateMachine.TabIndex = 12;
            // 
            // txtZStateMachine
            // 
            this.txtZStateMachine.Location = new System.Drawing.Point(98, 134);
            this.txtZStateMachine.Name = "txtZStateMachine";
            this.txtZStateMachine.ReadOnly = true;
            this.txtZStateMachine.Size = new System.Drawing.Size(265, 26);
            this.txtZStateMachine.TabIndex = 14;
            // 
            // RichTextState
            // 
            this.RichTextState.FillColor = System.Drawing.Color.White;
            this.RichTextState.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RichTextState.Location = new System.Drawing.Point(22, 204);
            this.RichTextState.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RichTextState.MinimumSize = new System.Drawing.Size(1, 1);
            this.RichTextState.Name = "RichTextState";
            this.RichTextState.Padding = new System.Windows.Forms.Padding(2);
            this.RichTextState.ShowText = false;
            this.RichTextState.Size = new System.Drawing.Size(713, 98);
            this.RichTextState.TabIndex = 17;
            this.RichTextState.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtYStateMachine
            // 
            this.txtYStateMachine.Location = new System.Drawing.Point(98, 102);
            this.txtYStateMachine.Name = "txtYStateMachine";
            this.txtYStateMachine.ReadOnly = true;
            this.txtYStateMachine.Size = new System.Drawing.Size(265, 26);
            this.txtYStateMachine.TabIndex = 13;
            // 
            // UStateReset
            // 
            this.UStateReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UStateReset.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.UStateReset.Location = new System.Drawing.Point(381, 165);
            this.UStateReset.MinimumSize = new System.Drawing.Size(1, 1);
            this.UStateReset.Name = "UStateReset";
            this.UStateReset.Size = new System.Drawing.Size(107, 29);
            this.UStateReset.TabIndex = 16;
            this.UStateReset.Text = "U轴复位";
            this.UStateReset.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.UStateReset.Click += new System.EventHandler(this.UStateReset_Click);
            // 
            // txtXStateMachine
            // 
            this.txtXStateMachine.Location = new System.Drawing.Point(98, 70);
            this.txtXStateMachine.Name = "txtXStateMachine";
            this.txtXStateMachine.ReadOnly = true;
            this.txtXStateMachine.Size = new System.Drawing.Size(265, 26);
            this.txtXStateMachine.TabIndex = 12;
            // 
            // ZStateReset
            // 
            this.ZStateReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ZStateReset.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ZStateReset.Location = new System.Drawing.Point(381, 133);
            this.ZStateReset.MinimumSize = new System.Drawing.Size(1, 1);
            this.ZStateReset.Name = "ZStateReset";
            this.ZStateReset.Size = new System.Drawing.Size(107, 29);
            this.ZStateReset.TabIndex = 15;
            this.ZStateReset.Text = "Z轴复位";
            this.ZStateReset.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ZStateReset.Click += new System.EventHandler(this.ZStateReset_Click);
            // 
            // YStateReset
            // 
            this.YStateReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.YStateReset.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YStateReset.Location = new System.Drawing.Point(381, 101);
            this.YStateReset.MinimumSize = new System.Drawing.Size(1, 1);
            this.YStateReset.Name = "YStateReset";
            this.YStateReset.Size = new System.Drawing.Size(107, 29);
            this.YStateReset.TabIndex = 14;
            this.YStateReset.Text = "Y轴复位";
            this.YStateReset.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YStateReset.Click += new System.EventHandler(this.YStateReset_Click);
            // 
            // XStateReset
            // 
            this.XStateReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.XStateReset.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XStateReset.Location = new System.Drawing.Point(381, 69);
            this.XStateReset.MinimumSize = new System.Drawing.Size(1, 1);
            this.XStateReset.Name = "XStateReset";
            this.XStateReset.Size = new System.Drawing.Size(107, 29);
            this.XStateReset.TabIndex = 13;
            this.XStateReset.Text = "X轴复位";
            this.XStateReset.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XStateReset.Click += new System.EventHandler(this.XStateReset_Click);
            // 
            // btnECatSoftRe
            // 
            this.btnECatSoftRe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnECatSoftRe.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnECatSoftRe.Location = new System.Drawing.Point(494, 37);
            this.btnECatSoftRe.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnECatSoftRe.Name = "btnECatSoftRe";
            this.btnECatSoftRe.Size = new System.Drawing.Size(107, 29);
            this.btnECatSoftRe.TabIndex = 12;
            this.btnECatSoftRe.Text = "软件复位";
            this.btnECatSoftRe.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnECatSoftRe.Click += new System.EventHandler(this.btnECatSoftRe_Click);
            // 
            // btnECatHardware
            // 
            this.btnECatHardware.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnECatHardware.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnECatHardware.Location = new System.Drawing.Point(381, 37);
            this.btnECatHardware.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnECatHardware.Name = "btnECatHardware";
            this.btnECatHardware.Size = new System.Drawing.Size(107, 29);
            this.btnECatHardware.TabIndex = 11;
            this.btnECatHardware.Text = "硬件复位";
            this.btnECatHardware.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnECatHardware.Click += new System.EventHandler(this.btnECatHardware_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FrmMainTwo
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 663);
            this.Controls.Add(this.uiGroupBox1);
            this.Name = "FrmMainTwo";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "主界面";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMainTwo_FormClosing);
            this.Load += new System.EventHandler(this.FrmMainTwo_Load);
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UIRichTextBox RichTextState;
        private Sunny.UI.UIButton UStateReset;
        private Sunny.UI.UIButton ZStateReset;
        private Sunny.UI.UIButton YStateReset;
        private Sunny.UI.UIButton XStateReset;
        private Sunny.UI.UIButton btnECatSoftRe;
        private Sunny.UI.UIButton btnECatHardware;
        private System.Windows.Forms.TextBox txtECatStateMachine;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txtXStateMachine;
        private System.Windows.Forms.TextBox txtYStateMachine;
        private System.Windows.Forms.TextBox txtZStateMachine;
        private System.Windows.Forms.TextBox txtUStateMachine;
    }
}