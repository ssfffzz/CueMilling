namespace 球杆雕铣机
{
    partial class FrmEditUser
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
            this.uiGroupBox1 = new Sunny.UI.UIGroupBox();
            this.btnDelUser = new Sunny.UI.UIButton();
            this.btnEditUser = new Sunny.UI.UIButton();
            this.btnAddUser = new Sunny.UI.UIButton();
            this.rdoSupervisor = new Sunny.UI.UIRadioButton();
            this.rdoTechnician = new Sunny.UI.UIRadioButton();
            this.rdoOperator = new Sunny.UI.UIRadioButton();
            this.txtUserPin = new Sunny.UI.UITextBox();
            this.txtUserName = new Sunny.UI.UITextBox();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.lstUsers = new System.Windows.Forms.ListView();
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.btnDelUser);
            this.uiGroupBox1.Controls.Add(this.btnEditUser);
            this.uiGroupBox1.Controls.Add(this.btnAddUser);
            this.uiGroupBox1.Controls.Add(this.rdoSupervisor);
            this.uiGroupBox1.Controls.Add(this.rdoTechnician);
            this.uiGroupBox1.Controls.Add(this.rdoOperator);
            this.uiGroupBox1.Controls.Add(this.txtUserPin);
            this.uiGroupBox1.Controls.Add(this.txtUserName);
            this.uiGroupBox1.Controls.Add(this.uiLabel4);
            this.uiGroupBox1.Controls.Add(this.uiLabel3);
            this.uiGroupBox1.Controls.Add(this.uiLabel2);
            this.uiGroupBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiGroupBox1.Location = new System.Drawing.Point(92, 82);
            this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiGroupBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.uiGroupBox1.Size = new System.Drawing.Size(591, 210);
            this.uiGroupBox1.TabIndex = 1;
            this.uiGroupBox1.Text = "用户参数";
            this.uiGroupBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDelUser
            // 
            this.btnDelUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelUser.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDelUser.Location = new System.Drawing.Point(394, 154);
            this.btnDelUser.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnDelUser.Name = "btnDelUser";
            this.btnDelUser.Size = new System.Drawing.Size(100, 35);
            this.btnDelUser.TabIndex = 10;
            this.btnDelUser.Text = "删除用户";
            this.btnDelUser.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDelUser.Click += new System.EventHandler(this.btnDelUser_Click);
            // 
            // btnEditUser
            // 
            this.btnEditUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditUser.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnEditUser.Location = new System.Drawing.Point(251, 154);
            this.btnEditUser.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(100, 35);
            this.btnEditUser.TabIndex = 9;
            this.btnEditUser.Text = "修改用户";
            this.btnEditUser.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnEditUser.Click += new System.EventHandler(this.btnEditUser_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddUser.Location = new System.Drawing.Point(108, 154);
            this.btnAddUser.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(100, 35);
            this.btnAddUser.TabIndex = 8;
            this.btnAddUser.Text = "新增用户";
            this.btnAddUser.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // rdoSupervisor
            // 
            this.rdoSupervisor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoSupervisor.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdoSupervisor.Location = new System.Drawing.Point(386, 98);
            this.rdoSupervisor.MinimumSize = new System.Drawing.Size(1, 1);
            this.rdoSupervisor.Name = "rdoSupervisor";
            this.rdoSupervisor.Size = new System.Drawing.Size(108, 29);
            this.rdoSupervisor.TabIndex = 7;
            this.rdoSupervisor.Text = "管理员(A)";
            // 
            // rdoTechnician
            // 
            this.rdoTechnician.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTechnician.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdoTechnician.Location = new System.Drawing.Point(267, 98);
            this.rdoTechnician.MinimumSize = new System.Drawing.Size(1, 1);
            this.rdoTechnician.Name = "rdoTechnician";
            this.rdoTechnician.Size = new System.Drawing.Size(108, 29);
            this.rdoTechnician.TabIndex = 6;
            this.rdoTechnician.Text = "技术员(B)";
            // 
            // rdoOperator
            // 
            this.rdoOperator.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoOperator.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdoOperator.Location = new System.Drawing.Point(157, 98);
            this.rdoOperator.MinimumSize = new System.Drawing.Size(1, 1);
            this.rdoOperator.Name = "rdoOperator";
            this.rdoOperator.Size = new System.Drawing.Size(108, 29);
            this.rdoOperator.TabIndex = 5;
            this.rdoOperator.Text = "操作员(C)";
            // 
            // txtUserPin
            // 
            this.txtUserPin.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserPin.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtUserPin.Location = new System.Drawing.Point(386, 47);
            this.txtUserPin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserPin.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtUserPin.Name = "txtUserPin";
            this.txtUserPin.Padding = new System.Windows.Forms.Padding(5);
            this.txtUserPin.ShowText = false;
            this.txtUserPin.Size = new System.Drawing.Size(137, 29);
            this.txtUserPin.TabIndex = 4;
            this.txtUserPin.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtUserPin.Watermark = "";
            // 
            // txtUserName
            // 
            this.txtUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserName.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtUserName.Location = new System.Drawing.Point(144, 47);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Padding = new System.Windows.Forms.Padding(5);
            this.txtUserName.ShowText = false;
            this.txtUserName.Size = new System.Drawing.Size(137, 29);
            this.txtUserName.TabIndex = 3;
            this.txtUserName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtUserName.Watermark = "";
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(34, 101);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(105, 23);
            this.uiLabel4.TabIndex = 2;
            this.uiLabel4.Text = "用户权限:";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(275, 50);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(105, 23);
            this.uiLabel3.TabIndex = 1;
            this.uiLabel3.Text = "用户密码:";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(34, 50);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(105, 23);
            this.uiLabel2.TabIndex = 0;
            this.uiLabel2.Text = "用户名称:";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lstUsers
            // 
            this.lstUsers.GridLines = true;
            this.lstUsers.HideSelection = false;
            this.lstUsers.Location = new System.Drawing.Point(92, 316);
            this.lstUsers.Name = "lstUsers";
            this.lstUsers.Size = new System.Drawing.Size(591, 225);
            this.lstUsers.TabIndex = 9;
            this.lstUsers.UseCompatibleStateImageBehavior = false;
            this.lstUsers.View = System.Windows.Forms.View.Details;
            this.lstUsers.SelectedIndexChanged += new System.EventHandler(this.lstUsers_SelectedIndexChanged);
            // 
            // uiLabel5
            // 
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.uiLabel5.Location = new System.Drawing.Point(297, 33);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(186, 44);
            this.uiLabel5.TabIndex = 10;
            this.uiLabel5.Text = "用户编辑";
            // 
            // FrmEditUser
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 663);
            this.Controls.Add(this.uiLabel5);
            this.Controls.Add(this.lstUsers);
            this.Controls.Add(this.uiGroupBox1);
            this.Name = "FrmEditUser";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "用户设置";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.Load += new System.EventHandler(this.FrmEditUser_Load);
            this.uiGroupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UIGroupBox uiGroupBox1;
        private Sunny.UI.UITextBox txtUserPin;
        private Sunny.UI.UITextBox txtUserName;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UIButton btnDelUser;
        private Sunny.UI.UIButton btnEditUser;
        private Sunny.UI.UIButton btnAddUser;
        private Sunny.UI.UIRadioButton rdoSupervisor;
        private Sunny.UI.UIRadioButton rdoTechnician;
        private Sunny.UI.UIRadioButton rdoOperator;
        private System.Windows.Forms.ListView lstUsers;
        private Sunny.UI.UILabel uiLabel5;
    }
}