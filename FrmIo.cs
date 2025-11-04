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
using VBT_Motion;
using Zazaniao;

namespace 球杆雕铣机
{
    public partial class FrmIo : UIForm
    {
        public FrmIo()
        {
            InitializeComponent();
            //实时读取IO状态
            Task.Run(new Action(() =>
            {
                GetStatus();
            }));

        }

        //读取IO状态
        public static void GetStatus()
        {
            ushort i = 0;
            while (true)
            {
                IO.InPutStatus[i] = LTDMC.dmc_read_inbit(0, i);
                IO.OutPutStatus[i] = LTDMC.dmc_read_outbit(0, i);
                i++;
                if (i > 7)
                {
                    i = 0;
                }
            }
        }

        private void FrmIo_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void FrmIo_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ShowIo();
        }

        #region IO显示
        private void ShowIo()
        {
            //IO输入显示
            this.btn_IN00.BackColor = IO.InPutStatus[0] == 0 ? Color.Green : Color.Red;
            this.btn_IN01.BackColor = IO.InPutStatus[1] == 0 ? Color.Green : Color.Red;
            this.btn_IN02.BackColor = IO.InPutStatus[2] == 0 ? Color.Green : Color.Red;
            this.btn_IN03.BackColor = IO.InPutStatus[3] == 0 ? Color.Green : Color.Red;
            this.btn_IN04.BackColor = IO.InPutStatus[4] == 0 ? Color.Green : Color.Red;
            this.btn_IN05.BackColor = IO.InPutStatus[5] == 0 ? Color.Green : Color.Red;
            this.btn_IN06.BackColor = IO.InPutStatus[6] == 0 ? Color.Green : Color.Red;
            this.btn_IN07.BackColor = IO.InPutStatus[7] == 0 ? Color.Green : Color.Red;

            //IO输出显示
            this.btn_OUT00.BackColor = IO.OutPutStatus[0] == 0 ? Color.Green : Color.Red;
            this.btn_OUT01.BackColor = IO.OutPutStatus[1] == 0 ? Color.Green : Color.Red;
            this.btn_OUT02.BackColor = IO.OutPutStatus[2] == 0 ? Color.Green : Color.Red;
            this.btn_OUT03.BackColor = IO.OutPutStatus[3] == 0 ? Color.Green : Color.Red;
            this.btn_OUT04.BackColor = IO.OutPutStatus[4] == 0 ? Color.Green : Color.Red;
            this.btn_OUT05.BackColor = IO.OutPutStatus[5] == 0 ? Color.Green : Color.Red;
            this.btn_OUT06.BackColor = IO.OutPutStatus[6] == 0 ? Color.Green : Color.Red;
            this.btn_OUT07.BackColor = IO.OutPutStatus[7] == 0 ? Color.Green : Color.Red;

        }
        #endregion

        #region IO输出
        bool b0, b1, b2, b3, b4, b5, b6, b7;
        short strn;
        private void btn_OUT00_Click(object sender, EventArgs e)
        {
            b0 = !b0;
            strn = b0 == true ? LTDMC.dmc_write_outbit(0, 0, 0) : LTDMC.dmc_write_outbit(0, 0, 1);
        }

        private void btn_OUT07_Click(object sender, EventArgs e)
        {
            b7 = !b7;
            strn = b7 == true ? LTDMC.dmc_write_outbit(0, 7, 0) : LTDMC.dmc_write_outbit(0, 7, 1);
        }

        private void btn_OUT06_Click(object sender, EventArgs e)
        {
            b6 = !b6;
            strn = b6 == true ? LTDMC.dmc_write_outbit(0, 6, 0) : LTDMC.dmc_write_outbit(0, 6, 1);
        }

        private void btn_OUT05_Click(object sender, EventArgs e)
        {
            b5 = !b5;
            strn = b5 == true ? LTDMC.dmc_write_outbit(0, 5, 0) : LTDMC.dmc_write_outbit(0, 5, 1);
        }

        private void btn_OUT04_Click(object sender, EventArgs e)
        {
            b4 = !b4;
            strn = b4 == true ? LTDMC.dmc_write_outbit(0, 4, 0) : LTDMC.dmc_write_outbit(0, 4, 1);
        }

        private void btn_OUT03_Click(object sender, EventArgs e)
        {
            b3 = !b3;
            strn = b3 == true ? LTDMC.dmc_write_outbit(0, 3, 0) : LTDMC.dmc_write_outbit(0, 3, 1);
        }

        private void btn_OUT02_Click(object sender, EventArgs e)
        {
            b2 = !b2;
            strn = b2 == true ? LTDMC.dmc_write_outbit(0, 2, 0) : LTDMC.dmc_write_outbit(0, 2, 1);
        }

        private void btn_OUT01_Click(object sender, EventArgs e)
        {
            b1 = !b1;
            strn = b1 == true ? LTDMC.dmc_write_outbit(0, 1, 0) : LTDMC.dmc_write_outbit(0, 1, 1);
        }
        #endregion

    }
}
