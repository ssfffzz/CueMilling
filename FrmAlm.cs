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
    public partial class FrmAlm : UIForm
    {
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;
        public FrmAlm()
        {
            InitializeComponent();
        }

        private void FrmAlm_Load(object sender, EventArgs e)
        {
            alarmgrid.RowHeadersVisible = false;
            alarmgrid.AllowUserToAddRows = false;
            alarmgrid.AllowUserToResizeRows = false;
            alarmgrid.Columns.Add("col1", "序号");
            alarmgrid.Columns.Add("col2", "报警内容");
            alarmgrid.Columns.Add("col3", "报警时间");
            alarmgrid.Columns[0].Width = 70;
            alarmgrid.Columns[1].Width = 300;
            alarmgrid.Columns[2].Width = 200;
            alarmgrid.Rows.Add(50);   //增加50行

            //foreach (DataGridViewRow row in alarmgrid.Rows)
            //{
            //    row.Height = 17;
            //}
            //alarmgrid.ForeColor = Color.Red;
            //alarmgrid.Font = new Font("宋体", 9, FontStyle.Italic);
            int count = m_theGbl.m_AlmInfo.alarmlist.Count;
            for (int i = 0; i < count; i++)
            {
                alarmgrid.Rows[i].Cells[0].Value = i.ToString();    //行i的第1个元素显示序号i
                alarmgrid.Rows[i].Cells[1].Value = m_theGbl.m_AlmInfo.alarmlist[i].alarmstring;   //行i的第2个元素显示报警信息
                alarmgrid.Rows[i].Cells[2].Value = m_theGbl.m_AlmInfo.alarmlist[i].timestring;   //行i的第3个元素显示报警时间
            }
        }

        private void alarmgrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            int row = e.RowIndex;  //行
            int col = e.ColumnIndex;    //列
            if ((row < 50) && (col < 3))
            {
                //grid.Rows[row].Cells[col].Style.BackColor = Color.FromArgb(224, 224, 224);   //设置每个元素的背景颜色
                //grid.Rows[row].Cells[col].Style.BackColor = Color.Red;   //设置每个元素的背景颜色
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            m_theGbl.m_AlmInfo.alarmlist.Clear();    //将报警列表框清除
            this.alarmgrid.Rows.Clear();     //将行清除
            this.alarmgrid.Rows.Add(50);   //再增加50个行
            //foreach (DataGridViewRow row in alarmgrid.Rows)   //遍历报警列表框里面的每一行
            //{
            //    row.Height = 17;    //设置每行的高度
            //}
        }
    }
}
