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
    public partial class ucBase_Cycler : UserControl
    {
        MainFrame m_MainFrame;

        List<DirectoryInfo> m_CH_List;
        Dictionary<string, Dictionary<string, List<Define_File>>> m_CH_Data_List;

        Dictionary<string, ucCycler> m_ucCycler;

        public List<DirectoryInfo> CH_LIST
        {
            set
            {
                if (value != null && value.Count > 0)
                {
                    m_CH_List = value;
                    Init_Ctrl();
                }
                else
                {
                    m_CH_List = null;
                    Init_Ctrl(true);
                }
            }
            get
            {
                return m_CH_List;
            }
        }

        public Dictionary<string, Dictionary<string, List<Define_File>>> DATA_LIST
        {
            set
            {
                if (value != null && value.Count > 0)
                {
                    m_CH_Data_List = value;
                }
                else
                {
                    m_CH_Data_List = null;
                }
            }
            get
            {
                return m_CH_Data_List;
            }
        }

        public ucBase_Cycler(MainFrame n_MainFrame, List<DirectoryInfo> n_CH_List = null, Dictionary<string, Dictionary<string, List<Define_File>>> n_CH_Data_List = null)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            m_CH_List   = n_CH_List;
            m_CH_Data_List = n_CH_Data_List;

            m_ucCycler = new Dictionary<string, ucCycler>();
        }

        private void Init_Ctrl(bool n_bInit = false)
        {
            if(m_CH_List != null && m_CH_List.Count > 0)
            {
                if(m_ucCycler != null && m_ucCycler.Count > 0)
                {
                    m_ucCycler.Clear();
                }

                if(tc_CH_Base.TabPages != null && tc_CH_Base.TabPages.Count > 0)
                {
                    tc_CH_Base.TabPages.Clear();
                }

                for (int i = 0; i < m_CH_List.Count; i++)
                {
                    if (m_CH_Data_List[m_CH_List[i].Name].ContainsKey(".CYC"))
                    {
                        TabPage n_TabPage = new TabPage(m_CH_List[i].Name);

                        n_TabPage.Margin = new Padding(0);
                        n_TabPage.Padding = new Padding(0);

                        List<Define_File> n_FileList = m_CH_Data_List[m_CH_List[i].Name][".CYC"];

                        Dictionary<Cyc_Type, FileInfo> n_sFileInfo = new Dictionary<Cyc_Type, FileInfo>();

                        for (int k = 0; k < n_FileList.Count; k++)
                        {
                            string[] n_sName_Splite = n_FileList[k].File_Info.Name.Split('_');

                            if (n_sName_Splite.Length == 2)
                            {
                                n_sFileInfo.Add(Cyc_Type.Raw_Data, n_FileList[k].File_Info);
                            }
                            else if (n_sName_Splite.Length == 3)
                            {
                                n_sFileInfo.Add(Cyc_Type.End_Data, n_FileList[k].File_Info);
                            }

                        }

                        ucCycler n_ucCycler = new ucCycler(m_MainFrame, m_CH_List[i].Name, n_sFileInfo);

                        n_TabPage.Controls.Add(n_ucCycler);
                        n_ucCycler.Dock = DockStyle.Fill;

                        tc_CH_Base.TabPages.Add(n_TabPage);

                        m_ucCycler.Add(m_CH_List[i].Name, n_ucCycler);
                    }
                }
            }
            else
            {
                MessageBox.Show("The channel you selected does not have data.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
