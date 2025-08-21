using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABT_Analyzer
{
    public partial class frmLoad_Status : Form
    {
        public frmLoad_Status()
        {
            InitializeComponent();
        }

        private void frmLoad_Status_Load(object sender, EventArgs e)
        {
            // 채널 로딩 Progress 초기화
            prog_CH.Minimum = 0;
            prog_CH.Maximum = 100;
            prog_CH.Value = 0;
        }

        /// <summary>
        /// 전체 채널의 로딩 표시를 위한 Function
        /// </summary>
        /// <param name="n_iTotal_Cnt">로딩하는 전체 채널 수</param>
        /// <param name="n_iCur_Cnt">현재 로딩 완료된 채널 수</param>
        public delegate void delegate_Set_Progress_CH(int n_iTotal_Cnt, int n_iCur_Cnt);
        public void Set_Progress_CH(int n_iTotal_Cnt, int n_iCur_Cnt)
        {
            //if (this.InvokeRequired)
            //{
            //    var d = new delegate_Set_Progress_CH(Set_Progress_CH);
            //    this.Invoke(d, new object[] { n_iTotal_Cnt, n_iCur_Cnt });
            //}
            //else
            {
                prog_CH.Minimum = 0;
                prog_CH.Maximum = n_iTotal_Cnt;

                prog_CH.Value = n_iCur_Cnt;
            }
        }
    }
}
