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
    public partial class FrmEditUser : UIForm
    {
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;
        public FrmEditUser()
        {
            InitializeComponent();
        }

        // listview1显示消息方法
        public void ShowMessage()
        {
            try
            {
                //将列标题添至具有指定文本，宽度和对齐方式设置的集合
                this.lstUsers.Columns.Add("用户名称", 150, HorizontalAlignment.Left);
                this.lstUsers.Columns.Add("用户密码", 150, HorizontalAlignment.Left);
                this.lstUsers.Columns.Add("用户权限", this.lstUsers.Width - 300, HorizontalAlignment.Left);
                this.lstUsers.BeginUpdate();//listview准备更新
                for (int i = 0; i < m_theGbl.m_User.m_UserInfos.Count; i++)
                {
                    ListViewItem item = new ListViewItem();
                    item.Text = m_theGbl.m_User.m_UserInfos[i].name;
                    item.SubItems.Add(m_theGbl.m_User.m_UserInfos[i].pin);
                    item.SubItems.Add(m_theGbl.m_User.m_UserInfos[i].authority);
                    this.lstUsers.Items.Add(item);
                    this.lstUsers.EnsureVisible(lstUsers.Items.Count - 1);//滚动控件内容

                }
                this.lstUsers.EndUpdate();//刷新
                this.lstUsers.Items[0].Selected = true;

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }


        }

        private void FrmEditUser_Load(object sender, EventArgs e)
        {
            ShowMessage();
        }


        #region 删除用户
        private void btnDelUser_Click(object sender, EventArgs e)
        {
            //提示信息          
            DialogResult dr = MessageBox.Show("确认删除用户信息？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;
            if (lstUsers.SelectedItems.Count == 1)
            {
                int nindex = lstUsers.SelectedItems[0].Index;
                m_theGbl.m_User.m_UserInfos.Remove(m_theGbl.m_User.m_UserInfos[nindex]);
                //删除用户后用户集合中的用户索引重新排序
                for (int i = 0; i < m_theGbl.m_User.m_UserInfos.Count; i++)
                {
                    m_theGbl.m_User.m_UserInfos[i].index = i;
                }
                //更新用户信息INI文件
                m_theGbl.m_User.UpdateUsers();
                //更新显示
                lstUsers.Clear();
                ShowMessage();
            }
        }
        #endregion

        #region 新增用户
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                UserInfo AddUser = new UserInfo();
                if (m_theGbl.m_User.m_UserInfos.Count == m_theGbl.m_User.m_UserNums)
                {
                    MessageBox.Show("用户数已满，请删除用户");
                    return;
                }
                if (txtUserName.Text.Trim() == "" || txtUserPin.Text.Trim() == "")
                {
                    MessageBox.Show("用户输入错误，请检查");
                    return;
                }
                AddUser.name = txtUserName.Text.Trim();
                AddUser.pin = txtUserPin.Text.Trim();
                if (rdoOperator.Checked)
                {
                    AddUser.authority = "C";
                }
                else if (rdoTechnician.Checked)
                {
                    AddUser.authority = "B";
                }
                else
                {
                    AddUser.authority = "A";
                }
                AddUser.index = m_theGbl.m_User.m_UserInfos.Count;
                m_theGbl.m_User.m_UserInfos.Add(AddUser);
                m_theGbl.m_User.WriteUsers(AddUser);
                MessageBox.Show("添加用户成功");
            }
            catch (Exception)
            {
                MessageBox.Show("添加用户失败");
                return;
            }        
            //更新显示
            lstUsers.Clear();
            ShowMessage();

        }
        #endregion

        #region 更改用户信息
        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (txtUserName.Text.Trim() == "" || txtUserPin.Text.Trim() == "")
            {
                MessageBox.Show("用户输入错误，请检查");
                return;
            }
            if (lstUsers.SelectedItems.Count == 1)
            {
                int nindex = lstUsers.SelectedItems[0].Index;
                m_theGbl.m_User.m_UserInfos[nindex].name = txtUserName.Text.Trim();
                m_theGbl.m_User.m_UserInfos[nindex].pin = txtUserPin.Text.Trim();
                if (rdoOperator.Checked)
                {
                    m_theGbl.m_User.m_UserInfos[nindex].authority = "C";
                }
                else if (rdoTechnician.Checked)
                {
                    m_theGbl.m_User.m_UserInfos[nindex].authority = "B";
                }
                else
                    m_theGbl.m_User.m_UserInfos[nindex].authority = "A";
                //写入ini
                m_theGbl.m_User.WriteUsers(m_theGbl.m_User.m_UserInfos[nindex]);
                lstUsers.Clear();
                ShowMessage();
            }
            else
            {
                MessageBox.Show("请选择一个用户");
                return;
            }

        }
        #endregion

        #region 显示列表选中的用户信息
        public void ShowSelectedUser()
        {
            if (lstUsers.SelectedItems.Count == 1)
            {
                int nindex = lstUsers.SelectedItems[0].Index;
                txtUserName.Text = m_theGbl.m_User.m_UserInfos[nindex].name;
                txtUserPin.Text = m_theGbl.m_User.m_UserInfos[nindex].pin;
                if (m_theGbl.m_User.m_UserInfos[nindex].authority == "C")
                {
                    rdoOperator.Checked = true;
                }
                else if (m_theGbl.m_User.m_UserInfos[nindex].authority == "B")
                {
                    rdoTechnician.Checked = true;
                }
                else
                    rdoSupervisor.Checked = true;

            }
        
        }

        #endregion

        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelectedUser();
        }
    }
}
