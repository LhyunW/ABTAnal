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
    public partial class frmGraph_Set : Form
    {
        MainFrame m_MainFrame;
        public Graph_Set m_st_G_Set;

        bool m_bCheck_Value;

        public frmGraph_Set(MainFrame n_MainFrame)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;
            m_st_G_Set  = m_MainFrame.m_clsAppSet.GRAPH_SET;

            m_bCheck_Value = true;
        }

        private void frmGraph_RealTime_Set_Load(object sender, EventArgs e)
        {
            Init_Val();
        }

        public void Init_Val()
        {
            chb_Grid_Use.Checked = m_st_G_Set.Grid_Use;

            nud_Volt_Min.Value = (decimal)m_st_G_Set.Volt_Min;
            nud_Volt_Max.Value = (decimal)m_st_G_Set.Volt_Max;
            lb_V_Volt_Color.BackColor = m_st_G_Set.Volt_Color;

            nud_Curr_Min.Value = (decimal)m_st_G_Set.Curr_Min;
            nud_Curr_Max.Value = (decimal)m_st_G_Set.Curr_Max;
            lb_V_Curr_Color.BackColor = m_st_G_Set.Curr_Color;

            nud_Capa_Min.Value = (decimal)m_st_G_Set.Capa_Min;
            nud_Capa_Max.Value = (decimal)m_st_G_Set.Capa_Max;
            lb_V_Capa_Color.BackColor = m_st_G_Set.Capa_Color;
        }

        private void bt_Save_Click(object sender, EventArgs e)
        {
            if(nud_Volt_Min.Value > nud_Volt_Max.Value)
            {
                MessageBox.Show("You have entered the wrong voltage graph range.\nPlease check and proceed.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                m_bCheck_Value = true;
                return;
            }

            if (nud_Curr_Min.Value > nud_Curr_Max.Value)
            {
                MessageBox.Show("You have entered the wrong current graph range.\nPlease check and proceed.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                m_bCheck_Value = true;
                return;
            }

            if (nud_Capa_Min.Value > nud_Capa_Max.Value)
            {
                MessageBox.Show("You have entered the wrong capacity graph range.\nPlease check and proceed.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                m_bCheck_Value = true;
                return;
            }

            m_st_G_Set.Grid_Use = chb_Grid_Use.Checked;

            m_st_G_Set.Volt_Min = (double)nud_Volt_Min.Value;
            m_st_G_Set.Volt_Max = (double)nud_Volt_Max.Value;

            m_st_G_Set.Curr_Min = (double)nud_Curr_Min.Value;
            m_st_G_Set.Curr_Max = (double)nud_Curr_Max.Value;

            m_st_G_Set.Capa_Min = (double)nud_Capa_Min.Value;
            m_st_G_Set.Capa_Max = (double)nud_Capa_Max.Value;

            m_MainFrame.m_clsAppSet.GRAPH_SET = m_st_G_Set;

            m_bCheck_Value = false;
        }

        private void lb_V_Volt_Color_DoubleClick(object sender, EventArgs e)
        {
            ColorDialog n_dlg = new ColorDialog();
            n_dlg.Color = lb_V_Volt_Color.BackColor;

            if(n_dlg.ShowDialog() == DialogResult.OK)
            {
                lb_V_Volt_Color.BackColor = n_dlg.Color;
                m_st_G_Set.Volt_Color = n_dlg.Color;

                m_st_G_Set.Volt_Color_R = n_dlg.Color.R;
                m_st_G_Set.Volt_Color_G = n_dlg.Color.G;
                m_st_G_Set.Volt_Color_B = n_dlg.Color.B;
            }
        }

        private void lb_V_Curr_Color_DoubleClick(object sender, EventArgs e)
        {
            ColorDialog n_dlg = new ColorDialog();
            n_dlg.Color = lb_V_Curr_Color.BackColor;

            if (n_dlg.ShowDialog() == DialogResult.OK)
            {
                lb_V_Curr_Color.BackColor = n_dlg.Color;
                m_st_G_Set.Curr_Color = n_dlg.Color;

                m_st_G_Set.Curr_Color_R = n_dlg.Color.R;
                m_st_G_Set.Curr_Color_G = n_dlg.Color.G;
                m_st_G_Set.Curr_Color_B = n_dlg.Color.B;
            }
        }

        private void lb_V_Capa_Color_DoubleClick(object sender, EventArgs e)
        {
            ColorDialog n_dlg = new ColorDialog();
            n_dlg.Color = lb_V_Capa_Color.BackColor;

            if (n_dlg.ShowDialog() == DialogResult.OK)
            {
                lb_V_Capa_Color.BackColor = n_dlg.Color;
                m_st_G_Set.Capa_Color = n_dlg.Color;

                m_st_G_Set.Capa_Color_R = n_dlg.Color.R;
                m_st_G_Set.Capa_Color_G = n_dlg.Color.G;
                m_st_G_Set.Capa_Color_B = n_dlg.Color.B;
            }
        }

        private void bt_Close_Click(object sender, EventArgs e)
        {
            m_bCheck_Value = false;
        }

        private void frmGraph_RealTime_Set_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(m_bCheck_Value)
            {
                e.Cancel = true;
            }
        }
    }
}
