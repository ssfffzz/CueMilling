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
using Zazaniao;

namespace 球杆雕铣机
{
    public partial class FrmParamsSec : UIForm
    {
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;
    
        public FrmParamsSec(OpenFormDelegate openFormDel)
        {         
            m_theGbl.openFormDelegate = openFormDel;
        }

        public FrmParamsSec()
        {
            InitializeComponent();
        }

        #region 进入页面二时加载参数
        private void FrmParamsSec_Load(object sender, EventArgs e)
        {
            
            m_theGbl.m_MotionMotor.ReadMoveParams();
            this.txtXSinglePulse.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_X_Pluse);
            this.txtYSinglePulse.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Y_Pluse);
            this.txtZSinglePulse.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Z_Pluse);
            this.txtUSinglePulse.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_U_Pluse);

            this.txtXLead.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_X_Lead);
            this.txtYLead.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Y_Lead);
            this.txtZLead.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Z_Lead);
            this.txtULead.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_U_Lead);

            this.txtXReductionRatio.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_X_Ratio);
            this.txtYReductionRatio.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Y_Ratio);
            this.txtZReductionRatio.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Z_Ratio);
            this.txtUReductionRatio.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_U_Ratio);

            this.txtXHomeOffset.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_X_HomeOffset);
            this.txtYHomeOffset.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Y_HomeOffset);
            this.txtZHomeOffset.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Z_HomeOffset);
            this.txtUHomeOffset.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_U_HomeOffset);
        }
        #endregion

        #region 页面二保存参数按钮
        private void btnSaveParms_Click(object sender, EventArgs e)
        {
            //提示信息          
            DialogResult dr = MessageBox.Show("确认保存参数信息？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            //文本框数值赋值给全局变量
            m_theGbl.m_MotionMotor.m_dAxis_X_Pluse = Convert.ToInt32(txtXSinglePulse.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Pluse = Convert.ToInt32(txtYSinglePulse.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Pluse = Convert.ToInt32(txtZSinglePulse.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Pluse = Convert.ToInt32(txtUSinglePulse.Text);

            m_theGbl.m_MotionMotor.m_dAxis_X_Lead = Convert.ToDouble(txtXLead.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Lead = Convert.ToDouble(txtYLead.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Lead = Convert.ToDouble(txtZLead.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Lead = Convert.ToDouble(txtULead.Text);

            m_theGbl.m_MotionMotor.m_dAxis_X_Ratio = Convert.ToDouble(txtXReductionRatio.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_Ratio = Convert.ToDouble(txtYReductionRatio.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_Ratio = Convert.ToDouble(txtZReductionRatio.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_Ratio = Convert.ToDouble(txtUReductionRatio.Text);

            m_theGbl.m_MotionMotor.m_dAxis_X_HomeOffset = Convert.ToDouble(txtXHomeOffset.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Y_HomeOffset = Convert.ToDouble(txtYHomeOffset.Text);
            m_theGbl.m_MotionMotor.m_dAxis_Z_HomeOffset = Convert.ToDouble(txtZHomeOffset.Text);
            m_theGbl.m_MotionMotor.m_dAxis_U_HomeOffset = Convert.ToDouble(txtUHomeOffset.Text);

            //配置文件路劲
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "X_Pulse", m_theGbl.m_MotionMotor.m_dAxis_X_Pluse.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_Pulse", m_theGbl.m_MotionMotor.m_dAxis_Y_Pluse.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_Pulse", m_theGbl.m_MotionMotor.m_dAxis_Z_Pluse.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "U_Pulse", m_theGbl.m_MotionMotor.m_dAxis_U_Pluse.ToString(), strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "X_Lead", m_theGbl.m_MotionMotor.m_dAxis_X_Lead.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_Lead", m_theGbl.m_MotionMotor.m_dAxis_Y_Lead.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_Lead", m_theGbl.m_MotionMotor.m_dAxis_Z_Lead.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "U_Lead", m_theGbl.m_MotionMotor.m_dAxis_U_Lead.ToString(), strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "X_Ratio", m_theGbl.m_MotionMotor.m_dAxis_X_Ratio.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_Ratio", m_theGbl.m_MotionMotor.m_dAxis_Y_Ratio.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_Ratio", m_theGbl.m_MotionMotor.m_dAxis_Z_Ratio.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "U_Ratio", m_theGbl.m_MotionMotor.m_dAxis_U_Ratio.ToString(), strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "X_HomeOffset", m_theGbl.m_MotionMotor.m_dAxis_X_HomeOffset.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_HomeOffset", m_theGbl.m_MotionMotor.m_dAxis_Y_HomeOffset.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_HomeOffset", m_theGbl.m_MotionMotor.m_dAxis_Z_HomeOffset.ToString(), strFile);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Mechanical", "U_HomeOffset", m_theGbl.m_MotionMotor.m_dAxis_U_HomeOffset.ToString(), strFile);
        }
        #endregion

        #region 参数页面二返回页面一按钮
        private void btnParBackPage_Click(object sender, EventArgs e)
        {
            //m_theGbl.openFormDelegate(new FrmParams());
            m_theGbl.openFormDelegate(((UIButton)sender).Text);
        }
        #endregion
    }
}
