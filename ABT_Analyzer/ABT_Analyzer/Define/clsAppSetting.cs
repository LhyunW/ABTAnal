using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Data;
using System.Drawing;

namespace ABT_Analyzer
{
    public class clsAppSetting
    {
        MainFrame m_MainFrame;

        string m_sFilePath;

        DataSet m_App_Set;

        readonly string m_dt_Nm_Graph_Set_RealTime  = "Graph_Set_RealTime";
        readonly string m_dt_Nm_File_Path           = "App_Set_Path";

        Graph_Set m_st_G_Set;

        public Graph_Set GRAPH_SET
        {
            get
            {
                return m_st_G_Set;
            }
            set
            {
                m_st_G_Set = value;
            }
        }

        Data_Path_Set m_st_Path_Set;

        public Data_Path_Set DATA_PATH
        {
            get
            {
                return m_st_Path_Set;
            }
            set
            {
                m_st_Path_Set = value;
            }
        }

        public clsAppSetting(MainFrame n_MainFrame)
        {
            m_MainFrame = n_MainFrame;
            m_sFilePath = m_MainFrame.App_StartPath + "\\App_Setting.xml";

            m_st_G_Set = new Graph_Set();
            m_st_G_Set.Init_Val();

            m_st_Path_Set = new Data_Path_Set();
            m_st_Path_Set.Init_Val();

            Read_App_Setting();
        }

        private void Read_App_Setting()
        {
            if (!File.Exists(m_sFilePath))   // 해당 설정 파일이 없을 경우
            {
                string n_Define_Path = m_MainFrame.App_StartPath + "\\Define\\Define_App_Setting.xml";
                File.Copy(n_Define_Path, m_sFilePath);
            }

            if (m_App_Set == null)
            {
                m_App_Set = new DataSet();
            }

            m_App_Set.ReadXml(m_sFilePath);

            //+ Graph Setting
            DataTable n_dt_G_Set = m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].DefaultView.ToTable();

            if (n_dt_G_Set != null && n_dt_G_Set.Rows.Count > 0)
            {
                bool.TryParse(n_dt_G_Set.Rows[0]["Grid_Use"].ToString(), out m_st_G_Set.Grid_Use);

                double.TryParse(n_dt_G_Set.Rows[0]["Volt_Min"].ToString(), out m_st_G_Set.Volt_Min);
                double.TryParse(n_dt_G_Set.Rows[0]["Volt_Max"].ToString(), out m_st_G_Set.Volt_Max);
                int.TryParse(n_dt_G_Set.Rows[0]["Volt_Color_R"].ToString(), out m_st_G_Set.Volt_Color_R);
                int.TryParse(n_dt_G_Set.Rows[0]["Volt_Color_G"].ToString(), out m_st_G_Set.Volt_Color_G);
                int.TryParse(n_dt_G_Set.Rows[0]["Volt_Color_B"].ToString(), out m_st_G_Set.Volt_Color_B);

                if (m_st_G_Set.Volt_Color_R >= 0 && m_st_G_Set.Volt_Color_G >= 0 && m_st_G_Set.Volt_Color_B >= 0)
                {
                    m_st_G_Set.Volt_Color = Color.FromArgb(m_st_G_Set.Volt_Color_R, m_st_G_Set.Volt_Color_G, m_st_G_Set.Volt_Color_B);
                }
                else
                {
                    m_st_G_Set.Volt_Color = Color.Transparent;
                }

                double.TryParse(n_dt_G_Set.Rows[0]["Curr_Min"].ToString(), out m_st_G_Set.Curr_Min);
                double.TryParse(n_dt_G_Set.Rows[0]["Curr_Max"].ToString(), out m_st_G_Set.Curr_Max);
                int.TryParse(n_dt_G_Set.Rows[0]["Curr_Color_R"].ToString(), out m_st_G_Set.Curr_Color_R);
                int.TryParse(n_dt_G_Set.Rows[0]["Curr_Color_G"].ToString(), out m_st_G_Set.Curr_Color_G);
                int.TryParse(n_dt_G_Set.Rows[0]["Curr_Color_B"].ToString(), out m_st_G_Set.Curr_Color_B);

                if (m_st_G_Set.Curr_Color_R >= 0 && m_st_G_Set.Curr_Color_G >= 0 && m_st_G_Set.Curr_Color_B >= 0)
                {
                    m_st_G_Set.Curr_Color = Color.FromArgb(m_st_G_Set.Curr_Color_R, m_st_G_Set.Curr_Color_G, m_st_G_Set.Curr_Color_B);
                }
                else
                {
                    m_st_G_Set.Curr_Color = Color.Transparent;
                }

                double.TryParse(n_dt_G_Set.Rows[0]["Capa_Min"].ToString(), out m_st_G_Set.Capa_Min);
                double.TryParse(n_dt_G_Set.Rows[0]["Capa_Max"].ToString(), out m_st_G_Set.Capa_Max);
                int.TryParse(n_dt_G_Set.Rows[0]["Capa_Color_R"].ToString(), out m_st_G_Set.Capa_Color_R);
                int.TryParse(n_dt_G_Set.Rows[0]["Capa_Color_G"].ToString(), out m_st_G_Set.Capa_Color_G);
                int.TryParse(n_dt_G_Set.Rows[0]["Capa_Color_B"].ToString(), out m_st_G_Set.Capa_Color_B);

                if (m_st_G_Set.Capa_Color_R >= 0 && m_st_G_Set.Capa_Color_G >= 0 && m_st_G_Set.Capa_Color_B >= 0)
                {
                    m_st_G_Set.Capa_Color = Color.FromArgb(m_st_G_Set.Capa_Color_R, m_st_G_Set.Capa_Color_G, m_st_G_Set.Capa_Color_B);
                }
                else
                {
                    m_st_G_Set.Capa_Color = Color.Transparent;
                }
            }
            //-

            //+ App Setting File Path
            DataTable n_dt_F_Set = m_App_Set.Tables[m_dt_Nm_File_Path].DefaultView.ToTable();

            if (n_dt_F_Set != null && n_dt_F_Set.Rows.Count > 0)
            {
                bool.TryParse(n_dt_F_Set.Rows[0]["Data_Path_Use"].ToString(), out m_st_Path_Set.Data_Path_Use);
                m_st_Path_Set.Data_Path = n_dt_F_Set.Rows[0]["Data_Path"].ToString();
            }
        }

        public void Save_App_Setting()
        {
            if (m_App_Set != null)
            {
                //+ 설비 사용 유무 Set
                if (m_App_Set.Tables.Contains(m_dt_Nm_Graph_Set_RealTime))
                {
                    if (m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].Rows.Count > 0)
                    {
                        m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].Rows.Clear();
                        m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].AcceptChanges();
                    }

                    DataRow n_Row = m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].NewRow();

                    n_Row["Grid_Use"]       = m_st_G_Set.Grid_Use.ToString();
                    n_Row["Volt_Min"]       = m_st_G_Set.Volt_Min.ToString();
                    n_Row["Volt_Max"]       = m_st_G_Set.Volt_Max.ToString();
                    n_Row["Volt_Color_R"]   = m_st_G_Set.Volt_Color_R.ToString();
                    n_Row["Volt_Color_G"]   = m_st_G_Set.Volt_Color_G.ToString();
                    n_Row["Volt_Color_B"]   = m_st_G_Set.Volt_Color_B.ToString();

                    n_Row["Curr_Min"]       = m_st_G_Set.Curr_Min.ToString();
                    n_Row["Curr_Max"]       = m_st_G_Set.Curr_Max.ToString();
                    n_Row["Curr_Color_R"]   = m_st_G_Set.Curr_Color_R.ToString();
                    n_Row["Curr_Color_G"]   = m_st_G_Set.Curr_Color_G.ToString();
                    n_Row["Curr_Color_B"]   = m_st_G_Set.Curr_Color_B.ToString();

                    n_Row["Capa_Min"]       = m_st_G_Set.Capa_Min.ToString();
                    n_Row["Capa_Max"]       = m_st_G_Set.Capa_Max.ToString();
                    n_Row["Capa_Color_R"]   = m_st_G_Set.Capa_Color_R.ToString();
                    n_Row["Capa_Color_G"]   = m_st_G_Set.Capa_Color_G.ToString();
                    n_Row["Capa_Color_B"]   = m_st_G_Set.Capa_Color_B.ToString();

                    m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].Rows.Add(n_Row);
                    m_App_Set.Tables[m_dt_Nm_Graph_Set_RealTime].AcceptChanges();
                }
                //-

                //+ Data Path Set
                if (m_App_Set.Tables.Contains(m_dt_Nm_File_Path))
                {
                    if (m_App_Set.Tables[m_dt_Nm_File_Path].Rows.Count > 0)
                    {
                        m_App_Set.Tables[m_dt_Nm_File_Path].Rows.Clear();
                        m_App_Set.Tables[m_dt_Nm_File_Path].AcceptChanges();
                    }

                    DataRow n_Row = m_App_Set.Tables[m_dt_Nm_File_Path].NewRow();

                    n_Row["Data_Path_Use"]  = m_st_Path_Set.Data_Path_Use.ToString();
                    n_Row["Data_Path"]      = m_st_Path_Set.Data_Path;

                    m_App_Set.Tables[m_dt_Nm_File_Path].Rows.Add(n_Row);
                    m_App_Set.Tables[m_dt_Nm_File_Path].AcceptChanges();
                }
                //-

                m_App_Set.WriteXml(m_sFilePath);
            }
        }
    }

    public struct Graph_Set
    {
		public bool Grid_Use;
		public double Volt_Min;
		public double Volt_Max;
		public int Volt_Color_R;
		public int Volt_Color_G;
		public int Volt_Color_B;
        public Color Volt_Color;
		public double Curr_Min;
		public double Curr_Max;
		public int Curr_Color_R;
		public int Curr_Color_G;
		public int Curr_Color_B;
        public Color Curr_Color;
        public double Capa_Min;
		public double Capa_Max;
		public int Capa_Color_R;
		public int Capa_Color_G;
		public int Capa_Color_B;
        public Color Capa_Color;

        public void Init_Val()
        {
            Grid_Use        = false;
            Volt_Min        = -1;
            Volt_Max        = -1;
            Volt_Color_R    = -1;
            Volt_Color_G    = -1;
            Volt_Color_B    = -1;
            Volt_Color      = Color.Transparent;
            Curr_Min        = -1;
            Curr_Max        = -1;
            Curr_Color_R    = -1;
            Curr_Color_G    = -1;
            Curr_Color_B    = -1;
            Curr_Color      = Color.Transparent;
            Capa_Min        = -1;
            Capa_Max        = -1;
            Capa_Color_R    = -1;
            Capa_Color_G    = -1;
            Capa_Color_B    = -1;
            Capa_Color      = Color.Transparent;
        }
    }

    public struct Data_Path_Set
    {
        public bool     Data_Path_Use;
        public string   Data_Path;

        public void Init_Val()
        {
            Data_Path_Use   = false;
            Data_Path       = string.Empty;
        }
    }
}