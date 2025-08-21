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
using System.Threading;

namespace ABT_Analyzer
{
    public partial class MainFrame : Form
    {
        List<DirectoryInfo> m_Sche_List;
        List<DirectoryInfo> m_Work_List;
        List<DirectoryInfo> m_Date_List;
        List<DirectoryInfo> m_CH_List;

        ListViewItem m_CurScheItem;
        ListViewItem m_CurWorkItem;
        ListViewItem m_CurDateItem;

        List<string> m_File_Filters = new List<string> { ".CSV", ".CYC", ".ACI", ".INS", ".CAN", ".XML" };

        ucBase_Result m_ucBase_Result;
        ucBase_Cycler m_ucBase_Cycler;
        ucBase_ACIA m_ucBase_ACIA;

        Dictionary<string, Dictionary<string, List<Define_File>>> m_CH_Data_List;

        public clsAppSetting m_clsAppSet;

        int m_iProg_Val;

        string m_sSchedule_Path;

        public string App_StartPath
        {
            get
            {
                return Application.StartupPath;
            }
        }

        public Point Cursor_Location
        {
            get
            {
                return Cursor.Position;
            }
        }

        public Point MainForm_Center
        {
            get
            {
                int n_iMain_X = this.Location.X;
                int n_iMain_Y = this.Location.Y;

                int n_iMainWidth = this.Width;
                int n_iMainHeight = this.Height;

                Point n_Ret_Pos = new Point();

                n_Ret_Pos.X = n_iMain_X + (n_iMainWidth / 2);
                n_Ret_Pos.Y = n_iMain_Y + (n_iMainHeight / 2);

                return n_Ret_Pos;
            }
        }

        public MainFrame()
        {
            InitializeComponent();

            m_ucBase_Cycler = null;
            m_ucBase_ACIA = null;

            Init_Ctrl();

            m_Sche_List = new List<DirectoryInfo>();
            m_Work_List = new List<DirectoryInfo>();
            m_Date_List = new List<DirectoryInfo>();

            m_CH_List = new List<DirectoryInfo>();

            m_CH_Data_List = new Dictionary<string, Dictionary<string, List<Define_File>>>();

            m_iProg_Val = 0;

            m_sSchedule_Path = string.Empty;
        }

        public void Init_Ctrl()
        {
            try
            {
                //+ Result
                if (m_ucBase_Result == null)
                {
                    m_ucBase_Result = new ucBase_Result(this);
                }

                m_ucBase_Result.Dock = DockStyle.Fill;

                tbp_Result.Controls.Add(m_ucBase_Result);
                //-

                //+ Cycler
                if (m_ucBase_Cycler == null)
                {
                    m_ucBase_Cycler = new ucBase_Cycler(this);
                }

                m_ucBase_Cycler.Dock = DockStyle.Fill;

                tbp_Cycler.Controls.Add(m_ucBase_Cycler);
                //-

                //+ ACIA
                if (m_ucBase_ACIA == null)
                {
                    m_ucBase_ACIA = new ucBase_ACIA(this);
                }

                m_ucBase_ACIA.Dock = DockStyle.Fill;

                tbp_ACIA.Controls.Add(m_ucBase_ACIA);
                //-
            }
            catch
            {

            }
        }

        private void MainFrame_Load(object sender, EventArgs e)
        {
            m_clsAppSet = new clsAppSetting(this);

            if(m_clsAppSet.DATA_PATH.Data_Path_Use)
            {
                tbt_Open_Work.Visible = false;
                tbt_Splite_01.Visible = false;

                Sche_List_Load();
            }

            this.WindowState = FormWindowState.Maximized;
        }

        private void tbt_Open_Work_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog n_Dlg = new FolderBrowserDialog();
            n_Dlg.ShowNewFolderButton = false;

            if (n_Dlg.ShowDialog() == DialogResult.OK)
            {
                string n_sPath = n_Dlg.SelectedPath;

                DirectoryInfo n_Dir_Info = new DirectoryInfo(n_sPath);
                m_Work_List = n_Dir_Info.GetDirectories().ToList();

                if (m_Sche_List.Count > 0)
                {
                    Disp_Sche_List();
                }
            }
        }

        private void Sche_List_Load()
        {
            //if (File.Exists(m_clsAppSet.DATA_PATH.Data_Path))
            //{
                DirectoryInfo n_Dir_Info = new DirectoryInfo(m_clsAppSet.DATA_PATH.Data_Path);
                m_Work_List = n_Dir_Info.GetDirectories().ToList();

                if (m_Work_List.Count > 0)
                {
                    Disp_Work_List();
                }
                else
                {
                    if (lv_Work_List.Items.Count > 0)
                    {
                        lv_Work_List.Items.Clear();
                    }
                }
            //}
            //else
            //{
            //    MessageBox.Show("No work information has been selected.\nPlease check and proceed.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //    FolderBrowserDialog n_Dlg = new FolderBrowserDialog();
            //    n_Dlg.ShowNewFolderButton = false;

            //    if (n_Dlg.ShowDialog() == DialogResult.OK)
            //    {
            //        string n_sPath = n_Dlg.SelectedPath;

            //        DirectoryInfo n_Dir_Info = new DirectoryInfo(n_sPath);
            //        m_Work_List = n_Dir_Info.GetDirectories().ToList();

            //        if (m_Sche_List.Count > 0)
            //        {
            //            Disp_Sche_List();
            //        }

            //        Data_Path_Set n_Path_Set = new Data_Path_Set();
            //        n_Path_Set.Init_Val();

            //        n_Path_Set.Data_Path_Use = true;
            //        n_Path_Set.Data_Path = n_sPath;

            //        m_clsAppSet.DATA_PATH = n_Path_Set;

            //        m_clsAppSet.Save_App_Setting();
            //    }
            //}
        }

        private void Disp_Work_List()
        {
            if(lv_Work_List.Items.Count > 0)
            {
                lv_Work_List.Items.Clear();
            }

            List<ListViewItem> n_Items = new List<ListViewItem>();

            for (int i = 0; i < m_Work_List.Count; i++)
            {
                ListViewItem n_Item = new ListViewItem((i + 1).ToString());
                n_Item.SubItems.Add(m_Work_List[i].Name);

                n_Items.Add(n_Item);
            }

            lv_Work_List.Items.AddRange(n_Items.ToArray());
        }

        private void lv_Work_List_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lv_Work_List.Items.Count > 0)
            {
                m_CurScheItem = lv_Work_List.GetItemAt(e.X, e.Y);

                int n_idx = m_CurScheItem.Index;

                if (m_Work_List.Count >= n_idx)
                {
                    m_Sche_List = m_Work_List[n_idx].GetDirectories().ToList();

                    if (m_Sche_List.Count > 0)
                    {
                        Disp_Sche_List();
                    }
                }
            }
        }

        private void Disp_Sche_List()
        {
            if (lv_Schedule_List.Items.Count > 0)
            {
                lv_Schedule_List.Items.Clear();
            }

            List<ListViewItem> n_Items = new List<ListViewItem>();

            for (int i = 0; i < m_Sche_List.Count; i++)
            {
                ListViewItem n_Item = new ListViewItem((i + 1).ToString());
                n_Item.SubItems.Add(m_Sche_List[i].Name);

                n_Items.Add(n_Item);
            }

            lv_Schedule_List.Items.AddRange(n_Items.ToArray());
        }

        private void lv_Sche_List_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lv_Schedule_List.Items.Count > 0)
            {
                m_CurWorkItem = lv_Schedule_List.GetItemAt(e.X, e.Y);

                int n_idx = m_CurWorkItem.Index;

                if (m_Sche_List.Count >= n_idx)
                {
                    m_Date_List = m_Sche_List[n_idx].GetDirectories().ToList();

                    if (m_Date_List.Count > 0)
                    {
                        Disp_Date_List();
                    }
                }
            }
        }

        private void Disp_Date_List()
        {
            if (lv_Date_List.Items.Count > 0)
            {
                lv_Date_List.Items.Clear();
            }

            List<ListViewItem> n_Items = new List<ListViewItem>();
            for (int i = 0; i < m_Date_List.Count; i++)
            {
                ListViewItem n_Item = new ListViewItem((i + 1).ToString());
                n_Item.SubItems.Add(m_Date_List[i].Name);

                n_Items.Add(n_Item);
            }

            lv_Date_List.Items.AddRange(n_Items.ToArray());
        }

        private void lv_Date_List_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lv_Date_List.Items.Count > 0)
            {
                m_CurDateItem = lv_Date_List.GetItemAt(e.X, e.Y);

                int n_idx = m_CurDateItem.Index;

                m_CH_List = m_Date_List[n_idx].GetDirectories().ToList();

                if (m_CH_List.Count > 0)
                {
                    pn_Base_Frame.Visible = false;
                    pn_Load_Status.Visible = true;

                    Thread n_Prog_Thread = new Thread(new ThreadStart(Porg_Status_Thread_Func));
                    n_Prog_Thread.Start();

                    m_iProg_Val = 0;

                    if (m_CH_Data_List != null && m_CH_Data_List.Count > 0)
                    {
                        m_CH_Data_List.Clear();
                    }

                    for (int i = 0; i < m_CH_List.Count; i++)
                    {
                        Dictionary<string, List<Define_File>> n_File_Info_List = fn_getPcFiles(m_CH_List[i].Name, m_CH_List[i].FullName, m_File_Filters);

                        if (n_File_Info_List.Count > 0)
                        {
                            m_CH_Data_List.Add(m_CH_List[i].Name, n_File_Info_List);
                        }

                        m_iProg_Val = i + 1;
                    }

                    if(m_CH_Data_List.Count > 0)
                    {
                        // Result Data
                        {
                            m_ucBase_Result.DATA_LIST   = m_CH_Data_List;
                            m_ucBase_Result.CH_LIST     = m_CH_List;
                        }

                        // Cycle Data
                        {
                            m_ucBase_Cycler.DATA_LIST   = m_CH_Data_List;
                            m_ucBase_Cycler.CH_LIST     = m_CH_List;
                        }

                        // ACIA Data
                        {
                            m_ucBase_ACIA.DATA_LIST     = m_CH_Data_List;
                            m_ucBase_ACIA.CH_LIST       = m_CH_List;
                        }
                    }
                    else
                    {
                        // 채널에 관련된 Data가 없다면 해당 Message를 표출
                    }

                    pn_Base_Frame.Visible   = true;
                    pn_Load_Status.Visible  = false;

                    m_iProg_Val = 0;
                    
                    if(n_Prog_Thread.IsAlive)
                    {
                        n_Prog_Thread.Abort();
                    }
                }
                else
                {
                    // 채널에 관련된 폴더가 없다면 해당 Message를 표출
                }
            }
        }

        private void Porg_Status_Thread_Func()
        {
            while (true)
            {
                Set_Progress_CH(m_CH_List.Count, m_iProg_Val);
            }
        }

        public Dictionary<string, List<Define_File>> fn_getPcFiles(string n_sCH_Nm, string n_sDir_Path, List<string> n_Fillter_List)
        {
            Dictionary<string, List<Define_File>> n_File_List = new Dictionary<string, List<Define_File>>();

            var ext = n_Fillter_List;

            foreach (string n_FileName in Directory.GetFiles(n_sDir_Path, "*.*", SearchOption.AllDirectories).Where(s => ext.Any(e => s.ToUpper().EndsWith(e))).OrderByDescending(f => new FileInfo(f).LastWriteTime))
            {
                Define_File n_Define_File = new Define_File();
                n_Define_File.Reset_Value();

                FileInfo n_File_Info = new FileInfo(n_FileName);

                n_Define_File.FileExtention = Path.GetExtension(n_File_Info.FullName).ToUpper();

                if (n_Define_File.FileExtention.Equals(".CYC"))
                {
                    n_Define_File.DataType = Data_Type.CYC;
                }
                else if (n_Define_File.FileExtention.Equals(".ACI"))
                {
                    n_Define_File.DataType = Data_Type.ACI;
                }
                else if (n_Define_File.FileExtention.Equals(".INS"))
                {
                    n_Define_File.DataType = Data_Type.INS;
                }
                else if (n_Define_File.FileExtention.Equals(".CAN"))
                {
                    n_Define_File.DataType = Data_Type.CAN;
                }
                else if (n_Define_File.FileExtention.Equals(".CSV"))
                {
                    n_Define_File.DataType = Data_Type.RES;
                }
                else if (n_Define_File.FileExtention.Equals(".XML"))
                {
                    n_Define_File.DataType = Data_Type.SCH;
                    m_sSchedule_Path = n_FileName;
                }
                else
                {
                    n_Define_File.DataType = Data_Type.NON;
                }

                n_Define_File.CH_NAME = n_sCH_Nm;
                n_Define_File.File_Info = new FileInfo(n_FileName);

                if (n_File_List.ContainsKey(n_Define_File.FileExtention))
                {
                    List<Define_File> n_File_Info_List = n_File_List[n_Define_File.FileExtention];
                    n_File_Info_List.Add(n_Define_File);

                    n_File_List[n_Define_File.FileExtention] = n_File_Info_List;
                }
                else
                {
                    List<Define_File> n_File_Info_List = new List<Define_File>();
                    n_File_Info_List.Add(n_Define_File);

                    n_File_List.Add(n_Define_File.FileExtention, n_File_Info_List);
                }
            }
            return n_File_List;
        }

        /// <summary>
        /// 전체 채널의 로딩 표시를 위한 Function
        /// </summary>
        /// <param name="n_iTotal_Cnt">로딩하는 전체 채널 수</param>
        /// <param name="n_iCur_Cnt">현재 로딩 완료된 채널 수</param>
        private delegate void delegate_Set_Progress_CH(int n_iTotal_Cnt, int n_iCur_Cnt);
        private void Set_Progress_CH(int n_iTotal_Cnt, int n_iCur_Cnt)
        {
            if (this.InvokeRequired)
            {
                var d = new delegate_Set_Progress_CH(Set_Progress_CH);
                this.Invoke(d, new object[] { n_iTotal_Cnt, n_iCur_Cnt });
            }
            else
            {
                prog_CH.Minimum = 0;
                prog_CH.Maximum = n_iTotal_Cnt;

                prog_CH.Value = n_iCur_Cnt;
            }
        }

        private void tbt_Schedule_View_Click(object sender, EventArgs e)
        {
            if(m_sSchedule_Path != null && m_sSchedule_Path.Length > 0)
            {
                frmSchedule_Viewer n_frmScheduleViewer = new frmSchedule_Viewer(m_sSchedule_Path);
                Set_Parent_Center_Location(n_frmScheduleViewer);
            }
            else
            {
                MessageBox.Show("No work information has been selected.\nPlease check and proceed.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void MainMenu_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem n_MenuItem = (ToolStripMenuItem)sender;
            string n_sTag = n_MenuItem.Tag.ToString();

            switch(n_sTag)
            {
                case Menu_Type.File_Path:
                    Set_Data_Directory();
                    break;
                case Menu_Type.File_Exit:
                    this.Close();
                    break;
                case Menu_Type.View_Sch:
                    tbt_Schedule_View_Click(tbt_Schedule_View, EventArgs.Empty);
                    break;
                case Menu_Type.View_Res:
                    tbc_Work_Data.SelectedIndex = (int)TabPage_Type.Res;
                    break;
                case Menu_Type.View_Cyc:
                    tbc_Work_Data.SelectedIndex = (int)TabPage_Type.Cyc;
                    break;
                case Menu_Type.View_ACI:
                    tbc_Work_Data.SelectedIndex = (int)TabPage_Type.ACI;
                    break;
                case Menu_Type.View_DAQ:
                    tbc_Work_Data.SelectedIndex = (int)TabPage_Type.DAQ;
                    break;
                case Menu_Type.Info_APP:
                    Show_About();
                    break;
            }
        }

        private void Set_Data_Directory()
        {
            FolderBrowserDialog n_dlg = new FolderBrowserDialog();
            n_dlg.SelectedPath = m_clsAppSet.DATA_PATH.Data_Path;
            n_dlg.Description = "Set the data storage path that ABT v2 generates.";

            if (n_dlg.ShowDialog() == DialogResult.OK)
            {
                Data_Path_Set n_Set = new Data_Path_Set();
                n_Set.Data_Path_Use = true;
                n_Set.Data_Path = n_dlg.SelectedPath;

                m_clsAppSet.DATA_PATH = n_Set;
                m_clsAppSet.Save_App_Setting();

                Sche_List_Load();
            }
        }

        private void Show_About()
        {
            frmAbout n_frmAbout = new frmAbout();
            Set_Parent_Center_Location(n_frmAbout);
        }

        private void Set_Parent_Center_Location(Form n_SetForm)
        {
            Form n_Form = Application.OpenForms[n_SetForm.Name];

            Point n_MainCenter = MainForm_Center;

            if (n_Form != null)
            {
                n_Form.Location = new Point(n_MainCenter.X - (n_Form.Width / 2), n_MainCenter.Y - (n_Form.Height / 2));
                n_Form.Activate();
            }
            else
            {
                n_SetForm.StartPosition = FormStartPosition.Manual;
                n_SetForm.Location = new Point(n_MainCenter.X - (n_SetForm.Width / 2), n_MainCenter.Y - (n_SetForm.Height / 2));

                n_SetForm.Show();
            }
        }

        private void MainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit the program?", "ABT v2 Analyzer", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void bt_Work_List_Refresh_Click(object sender, EventArgs e)
        {
            Sche_List_Load();
        }
    }
}