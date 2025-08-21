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
    public partial class ucACIA_RawData : UserControl
    {
        DataTable m_RawData;
        public ucACIA_RawData(DataTable n_Data)
        {
            InitializeComponent();

            m_RawData = n_Data;
        }

        private void ucACIA_RawData_Load(object sender, EventArgs e)
        {
            Disp_RawData();
        }

        private void Disp_RawData()
        {
            dgv_Data_Raw.DataSource = m_RawData;
        }

        private void dgv_Data_Raw_DataSourceChanged(object sender, EventArgs e)
        {
            dgv_Data_Raw.AutoResizeColumns();
        }
    }
}
