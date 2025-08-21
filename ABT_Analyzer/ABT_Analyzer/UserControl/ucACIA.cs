using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;



namespace ABT_Analyzer
{
    public partial class ucACIA : UserControl
    {
        MainFrame m_MainFrame;

        string m_sCH;

        Dictionary<string, FileInfo> m_Data_Info;

        readonly string[] m_Cols = { "No.", "Time(s)", "Freq(Hz)", "Z_re(mOhm)", "Z_im(mOhm)", "Z_mag(mOhm)", "Z_phase(degree)", "Vdc(V)", "Temp(C)" };

        List<DataTable> m_Raw_Data;

        List<string>    m_File_Key;
        List<FileInfo>  m_File_Val;

        Dictionary<string, ucACIA_RawData> m_ucACIA_RawData;

        List<ACIA_Meas_Info> m_Meas_Info;
        Dictionary<string, ucACIA_Meas_Info> m_ucACIA_Meas_Info;

        public ucACIA(MainFrame n_MainFrame, string n_sCH, Dictionary<string, FileInfo> n_Data_Info)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            m_sCH = n_sCH;

            m_Data_Info = n_Data_Info;

            m_Raw_Data = new List<DataTable>();

            m_ucACIA_RawData    = new Dictionary<string, ucACIA_RawData>();
            m_Meas_Info         = new List<ACIA_Meas_Info>();
            m_ucACIA_Meas_Info  = new Dictionary<string, ucACIA_Meas_Info>();

            m_File_Key = new List<string>();
            m_File_Val = new List<FileInfo>();
        }

        private void ucACIA_Load(object sender, EventArgs e)
        {
            if (m_Data_Info != null && m_Data_Info.Count > 0)
            {
                m_File_Key = m_Data_Info.Keys.ToList();
                m_File_Val = m_Data_Info.Values.ToList();

                for (int i = 0; i < m_Data_Info.Count; i++)
                {
                    m_Raw_Data.Add(Load_Data("tb_Raw_Data_" + i.ToString("00"), m_File_Val[i].FullName, true));
                }

                Disp_RawData();
                Disp_Meas_Info();

                Disp_Graph_Nyquist();
                Disp_Graph_Nyquist_Total();

                Disp_Graph_Bode_Z();
                Disp_Graph_Bode_Z_Total();

                Disp_Graph_Bode_phase();
                Disp_Graph_Bode_phase_Total();
            }
        }

        private DataTable Load_Data(string n_sTableNm, string n_sData_Path, bool n_bISFirstRowHeader)
        {
            DataTable n_ret_Table = null;

            if (File.Exists(n_sData_Path))
            {
                n_ret_Table = new DataTable(n_sTableNm);

                bool n_bHeader_Pass = false;

                for (int i = 0; i < m_Cols.Length; i++)
                {
                    n_ret_Table.Columns.Add(m_Cols[i], typeof(string));
                }
                n_ret_Table.AcceptChanges();

                if (!n_bISFirstRowHeader)
                {
                    n_bHeader_Pass = true;
                }

                StreamReader n_Reader = new StreamReader(n_sData_Path);

                try
                {
                    ACIA_Meas_Info n_Meas_Info = new ACIA_Meas_Info();
                    n_Meas_Info.Value_Reset();

                    using (FileStream n_FileStream = File.Open(n_sData_Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (BufferedStream n_BufferStream = new BufferedStream(n_FileStream))
                    using (StreamReader n_StreamReader = new StreamReader(n_BufferStream))
                    {
                        string n_sRead_Line = string.Empty;

                        n_StreamReader.ReadLine();      // Instrument Information
                        n_StreamReader.ReadLine();      // Instrument Information : Header

                        n_sRead_Line = n_StreamReader.ReadLine();

                        string[] n_sSplit_Val = n_sRead_Line.Split(',');

                        try {   n_Meas_Info.Model       = n_sSplit_Val[1].Replace("\0", string.Empty);  }   catch   {   n_Meas_Info.Model       = "None";   }
                        try {   n_Meas_Info.Serial_No   = n_sSplit_Val[2].Replace("\0", string.Empty);  }   catch   {   n_Meas_Info.Serial_No   = "None";   }

                        n_StreamReader.ReadLine();      // Empty Line

                        n_StreamReader.ReadLine();      // Measuring Time
                        n_StreamReader.ReadLine();      // Measuring Time : Header

                        n_sRead_Line = n_StreamReader.ReadLine();
                        n_sSplit_Val = n_sRead_Line.Split(',');

                        try {   n_Meas_Info.Time_Start  = n_sSplit_Val[1];  }   catch   {   n_Meas_Info.Time_Start  = "None";   }
                        try {   n_Meas_Info.Time_End    = n_sSplit_Val[2];  }   catch   {   n_Meas_Info.Time_End    = "None";   }
                        try {   n_Meas_Info.Duration    = n_sSplit_Val[3];  }   catch   {   n_Meas_Info.Duration    = "None";   }

                        n_StreamReader.ReadLine();      // Empty Line

                        n_StreamReader.ReadLine();      // Measuring Time
                        n_StreamReader.ReadLine();      // Measuring Time : Header

                        n_sRead_Line = n_StreamReader.ReadLine();
                        n_sSplit_Val = n_sRead_Line.Split(',');

                        try {   n_Meas_Info.Alter_Curr  = n_sSplit_Val[1];  }   catch   {   n_Meas_Info.Alter_Curr  = "None";   }
                        try {   n_Meas_Info.Skip_Cycle  = n_sSplit_Val[2];  }   catch   {   n_Meas_Info.Skip_Cycle  = "None";   }
                        try {   n_Meas_Info.Max_Delay   = n_sSplit_Val[3];  }   catch   {   n_Meas_Info.Max_Delay   = "None";   }
                        try {   n_Meas_Info.Cable_Type  = n_sSplit_Val[4];  }   catch   {   n_Meas_Info.Cable_Type  = "None";   }

                        bool n_bCheck_Element = false;

                        while ((n_sRead_Line = n_StreamReader.ReadLine()) != null)
                        {
                            string[] n_sData_Split = n_sRead_Line.Split(',');

                            if (n_sData_Split.Length > 8)
                            {
                                if (n_bHeader_Pass)
                                {
                                    DataRow n_Row = n_ret_Table.NewRow();

                                    for (int i = 0; i < m_Cols.Length; i++)
                                    {
                                        n_Row[m_Cols[i]] = n_sData_Split[i + 1];
                                    }

                                    n_ret_Table.Rows.Add(n_Row);
                                }
                                else
                                {
                                    n_bHeader_Pass = true;
                                }
                            }
                            else if (n_sData_Split.Length > 5)
                            {
                                if (n_bCheck_Element)
                                {
                                    try {   n_Meas_Info.RS          = n_sData_Split[1]; }   catch   {   n_Meas_Info.RS          = "None";   }
                                    try {   n_Meas_Info.RST         = n_sData_Split[2]; }   catch   {   n_Meas_Info.RST         = "None";   }
                                    try {   n_Meas_Info.Cdl         = n_sData_Split[3]; }   catch   {   n_Meas_Info.Cdl         = "None";   }
                                    try {   n_Meas_Info.Appr_Start  = n_sData_Split[4]; }   catch   {   n_Meas_Info.Appr_Start  = "None";   }
                                    try {   n_Meas_Info.Appr_End    = n_sData_Split[5]; }   catch   {   n_Meas_Info.Appr_End    = "None";   }
                                }
                                else
                                {
                                    n_bCheck_Element = true;
                                }
                            }
                        }

                        n_ret_Table.AcceptChanges();
                        m_Meas_Info.Add(n_Meas_Info);
                    }
                }
                catch
                {

                }
            }
            return n_ret_Table;
        }

        private void Disp_Meas_Info()
        {
            if (m_Raw_Data.Count > 0)
            {
                for (int i = 0; i < m_Meas_Info.Count; i++)
                {
                    TabPage n_TabPage = new TabPage(m_File_Key[i]);

                    n_TabPage.Margin = new Padding(0);
                    n_TabPage.Padding = new Padding(0);

                    ucACIA_Meas_Info n_ucACIA_Meas_Info = new ucACIA_Meas_Info(m_Meas_Info[i]);

                    n_TabPage.Controls.Add(n_ucACIA_Meas_Info);
                    n_ucACIA_Meas_Info.Dock = DockStyle.Fill;

                    tc_Meas_Info.TabPages.Add(n_TabPage);
                }
            }
        }

        private void Disp_RawData()
        {
            if(m_Raw_Data.Count > 0)
            {
                for(int i = 0; i < m_Raw_Data.Count; i++)
                {
                    TabPage n_TabPage = new TabPage(m_File_Key[i]);

                    n_TabPage.Margin = new Padding(0);
                    n_TabPage.Padding = new Padding(0);

                    ucACIA_RawData n_ucACIA_RawData = new ucACIA_RawData(m_Raw_Data[i]);

                    n_TabPage.Controls.Add(n_ucACIA_RawData);
                    n_ucACIA_RawData.Dock = DockStyle.Fill;

                    tc_RawData.TabPages.Add(n_TabPage);

                    m_ucACIA_RawData.Add(m_File_Key[i], n_ucACIA_RawData);
                }
            }
        }

        private void Disp_Graph_Nyquist()
        {
            if (m_Raw_Data.Count > 0)
            {
                for (int i = 0; i < m_Raw_Data.Count; i++)
                {
                    TabPage n_TabPage = new TabPage(m_File_Key[i]);

                    n_TabPage.Margin = new Padding(0);
                    n_TabPage.Padding = new Padding(0);

                    ucACIA_Graph n_ucACIA_Graph = new ucACIA_Graph(m_MainFrame, ACIA_Graph_Type.Nyquist, m_Raw_Data[i], m_sCH );

                    n_TabPage.Controls.Add(n_ucACIA_Graph);
                    n_ucACIA_Graph.Dock = DockStyle.Fill;

                    tc_Nyquist.TabPages.Add(n_TabPage);
                }
            }
        }

        private void Disp_Graph_Nyquist_Total()
        {
            if (m_Raw_Data.Count > 0)
            {
                TabPage n_TabPage = new TabPage("Total");
                    
                n_TabPage.Margin = new Padding(0);
                n_TabPage.Padding = new Padding(0);

                ucACIA_Graph_Total n_ucACIA_Graph_Total = new ucACIA_Graph_Total(m_MainFrame, ACIA_Graph_Type.Nyquist, m_Raw_Data, m_sCH);

                n_TabPage.Controls.Add(n_ucACIA_Graph_Total);
                n_ucACIA_Graph_Total.Dock = DockStyle.Fill;

                tc_Nyquist.TabPages.Add(n_TabPage);
            }
        }

        private void Disp_Graph_Bode_Z()
        {
            if (m_Raw_Data.Count > 0)
            {
                for (int i = 0; i < m_Raw_Data.Count; i++)
                {
                    TabPage n_TabPage = new TabPage(m_File_Key[i]);

                    n_TabPage.Margin = new Padding(0);
                    n_TabPage.Padding = new Padding(0);

                    ucACIA_Graph n_ucACIA_Graph = new ucACIA_Graph(m_MainFrame, ACIA_Graph_Type.Bode_Z, m_Raw_Data[i], m_sCH );

                    n_TabPage.Controls.Add(n_ucACIA_Graph);
                    n_ucACIA_Graph.Dock = DockStyle.Fill;

                    tc_Bode_Z.TabPages.Add(n_TabPage);
                }
            }
        }

        private void Disp_Graph_Bode_Z_Total()
        {
            if (m_Raw_Data.Count > 0)
            {
                TabPage n_TabPage = new TabPage("Total");

                n_TabPage.Margin = new Padding(0);
                n_TabPage.Padding = new Padding(0);

                ucACIA_Graph_Total n_ucACIA_Graph_Total = new ucACIA_Graph_Total(m_MainFrame, ACIA_Graph_Type.Bode_Z, m_Raw_Data, m_sCH);

                n_TabPage.Controls.Add(n_ucACIA_Graph_Total);
                n_ucACIA_Graph_Total.Dock = DockStyle.Fill;

                tc_Bode_Z.TabPages.Add(n_TabPage);
            }
        }

        private void Disp_Graph_Bode_phase()
        {
            if (m_Raw_Data.Count > 0)
            {
                for (int i = 0; i < m_Raw_Data.Count; i++)
                {
                    TabPage n_TabPage = new TabPage(m_File_Key[i]);

                    n_TabPage.Margin = new Padding(0);
                    n_TabPage.Padding = new Padding(0);

                    ucACIA_Graph n_ucACIA_Graph = new ucACIA_Graph(m_MainFrame, ACIA_Graph_Type.Bode_phase, m_Raw_Data[i], m_sCH );

                    n_TabPage.Controls.Add(n_ucACIA_Graph);
                    n_ucACIA_Graph.Dock = DockStyle.Fill;

                    tc_Bode_Phase.TabPages.Add(n_TabPage);
                }
            }
        }

        private void Disp_Graph_Bode_phase_Total()
        {
            if (m_Raw_Data.Count > 0)
            {
                TabPage n_TabPage = new TabPage("Total");

                n_TabPage.Margin = new Padding(0);
                n_TabPage.Padding = new Padding(0);

                ucACIA_Graph_Total n_ucACIA_Graph_Total = new ucACIA_Graph_Total(m_MainFrame, ACIA_Graph_Type.Bode_phase, m_Raw_Data, m_sCH);

                n_TabPage.Controls.Add(n_ucACIA_Graph_Total);
                n_ucACIA_Graph_Total.Dock = DockStyle.Fill;

                tc_Bode_Phase.TabPages.Add(n_TabPage);
            }
        }
    }
}
