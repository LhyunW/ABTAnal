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
    public partial class ucACIA_Meas_Info : UserControl
    {
        ACIA_Meas_Info m_Meas_Info;

        public ucACIA_Meas_Info(ACIA_Meas_Info n_Meas_Info)
        {
            InitializeComponent();

            m_Meas_Info = n_Meas_Info;
        }

        private void uc_ACIA_Meas_Info_Load(object sender, EventArgs e)
        {
            lb_V_Model.Text         = m_Meas_Info.Model;
            lb_V_Serial_No.Text     = m_Meas_Info.Serial_No;

            lb_V_Time_Start.Text    = m_Meas_Info.Time_Start;
            lb_V_Time_End.Text      = m_Meas_Info.Time_End;
            lb_V_Duration.Text      = m_Meas_Info.Duration;

            lb_V_Alter_Curr.Text    = m_Meas_Info.Alter_Curr;
            lb_V_Skip_Cycle.Text    = m_Meas_Info.Skip_Cycle;
            lb_V_Max_Delay.Text     = m_Meas_Info.Max_Delay;
            lb_V_Cable_Type.Text    = m_Meas_Info.Cable_Type;

            lb_V_RS.Text            = m_Meas_Info.RS;
            lb_V_RST.Text           = m_Meas_Info.RST;
            lb_V_Cdl.Text           = m_Meas_Info.Cdl;
            lb_V_Appr_Start.Text    = m_Meas_Info.Appr_Start;
            lb_V_Appr_End.Text      = m_Meas_Info.Appr_End;
        }
    }
}
