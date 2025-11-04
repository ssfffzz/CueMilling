using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Assemble;
using Sunny.UI;
using VBT_Motion;
using Zazaniao;

namespace 球杆雕铣机
{
    public partial class FrmLogin : UIForm
    {
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;
        private UserInfo visitorUser = new UserInfo();

        public FrmLogin()
        {
            InitializeComponent();
        }

        public FrmLogin(OpenFormDelegate openFormDel)
        {
            m_theGbl.openFormDelegate = openFormDel;
        }

        private void btnOut_Click(object sender, EventArgs e)
        {           
            m_theGbl.m_User.m_CurrentUser = visitorUser;
            this.txtUser.Text = "";
            this.txtPin.Text = "";
            m_theGbl.m_User.m_HideButon();
        }

        private void btnEN_Click(object sender, EventArgs e)
        {
            if (this.txtUser.Text.Trim() == "" || this .txtPin.Text.Trim() == "")
            {
                MessageBox.Show("用户名或密码不能为空","提示");
                return;
            }

            UserInfo userInfo = new UserInfo();
            userInfo.name = this.txtUser.Text.Trim();
            userInfo.pin = this.txtPin.Text.Trim();
            if (m_theGbl.m_User.MatchUser(ref userInfo))
            {
                // 获取用户
                m_theGbl.m_User.m_CurrentUser = userInfo;
                //显示界面按钮
                m_theGbl.m_User.m_ShowButton(m_theGbl.m_User.m_CurrentUser.authority);
                this.Close();
                //m_theGbl.openFormDelegate(new FrmAuto());
            }
            else
            {
                m_theGbl.m_User.m_CurrentUser = visitorUser;
                MessageBox.Show("登录失败","提示");

            }
        }

        private void cbkShowPin_CheckedChanged(object sender, EventArgs e)
        {
            if (!cbkShowPin.Checked)           
                this.txtPin.UseSystemPasswordChar = true;
            else
                this.txtPin.UseSystemPasswordChar = false;

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            this.txtUser.Text = m_theGbl.m_User.m_CurrentUser.name;
            this.txtPin.Text = m_theGbl.m_User.m_CurrentUser.pin;
            this.cbkShowPin.Checked = false;
            this.txtPin.UseSystemPasswordChar = true;
        }
    }
}
