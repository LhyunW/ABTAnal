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
    public partial class ucResult : UserControl
    {
        MainFrame m_MainFrame;

        string m_sCH;

        Dictionary<Res_Type, FileInfo> m_Data_Info;

        readonly string[] m_Res_Cols = { "Timestamp", "Step", "Mode", "Voltage(V)", "Current(A)", "Capacity(Ah)", "Energy(Wh)", "Freq(Hz)", "Re(mΩ)", "Im(mΩ)", "Mag(mΩ)", "Rs(mΩ)", "Rct(mΩ)", "Temp(℃)" };

        DataTable m_Raw_Data;
        DataTable m_End_Data;

        public ucResult(MainFrame n_MainFrame, string n_sCH, Dictionary<Res_Type, FileInfo> n_Data_Info)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            m_sCH = n_sCH;

            m_Data_Info = n_Data_Info;

            m_Raw_Data = null;
            m_End_Data = null;
        }

        private void ucResult_Load(object sender, EventArgs e)
        {
            if (m_Data_Info != null && m_Data_Info.Count > 0)
            {
                m_Raw_Data = Load_Data("tb_Raw_Data", m_Data_Info[Res_Type.Raw_Data].FullName, true);
                m_End_Data = Load_Data("tb_End_Data", m_Data_Info[Res_Type.End_Data].FullName, true);

                Disp_RawData(m_Raw_Data);
                Disp_EndData(m_End_Data);
            }
        }

        private DataTable Load_Data(string n_sTableNm, string n_sData_Path, bool n_bISFirstRowHeader)
        {
            DataTable n_ret_Table = null;

            if (File.Exists(n_sData_Path))
            {
                //+ 1. 신규 DataTable 생성
                n_ret_Table = new DataTable(n_sTableNm);

                for (int i = 0; i < m_Res_Cols.Length; i++)
                {
                    n_ret_Table.Columns.Add(m_Res_Cols[i], typeof(string));
                }
                n_ret_Table.AcceptChanges();
                //-

                //+ 2. Header 유무에 따라 첫번째 Row를 버릴 건지에 대한 Check 설정
                bool n_bHeader_Pass = false;

                if (!n_bISFirstRowHeader)
                {
                    n_bHeader_Pass = true;
                }
                //-

                //+ 3. CSV 파일에 데이터를 읽어 생성한 DataTable에 Insert
                try
                {
                    //Stopwatch n_StopWatch = new Stopwatch();
                    //n_StopWatch.Start();

                    using (FileStream n_FileStream = File.Open(n_sData_Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (BufferedStream n_BufferStream = new BufferedStream(n_FileStream))
                    using (StreamReader n_StreamReader = new StreamReader(n_BufferStream))
                    {
                        string n_sRead_Line = string.Empty;

                        while ((n_sRead_Line = n_StreamReader.ReadLine()) != null)
                        {
                            string[] n_sData_Split = n_sRead_Line.Split(',');

                            if (n_bHeader_Pass)
                            {
                                DataRow n_Row = n_ret_Table.NewRow();

                                //+ CSV 파일의 Column과 Sync를 맞추면 좋지만 필요한 Data만 넣어도 됨
                                for (int i = 0; i < m_Res_Cols.Length; i++)
                                {
                                    n_Row[m_Res_Cols[i]] = n_sData_Split[i];
                                }
                                //-

                                n_ret_Table.Rows.Add(n_Row);
                            }
                            else
                            {
                                n_bHeader_Pass = true;
                            }
                        }

                        n_ret_Table.AcceptChanges();
                    }
                }
                catch { }
                //-
            }
            return n_ret_Table;
        }

        private void Disp_RawData(DataTable n_Data)
        {
            if (n_Data != null && n_Data.Rows.Count > 0)
            {
                dgv_Data_Raw.DataSource = n_Data;
            }
        }

        private void Disp_EndData(DataTable n_Data)
        {
            if (n_Data != null && n_Data.Rows.Count > 0)
            {
                dgv_Data_End.DataSource = n_Data;
            }
        }

        private void dgv_Data_End_DataSourceChanged(object sender, EventArgs e)
        {
            dgv_Data_End.AutoResizeColumns();
        }

        private void dgv_Data_Raw_DataSourceChanged(object sender, EventArgs e)
        {
            dgv_Data_Raw.AutoResizeColumns();
        }

        private void dgv_Data_End_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            DataGridView n_GridView = (DataGridView)sender;

            string n_Selected_Type = string.Empty;
            string n_Selected_Time_Start = string.Empty;
            string n_Selected_Time_End = string.Empty;

            DataRow[] n_DataRow_Start = null;
            DataRow[] n_DataRow_End = null;

            int n_iIndex_Start = -1;
            int n_iIndex_End = -1;

            if (n_GridView.CurrentCell.RowIndex == 0)
            {
                n_Selected_Time_End = n_GridView.Rows[n_GridView.CurrentCell.RowIndex].Cells[m_Res_Cols[0]].Value.ToString();
                n_Selected_Time_End = n_Selected_Time_End.Substring(0, n_Selected_Time_End.Length - 3);

                n_DataRow_End = m_Raw_Data.Select(string.Format("{0} LIKE '%{1}%'", m_Res_Cols[0], n_Selected_Time_End));

                n_iIndex_Start = 0;
                n_iIndex_End = m_Raw_Data.Rows.IndexOf(n_DataRow_End[0]);
            }
            else
            {
                try
                {
                    n_Selected_Type = n_GridView.Rows[n_GridView.CurrentCell.RowIndex - 1].Cells[m_Res_Cols[2]].Value.ToString();
                    n_Selected_Time_Start = n_GridView.Rows[n_GridView.CurrentCell.RowIndex - 1].Cells[m_Res_Cols[0]].Value.ToString();
                    n_Selected_Time_End = n_GridView.Rows[n_GridView.CurrentCell.RowIndex].Cells[m_Res_Cols[0]].Value.ToString();

                    n_Selected_Time_Start = n_Selected_Time_Start.Substring(0, n_Selected_Time_Start.Length - 3);
                    n_Selected_Time_End = n_Selected_Time_End.Substring(0, n_Selected_Time_End.Length - 3);

                    n_DataRow_Start = m_Raw_Data.Select(string.Format("{0} LIKE '{1}%'", m_Res_Cols[0], n_Selected_Time_Start));
                    n_DataRow_End = m_Raw_Data.Select(string.Format("{0} LIKE '%{1}%'", m_Res_Cols[0], n_Selected_Time_End));

                    n_iIndex_Start = m_Raw_Data.Rows.IndexOf(n_DataRow_Start[0]);
                    n_iIndex_End = m_Raw_Data.Rows.IndexOf(n_DataRow_End[0]);
                }
                catch { }

                for (int i = 0; i < dgv_Data_Raw.Rows.Count; i++)
                {
                    dgv_Data_Raw.Rows[i].Selected = false;
                }

                for (int i = n_iIndex_Start; i <= n_iIndex_End; i++)
                {
                    dgv_Data_Raw.Rows[i].Selected = true;
                }

                dgv_Data_Raw.FirstDisplayedScrollingRowIndex = n_iIndex_Start;
            }
        }

        private void tsb_RawData_Sel_Save_Click(object sender, EventArgs e)
        {
            if (dgv_Data_Raw.Rows.Count > 0 && dgv_Data_Raw.SelectedRows.Count > 0)
            {
                SaveFileDialog n_dlg = new SaveFileDialog();
                n_dlg.InitialDirectory = Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
                n_dlg.Filter = "CSV File (*.csv)|*.csv";

                if (n_dlg.ShowDialog() == DialogResult.OK)
                {
                    FileStream n_FileStream = new FileStream(n_dlg.FileName, FileMode.Create, FileAccess.Write);
                    StreamWriter n_StreamWriter = new StreamWriter(n_FileStream, Encoding.UTF8);

                    string n_sWriteHeader = string.Join(",", m_Res_Cols.Cast<object>());
                    n_StreamWriter.WriteLine(n_sWriteHeader);

                    foreach (DataGridViewRow n_Row in dgv_Data_Raw.SelectedRows)
                    {
                        List<string> n_WriteList = new List<string>();

                        for (int i = 0; i < n_Row.Cells.Count; i++)
                        {
                            n_WriteList.Add(n_Row.Cells[i].Value.ToString());
                        }
                        
                        string n_sWriteData = string.Join(",", n_WriteList.Cast<object>());
                        n_StreamWriter.WriteLine(n_sWriteData);
                    }
                    n_StreamWriter.Close();

                    MessageBox.Show("Data storage is complete.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("No data has been selected.\nPlease check and proceed again.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsb_RawData_Sel_Copy_Click(object sender, EventArgs e)
        {
            if (dgv_Data_Raw.Rows.Count > 0 && dgv_Data_Raw.SelectedRows.Count > 0)
            {
                DataObject n_DataObject = dgv_Data_Raw.GetClipboardContent();

                if (n_DataObject != null)
                {
                    Clipboard.SetDataObject(n_DataObject);
                    MessageBox.Show("Data copy completed.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to copy to clipboard.\nPlease try again.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("No data has been selected.\nPlease check and proceed again.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
