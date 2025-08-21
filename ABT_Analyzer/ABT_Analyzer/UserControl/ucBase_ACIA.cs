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
    public partial class ucBase_ACIA : UserControl
    {
        MainFrame m_MainFrame;

        List<DirectoryInfo> m_CH_List;
        Dictionary<string, Dictionary<string, List<Define_File>>> m_CH_Data_List;

        Dictionary<string, ucACIA> m_ucACIA;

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

        public ucBase_ACIA(MainFrame n_MainFrame, List<DirectoryInfo> n_CH_List = null, Dictionary<string, Dictionary<string, List<Define_File>>> n_CH_Data_List = null)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            m_CH_List   = n_CH_List;
            m_CH_Data_List = n_CH_Data_List;

            m_ucACIA = new Dictionary<string, ucACIA>();
        }

        private void Init_Ctrl(bool n_bInit = false)
        {
            if(m_CH_List != null && m_CH_List.Count > 0)
            {
                if(m_ucACIA != null && m_ucACIA.Count > 0)
                {
                    m_ucACIA.Clear();
                }

                if(tc_CH_Base.TabPages != null && tc_CH_Base.TabPages.Count > 0)
                {
                    tc_CH_Base.TabPages.Clear();
                }

                for (int i = 0; i < m_CH_List.Count; i++)
                {
                    if (m_CH_Data_List[m_CH_List[i].Name].ContainsKey(".ACI"))
                    {
                        TabPage n_TabPage = new TabPage(m_CH_List[i].Name);

                        n_TabPage.Margin = new Padding(0);
                        n_TabPage.Padding = new Padding(0);

                        List<Define_File> n_FileList = m_CH_Data_List[m_CH_List[i].Name][".ACI"];

                        Dictionary<string, FileInfo> n_sFileInfo = new Dictionary<string, FileInfo>();

                        for (int k = 0; k < n_FileList.Count; k++)
                        {
                            string[] n_sFileNm_Splite = n_FileList[k].File_Info.Name.Split('.');
                            string[] n_sFileNm_Last = n_sFileNm_Splite[0].Split('_');

                            n_sFileInfo.Add(n_sFileNm_Last[2], n_FileList[k].File_Info);
                        }

                        List<string> n_Keys = n_sFileInfo.Keys.ToList();
                        n_Keys.Sort();

                        Dictionary<string, FileInfo> n_sFileInfo_Sort = new Dictionary<string, FileInfo>();

                        foreach (var key in n_Keys)
                        {
                            n_sFileInfo_Sort.Add(key, n_sFileInfo[key]);
                        }

                        ucACIA n_ucACIA = new ucACIA(m_MainFrame, m_CH_List[i].Name, n_sFileInfo_Sort);

                        n_TabPage.Controls.Add(n_ucACIA);
                        n_ucACIA.Dock = DockStyle.Fill;

                        tc_CH_Base.TabPages.Add(n_TabPage);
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
