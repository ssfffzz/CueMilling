namespace 球杆雕铣机
{
    partial class FrmHandWheel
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
            this.btnParBackPage = new Sunny.UI.UIButton();
            this.uiGroupBox2 = new Sunny.UI.UIGroupBox();
            this.btnUHomePosition = new Sunny.UI.UIButton();
            this.btnZHomePosition = new Sunny.UI.UIButton();
            this.btnYHomePosition = new Sunny.UI.UIButton();
            this.btnXHomePosition = new Sunny.UI.UIButton();
            this.uiGroupBox3 = new Sunny.UI.UIGroupBox();
            this.YCenterPosition = new Sunny.UI.UILabel();
            this.XCenterPosition = new Sunny.UI.UILabel();
            this.YPositionTwo = new Sunny.UI.UILabel();
            this.YPositionOne = new Sunny.UI.UILabel();
            this.XPositionTwo = new Sunny.UI.UILabel();
            this.XPositionOne = new Sunny.UI.UILabel();
            this.YRecordTwo = new Sunny.UI.UIButton();
            this.YRecordOne = new Sunny.UI.UIButton();
            this.XRecordTwo = new Sunny.UI.UIButton();
            this.XRecordOne = new Sunny.UI.UIButton();
            this.ClearPosition = new Sunny.UI.UIButton();
            this.uiLabel15 = new Sunny.UI.UILabel();
            this.uiLabel14 = new Sunny.UI.UILabel();
            this.uiLabel13 = new Sunny.UI.UILabel();
            this.uiLabel12 = new Sunny.UI.UILabel();
            this.uiLabel11 = new Sunny.UI.UILabel();
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.btnCloseHandWheel = new Sunny.UI.UIButton();
            this.btnOpenHandWheel = new Sunny.UI.UIButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.uiGroupBox4 = new Sunny.UI.UIGroupBox();
            this.uiButton1 = new Sunny.UI.UIButton();
            this.SpindleRun = new Sunny.UI.UIButton();
            this.SpindleSpeed = new Sunny.UI.UITextBox();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.btnSpindleAir = new Sunny.UI.UIButton();
            this.uiGroupBox2.SuspendLayout();
            this.uiGroupBox3.SuspendLayout();
            this.uiGroupBox1.SuspendLayout();
            this.uiGroupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnParBackPage
            // 
            this.btnParBackPage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnParBackPage.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnParBackPage.Location = new System.Drawing.Point(669, 584);
            this.btnParBackPage.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnParBackPage.Name = "btnParBackPage";
            this.btnParBackPage.Size = new System.Drawing.Size(100, 35);
            this.btnParBackPage.TabIndex = 33;
            this.btnParBackPage.Text = "手动页面";
            this.btnParBackPage.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnParBackPage.Click += new System.EventHandler(this.btnParBackPage_Click);
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Controls.Add(this.btnUHomePosition);
            this.uiGroupBox2.Controls.Add(this.btnZHomePosition);
            this.uiGroupBox2.Controls.Add(this.btnYHomePosition);
            this.uiGroupBox2.Controls.Add(this.btnXHomePosition);
            this.uiGroupBox2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox2.Location = new System.Drawing.Point(390, 14);
            this.uiGroupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox2.Size = new System.Drawing.Size(270, 180);
            this.uiGroupBox2.TabIndex = 34;
            this.uiGroupBox2.Text = "确认原点";
            this.uiGroupBox2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUHomePosition
            // 
            this.btnUHomePosition.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUHomePosition.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnUHomePosition.Location = new System.Drawing.Point(142, 103);
            this.btnUHomePosition.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnUHomePosition.Name = "btnUHomePosition";
            this.btnUHomePosition.Size = new System.Drawing.Size(100, 35);
            this.btnUHomePosition.TabIndex = 34;
            this.btnUHomePosition.Text = "U轴标定";
            this.btnUHomePosition.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnUHomePosition.Click += new System.EventHandler(this.btnUHomePosition_Click);
            // 
            // btnZHomePosition
            // 
            this.btnZHomePosition.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZHomePosition.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnZHomePosition.Location = new System.Drawing.Point(12, 103);
            this.btnZHomePosition.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnZHomePosition.Name = "btnZHomePosition";
            this.btnZHomePosition.Size = new System.Drawing.Size(100, 35);
            this.btnZHomePosition.TabIndex = 33;
            this.btnZHomePosition.Text = "Z轴标定";
            this.btnZHomePosition.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnZHomePosition.Click += new System.EventHandler(this.btnZHomePosition_Click);
            // 
            // btnYHomePosition
            // 
            this.btnYHomePosition.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYHomePosition.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnYHomePosition.Location = new System.Drawing.Point(142, 51);
            this.btnYHomePosition.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnYHomePosition.Name = "btnYHomePosition";
            this.btnYHomePosition.Size = new System.Drawing.Size(100, 35);
            this.btnYHomePosition.TabIndex = 32;
            this.btnYHomePosition.Text = "Y轴标定";
            this.btnYHomePosition.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnYHomePosition.Click += new System.EventHandler(this.btnYHomePosition_Click);
            // 
            // btnXHomePosition
            // 
            this.btnXHomePosition.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXHomePosition.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnXHomePosition.Location = new System.Drawing.Point(12, 51);
            this.btnXHomePosition.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnXHomePosition.Name = "btnXHomePosition";
            this.btnXHomePosition.Size = new System.Drawing.Size(100, 35);
            this.btnXHomePosition.TabIndex = 31;
            this.btnXHomePosition.Text = "X轴标定";
            this.btnXHomePosition.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnXHomePosition.Click += new System.EventHandler(this.btnXHomePosition_Click);
            // 
            // uiGroupBox3
            // 
            this.uiGroupBox3.Controls.Add(this.YCenterPosition);
            this.uiGroupBox3.Controls.Add(this.XCenterPosition);
            this.uiGroupBox3.Controls.Add(this.YPositionTwo);
            this.uiGroupBox3.Controls.Add(this.YPositionOne);
            this.uiGroupBox3.Controls.Add(this.XPositionTwo);
            this.uiGroupBox3.Controls.Add(this.XPositionOne);
            this.uiGroupBox3.Controls.Add(this.YRecordTwo);
            this.uiGroupBox3.Controls.Add(this.YRecordOne);
            this.uiGroupBox3.Controls.Add(this.XRecordTwo);
            this.uiGroupBox3.Controls.Add(this.XRecordOne);
            this.uiGroupBox3.Controls.Add(this.ClearPosition);
            this.uiGroupBox3.Controls.Add(this.uiLabel15);
            this.uiGroupBox3.Controls.Add(this.uiLabel14);
            this.uiGroupBox3.Controls.Add(this.uiLabel13);
            this.uiGroupBox3.Controls.Add(this.uiLabel12);
            this.uiGroupBox3.Controls.Add(this.uiLabel11);
            this.uiGroupBox3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox3.Location = new System.Drawing.Point(30, 204);
            this.uiGroupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox3.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox3.Name = "uiGroupBox3";
            this.uiGroupBox3.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox3.Size = new System.Drawing.Size(328, 181);
            this.uiGroupBox3.TabIndex = 35;
            this.uiGroupBox3.Text = "分中参数";
            this.uiGroupBox3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // YCenterPosition
            // 
            this.YCenterPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.YCenterPosition.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YCenterPosition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.YCenterPosition.Location = new System.Drawing.Point(265, 98);
            this.YCenterPosition.Name = "YCenterPosition";
            this.YCenterPosition.Size = new System.Drawing.Size(52, 23);
            this.YCenterPosition.TabIndex = 44;
            // 
            // XCenterPosition
            // 
            this.XCenterPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.XCenterPosition.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XCenterPosition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.XCenterPosition.Location = new System.Drawing.Point(265, 55);
            this.XCenterPosition.Name = "XCenterPosition";
            this.XCenterPosition.Size = new System.Drawing.Size(52, 23);
            this.XCenterPosition.TabIndex = 43;
            // 
            // YPositionTwo
            // 
            this.YPositionTwo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.YPositionTwo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YPositionTwo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.YPositionTwo.Location = new System.Drawing.Point(207, 98);
            this.YPositionTwo.Name = "YPositionTwo";
            this.YPositionTwo.Size = new System.Drawing.Size(52, 23);
            this.YPositionTwo.TabIndex = 42;
            // 
            // YPositionOne
            // 
            this.YPositionOne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.YPositionOne.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YPositionOne.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.YPositionOne.Location = new System.Drawing.Point(102, 98);
            this.YPositionOne.Name = "YPositionOne";
            this.YPositionOne.Size = new System.Drawing.Size(52, 23);
            this.YPositionOne.TabIndex = 41;
            // 
            // XPositionTwo
            // 
            this.XPositionTwo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.XPositionTwo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XPositionTwo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.XPositionTwo.Location = new System.Drawing.Point(207, 55);
            this.XPositionTwo.Name = "XPositionTwo";
            this.XPositionTwo.Size = new System.Drawing.Size(52, 23);
            this.XPositionTwo.TabIndex = 40;
            // 
            // XPositionOne
            // 
            this.XPositionOne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.XPositionOne.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XPositionOne.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.XPositionOne.Location = new System.Drawing.Point(102, 55);
            this.XPositionOne.Name = "XPositionOne";
            this.XPositionOne.Size = new System.Drawing.Size(52, 23);
            this.XPositionOne.TabIndex = 39;
            // 
            // YRecordTwo
            // 
            this.YRecordTwo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.YRecordTwo.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YRecordTwo.Location = new System.Drawing.Point(161, 93);
            this.YRecordTwo.MinimumSize = new System.Drawing.Size(1, 1);
            this.YRecordTwo.Name = "YRecordTwo";
            this.YRecordTwo.Size = new System.Drawing.Size(41, 33);
            this.YRecordTwo.TabIndex = 38;
            this.YRecordTwo.Text = "记录";
            this.YRecordTwo.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YRecordTwo.Click += new System.EventHandler(this.YRecordTwo_Click);
            // 
            // YRecordOne
            // 
            this.YRecordOne.Cursor = System.Windows.Forms.Cursors.Hand;
            this.YRecordOne.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YRecordOne.Location = new System.Drawing.Point(55, 93);
            this.YRecordOne.MinimumSize = new System.Drawing.Size(1, 1);
            this.YRecordOne.Name = "YRecordOne";
            this.YRecordOne.Size = new System.Drawing.Size(41, 33);
            this.YRecordOne.TabIndex = 37;
            this.YRecordOne.Text = "记录";
            this.YRecordOne.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.YRecordOne.Click += new System.EventHandler(this.YRecordOne_Click);
            // 
            // XRecordTwo
            // 
            this.XRecordTwo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.XRecordTwo.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XRecordTwo.Location = new System.Drawing.Point(161, 50);
            this.XRecordTwo.MinimumSize = new System.Drawing.Size(1, 1);
            this.XRecordTwo.Name = "XRecordTwo";
            this.XRecordTwo.Size = new System.Drawing.Size(41, 33);
            this.XRecordTwo.TabIndex = 36;
            this.XRecordTwo.Text = "记录";
            this.XRecordTwo.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XRecordTwo.Click += new System.EventHandler(this.XRecordTwo_Click);
            // 
            // XRecordOne
            // 
            this.XRecordOne.Cursor = System.Windows.Forms.Cursors.Hand;
            this.XRecordOne.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XRecordOne.Location = new System.Drawing.Point(55, 50);
            this.XRecordOne.MinimumSize = new System.Drawing.Size(1, 1);
            this.XRecordOne.Name = "XRecordOne";
            this.XRecordOne.Size = new System.Drawing.Size(41, 33);
            this.XRecordOne.TabIndex = 31;
            this.XRecordOne.Text = "记录";
            this.XRecordOne.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.XRecordOne.Click += new System.EventHandler(this.XRecordOne_Click);
            // 
            // ClearPosition
            // 
            this.ClearPosition.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClearPosition.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ClearPosition.Location = new System.Drawing.Point(216, 140);
            this.ClearPosition.MinimumSize = new System.Drawing.Size(1, 1);
            this.ClearPosition.Name = "ClearPosition";
            this.ClearPosition.Size = new System.Drawing.Size(100, 35);
            this.ClearPosition.TabIndex = 31;
            this.ClearPosition.Text = "位置清零";
            this.ClearPosition.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ClearPosition.Click += new System.EventHandler(this.ClearPosition_Click);
            // 
            // uiLabel15
            // 
            this.uiLabel15.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel15.Location = new System.Drawing.Point(269, 30);
            this.uiLabel15.Name = "uiLabel15";
            this.uiLabel15.Size = new System.Drawing.Size(50, 16);
            this.uiLabel15.TabIndex = 35;
            this.uiLabel15.Text = "中心距:";
            // 
            // uiLabel14
            // 
            this.uiLabel14.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel14.Location = new System.Drawing.Point(212, 30);
            this.uiLabel14.Name = "uiLabel14";
            this.uiLabel14.Size = new System.Drawing.Size(50, 16);
            this.uiLabel14.TabIndex = 34;
            this.uiLabel14.Text = "第二点:";
            // 
            // uiLabel13
            // 
            this.uiLabel13.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel13.Location = new System.Drawing.Point(106, 31);
            this.uiLabel13.Name = "uiLabel13";
            this.uiLabel13.Size = new System.Drawing.Size(50, 16);
            this.uiLabel13.TabIndex = 33;
            this.uiLabel13.Text = "第一点:";
            // 
            // uiLabel12
            // 
            this.uiLabel12.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel12.Location = new System.Drawing.Point(9, 97);
            this.uiLabel12.Name = "uiLabel12";
            this.uiLabel12.Size = new System.Drawing.Size(46, 25);
            this.uiLabel12.TabIndex = 32;
            this.uiLabel12.Text = "Y轴:";
            this.uiLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiLabel11
            // 
            this.uiLabel11.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel11.Location = new System.Drawing.Point(9, 54);
            this.uiLabel11.Name = "uiLabel11";
            this.uiLabel11.Size = new System.Drawing.Size(46, 25);
            this.uiLabel11.TabIndex = 31;
            this.uiLabel11.Text = "X轴:";
            this.uiLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.btnSpindleAir);
            this.uiGroupBox1.Controls.Add(this.btnCloseHandWheel);
            this.uiGroupBox1.Controls.Add(this.btnOpenHandWheel);
            this.uiGroupBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.Location = new System.Drawing.Point(30, 14);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.Size = new System.Drawing.Size(328, 180);
            this.uiGroupBox1.TabIndex = 36;
            this.uiGroupBox1.Text = "基础控制";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCloseHandWheel
            // 
            this.btnCloseHandWheel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseHandWheel.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCloseHandWheel.Location = new System.Drawing.Point(190, 51);
            this.btnCloseHandWheel.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnCloseHandWheel.Name = "btnCloseHandWheel";
            this.btnCloseHandWheel.Size = new System.Drawing.Size(100, 35);
            this.btnCloseHandWheel.TabIndex = 48;
            this.btnCloseHandWheel.Text = "关闭手轮";
            this.btnCloseHandWheel.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCloseHandWheel.Click += new System.EventHandler(this.btnCloseHandWheel_Click);
            // 
            // btnOpenHandWheel
            // 
            this.btnOpenHandWheel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenHandWheel.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenHandWheel.Location = new System.Drawing.Point(38, 51);
            this.btnOpenHandWheel.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnOpenHandWheel.Name = "btnOpenHandWheel";
            this.btnOpenHandWheel.Size = new System.Drawing.Size(100, 35);
            this.btnOpenHandWheel.TabIndex = 47;
            this.btnOpenHandWheel.Text = "打开手轮";
            this.btnOpenHandWheel.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenHandWheel.Click += new System.EventHandler(this.btnOpenHandWheel_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // uiGroupBox4
            // 
            this.uiGroupBox4.Controls.Add(this.uiButton1);
            this.uiGroupBox4.Controls.Add(this.SpindleRun);
            this.uiGroupBox4.Controls.Add(this.SpindleSpeed);
            this.uiGroupBox4.Controls.Add(this.uiLabel3);
            this.uiGroupBox4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox4.Location = new System.Drawing.Point(390, 205);
            this.uiGroupBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox4.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox4.Name = "uiGroupBox4";
            this.uiGroupBox4.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox4.Size = new System.Drawing.Size(270, 180);
            this.uiGroupBox4.TabIndex = 37;
            this.uiGroupBox4.Text = "主轴手动";
            this.uiGroupBox4.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiButton1
            // 
            this.uiButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton1.Location = new System.Drawing.Point(12, 112);
            this.uiButton1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiButton1.Name = "uiButton1";
            this.uiButton1.Size = new System.Drawing.Size(100, 35);
            this.uiButton1.TabIndex = 46;
            this.uiButton1.Text = "设定转速";
            this.uiButton1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton1.Click += new System.EventHandler(this.uiButton1_Click);
            // 
            // SpindleRun
            // 
            this.SpindleRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SpindleRun.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.SpindleRun.Location = new System.Drawing.Point(142, 112);
            this.SpindleRun.MinimumSize = new System.Drawing.Size(1, 1);
            this.SpindleRun.Name = "SpindleRun";
            this.SpindleRun.Size = new System.Drawing.Size(100, 35);
            this.SpindleRun.TabIndex = 45;
            this.SpindleRun.Text = "启动主轴";
            this.SpindleRun.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.SpindleRun.Click += new System.EventHandler(this.SpindleRun_Click);
            // 
            // SpindleSpeed
            // 
            this.SpindleSpeed.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.SpindleSpeed.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.SpindleSpeed.Location = new System.Drawing.Point(119, 49);
            this.SpindleSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SpindleSpeed.MinimumSize = new System.Drawing.Size(1, 16);
            this.SpindleSpeed.Name = "SpindleSpeed";
            this.SpindleSpeed.Padding = new System.Windows.Forms.Padding(5);
            this.SpindleSpeed.ShowText = false;
            this.SpindleSpeed.Size = new System.Drawing.Size(112, 29);
            this.SpindleSpeed.TabIndex = 14;
            this.SpindleSpeed.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.SpindleSpeed.Watermark = "";
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(13, 52);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(99, 23);
            this.uiLabel3.TabIndex = 5;
            this.uiLabel3.Text = "主轴转速：";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSpindleAir
            // 
            this.btnSpindleAir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSpindleAir.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSpindleAir.Location = new System.Drawing.Point(38, 103);
            this.btnSpindleAir.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSpindleAir.Name = "btnSpindleAir";
            this.btnSpindleAir.Size = new System.Drawing.Size(100, 35);
            this.btnSpindleAir.TabIndex = 49;
            this.btnSpindleAir.Text = "主轴吹气";
            this.btnSpindleAir.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSpindleAir.Click += new System.EventHandler(this.btnSpindleAir_Click);
            // 
            // FrmHandWheel
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 663);
            this.Controls.Add(this.uiGroupBox4);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.uiGroupBox3);
            this.Controls.Add(this.uiGroupBox2);
            this.Controls.Add(this.btnParBackPage);
            this.Name = "FrmHandWheel";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "手动页面2";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmHandWheel_FormClosing);
            this.Load += new System.EventHandler(this.FrmHandWheel_Load);
            this.uiGroupBox2.ResumeLayout(false);
            this.uiGroupBox3.ResumeLayout(false);
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIButton btnParBackPage;
        private Sunny.UI.UIGroupBox uiGroupBox2;
        private Sunny.UI.UIButton btnUHomePosition;
        private Sunny.UI.UIButton btnZHomePosition;
        private Sunny.UI.UIButton btnYHomePosition;
        private Sunny.UI.UIButton btnXHomePosition;
        private Sunny.UI.UIGroupBox uiGroupBox3;
        private Sunny.UI.UILabel YCenterPosition;
        private Sunny.UI.UILabel XCenterPosition;
        private Sunny.UI.UILabel YPositionTwo;
        private Sunny.UI.UILabel YPositionOne;
        private Sunny.UI.UILabel XPositionTwo;
        private Sunny.UI.UILabel XPositionOne;
        private Sunny.UI.UIButton YRecordTwo;
        private Sunny.UI.UIButton YRecordOne;
        private Sunny.UI.UIButton XRecordTwo;
        private Sunny.UI.UIButton XRecordOne;
        private Sunny.UI.UIButton ClearPosition;
        private Sunny.UI.UILabel uiLabel15;
        private Sunny.UI.UILabel uiLabel14;
        private Sunny.UI.UILabel uiLabel13;
        private Sunny.UI.UILabel uiLabel12;
        private Sunny.UI.UILabel uiLabel11;
        private Sunny.UI.UIGroupBox uiGroupBox1;
        private System.Windows.Forms.Timer timer1;
        private Sunny.UI.UIGroupBox uiGroupBox4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIButton SpindleRun;
        private Sunny.UI.UITextBox SpindleSpeed;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIButton btnOpenHandWheel;
        private Sunny.UI.UIButton btnCloseHandWheel;
        private Sunny.UI.UIButton btnSpindleAir;
    }
}