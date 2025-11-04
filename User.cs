using Assemble;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zazaniao;
using 球杆雕铣机;

namespace VBT_Motion
{
   public class User
    {
        GlobalEx m_theGbl;
        Tools m_Tools;
        public User(GlobalEx gblEx, Tools tools)
        {

            m_theGbl = gblEx;
            m_Tools = tools;
        }

        public int m_UserNums = 6;
        public List<UserInfo> m_UserInfos;//用户对象集合
        public UserInfo m_CurrentUser = new UserInfo();//当前登录账户
        public ShowBtnDelegate m_ShowButton; //声明委托变量
        public HideButtonDelegate m_HideButon;
        

        //读取用户信息
        public void ReadUsers()
        {
            //用户配置文件路径
            //如果要增加或者修改点位，可以先在配置文件编辑好用户数量，用户名
            string strFile = m_Tools.GetDirectory() + "\\data\\Users.ini";
            //创建路径
            m_Tools.CreateAllDirectory(strFile);
            //获取用户数量
            m_UserNums = m_Tools.GetPrivateProfileInt("UserNum","Num",0,strFile);
            //创建用户集合
            m_UserInfos = new List<UserInfo>();
            //获取所有用户信息
            for (int i = 0; i < m_UserNums; i++)
            {
                //创建用户对象
                UserInfo user = new UserInfo();

                //从INI配置文件获取数据
                //用户节点名是：User0,User1,User2
                string strSec = string.Format("User{0}",i);
               //用户索引
                user.index = i;
                //用户名称
                user.name = m_Tools.GetPrivateProfileString(strSec,"Name","",strFile);
                //用户密码
                user.pin = m_Tools.GetPrivateProfileString(strSec, "Pin", "", strFile);
                //用户权限
                user.authority = m_Tools.GetPrivateProfileString(strSec, "Authority", "", strFile);
                if(user.name !="")
                {
                    m_UserInfos.Add(user);

                }
               
            }

        }
        //写入用户信息
        public void WriteUsers(UserInfo user)
        {
            //用户配置文件路径
            string strFile = m_Tools.GetDirectory() + "\\data\\Users.ini";
            //创建路径
            m_Tools.CreateAllDirectory(strFile);

            //把用户信息写入配置文件
            //用户名称
            string strSec=string.Format("User{0}", user.index);
            //用户名称
            m_Tools.WritePrivateProfileStringEx(strSec,"Name",user.name,strFile);
            //用户密码
            m_Tools.WritePrivateProfileStringEx(strSec, "Pin", user.pin, strFile);
            //用户权限
            m_Tools.WritePrivateProfileStringEx(strSec, "Authority", user.authority, strFile);

        }
        //更新用户
        public void UpdateUsers()
        {
            //用户配置文件路径
            string strFile = m_Tools.GetDirectory() + "\\data\\Users.ini";
            //创建路径
            m_Tools.CreateAllDirectory(strFile);

            //清空用户信息
            for (int i = 0; i < m_theGbl.m_User.m_UserNums; i++)
            {
                //用户名称
                string strSec = string.Format("User{0}", i);
                //用户名称
                m_Tools.WritePrivateProfileStringEx(strSec, "Name", "", strFile);
                //用户密码
                m_Tools.WritePrivateProfileStringEx(strSec, "Pin", "", strFile);
                //用户权限
                m_Tools.WritePrivateProfileStringEx(strSec, "Authority", "", strFile);


            }
            //写入集合中的用户信息
            for (int i = 0; i < m_UserInfos.Count; i++)
            {
                WriteUsers(m_UserInfos[i]);
            }

        }
        //用户匹配
        public bool MatchUser(ref UserInfo loggingUser)
        {
            //匹配成功临时变量
            bool matched = false;
            if(loggingUser != null)
            {
                foreach (var item in m_UserInfos)
                {
                    if(item.name==loggingUser.name && item.pin==loggingUser.pin)
                    {
                        loggingUser = item;
                        matched =true;

                    }
                }
                if(matched)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            else
            {

                return false;
            }

        }
    }
    //用户信息类
   public class UserInfo
    {
        public string name = "";//用户名称
        public string pin = "";//用户密码
        public string authority = "";//用户权限
        public int index;
    }
}
