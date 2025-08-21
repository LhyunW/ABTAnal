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
    public partial class frmSel_GraphLine : Form
    {
        const int m_iRow_Per = 5;

        List<CheckBox> m_chb_List;
        List<bool> m_Visiable;

        public List<bool> IS_Visialbe
        {
            get
            {
                List<bool> n_Ret = new List<bool>();

                for(int i = 0; i < m_chb_List.Count; i++)
                {
                    n_Ret.Add(m_chb_List[i].Checked);
                }

                return n_Ret;
            }
        }

        public frmSel_GraphLine(List<bool> n_Visiable)
        {
            InitializeComponent();

            m_Visiable = n_Visiable;

            m_chb_List = new List<CheckBox>();
        }

        private void frmSel_GraphLine_Load(object sender, EventArgs e)
        {
            int n_iLineCnt = m_Visiable.Count;

            for(int i = 0; i < n_iLineCnt; i++)
            {
                CheckBox n_chbCtrl = new CheckBox();
                n_chbCtrl.Name = "chb_" + i.ToString("00");
                //n_chbCtrl.AutoSize = false;
                n_chbCtrl.Text = "Graph Line " + (i + 1).ToString("00");
                //n_chbCtrl.Dock = DockStyle.Fill;
                n_chbCtrl.Checked = m_Visiable[i];
                
                m_chb_List.Add(n_chbCtrl);
            }

            flp_Grap_Check_Base.Controls.AddRange(m_chb_List.ToArray());
        }

        private void bt_Selected_All_Click(object sender, EventArgs e)
        {
            if(m_chb_List != null && m_chb_List.Count > 0)
            {
                for(int i = 0; i < m_chb_List.Count; i++)
                {
                    m_chb_List[i].Checked = true;
                }
            }
        }

        private void bt_Deselected_All_Click(object sender, EventArgs e)
        {
            if (m_chb_List != null && m_chb_List.Count > 0)
            {
                for (int i = 0; i < m_chb_List.Count; i++)
                {
                    m_chb_List[i].Checked = false;
                }
            }
        }
    }
}
