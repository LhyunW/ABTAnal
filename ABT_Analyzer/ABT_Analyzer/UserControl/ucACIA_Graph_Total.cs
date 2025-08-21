using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ScottPlot;
using ScottPlot.Plottable;
using ScottPlot.Renderable;

using System.IO;

namespace ABT_Analyzer
{
    public partial class ucACIA_Graph_Total : UserControl
    {
        readonly string[] m_Cols = { "No.", "Time(s)", "Freq(Hz)", "Z_re(mOhm)", "Z_im(mOhm)", "Z_mag(mOhm)", "Z_phase(degree)", "Vdc(V)", "Temp(C)" };

        readonly string[] m_Bode_X_Label = { "10" + "\u207B" + "\u00B9", "10" + "\u2070", "10" + "\u00B9", "10" + "\u00B2", "10" + "\u00B3", "10" + "\u2074" };
        readonly double[] m_Bode_X_Label_Pos = { 0, 10, 20, 30, 40, 50 };

        readonly string[] m_Mag_Y_Label = { "10" + "\u207B" + "\u00B9", "10" + "\u207B" + "\u00B2", "10" + "\u207B" + "\u00B3" };
        double[] m_Mag_Y_Label_Pos = new double[3];

        MainFrame m_MainFrame;

        ACIA_Graph_Type m_Graph_Type;

        List<DataTable> m_DataTable;
        string m_sCH;

        Plot m_Plot;

        string m_sX_Txt;
        string m_sY_Txt;

        string m_sCol_X;
        string m_sCol_Y;

        List<double[]> m_dVal_X;
        List<double[]> m_dVal_Y;

        List<ScatterPlotDraggable> m_Signal_Plot;

        public ucACIA_Graph_Total(MainFrame n_MainFrame, ACIA_Graph_Type n_Type, List<DataTable> n_DataTable, string n_sCH)
        {
            InitializeComponent();

            m_MainFrame = n_MainFrame;

            m_Graph_Type = n_Type;

            m_DataTable = n_DataTable;

            m_sCH = n_sCH;

            m_dVal_X = new List<double[]>();
            m_dVal_Y = new List<double[]>();

            m_Signal_Plot = new List<ScatterPlotDraggable>();
        }

        private void ucACIA_Graph_Load(object sender, EventArgs e)
        {
            Init_Graph();

            switch (m_Graph_Type)
            {
                case ACIA_Graph_Type.Nyquist:
                    m_sX_Txt = "Z_re [mΩ]";
                    m_sY_Txt = "Z_im [mΩ]";

                    m_sCol_X = m_Cols[3];
                    m_sCol_Y = m_Cols[4];
                    Draw_Graph_Nyquist();
                    break;
                case ACIA_Graph_Type.Bode_Z:
                    m_sX_Txt = "Freq(㎐)";
                    m_sY_Txt = "Z(mΩ)";

                    m_sCol_X = m_Cols[2];
                    m_sCol_Y = m_Cols[5];
                    Draw_Graph_Bode_Mag();
                    break;
                case ACIA_Graph_Type.Bode_phase:
                    m_sX_Txt = "Freq [㎐]";
                    m_sY_Txt = "Z_phase [˚]";

                    m_sCol_X = m_Cols[2];
                    m_sCol_Y = m_Cols[6];
                    Draw_Graph_Bode_phase();
                    break;
            }
        }

        private void Init_Graph()
        {
            Graph_ACIA.Configuration.RightClickDragZoom = false;
            Graph_ACIA.Configuration.MiddleClickAutoAxis = false;
            Graph_ACIA.Configuration.MiddleClickDragZoom = false;

            Graph_ACIA.RightClicked -= Graph_ACIA.DefaultRightClickEvent;

            Graph_ACIA.RightClicked += CustomRightClickEvent;
        }

        private void Draw_Graph_Nyquist()
        {
            m_Plot = new Plot(1000, 800);

            m_Plot.XAxis.Label(m_sX_Txt);
            m_Plot.YAxis.Label(m_sY_Txt);

            m_Plot.Clear();

            m_Plot.YAxis.TickLabelNotation(invertSign: true);

            double n_dY_Min = -1;
            double n_dY_Max = -1;

            double n_dX_Min = -1;
            double n_dX_Max = -1;

            for (int i = 0; i < m_DataTable.Count; i++)
            {
                double[] n_dVal_X = new double[m_DataTable[i].Rows.Count];
                double[] n_dVal_Y = new double[m_DataTable[i].Rows.Count];

                for (int k = 0; k < m_DataTable[i].Rows.Count; k++)
                {
                    n_dVal_X[k] = -1;
                    n_dVal_Y[k] = -1;

                    double.TryParse(m_DataTable[i].Rows[k][m_sCol_X].ToString(), out n_dVal_X[k]);
                    double.TryParse(m_DataTable[i].Rows[k][m_sCol_Y].ToString(), out n_dVal_Y[k]);

                    if (m_Graph_Type == ACIA_Graph_Type.Nyquist)
                    {
                        n_dVal_Y[k] = n_dVal_Y[k] * -1;

                        if (i == 0)
                        {
                            n_dX_Min = n_dVal_X[k];
                            n_dX_Max = n_dVal_X[k];

                            n_dY_Min = n_dVal_Y[k];
                            n_dY_Max = n_dVal_Y[k];
                        }
                        else
                        {
                            if (n_dX_Min > n_dVal_X[k])
                            {
                                n_dX_Min = n_dVal_X[k];
                            }

                            if (n_dX_Max < n_dVal_X[k])
                            {
                                n_dX_Max = n_dVal_X[k];
                            }

                            if (n_dY_Min > n_dVal_Y[k])
                            {
                                n_dY_Min = n_dVal_Y[k];
                            }

                            if (n_dY_Max < n_dVal_Y[k])
                            {
                                n_dY_Max = n_dVal_Y[k];
                            }
                        }
                    }
                }

                m_dVal_X.Add(n_dVal_X);
                m_dVal_Y.Add(n_dVal_Y);

                ScatterPlotDraggable n_Signal_Point = new ScatterPlotDraggable(m_dVal_X[i], m_dVal_Y[i]);
                n_Signal_Point.MarkerSize = 5;
                n_Signal_Point.DragEnabled = false;
                n_Signal_Point.Color = Graph_ACIA.Plot.Palette.GetColor(i);

                m_Plot.Add(n_Signal_Point);
                m_Signal_Plot.Add(n_Signal_Point);
            }

            double n_dY_Avg = (n_dY_Max + n_dY_Min) / 2;
            double n_dX_Avg = (n_dX_Max + n_dX_Min) / 2;

            double n_dPlus_Range = n_dX_Avg + (n_dY_Max - n_dY_Avg) + (n_dX_Max - n_dX_Avg);
            double n_dMinus_Range = n_dX_Avg - (n_dY_Avg - n_dY_Min) - (n_dX_Max - n_dX_Min);

            m_Plot.SetAxisLimitsX(xMin: n_dMinus_Range, xMax: n_dPlus_Range);

            tss_Shift_Chart_Data.Visible = true;
            tsb_Shift_Chart_Data.Visible = true;

            m_Plot.AddHorizontalLine(0, Color.DimGray);
            m_Plot.AddVerticalLine(0, Color.DimGray);

            this.Graph_ACIA.Reset(m_Plot);
            this.Graph_ACIA.Refresh();
        }

        private void Draw_Graph_Bode_Mag()
        {
            m_Plot = new Plot(1000, 800);

            m_Plot.XAxis.Label(m_sX_Txt);
            m_Plot.YAxis.Label(m_sY_Txt);

            m_Plot.Clear();

            double n_dY_Min = -1;
            double n_dY_Max = -1;

            double n_dX_Min = -1;
            double n_dX_Max = -1;

            for (int i = 0; i < m_DataTable.Count; i++)
            {
                double[] n_dVal_X = new double[m_DataTable[i].Rows.Count];
                double[] n_dVal_Y = new double[m_DataTable[i].Rows.Count];

                for (int k = 0; k < m_DataTable[i].Rows.Count; k++)
                {
                    n_dVal_X[k] = -1;
                    n_dVal_Y[k] = -1;

                    double.TryParse(m_DataTable[i].Rows[k][m_sCol_X].ToString(), out n_dVal_X[k]);
                    double.TryParse(m_DataTable[i].Rows[k][m_sCol_Y].ToString(), out n_dVal_Y[k]);

                    n_dVal_X[k] = GetXCoord(n_dVal_X[k]);

                    if (i == 0)
                    {
                        Get_Min_Max(n_dVal_Y[i], n_dY_Max, n_dY_Min, out n_dY_Max, out n_dY_Min, true);
                        Get_Min_Max(n_dVal_X[i], n_dX_Max, n_dX_Min, out n_dX_Max, out n_dX_Min, true);
                    }
                    else
                    {
                        Get_Min_Max(n_dVal_Y[i], n_dY_Max, n_dY_Min, out n_dY_Max, out n_dY_Min);
                        Get_Min_Max(n_dVal_X[i], n_dX_Max, n_dX_Min, out n_dX_Max, out n_dX_Min);
                    }
                }

                double n_dExp_add = 3;

                if (n_dY_Max > 10000)
                {
                    n_dExp_add = -3;
                }
                else if (n_dY_Max > 1000)
                {
                    n_dExp_add = -2;
                }
                else if (n_dY_Max > 100)
                {
                    n_dExp_add = -1;
                }
                else if (n_dY_Max > 10)
                {
                    n_dExp_add = 0;
                }
                else if (n_dY_Max > 1)
                {
                    n_dExp_add = 1;
                }
                else if (n_dY_Max > 0.1)
                {
                    n_dExp_add = 2;
                }
                else
                {
                    n_dExp_add = 3;
                }

                for (int k = 0; k < n_dVal_Y.Length; k++)
                {
                    n_dVal_Y[k] = GetYCoord_Mag(n_dVal_Y[k], n_dExp_add);

                    if (k == 0)
                    {
                        Get_Min_Max(n_dVal_Y[k], n_dY_Max, n_dY_Min, out n_dY_Max, out n_dY_Min, true);
                    }
                    else
                    {
                        Get_Min_Max(n_dVal_Y[k], n_dY_Max, n_dY_Min, out n_dY_Max, out n_dY_Min);
                    }
                }

                List<double> n_dVal_X_Reverse = Enumerable.Reverse(n_dVal_X).ToList();
                List<double> n_dVal_Y_Reverse = Enumerable.Reverse(n_dVal_Y).ToList();

                m_dVal_X.Add(n_dVal_X_Reverse.ToArray());
                m_dVal_Y.Add(n_dVal_Y_Reverse.ToArray());

                ScatterPlotDraggable n_Signal_Point = new ScatterPlotDraggable(n_dVal_X_Reverse.ToArray(), n_dVal_Y_Reverse.ToArray());
                n_Signal_Point.MarkerSize = 5;
                n_Signal_Point.DragEnabled = false;
                n_Signal_Point.Color = Graph_ACIA.Plot.Palette.GetColor(i);

                m_Plot.Add(n_Signal_Point);
                m_Signal_Plot.Add(n_Signal_Point);
            }

            m_Plot.SetAxisLimitsY(yMin: n_dY_Min - 90, yMax: n_dY_Max + 5);
            m_Plot.SetAxisLimitsX(xMin: 0, xMax: 55);

            m_Mag_Y_Label_Pos[0] = n_dY_Max + 5;
            m_Mag_Y_Label_Pos[1] = ((n_dY_Max + 5) + (n_dY_Min - 90)) / 2;
            m_Mag_Y_Label_Pos[2] = n_dY_Min - 90;

            m_Plot.XAxis.ManualTickPositions(m_Bode_X_Label_Pos.ToArray(), m_Bode_X_Label);
            m_Plot.YAxis.ManualTickPositions(m_Mag_Y_Label_Pos.ToArray(), m_Mag_Y_Label);

            this.Graph_ACIA.Reset(m_Plot);
            this.Graph_ACIA.Refresh();
        }

        private void Draw_Graph_Bode_phase()
        {
            m_Plot = new Plot(1000, 800);

            m_Plot.Clear();

            m_Plot.XAxis.Label(m_sX_Txt);
            m_Plot.YAxis.Label(m_sY_Txt);

            double n_dY_Min = -1;
            double n_dY_Max = -1;

            double n_dX_Min = -1;
            double n_dX_Max = -1;

            double n_dY_Min_Disp = -1;
            double n_dY_Max_Disp = -1;

            for (int i = 0; i < m_DataTable.Count; i++)
            {
                double[] n_dVal_X = new double[m_DataTable[i].Rows.Count];
                double[] n_dVal_Y = new double[m_DataTable[i].Rows.Count];

                for (int k = 0; k < m_DataTable[i].Rows.Count; k++)
                {
                    n_dVal_X[k] = -1;
                    n_dVal_Y[k] = -1;

                    double.TryParse(m_DataTable[i].Rows[k][m_sCol_X].ToString(), out n_dVal_X[k]);
                    double.TryParse(m_DataTable[i].Rows[k][m_sCol_Y].ToString(), out n_dVal_Y[k]);

                    n_dVal_X[k] = GetXCoord(n_dVal_X[k]);

                    if (k == 0)
                    {
                        Get_Min_Max(n_dVal_Y[k], n_dY_Max, n_dY_Min, out n_dY_Max, out n_dY_Min, true);
                        Get_Min_Max(n_dVal_X[k], n_dX_Max, n_dX_Min, out n_dX_Max, out n_dX_Min, true);
                    }
                    else
                    {
                        Get_Min_Max(n_dVal_Y[k], n_dY_Max, n_dY_Min, out n_dY_Max, out n_dY_Min);
                        Get_Min_Max(n_dVal_X[k], n_dX_Max, n_dX_Min, out n_dX_Max, out n_dX_Min);
                    }
                }

                for (int k = 0; k < n_dVal_Y.Length; k++)
                {
                    n_dVal_Y[k] = GetYCoord_Phase(n_dY_Max, n_dY_Min, n_dVal_Y[k]) * -1;

                    if (k == 0)
                    {
                        Get_Min_Max(n_dVal_Y[k], n_dY_Max_Disp, n_dY_Min_Disp, out n_dY_Max_Disp, out n_dY_Min_Disp, true);
                    }
                    else
                    {
                        Get_Min_Max(n_dVal_Y[k], n_dY_Max_Disp, n_dY_Min_Disp, out n_dY_Max_Disp, out n_dY_Min_Disp);
                    }
                }

                List<double> n_dVal_X_Reverse = Enumerable.Reverse(n_dVal_X).ToList();
                List<double> n_dVal_Y_Reverse = Enumerable.Reverse(n_dVal_Y).ToList();

                m_dVal_X.Add(n_dVal_X_Reverse.ToArray());
                m_dVal_Y.Add(n_dVal_Y_Reverse.ToArray());

                ScatterPlotDraggable n_Signal_Point = new ScatterPlotDraggable(n_dVal_X_Reverse.ToArray(), n_dVal_Y_Reverse.ToArray());
                n_Signal_Point.MarkerSize = 5;
                n_Signal_Point.DragEnabled = false;
                n_Signal_Point.Color = Graph_ACIA.Plot.Palette.GetColor(i);

                m_Plot.Add(n_Signal_Point);
                m_Signal_Plot.Add(n_Signal_Point);
            }

            m_Plot.AddHorizontalLine(0, Color.DimGray);

            m_Plot.YAxis.TickLabelNotation(invertSign: true);

            m_Plot.SetAxisLimitsY(yMin: n_dY_Min_Disp - 300, yMax: n_dY_Max_Disp + 10);
            m_Plot.SetAxisLimitsX(xMin: 0, xMax: 55);

            m_Plot.XAxis.ManualTickPositions(m_Bode_X_Label_Pos.ToArray(), m_Bode_X_Label);

            this.Graph_ACIA.Reset(m_Plot);
            this.Graph_ACIA.Refresh();
        }

        private void Get_Min_Max(double n_dVal, double n_dMax, double n_dMin, out double n_dMax_Ret, out double n_dMin_Ret, bool n_bFirst = false)
        {
            if (n_bFirst)
            {
                n_dMin_Ret = n_dVal;
                n_dMax_Ret = n_dVal;
            }
            else
            {
                if (n_dMin > n_dVal)
                {
                    n_dMin_Ret = n_dVal;
                }
                else
                {
                    n_dMin_Ret = n_dMin;
                }

                if (n_dMax < n_dVal)
                {
                    n_dMax_Ret = n_dVal;
                }
                else
                {
                    n_dMax_Ret = n_dMax;
                }
            }
        }

        private double GetXCoord(double n_dFeq_Val)
        {
            double n_dRet = 0.0;

            try
            {
                n_dRet = 1 + Math.Log10(n_dFeq_Val);
                n_dRet = n_dRet * 10;

                return n_dRet;
            }
            catch
            {
                return (-1);
            }
        }

        private double GetYCoord_Mag(double n_dMag_Val, double n_dExp_add)
        {
            double n_dRet = 0.0;

            try
            {
                n_dRet = Math.Log10(n_dMag_Val);
                n_dRet = n_dRet + n_dExp_add;
                n_dRet = n_dRet * 10;

                return n_dRet;
            }
            catch
            {
                return (-1);
            }
        }

        private double GetYCoord_Phase(double n_dMax, double n_dMin, double n_dPhase_Val)
        {
            double n_dRet_Val = 0f;
            double n_dOffset = 0f;

            double n_dCoordSub = 12.5;

            try
            {
                n_dOffset = Math.Abs(n_dMin / n_dCoordSub);

                if (n_dMax == n_dMin)
                {
                    return 0;
                }

                n_dRet_Val = n_dOffset + (n_dPhase_Val / (n_dMax - n_dMin)) * ((int)(n_dMax - n_dMin) / n_dCoordSub);

                return n_dRet_Val;
            }
            catch
            {
                return -1;
            }
        }

        private void CustomRightClickEvent(object sender, EventArgs e)
        {
            ContextMenuStrip n_PopMenu_Graph = new ContextMenuStrip();
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Export Chart Image",    null, new EventHandler(Export_Chart_Image)));
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Copy Chart Image",      null, new EventHandler(Copy_Chart_Image)));
            n_PopMenu_Graph.Items.Add(new ToolStripSeparator());
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Export Chart Data",     null, new EventHandler(Export_Chart_Data)));
            n_PopMenu_Graph.Items.Add(new ToolStripSeparator());
            n_PopMenu_Graph.Items.Add(new ToolStripMenuItem("Graph Shift Set",       null, new EventHandler(Shift_Chart_Data)));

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

        private void Shift_Chart_Data(object sender, EventArgs e)
        {
            Shift_Chart_Data();
        }

        private void tsb_Export_Chart_Image_Click(object sender, EventArgs e)
        {
            Export_Chart_Image();
        }

        private void tsb_Copy_Chart_Image_Click(object sender, EventArgs e)
        {
            Copy_Chart_Image();
        }

        private void tsb_Export_Chart_Data_Click(object sender, EventArgs e)
        {
            Export_Chart_Data();
        }

        private void tsb_Shift_Chart_Data_Click(object sender, EventArgs e)
        {
            Shift_Chart_Data();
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
            System.Drawing.Image n_Image = m_Plot.GetBitmap();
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

                for (int i = 0; i < m_DataTable.Count; i++)
                {
                    n_StreamWriter.WriteLine("Work No:" + i.ToString("00"));

                    string n_sWriteHeader = string.Join(",", m_DataTable[i].Columns.Cast<object>());
                    n_StreamWriter.WriteLine(n_sWriteHeader);

                    foreach (DataRow n_Data in m_DataTable[i].Rows)
                    {
                        string n_sWriteLine = string.Join(",", n_Data.ItemArray.Cast<object>());
                        n_StreamWriter.WriteLine(n_sWriteLine);
                    }

                    n_StreamWriter.WriteLine("");
                    n_StreamWriter.WriteLine("");
                }

                n_StreamWriter.Close();
                n_FileStream.Close();

                MessageBox.Show("Successfully saved graph data.", "ABT v2 Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Shift_Chart_Data()
        {
            frmShift_Set n_frmShift_Set = new frmShift_Set();
            n_frmShift_Set.StartPosition = FormStartPosition.CenterParent;

            if (n_frmShift_Set.ShowDialog() == DialogResult.OK)
            {
                Shift_Graph(n_frmShift_Set.Get_Shift_X, n_frmShift_Set.Get_Shift_Y);
            }
        }

        private void Shift_Graph(double n_dX, double n_dY)
        {
            if (m_dVal_X != null && m_dVal_X.Count > 0)
            {
                for (int i = 0; i < m_dVal_X.Count; i++)
                {
                    for (int k = 0; k < m_dVal_X[i].Length; k++)
                    {
                        m_dVal_X[i][k] = m_dVal_X[i][k] + n_dX;
                    }
                }
            }

            if (m_dVal_Y != null && m_dVal_Y.Count > 0)
            {
                for (int i = 0; i < m_dVal_Y.Count; i++)
                {
                    for (int k = 0; k < m_dVal_Y[i].Length; k++)
                    {
                        m_dVal_Y[i][k] = m_dVal_Y[i][k] + (n_dY * -1);
                    }
                }
            }

            m_Plot.Render();
            Graph_ACIA.Refresh();
        }

        private void tsb_Sel_Chart_Line_Click(object sender, EventArgs e)
        {

            if (m_Signal_Plot != null && m_Signal_Plot.Count > 0)
            {
                List<bool> n_Visiable = new List<bool>();

                for(int i = 0; i < m_Signal_Plot.Count; i++)
                {
                    n_Visiable.Add(m_Signal_Plot[i].IsVisible);
                }

                frmSel_GraphLine n_frmSel_GraphLine = new frmSel_GraphLine(n_Visiable);
                n_frmSel_GraphLine.StartPosition = FormStartPosition.CenterParent;

                if (n_frmSel_GraphLine.ShowDialog() == DialogResult.OK)
                {
                    n_Visiable = n_frmSel_GraphLine.IS_Visialbe;

                    for (int i = 0; i < m_Signal_Plot.Count; i++)
                    {
                        m_Signal_Plot[i].IsVisible = n_Visiable[i];
                    }

                    Graph_ACIA.Refresh();
                }
            }
        }
    }
}
