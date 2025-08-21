using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.IO;

using ScottPlot;
using ScottPlot.Plottable;
using ScottPlot.Renderable;

namespace ABT_Analyzer
{
    public partial class ucCycler : UserControl
    {
        MainFrame m_MainFrame;

        string m_sCH;

        Dictionary<Cyc_Type, FileInfo> m_Data_Info;

        /// <summary>
        /// 생성할 DataTable의 Column 리스트 및 이름
        /// </summary>
        readonly string[] m_Cols   = { "Timestamp", "Step", "Mode", "Voltage(V)", "Current(A)", "Capacity(Ah)", "Energy(Wh)", "Temp(℃)" };

        DataTable m_Raw_Data;
        DataTable m_End_Data;

        Plot m_Plot;

        SignalPlot m_SigVolt;
        SignalPlot m_SigCurr;
        SignalPlot m_SigCapa;

        Axis m_AxisVolt;
        Axis m_AxisCurr;
        Axis m_AxisCapa;

        List<double> m_dValVolt;
        List<double> m_dValCurr;
        List<double> m_dValCapa;

        HSpan m_Graph_Span;

        DataTable m_Search_Data;

        public ucCycler(MainFrame n_MainFrame, string n_sCH, Dictionary<Cyc_Type, FileInfo> n_Data_Info)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            m_sCH = n_sCH;

            m_Data_Info = n_Data_Info;

            m_Raw_Data = null;
            m_End_Data = null;

            m_Graph_Span = null;
        }

        private void ucCharger_Load(object sender, EventArgs e)
        {
            if(m_Data_Info != null && m_Data_Info.Count > 0)
            {
                m_Raw_Data = Load_Data("tb_Raw_Data", m_Data_Info[Cyc_Type.Raw_Data].FullName, true);
                m_End_Data = Load_Data("tb_End_Data", m_Data_Info[Cyc_Type.End_Data].FullName, true);

                Disp_RawData(m_Raw_Data);
                Disp_Graph(m_Raw_Data);

                Disp_EndData(m_End_Data);

                Set_SearchTime();
            }
        }

        /// <summary>
        /// CSV 파일을 읽어 DataTable 형식으로 Return
        /// </summary>
        /// <param name="n_sTableNm">생성할 Table Name</param>
        /// <param name="n_sData_Path">Load 할 CSV 파일 경로</param>
        /// <param name="n_bISFirstRowHeader">Header 존재 유무</param>
        /// <returns>CSV 파일에서 Load한 Data를 DataTable로 반환</returns>
        private DataTable Load_Data(string n_sTableNm, string n_sData_Path, bool n_bISFirstRowHeader)
        {
            DataTable n_ret_Table = null;

            if(File.Exists(n_sData_Path))
            {
                //+ 1. 신규 DataTable 생성
                n_ret_Table = new DataTable(n_sTableNm);

                for (int i = 0; i < m_Cols.Length; i++)
                {
                    n_ret_Table.Columns.Add(m_Cols[i], typeof(string));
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
                                for (int i = 0; i < m_Cols.Length; i++)
                                {
                                    n_Row[m_Cols[i]] = n_sData_Split[i];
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

        private void Disp_EndData(DataTable n_Data)
        {
            if(n_Data != null && n_Data.Rows.Count > 0)
            {
                dgv_Data_End.DataSource = n_Data;
            }
        }

        private void Disp_RawData(DataTable n_Data)
        {
            if (n_Data != null && n_Data.Rows.Count > 0)
            {
                dgv_Data_Raw.DataSource = n_Data;
            }
        }

        private void Disp_Graph(DataTable n_Data, bool n_ReLoad = false)
        {
            if (n_ReLoad)
            {
                m_dValVolt.Clear();
                m_dValCurr.Clear();
                m_dValCapa.Clear();

                for (int i = 0; i < n_Data.Rows.Count; i++)
                {
                    double n_Val_Volt = 0;
                    double n_Val_Curr = 0;
                    double n_Val_Capa = 0;
                    double n_Val_Energy = 0;

                    double.TryParse(n_Data.Rows[i][m_Cols[3]].ToString(), out n_Val_Volt);
                    double.TryParse(n_Data.Rows[i][m_Cols[4]].ToString(), out n_Val_Curr);
                    double.TryParse(n_Data.Rows[i][m_Cols[5]].ToString(), out n_Val_Capa);
                    double.TryParse(n_Data.Rows[i][m_Cols[6]].ToString(), out n_Val_Energy);

                    m_dValVolt.Add(n_Val_Volt);
                    m_dValCurr.Add(n_Val_Curr);
                    m_dValCapa.Add(n_Val_Capa);

                    dgv_Data_Raw.Rows[i].Selected = true;
                }

                Init_Graph();
            }
            else
            {
                if (m_dValVolt != null && m_dValVolt.Count > 0)
                {
                    m_dValVolt.Clear();
                }
                else
                {
                    m_dValVolt = new List<double>();
                }

                if (m_dValCurr != null && m_dValCurr.Count > 0)
                {
                    m_dValCurr.Clear();
                }
                else
                {
                    m_dValCurr = new List<double>();
                }

                if (m_dValCapa != null && m_dValCapa.Count > 0)
                {
                    m_dValCapa.Clear();
                }
                else
                {
                    m_dValCapa = new List<double>();
                }

                if (n_Data != null && n_Data.Rows.Count > 0)
                {
                    for (int i = 0; i < n_Data.Rows.Count; i++)
                    {
                        double n_Val_Volt = 0;
                        double n_Val_Curr = 0;
                        double n_Val_Capa = 0;

                        double.TryParse(n_Data.Rows[i][m_Cols[3]].ToString(), out n_Val_Volt);
                        double.TryParse(n_Data.Rows[i][m_Cols[4]].ToString(), out n_Val_Curr);
                        double.TryParse(n_Data.Rows[i][m_Cols[5]].ToString(), out n_Val_Capa);

                        m_dValVolt.Add(n_Val_Volt);
                        m_dValCurr.Add(n_Val_Curr);
                        m_dValCapa.Add(n_Val_Capa);
                    }

                    Init_Graph();
                }
            }
        }

        private void Init_Graph()
        {
            m_Plot = new Plot(1000, 800);

            m_SigVolt = m_Plot.AddSignal(m_dValVolt.ToArray());
            m_SigVolt.YAxisIndex = 0;
            m_Plot.YAxis.Label("Voltage (V)");
            m_Plot.YAxis.Color(m_SigVolt.Color);
            m_AxisVolt = m_Plot.YAxis;

            // plot another set of data using an additional axis
            m_SigCurr = m_Plot.AddSignal(m_dValCurr.ToArray());
            m_AxisCurr = m_Plot.AddAxis(ScottPlot.Renderable.Edge.Left, 2, "Current (A)", m_SigCurr.Color);
            m_SigCurr.YAxisIndex = 2;


            m_SigCapa = m_Plot.AddSignal(m_dValCapa.ToArray());
            m_AxisCapa = m_Plot.AddAxis(ScottPlot.Renderable.Edge.Right, 3, "Capacity (Ah)", m_SigCapa.Color);
            m_SigCapa.YAxisIndex = 3;

            Graph_Set n_st_G_Set = m_MainFrame.m_clsAppSet.GRAPH_SET;

            m_Plot.YAxis.LockLimits(false);                                                                                     // 전압 Y축 Auto Scale X
            m_AxisCurr.LockLimits(false);                                                                                       // 전류 Y축 Auto Scale X
            m_AxisCapa.LockLimits(false);                                                                                       // 용량 Y축 Auto Scale X

            m_Plot.SetAxisLimitsY(n_st_G_Set.Volt_Min, n_st_G_Set.Volt_Max);                                                    // 전압 Y축 Data Range 설정
            m_Plot.SetAxisLimits(yMin: n_st_G_Set.Curr_Min, yMax: n_st_G_Set.Curr_Max, yAxisIndex: m_AxisCurr.AxisIndex);       // 전류 Y축 Data Range 설정
            m_Plot.SetAxisLimits(yMin: n_st_G_Set.Capa_Min, yMax: n_st_G_Set.Capa_Max, yAxisIndex: m_AxisCapa.AxisIndex);       // 용량 Y축 Data Range 설정

            m_Plot.YAxis.LockLimits();                                                                                          // 전압 Y축 Auto Scale X
            m_AxisCurr.LockLimits();                                                                                            // 전류 Y축 Auto Scale X
            m_AxisCapa.LockLimits();                                                                                            // 용량 Y축 Auto Scale X

            m_Plot.YAxis.Color(n_st_G_Set.Volt_Color);
            m_AxisCurr.Color(n_st_G_Set.Curr_Color);
            m_AxisCapa.Color(n_st_G_Set.Capa_Color);

            m_SigVolt.Color = n_st_G_Set.Volt_Color;
            m_SigCurr.Color = n_st_G_Set.Curr_Color;
            m_SigCapa.Color = n_st_G_Set.Capa_Color;

            m_Plot.Grid(n_st_G_Set.Grid_Use);

            chb_Volt.ForeColor = n_st_G_Set.Volt_Color;
            chb_Curr.ForeColor = n_st_G_Set.Curr_Color;
            chb_Capa.ForeColor = n_st_G_Set.Capa_Color;

            m_Plot.YAxis.LockLimits();                                                      // 전압 Y축 Auto Scale X
            m_AxisCurr.LockLimits();                                                        // 전류 Y축 Auto Scale X
            m_AxisCapa.LockLimits();                                                        // 용량 Y축 Auto Scale X

            this.Graph_RawData.Reset(m_Plot);
            this.Graph_RawData.Refresh();

            // unsubscribe from the default right-click menu event
            Graph_RawData.RightClicked -= Graph_RawData.DefaultRightClickEvent;

            // add a custom right-click action
            Graph_RawData.RightClicked += CustomRightClickEvent;
        }

        private void chb_AutoFit_CheckedChanged(object sender, EventArgs e)
        {
            if (chb_AutoFit.Checked)
            {
                m_Plot.AxisAuto();

                m_Plot.XAxis.LockLimits(chb_AutoFit.Checked);
                m_Plot.YAxis.LockLimits(chb_AutoFit.Checked);
                m_AxisCurr.LockLimits(chb_AutoFit.Checked);
                m_AxisCapa.LockLimits(chb_AutoFit.Checked);

                this.Graph_RawData.Refresh();
            }
            else
            {
                m_Plot.XAxis.LockLimits(chb_AutoFit.Checked);
                m_Plot.YAxis.LockLimits(chb_AutoFit.Checked);
                m_AxisCurr.LockLimits(chb_AutoFit.Checked);
                m_AxisCapa.LockLimits(chb_AutoFit.Checked);
            }
        }

        private void chb_Volt_CheckedChanged(object sender, EventArgs e)
        {
            m_SigVolt.IsVisible = chb_Volt.Checked;
            this.Graph_RawData.Refresh();
        }

        private void chb_Curr_CheckedChanged(object sender, EventArgs e)
        {
            m_SigCurr.IsVisible = chb_Curr.Checked;
            this.Graph_RawData.Refresh();
        }

        private void chb_Capa_CheckedChanged(object sender, EventArgs e)
        {
            m_SigCapa.IsVisible = chb_Capa.Checked;
            this.Graph_RawData.Refresh();
        }

        private void CustomRightClickEvent(object sender, EventArgs e)
        {
            ContextMenuStrip n_PopMenu_Graph = new ContextMenuStrip();
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Export Chart Image", null, new EventHandler(Export_Chart_Image)));
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Copy Chart Image", null, new EventHandler(Copy_Chart_Image)));
            n_PopMenu_Graph.Items.Add(new ToolStripSeparator());
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Export Chart Data", null, new EventHandler(Export_Chart_Data)));
            n_PopMenu_Graph.Items.Add(new ToolStripSeparator());
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Setting Chart Legend", null, new EventHandler(Setting_Chart_Legend)));

            Point n_Mouse_Point = m_MainFrame.Cursor_Location;
            n_PopMenu_Graph.Show(n_Mouse_Point);
        }

        private void Export_Chart_Image(object sender, EventArgs e)
        {
            Export_Chart_Image();
        }

        private void Copy_Chart_Image(object sender, EventArgs e)
        {
            Copy_Chart_Image();
        }

        private void Export_Chart_Data(object sender, EventArgs e)
        {
            Export_Chart_Data();
        }

        private void Setting_Chart_Legend(object sender, EventArgs e)
        {
            Set_Chart_Legend();
        }

        private void tsb_Export_Chart_Click(object sender, EventArgs e)
        {
            Export_Chart_Image();
        }

        private void tsb_Copy_Chart_Click(object sender, EventArgs e)
        {
            Copy_Chart_Image();
        }

        private void tsb_Export_Data_Click(object sender, EventArgs e)
        {
            Export_Chart_Data();
        }

        private void tsb_Chart_Set_Click(object sender, EventArgs e)
        {
            Set_Chart_Legend();
        }

        private void Export_Chart_Image()
        {
            SaveFileDialog n_dlg = new SaveFileDialog();
            n_dlg.Filter = "Image File (*.png)|*.png";

            if (n_dlg.ShowDialog() == DialogResult.OK)
            {
                m_Plot.SaveFig(n_dlg.FileName);

                MessageBox.Show("The graph image has been saved successfully.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Copy_Chart_Image()
        {
            System.Drawing.Image n_Image = Graph_RawData.Plot.GetBitmap();
            Clipboard.SetImage(n_Image);

            MessageBox.Show("Completed copying the graph image.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Export_Chart_Data()
        {
            SaveFileDialog n_dlg = new SaveFileDialog();
            n_dlg.Filter = "CSV File (*.csv)|*.csv";
            n_dlg.FileName = m_sCH;

            if (n_dlg.ShowDialog() == DialogResult.OK)
            {
                FileStream n_FileStream = new FileStream(n_dlg.FileName, FileMode.Create, FileAccess.Write);
                StreamWriter n_StreamWriter = new StreamWriter(n_FileStream, Encoding.UTF8);

                string n_sWriteHeader = string.Join(",", m_Raw_Data.Columns.Cast<object>());
                n_StreamWriter.WriteLine(n_sWriteHeader);

                DataTable n_WriteData = null;

                if(m_Search_Data != null)
                {
                    n_WriteData = m_Search_Data;
                }
                else
                {
                    n_WriteData = m_Raw_Data;
                }

                foreach (DataRow n_Data in n_WriteData.Rows)
                {
                    string n_sWriteLine = string.Join(",", n_Data.ItemArray.Cast<object>());
                    n_StreamWriter.WriteLine(n_sWriteLine);
                }

                n_StreamWriter.Close();
                n_FileStream.Close();

                MessageBox.Show("Successfully saved graph data.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Set_Chart_Legend()
        {
            frmGraph_Set n_frmGraph_Set = new frmGraph_Set(m_MainFrame);
            n_frmGraph_Set.StartPosition = FormStartPosition.CenterParent;

            if (n_frmGraph_Set.ShowDialog() == DialogResult.OK)
            {
                Graph_Set n_st_G_Set = m_MainFrame.m_clsAppSet.GRAPH_SET;

                m_Plot.SetAxisLimitsY(n_st_G_Set.Volt_Min, n_st_G_Set.Volt_Max);                                                    // 전압 Y축 Data Range 설정
                m_Plot.SetAxisLimits(yMin: n_st_G_Set.Curr_Min, yMax: n_st_G_Set.Curr_Max, yAxisIndex: m_AxisCurr.AxisIndex);       // 전류 Y축 Data Range 설정
                m_Plot.SetAxisLimits(yMin: n_st_G_Set.Capa_Min, yMax: n_st_G_Set.Capa_Max, yAxisIndex: m_AxisCapa.AxisIndex);       // 용량 Y축 Data Range 설정

                m_Plot.YAxis.Color(n_st_G_Set.Volt_Color);
                m_AxisCurr.Color(n_st_G_Set.Curr_Color);
                m_AxisCapa.Color(n_st_G_Set.Capa_Color);

                m_SigVolt.Color = n_st_G_Set.Volt_Color;
                m_SigCurr.Color = n_st_G_Set.Curr_Color;
                m_SigCapa.Color = n_st_G_Set.Capa_Color;

                m_Plot.Grid(n_st_G_Set.Grid_Use);

                chb_Volt.ForeColor = n_st_G_Set.Volt_Color;
                chb_Curr.ForeColor = n_st_G_Set.Curr_Color;
                chb_Capa.ForeColor = n_st_G_Set.Capa_Color;

                m_MainFrame.m_clsAppSet.Save_App_Setting();

                m_Plot.XAxis.LockLimits(false);
                m_Plot.YAxis.LockLimits(false);
                m_AxisCurr.LockLimits(false);
                m_AxisCapa.LockLimits(false);

                Graph_RawData.Render();
            }
        }

        private void dgv_Data_End_DataSourceChanged(object sender, EventArgs e)
        {
            dgv_Data_End.AutoResizeColumns();
        }

        private void dgv_Data_End_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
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
                n_Selected_Time_End = n_GridView.Rows[n_GridView.CurrentCell.RowIndex].Cells[m_Cols[0]].Value.ToString();
                n_Selected_Time_End = n_Selected_Time_End.Substring(0, n_Selected_Time_End.Length - 3);

                n_DataRow_End = m_Raw_Data.Select(string.Format("{0} LIKE '%{1}%'", m_Cols[0], n_Selected_Time_End));

                n_iIndex_Start = 0;
                n_iIndex_End = m_Raw_Data.Rows.IndexOf(n_DataRow_End[0]);
            }
            else
            {
                try
                {
                    n_Selected_Type = n_GridView.Rows[n_GridView.CurrentCell.RowIndex - 1].Cells[m_Cols[2]].Value.ToString();
                    n_Selected_Time_Start = n_GridView.Rows[n_GridView.CurrentCell.RowIndex - 1].Cells[m_Cols[0]].Value.ToString();
                    n_Selected_Time_End = n_GridView.Rows[n_GridView.CurrentCell.RowIndex].Cells[m_Cols[0]].Value.ToString();

                    n_Selected_Time_Start = n_Selected_Time_Start.Substring(0, n_Selected_Time_Start.Length - 3);
                    n_Selected_Time_End = n_Selected_Time_End.Substring(0, n_Selected_Time_End.Length - 3);

                    n_DataRow_Start = m_Raw_Data.Select(string.Format("{0} LIKE '{1}%'", m_Cols[0], n_Selected_Time_Start));
                    n_DataRow_End = m_Raw_Data.Select(string.Format("{0} LIKE '%{1}%'", m_Cols[0], n_Selected_Time_End));

                    n_iIndex_Start = m_Raw_Data.Rows.IndexOf(n_DataRow_Start[0]);
                    n_iIndex_End = m_Raw_Data.Rows.IndexOf(n_DataRow_End[0]);
                }
                catch { }
            }

            if(m_Graph_Span == null)
            {
                m_Graph_Span = m_Plot.AddHorizontalSpan(n_iIndex_Start, n_iIndex_End);
                m_Graph_Span.Color = Color.FromArgb(50, Color.LimeGreen);
                Graph_RawData.Refresh();
            }
            else
            {
                m_Graph_Span.X1 = n_iIndex_Start;
                m_Graph_Span.X2 = n_iIndex_End;

                Graph_RawData.Refresh();
            }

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

        private void Set_SearchTime()
        {
            if (m_Raw_Data != null && m_Raw_Data.Rows.Count > 0)
            {
                DateTime n_Search_Start;
                DateTime n_Search_End;

                string n_sDate_Start    = m_Raw_Data.Rows[0][m_Cols[0]].ToString();
                string n_sDate_End      = m_Raw_Data.Rows[m_Raw_Data.Rows.Count - 1][m_Cols[0]].ToString();

                DateTime.TryParse(n_sDate_Start, out n_Search_Start);
                DateTime.TryParse(n_sDate_End, out n_Search_End);

                try
                {
                    dtp_Search_Start.Value = n_Search_Start;
                    dtp_Search_End.Value = n_Search_End;
                }
                catch { }
            }
        }

        private void bt_Search_Click(object sender, EventArgs e)
        {
            DateTime n_SearchStart = dtp_Search_Start.Value;
            DateTime n_SearchEnd = dtp_Search_End.Value;

            TimeSpan n_TimeSpan = n_SearchEnd - n_SearchStart;

            if (n_TimeSpan.TotalSeconds > 0)
            {
                if (m_Search_Data != null && m_Search_Data.Rows.Count > 0)
                {
                    m_Search_Data = null;
                }

                m_Search_Data = m_Raw_Data.Select().Where(p => (Convert.ToDateTime(p[m_Cols[0]]) >= n_SearchStart) && (Convert.ToDateTime(p[m_Cols[0]]) <= n_SearchEnd)).CopyToDataTable();
                Disp_Graph(m_Search_Data, true);
            }
            else
            {
                MessageBox.Show("You have entered an invalid search criteria.\nPlease check and proceed again.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void bt_Init_Click(object sender, EventArgs e)
        {
            m_Search_Data = null;
            Set_SearchTime();
            Disp_Graph(m_Raw_Data, true);
        }

        private void dgv_Data_Raw_DataSourceChanged(object sender, EventArgs e)
        {
            dgv_Data_Raw.AutoResizeColumns();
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

                    string n_sWriteHeader = string.Join(",", m_Cols.Cast<object>());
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
            if(dgv_Data_Raw.Rows.Count > 0 && dgv_Data_Raw.SelectedRows.Count > 0)
            {
                DataObject n_DataObject = dgv_Data_Raw.GetClipboardContent();
                
                if(n_DataObject != null)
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


