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
    public partial class ucBase_Result : UserControl
    {
        MainFrame m_MainFrame;

        List<DirectoryInfo> m_CH_List;
        Dictionary<string, Dictionary<string, List<Define_File>>> m_CH_Data_List;

        Dictionary<string, ucResult> m_ucResult;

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

        public ucBase_Result(MainFrame n_MainFrame, List<DirectoryInfo> n_CH_List = null, Dictionary<string, Dictionary<string, List<Define_File>>> n_CH_Data_List = null)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            m_CH_List = n_CH_List;
            m_CH_Data_List = n_CH_Data_List;

            m_ucResult = new Dictionary<string, ucResult>();
        }

        private void Init_Ctrl(bool n_bInit = false)
        {
            if (m_CH_List != null && m_CH_List.Count > 0)
            {
                if (m_ucResult != null && m_ucResult.Count > 0)
                {
                    m_ucResult.Clear();
                }

                if (tc_CH_Base.TabPages != null && tc_CH_Base.TabPages.Count > 0)
                {
                    tc_CH_Base.TabPages.Clear();
                }

                for (int i = 0; i < m_CH_List.Count; i++)
                {
                    if (m_CH_Data_List[m_CH_List[i].Name].ContainsKey(".CSV"))
                    {
                        TabPage n_TabPage = new TabPage(m_CH_List[i].Name);

                        n_TabPage.Margin = new Padding(0);
                        n_TabPage.Padding = new Padding(0);

                        List<Define_File> n_FileList = m_CH_Data_List[m_CH_List[i].Name][".CSV"];

                        Dictionary<Res_Type, FileInfo> n_sFileInfo = new Dictionary<Res_Type, FileInfo>();

                        for (int k = 0; k < n_FileList.Count; k++)
                        {
                            string[] n_sName_Splite = n_FileList[k].File_Info.Name.Split('_');

                            if (n_sName_Splite.Length == 2)
                            {
                                if (n_sName_Splite[1].Equals("Datalog.csv"))
                                {
                                    n_sFileInfo.Add(Res_Type.Raw_Data, n_FileList[k].File_Info);
                                }
                                else if (n_sName_Splite[1].Equals("StepResult.csv"))
                                {
                                    n_sFileInfo.Add(Res_Type.End_Data, n_FileList[k].File_Info);
                                }
                            }
                        }

                        ucResult n_ucResult = new ucResult(m_MainFrame, m_CH_List[i].Name, n_sFileInfo);

                        n_TabPage.Controls.Add(n_ucResult);
                        n_ucResult.Dock = DockStyle.Fill;

                        tc_CH_Base.TabPages.Add(n_TabPage);

                        m_ucResult.Add(m_CH_List[i].Name, n_ucResult);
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
