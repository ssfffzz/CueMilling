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
using csLTDMC;
using Sunny.UI;
using Zazaniao;

namespace 球杆雕铣机
{
    public partial class FrmParams : UIForm
    {
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;
 
        public FrmParams(OpenFormDelegate openFormDel)
        {         
            m_theGbl.openFormDelegate = openFormDel;
        }
        public FrmParams()
        {
            InitializeComponent();
        }

        #region 保存参数按钮
        private void btnSaveParms_Click(object sender, EventArgs e)
        {
            //提示信息          
            DialogResult dr = MessageBox.Show("确认保存参数信息？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            //文本框数值赋值给全局变量
            m_theGbl.m_MotionMotor.m_dAxis_X_Manual_Speed = Convert.ToDouble(txtXManulSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Manual_Speed = Convert.ToDouble(txtYManulSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Manual_Speed = Convert.ToDouble(txtZManulSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Manual_Speed = Convert.ToDouble(txtUManulSpeed.Text);

            m_theGbl.m_MotionMotor.m_dAxis_X_Auto_Speed = Convert.ToDouble(txtXAutoSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Auto_Speed = Convert.ToDouble(txtYAutoSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Auto_Speed = Convert.ToDouble(txtZAutoSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Auto_Speed = Convert.ToDouble(txtUAutoSpeed.Text);

            m_theGbl.m_MotionMotor.m_dAxis_X_Home_Speed = Convert.ToDouble(txtXHomeSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Home_Speed = Convert.ToDouble(txtYHomeSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Home_Speed = Convert.ToDouble(txtZHomeSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Home_Speed = Convert.ToDouble(txtUHomeSpeed.Text);

            m_theGbl.m_MotionMotor.m_dAxis_X_Start_Speed = Convert.ToDouble(txtXStartSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Start_Speed = Convert.ToDouble(txtYStartSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Start_Speed = Convert.ToDouble(txtZStartSpeed.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Start_Speed = Convert.ToDouble(txtUStartSpeed.Text);

            m_theGbl.m_MotionMotor.m_dAxis_X_Acc = Convert.ToDouble(txtXAccTime.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Acc = Convert.ToDouble(txtYAccTime.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Acc = Convert.ToDouble(txtZAccTime.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Acc = Convert.ToDouble(txtUAccTime.Text);

            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Speed", "X_Manual", m_theGbl.m_MotionMotor.m_dAxis_X_Manual_Speed.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Speed", "Y_Manual", m_theGbl.m_MotionMotor.m_dAxis_Y_Manual_Speed.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Speed", "Z_Manual", m_theGbl.m_MotionMotor.m_dAxis_Z_Manual_Speed.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Speed", "U_Manual", m_theGbl.m_MotionMotor.m_dAxis_U_Manual_Speed.ToString(), strFile);

            m_Tools.WritePrivateProfileStringEx("Speed", "X_Auto", m_theGbl.m_MotionMotor.m_dAxis_X_Auto_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Y_Auto", m_theGbl.m_MotionMotor.m_dAxis_Y_Auto_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Z_Auto", m_theGbl.m_MotionMotor.m_dAxis_Z_Auto_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "U_Auto", m_theGbl.m_MotionMotor.m_dAxis_U_Auto_Speed.ToString(), strFile);

            m_Tools.WritePrivateProfileStringEx("Speed", "X_Home", m_theGbl.m_MotionMotor.m_dAxis_X_Home_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Y_Home", m_theGbl.m_MotionMotor.m_dAxis_Y_Home_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Z_Home", m_theGbl.m_MotionMotor.m_dAxis_Z_Home_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "U_Home", m_theGbl.m_MotionMotor.m_dAxis_U_Home_Speed.ToString(), strFile);

            m_Tools.WritePrivateProfileStringEx("Speed", "X_Start", m_theGbl.m_MotionMotor.m_dAxis_X_Start_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Y_Start", m_theGbl.m_MotionMotor.m_dAxis_Y_Start_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Z_Start", m_theGbl.m_MotionMotor.m_dAxis_Z_Start_Speed.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "U_Start", m_theGbl.m_MotionMotor.m_dAxis_U_Start_Speed.ToString(), strFile);

            m_Tools.WritePrivateProfileStringEx("Acc", "X_Acc", m_theGbl.m_MotionMotor.m_dAxis_X_Acc.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "Y_Acc", m_theGbl.m_MotionMotor.m_dAxis_Y_Acc.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "Z_Acc", m_theGbl.m_MotionMotor.m_dAxis_Z_Acc.ToString(), strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "U_Acc", m_theGbl.m_MotionMotor.m_dAxis_U_Acc.ToString(), strFile);
        }
        #endregion

        #region 加载界面时加载参数
        private void FrmParams_Load(object sender, EventArgs e)
        {
            m_theGbl.m_MotionMotor.ReadMoveParams();
            txtXManulSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_X_Manual_Speed.ToString(); //X轴手动速度
            txtYManulSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Y_Manual_Speed.ToString();//Y轴手动速度
            txtZManulSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Z_Manual_Speed.ToString();//Z轴手动速度
            txtUManulSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_U_Manual_Speed.ToString();//U轴手动速度

            txtXAutoSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_X_Auto_Speed.ToString();//X轴自动速度
            txtYAutoSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Y_Auto_Speed.ToString();//Y轴自动速度
            txtZAutoSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Z_Auto_Speed.ToString();//Z轴自动速度
            txtUAutoSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_U_Auto_Speed.ToString();//U轴自动速度

            txtXHomeSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_X_Home_Speed.ToString();//X轴复位速度
            txtYHomeSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Y_Home_Speed.ToString();//Y轴复位速度
            txtZHomeSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Z_Home_Speed.ToString();//Z轴复位速度
            txtUHomeSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_U_Home_Speed.ToString();//U轴复位速度

            txtXStartSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_X_Start_Speed.ToString();//X轴起始速度
            txtYStartSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Y_Start_Speed.ToString();//Y轴起始速度
            txtZStartSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_Z_Start_Speed.ToString();//Z轴起始速度
            txtUStartSpeed.Text = m_theGbl.m_MotionMotor.m_dAxis_U_Start_Speed.ToString();//U轴起始速度

            txtXAccTime.Text = m_theGbl.m_MotionMotor.m_dAxis_X_Acc.ToString();//X轴加速度
            txtYAccTime.Text = m_theGbl.m_MotionMotor.m_dAxis_Y_Acc.ToString();//X轴加速度
            txtZAccTime.Text = m_theGbl.m_MotionMotor.m_dAxis_Z_Acc.ToString();//X轴加速度
            txtUAccTime.Text = m_theGbl.m_MotionMotor.m_dAxis_U_Acc.ToString();//X轴加速度
            txtSpindleFeedPer.Text = m_theGbl.m_MotionMotor.m_SpindleFeedPer.ToString();//主轴进给百分比
        }
        #endregion

        #region 按钮下一页，参数第二页
        private void btnParNextPage_Click(object sender, EventArgs e)
        {
            //m_theGbl.openFormDelegate(new FrmParamsSec());
            m_theGbl.openFormDelegate(((UIButton)sender).Text);
        }




        #endregion

        private void btnSaveParmsPer_Click(object sender, EventArgs e)
        {
            //提示信息          
            DialogResult dr = MessageBox.Show("确认保存参数信息？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            //文本框数值赋值给全局变量
            m_theGbl.m_MotionMotor.m_SpindleFeedPer = Convert.ToDouble(txtSpindleFeedPer.Text);
            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Scale", "SpindleFeedPer", m_theGbl.m_MotionMotor.m_SpindleFeedPer.ToString(), strFile);
        }
    }
}
