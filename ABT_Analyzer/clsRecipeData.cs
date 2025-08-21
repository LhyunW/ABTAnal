using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;

namespace ABT_Analyzer
{
    public class clsRecipeData
    {
        const string m_sTable_NM_Basic = "Basic_Info";
        const string m_sTable_NM_Safety = "Safety_Info";
        const string m_sTable_NM_Step = "Step_Info";
        const string m_sTable_NM_CAN = "CAN_Info";
        const string m_sTable_NM_MDBC = "MDBC_Info";

        const string m_sTable_NM_AUX_V = "AUX_Info_Volt";
        const string m_sTable_NM_AUX_T = "AUX_Info_Temp";

        DataSet m_dsRecipe;

        //+ 기본 정보 : Info_Table
        public string Group_Name;
        public string Scheduler_Name;
        //-

        //+ Safety 정보 : Safety_Table
        public bool Volt_Use;
        public float Volt_Min;
        public float Volt_Max;

        public bool Curr_Use;
        public float Curr_Min;
        public float Curr_Max;

        public bool Temp_Use;
        public float Temp_Min;
        public float Temp_Max;

        public bool DaqV_Use;
        public float DaqV_Min;
        public float DaqV_Max;

        public bool DaqT_Use;
        public float DaqT_Min;
        public float DaqT_Max;

        public bool BMSs_Use;
        public float BMSs_Min;
        public float BMSs_Max;

        public bool BMSv_Use;
        public float BMSv_Min;
        public float BMSv_Max;

        public bool BMSt_Use;
        public float BMSt_Min;
        public float BMSt_Max;
        //-

        //+ Step 정보 : Step_Table
        public List<Step_Info> Step_List = null;
        //-

        //+ MDBC 정보 : MDBC_Info
        public Dictionary<int, List<MDBC_Info>> MDBC_List = null;
        //-

        //+ AUX 정보(Voltage) : AUX_Info_Volt
        public Dictionary<int, List<AUX_Volt_Recipe>> AUX_Volt_List = null;
        //-

        //+ AUX 정보(Temp) : AUX_Info_Temp
        public Dictionary<int, List<AUX_Temp_Recipe>> AUX_Temp_List = null;
        //-

        public clsRecipeData(string n_Recipe_Path)
        {
            m_dsRecipe = new DataSet();
            m_dsRecipe.ReadXml(n_Recipe_Path);

            Recipe_ReadVal();
        }

        private void Recipe_ReadVal()
        {
            //+ Basic Info
            if (m_dsRecipe.Tables[m_sTable_NM_Basic].Rows.Count > 0)
            {
                Group_Name = m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Group_Name"].ToString();
                Scheduler_Name = m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Schedule_Name"].ToString();
            }
            //-

            //+ Safety Info
            if (m_dsRecipe.Tables[m_sTable_NM_Safety].Rows.Count > 0)
            {
                bool n_bSafety_ReadVal = false;
                float n_fSafety_ReadVal = -1;

                //Volt_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Use"].ToString(), out n_bSafety_ReadVal);
                Volt_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //Volt_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Min"].ToString(), out n_fSafety_ReadVal);
                Volt_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //Volt_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Max"].ToString(), out n_fSafety_ReadVal);
                Volt_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //Curr_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Use"].ToString(), out n_bSafety_ReadVal);
                Curr_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //Curr_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Min"].ToString(), out n_fSafety_ReadVal);
                Curr_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //Cruu_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Cruu_Max"].ToString(), out n_fSafety_ReadVal);
                Curr_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //Temp_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Use"].ToString(), out n_bSafety_ReadVal);
                Temp_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //Temp_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Min"].ToString(), out n_fSafety_ReadVal);
                Temp_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //Temp_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Max"].ToString(), out n_fSafety_ReadVal);
                Temp_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //DaqV_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Use"].ToString(), out n_bSafety_ReadVal);
                DaqV_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //DaqV_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Min"].ToString(), out n_fSafety_ReadVal);
                DaqV_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //DaqV_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Max"].ToString(), out n_fSafety_ReadVal);
                DaqV_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //DaqT_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Use"].ToString(), out n_bSafety_ReadVal);
                DaqT_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //DaqT_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Min"].ToString(), out n_fSafety_ReadVal);
                DaqT_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //DaqT_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Max"].ToString(), out n_fSafety_ReadVal);
                DaqT_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //BMSs_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Use"].ToString(), out n_bSafety_ReadVal);
                BMSs_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //BMSs_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Min"].ToString(), out n_fSafety_ReadVal);
                BMSs_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //BMSs_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Max"].ToString(), out n_fSafety_ReadVal);
                BMSs_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //BMSv_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Use"].ToString(), out n_bSafety_ReadVal);
                BMSv_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //BMSv_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Min"].ToString(), out n_fSafety_ReadVal);
                BMSv_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //BMSv_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Max"].ToString(), out n_fSafety_ReadVal);
                BMSv_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //BMSt_Use
                bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Use"].ToString(), out n_bSafety_ReadVal);
                BMSt_Use = n_bSafety_ReadVal;
                n_bSafety_ReadVal = false;

                //BMSt_Min
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Min"].ToString(), out n_fSafety_ReadVal);
                BMSt_Min = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;

                //BMSt_Max
                float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Max"].ToString(), out n_fSafety_ReadVal);
                BMSt_Max = n_fSafety_ReadVal;
                n_fSafety_ReadVal = -1;
            }
            //-

            //+ Step Info
            if (m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Count > 0)
            {
                if (Step_List == null)
                {
                    Step_List = new List<Step_Info>();
                }
                else
                {
                    Step_List.Clear();
                }

                for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Count; i++)
                {
                    int n_iStep_Val = -1;
                    float n_fStep_Val = -1;
                    double n_dStep_Val = -1;
                    bool n_bStep_Val = false;
                    Step_Info n_StepVal = new Step_Info();
                    n_StepVal.Reset();

                    //Step_No
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_No"].ToString(), out n_iStep_Val);
                    n_StepVal.Step_No = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Step_Type
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Type"].ToString(), out n_iStep_Val);
                    n_StepVal.Step_Type = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Step_Mode
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Step_Mode"].ToString(), out n_iStep_Val);
                    n_StepVal.Step_Mode = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Work_CV
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CV"].ToString(), out n_fStep_Val);
                    n_StepVal.Work_CV = n_fStep_Val;  // ghbaik
                    n_fStep_Val = -1;

                    //Work_CC
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CC"].ToString(), out n_fStep_Val);
                    n_StepVal.Work_CC = n_fStep_Val;
                    n_fStep_Val = -1;

                    //Work_CP
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CP"].ToString(), out n_fStep_Val);
                    n_StepVal.Work_CP = n_fStep_Val;
                    n_fStep_Val = -1;

                    //Work_CR
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_CR"].ToString(), out n_fStep_Val);
                    n_StepVal.Work_CR = n_fStep_Val;
                    n_fStep_Val = -1;

                    //Work_Pattern
                    n_StepVal.Work_Pattern = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Work_Pattern"].ToString();

                    //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
                    //ACIA Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["ACIA_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.ACIA_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //ACIA Type
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["ACIA_Type"].ToString(), out n_iStep_Val);
                    n_StepVal.ACIA_Type = n_iStep_Val;
                    n_iStep_Val = -1;

                    //+ MBT
                    //MBT_Start_Signal
                    double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Start_Signal"].ToString(), out n_dStep_Val);
                    n_StepVal.MBT_Start_Signal = n_dStep_Val;
                    n_dStep_Val = -1;

                    //MBT_End_Signal
                    double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_End_Signal"].ToString(), out n_dStep_Val);
                    n_StepVal.MBT_End_Signal = n_dStep_Val;
                    n_dStep_Val = -1;

                    //MBT_I_Range
                    double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_I_Range"].ToString(), out n_dStep_Val);
                    n_StepVal.MBT_I_Range = n_dStep_Val;
                    n_dStep_Val = -1;

                    //MBT_Density
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Density"].ToString(), out n_iStep_Val);
                    n_StepVal.MBT_Density = n_iStep_Val;
                    n_iStep_Val = -1;

                    //MBT_Delay
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Delay"].ToString(), out n_iStep_Val);
                    n_StepVal.MBT_Delay = n_iStep_Val;
                    n_iStep_Val = -1;
                    //-

                    //MBT_Skip_Cycle
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MBT_Skip_Cycle"].ToString(), out n_iStep_Val);
                    n_StepVal.MBT_Skip_Cycle = n_iStep_Val;
                    n_iStep_Val = -1;

                    //+ MxZ
                    //MxZ_Start_Delay
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Start_Delay"].ToString(), out n_iStep_Val);
                    n_StepVal.MxZ_Start_Delay = n_iStep_Val;
                    n_iStep_Val = -1;

                    //MxZ_Current
                    double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Current"].ToString(), out n_dStep_Val);
                    n_StepVal.MxZ_Current = n_dStep_Val;
                    n_dStep_Val = -1;

                    //MxZ_Density
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Density"].ToString(), out n_iStep_Val);
                    n_StepVal.MxZ_Density = n_iStep_Val;
                    n_iStep_Val = -1;

                    //MxZ_Delay
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Delay"].ToString(), out n_iStep_Val);
                    n_StepVal.MxZ_Delay = n_iStep_Val;
                    n_iStep_Val = -1;

                    //MxZ_Range_Signal
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Range_Signal"].ToString(), out n_iStep_Val);
                    n_StepVal.MxZ_Range_Signal = n_iStep_Val;
                    n_iStep_Val = -1;

                    //MxZ_Single_Signal
                    double.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["MxZ_Single_Signal"].ToString(), out n_dStep_Val);
                    n_StepVal.MxZ_Single_Signal = n_dStep_Val;
                    n_dStep_Val = -1;
                    //-
                    //-

                    //Cut_Volt_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Volt_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Cut_Volt_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Cut_Volt
                    //float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Volt"].ToString(), out n_fStep_Val);
                    //n_StepVal.Cut_Volt = n_fStep_Val;
                    //n_fStep_Val = -1;

                    //Cut_Curr_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Curr_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Cut_Curr_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Cut_Curr
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Curr"].ToString(), out n_fStep_Val);
                    n_StepVal.Cut_Curr = n_fStep_Val;
                    n_fStep_Val = -1;

                    //Cut_Time_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Cut_Time_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Cut_Time_Hour
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Hour"].ToString(), out n_iStep_Val);
                    n_StepVal.Cut_Time_Hour = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Cut_Time_Min
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Min"].ToString(), out n_iStep_Val);
                    n_StepVal.Cut_Time_Min = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Cut_Time_Sec
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Time_Sec"].ToString(), out n_iStep_Val);
                    n_StepVal.Cut_Time_Sec = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Cut_Time
                    n_StepVal.Cut_Time = (n_StepVal.Cut_Time_Hour * 3600) + (n_StepVal.Cut_Time_Min * 60) + n_StepVal.Cut_Time_Sec;

                    //Cut_Capacity_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Capacity_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Cut_Capacity_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Cut_Capacity_Type
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Capacity_Type"].ToString(), out n_iStep_Val);
                    n_StepVal.Cut_Capacity_Type = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Cut_Capacity
                    float.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Capacity"].ToString(), out n_fStep_Val);
                    n_StepVal.Cut_Capacity = n_fStep_Val;

                    //Cut_SOC_DOD_Type
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_SOC_DOD_Type"].ToString(), out n_iStep_Val);
                    n_StepVal.Cut_SOC_DOD_Type = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Cut_SOC_DOD_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_SOC_DOD_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Cut_SOC_DOD_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Cut_No_SOC_DOD
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_No_SOC_DOD"].ToString(), out n_iStep_Val);
                    n_StepVal.Cut_No_SOC_DOD = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Cut_Per_SOC_DOD
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cut_Per_SOC_DOD"].ToString(), out n_iStep_Val);
                    n_StepVal.Cut_Per_SOC_DOD = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Cycle_Cnt
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Cycle_Cnt"].ToString(), out n_iStep_Val);
                    n_StepVal.Cycle_Cnt = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Logging_Time_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Logging_Time_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Logging_Time
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time"].ToString(), out n_iStep_Val);
                    n_StepVal.Logging_Time = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Logging_Time_Volt_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Volt_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Logging_Time_Volt_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Logging_Time_Volt
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Volt"].ToString(), out n_iStep_Val);
                    n_StepVal.Logging_Time_Volt = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Logging_Time_Curr_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Curr_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Logging_Time_Curr_Use = n_bStep_Val;
                    n_bStep_Val = false;

                    //Logging_Time_Curr
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Curr"].ToString(), out n_iStep_Val);
                    n_StepVal.Logging_Time_Curr = n_iStep_Val;
                    n_iStep_Val = -1;

                    //Logging_Time_Temp_Use
                    bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Use"].ToString(), out n_bStep_Val);
                    n_StepVal.Logging_Time_Use = n_bStep_Val;

                    //Logging_Time_Temp
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Logging_Time_Temp"].ToString(), out n_iStep_Val);
                    n_StepVal.Logging_Time_Temp = n_iStep_Val;

                    //+ Move Step 추가
                    // Move Step Voltage
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Volt"].ToString(), out n_iStep_Val);
                    n_StepVal.Move_Step_Volt = n_iStep_Val;

                    // Move Step Current
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Curr"].ToString(), out n_iStep_Val);
                    n_StepVal.Move_Step_Curr = n_iStep_Val;

                    // Move Step Time
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Time"].ToString(), out n_iStep_Val);
                    n_StepVal.Move_Step_Time = n_iStep_Val;

                    // Move Step Capacity
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_Capa"].ToString(), out n_iStep_Val);
                    n_StepVal.Move_Step_Capa = n_iStep_Val;

                    // Move Step SOC_DOD
                    int.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["Move_Step_SOC_DOD"].ToString(), out n_iStep_Val);
                    n_StepVal.Move_Step_SOC_DOD = n_iStep_Val;
                    //-

                    try
                    {
                        //+ CAN Use Set
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_USE"].ToString(), out n_bStep_Val);
                        n_StepVal.CAN_USE = n_bStep_Val;
                        n_StepVal.CAN_File = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_File"].ToString();

                        if (n_StepVal.CAN_USE)
                        {
                            string n_sCAN_Idx = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["CAN_INDEX"].ToString();
                            string[] n_sParseVal = n_sCAN_Idx.Split(',');

                            for (int k = 0; k < n_sParseVal.Length; k++)
                            {
                                int n_iCAN_Idx = -1;
                                int.TryParse(n_sParseVal[k], out n_iCAN_Idx);
                                n_StepVal.CAN_INDEX.Add(n_iCAN_Idx);
                            }
                        }
                        //-
                    }
                    catch { }

                    //+ AUX Use Set
                    try
                    {
                        bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_USE"].ToString(), out n_bStep_Val);
                        n_StepVal.AUX_USE = n_bStep_Val;
                        n_StepVal.AUX_File = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_File"].ToString();

                        if (n_StepVal.AUX_USE)
                        {
                            string n_sAUX_V_Idx = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_V_INDEX"].ToString();
                            string n_sAUX_T_Idx = m_dsRecipe.Tables[m_sTable_NM_Step].Rows[i]["AUX_T_INDEX"].ToString();

                            string[] n_sParseVal_V = n_sAUX_V_Idx.Split(',');
                            string[] n_sParseVal_T = n_sAUX_T_Idx.Split(',');

                            for (int k = 0; k < n_sParseVal_V.Length; k++)
                            {
                                int n_iAUX_Idx = -1;
                                int.TryParse(n_sParseVal_V[k], out n_iAUX_Idx);
                                n_StepVal.AUX_V_INDEX.Add(n_iAUX_Idx);
                            }

                            for (int k = 0; k < n_sParseVal_T.Length; k++)
                            {
                                int n_iAUX_Idx = -1;
                                int.TryParse(n_sParseVal_T[k], out n_iAUX_Idx);
                                n_StepVal.AUX_T_INDEX.Add(n_iAUX_Idx);
                            }
                        }
                    }
                    catch { }
                    //-

                    Step_List.Add(n_StepVal);
                }
            }
            //-

            //+ MDBC Info
            try
            {
                if (m_dsRecipe.Tables.Contains(m_sTable_NM_MDBC))
                {
                    if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Count > 0)
                    {
                        bool n_bMDBC_ReadVal = false;
                        float n_fMDBC_ReadVal = -1;
                        int n_iMDBC_ReadVal = -1;

                        if (MDBC_List == null)
                        {
                            MDBC_List = new Dictionary<int, List<MDBC_Info>>();
                        }
                        else
                        {
                            MDBC_List.Clear();
                        }

                        for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Count; i++)
                        {
                            MDBC_Info n_Info = new MDBC_Info();
                            n_Info.Reset();

                            // File_Name
                            n_Info.File_Name = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["File_Name"].ToString();

                            // Step_Index
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Step_Index"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Step_Index = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // CAN_Use
                            bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Use"].ToString(), out n_bMDBC_ReadVal);
                            n_Info.CAN_Use = n_bMDBC_ReadVal;
                            n_bMDBC_ReadVal = false;

                            // Signal_Name
                            n_Info.Signal_Name = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Name"].ToString();

                            // Signal_Addr
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Addr"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Signal_Addr = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // Signal_SBit
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_SBit"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Signal_SBit = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // Signal_Size
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Size"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Signal_Size = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // Signal_ByteOrder
                            n_Info.Signal_ByteOrder = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_ByteOrder"].ToString();

                            // Signal_Type
                            n_Info.Signal_Type = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Type"].ToString();

                            // Signal_Factor
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Factor"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Signal_Factor = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // Signal_Offset
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Offset"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Signal_Offset = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // Signal_Min
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Min"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Signal_Min = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // Signal_Max
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Max"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.Signal_Max = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            // Signal_Unit
                            n_Info.Signal_Unit = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Unit"].ToString();

                            // Signal_Comment
                            n_Info.Signal_Comment = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["Signal_Comment"].ToString();

                            //CAN_Safty_Upper
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Safty_Upper"].ToString(), out n_fMDBC_ReadVal);
                            n_Info.CAN_Safty_Upper = n_fMDBC_ReadVal;
                            n_fMDBC_ReadVal = -1;

                            //CAN_Safty_Lower
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Safty_Lower"].ToString(), out n_fMDBC_ReadVal);
                            n_Info.CAN_Safty_Lower = n_fMDBC_ReadVal;
                            n_fMDBC_ReadVal = -1;

                            //CAN_Cut_Upper
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Cut_Upper"].ToString(), out n_fMDBC_ReadVal);
                            n_Info.CAN_Cut_Upper = n_fMDBC_ReadVal;
                            n_fMDBC_ReadVal = -1;

                            //CAN_Cut_Lower
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CAN_Cut_Lower"].ToString(), out n_fMDBC_ReadVal);
                            n_Info.CAN_Cut_Lower = n_fMDBC_ReadVal;
                            n_fMDBC_ReadVal = -1;

                            //CODE_NO
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CODE_NO"].ToString(), out n_iMDBC_ReadVal);
                            n_Info.CODE_NO = n_iMDBC_ReadVal;
                            n_iMDBC_ReadVal = -1;

                            //CODE_Name
                            n_Info.CODE_Name = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CODE_Name"].ToString();

                            //CODE_Desc
                            n_Info.CODE_Desc = m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows[i]["CODE_Desc"].ToString();

                            if (MDBC_List.ContainsKey(n_Info.Step_Index))
                            {
                                List<MDBC_Info> n_Item_List = MDBC_List[n_Info.Step_Index];
                                n_Item_List.Add(n_Info);
                                MDBC_List[n_Info.Step_Index] = n_Item_List;
                            }
                            else
                            {
                                List<MDBC_Info> n_Item_List = new List<MDBC_Info>();
                                n_Item_List.Add(n_Info);
                                MDBC_List.Add(n_Info.Step_Index, n_Item_List);
                            }
                        }
                    }
                }
                else
                {
                    if (MDBC_List == null)
                    {
                        MDBC_List = new Dictionary<int, List<MDBC_Info>>();
                    }
                    else
                    {
                        MDBC_List.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                if (MDBC_List == null)
                {
                    MDBC_List = new Dictionary<int, List<MDBC_Info>>();
                }
                else
                {
                    MDBC_List.Clear();
                }

                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                //m_MainFrame.Write_Log("clsRecipeData.Recipe_ReadVal(MDBC)", n_sDebugMsg);
            }
            //-

            //+ AUX_Info_Volt
            try
            {
                if (m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_V))
                {
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Count > 0)
                    {
                        bool n_bAUX_ReadVal = false;
                        float n_fAUX_ReadVal = -1;
                        int n_iAUX_ReadVal = -1;

                        if (AUX_Volt_List == null)
                        {
                            AUX_Volt_List = new Dictionary<int, List<AUX_Volt_Recipe>>();
                        }
                        else
                        {
                            AUX_Volt_List.Clear();
                        }

                        for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Count; i++)
                        {
                            AUX_Volt_Recipe n_Info = new AUX_Volt_Recipe();
                            n_Info.Reset();

                            // AUX_V_Use
                            bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Use"].ToString(), out n_bAUX_ReadVal);
                            n_Info.AUX_V_Recipe_Use = n_bAUX_ReadVal;
                            n_bAUX_ReadVal = false;

                            // AUX_V_File
                            n_Info.AUX_V_Recipe_File = m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_File"].ToString();

                            // AUX_V_Step_Index
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Step_Index"].ToString(), out n_iAUX_ReadVal);
                            n_Info.AUX_V_Recipe_Step_Index = n_iAUX_ReadVal;
                            n_iAUX_ReadVal = -1;

                            // AUX_V_Index
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Index"].ToString(), out n_iAUX_ReadVal);
                            n_Info.AUX_V_Recipe_Idx = n_iAUX_ReadVal;
                            n_iAUX_ReadVal = -1;

                            // AUX_V_Name
                            n_Info.AUX_V_Recipe_Name = m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Name"].ToString();

                            // AUX_V_Upper
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Upper"].ToString(), out n_fAUX_ReadVal);
                            n_Info.AUX_V_Recipe_Upper = n_fAUX_ReadVal;
                            n_fAUX_ReadVal = -1;

                            // AUX_V_Lower
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Lower"].ToString(), out n_fAUX_ReadVal);
                            n_Info.AUX_V_Recipe_Lower = n_fAUX_ReadVal;
                            n_fAUX_ReadVal = -1;

                            // AUX_V_Step
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows[i]["AUX_V_Step"].ToString(), out n_iAUX_ReadVal);
                            n_Info.AUX_V_Recipe_Step = n_iAUX_ReadVal;
                            n_iAUX_ReadVal = -1;

                            if (AUX_Volt_List.ContainsKey(n_Info.AUX_V_Recipe_Step_Index))
                            {
                                List<AUX_Volt_Recipe> n_Item_List = AUX_Volt_List[n_Info.AUX_V_Recipe_Step_Index];
                                n_Item_List.Add(n_Info);
                                AUX_Volt_List[n_Info.AUX_V_Recipe_Step_Index] = n_Item_List;
                            }
                            else
                            {
                                List<AUX_Volt_Recipe> n_Item_List = new List<AUX_Volt_Recipe>();
                                n_Item_List.Add(n_Info);
                                AUX_Volt_List.Add(n_Info.AUX_V_Recipe_Step_Index, n_Item_List);
                            }
                        }
                    }
                }
                else
                {
                    DataTable n_dt_AUX_V = new DataTable(m_sTable_NM_AUX_V);

                    DataColumn[] n_sCols = {    new DataColumn("AUX_V_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_V_Index", typeof(string))
                                            ,   new DataColumn("AUX_V_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_V_Name" , typeof(string))
                                            ,   new DataColumn("AUX_V_Upper", typeof(string))
                                            ,   new DataColumn("AUX_V_Lower", typeof(string))
                                            ,   new DataColumn("AUX_V_Step" , typeof(string)) };

                    n_dt_AUX_V.Columns.AddRange(n_sCols);
                    n_dt_AUX_V.AcceptChanges();


                    m_dsRecipe.Tables.Add(n_dt_AUX_V);
                    m_dsRecipe.AcceptChanges();

                    if (AUX_Volt_List == null)
                    {
                        AUX_Volt_List = new Dictionary<int, List<AUX_Volt_Recipe>>();
                    }
                    else
                    {
                        AUX_Volt_List.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                if (AUX_Volt_List == null)
                {
                    AUX_Volt_List = new Dictionary<int, List<AUX_Volt_Recipe>>();
                }
                else
                {
                    AUX_Volt_List.Clear();
                }

                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                //m_MainFrame.Write_Log("clsRecipeData.Recipe_ReadVal(AUX_Voltage)", n_sDebugMsg);
            }
            //-

            //+ AUX_Info_Temp
            try
            {
                if (m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_T))
                {
                    if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Count > 0)
                    {
                        bool n_bAUX_ReadVal = false;
                        float n_fAUX_ReadVal = -1;
                        int n_iAUX_ReadVal = -1;

                        if (AUX_Temp_List == null)
                        {
                            AUX_Temp_List = new Dictionary<int, List<AUX_Temp_Recipe>>();
                        }
                        else
                        {
                            AUX_Temp_List.Clear();
                        }

                        for (int i = 0; i < m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Count; i++)
                        {
                            AUX_Temp_Recipe n_Info = new AUX_Temp_Recipe();
                            n_Info.Reset();

                            // AUX_T_Step_Index
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Step_Index"].ToString(), out n_iAUX_ReadVal);
                            n_Info.AUX_T_Recipe_Step_Index = n_iAUX_ReadVal;
                            n_iAUX_ReadVal = -1;

                            // AUX_V_Use
                            bool.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Use"].ToString(), out n_bAUX_ReadVal);
                            n_Info.AUX_T_Recipe_Use = n_bAUX_ReadVal;
                            n_bAUX_ReadVal = false;

                            // AUX_T_File
                            n_Info.AUX_T_Recipe_File = m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_File"].ToString();

                            // AUX_T_Idx
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Index"].ToString(), out n_iAUX_ReadVal);
                            n_Info.AUX_T_Recipe_Idx = n_iAUX_ReadVal;
                            n_iAUX_ReadVal = -1;

                            // AUX_T_Name
                            n_Info.AUX_T_Recipe_Name = m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Name"].ToString();

                            // AUX_T_Upper
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Upper"].ToString(), out n_fAUX_ReadVal);
                            n_Info.AUX_T_Recipe_Upper = n_fAUX_ReadVal;
                            n_fAUX_ReadVal = -1;

                            // AUX_T_Lower
                            float.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Lower"].ToString(), out n_fAUX_ReadVal);
                            n_Info.AUX_T_Recipe_Lower = n_fAUX_ReadVal;
                            n_fAUX_ReadVal = -1;

                            // AUX_T_Step
                            int.TryParse(m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows[i]["AUX_T_Step"].ToString(), out n_iAUX_ReadVal);
                            n_Info.AUX_T_Recipe_Step = n_iAUX_ReadVal;
                            n_iAUX_ReadVal = -1;

                            if (AUX_Temp_List.ContainsKey(n_Info.AUX_T_Recipe_Step_Index))
                            {
                                List<AUX_Temp_Recipe> n_Item_List = AUX_Temp_List[n_Info.AUX_T_Recipe_Step_Index];
                                n_Item_List.Add(n_Info);
                                AUX_Temp_List[n_Info.AUX_T_Recipe_Step_Index] = n_Item_List;
                            }
                            else
                            {
                                List<AUX_Temp_Recipe> n_Item_List = new List<AUX_Temp_Recipe>();
                                n_Item_List.Add(n_Info);
                                AUX_Temp_List.Add(n_Info.AUX_T_Recipe_Step_Index, n_Item_List);
                            }
                        }
                    }
                }
                else
                {
                    DataTable n_dt_AUX_T = new DataTable(m_sTable_NM_AUX_T);

                    DataColumn[] n_sCols = {    new DataColumn("AUX_T_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_T_Index", typeof(string))
                                            ,   new DataColumn("AUX_T_Use"  , typeof(string))
                                            ,   new DataColumn("AUX_T_Name" , typeof(string))
                                            ,   new DataColumn("AUX_T_Upper", typeof(string))
                                            ,   new DataColumn("AUX_T_Lower", typeof(string))
                                            ,   new DataColumn("AUX_T_Step" , typeof(string)) };

                    n_dt_AUX_T.Columns.AddRange(n_sCols);
                    n_dt_AUX_T.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dt_AUX_T);
                    m_dsRecipe.AcceptChanges();

                    if (AUX_Temp_List == null)
                    {
                        AUX_Temp_List = new Dictionary<int, List<AUX_Temp_Recipe>>();
                    }
                    else
                    {
                        AUX_Temp_List.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                if (AUX_Temp_List == null)
                {
                    AUX_Temp_List = new Dictionary<int, List<AUX_Temp_Recipe>>();
                }
                else
                {
                    AUX_Temp_List.Clear();
                }

                string n_sDebugMsg = string.Format("Trace:{0}, Message:{1}", ex.StackTrace, ex.Message);
                //m_MainFrame.Write_Log("clsRecipeData.Recipe_ReadVal(AUX_Temperature)", n_sDebugMsg);
            }
            //-
        }

        public void Recipe_WriteVal(string n_sFile_Path)
        {
            //+ Basic Info
            if (m_dsRecipe.Tables[m_sTable_NM_Basic].Rows.Count > 0)
            {
                m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Group_Name"] = Group_Name;
                m_dsRecipe.Tables[m_sTable_NM_Basic].Rows[0]["Schedule_Name"] = Scheduler_Name;

                m_dsRecipe.Tables[m_sTable_NM_Basic].AcceptChanges();
            }
            //-

            //+ Safety Info
            if (m_dsRecipe.Tables[m_sTable_NM_Safety].Rows.Count > 0)
            {
                //Volt_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Use"] = Volt_Use.ToString();

                //Volt_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Min"] = Volt_Min.ToString();

                //Volt_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Volt_Max"] = Volt_Max.ToString();

                //Curr_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Use"] = Curr_Use.ToString();

                //Curr_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Curr_Min"] = Curr_Min.ToString();

                //Cruu_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Cruu_Max"] = Curr_Max.ToString();

                //Temp_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Use"] = Temp_Use.ToString();

                //Temp_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Min"] = Temp_Min.ToString();

                //Temp_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["Temp_Max"] = Temp_Max.ToString();

                //DaqV_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Use"] = DaqV_Use.ToString();

                //DaqV_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Min"] = DaqV_Min.ToString();

                //DaqV_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqV_Max"] = DaqV_Max.ToString();

                //DaqT_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Use"] = DaqT_Use.ToString();

                //DaqT_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Min"] = DaqT_Min.ToString();

                //DaqT_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["DaqT_Max"] = DaqT_Max.ToString();

                //BMSs_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Use"] = BMSs_Use.ToString();

                //BMSs_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Min"] = BMSs_Min.ToString();

                //BMSs_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSs_Max"] = BMSs_Max.ToString();

                //BMSv_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Use"] = BMSv_Use.ToString();

                //BMSv_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Min"] = BMSv_Min.ToString();

                //BMSv_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSv_Max"] = BMSv_Max.ToString();

                //BMSt_Use
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Use"] = BMSt_Use.ToString();

                //BMSt_Min
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Min"] = BMSt_Min.ToString();

                //BMSt_Max
                m_dsRecipe.Tables[m_sTable_NM_Safety].Rows[0]["BMSt_Max"] = BMSt_Max.ToString();

                m_dsRecipe.Tables[m_sTable_NM_Safety].AcceptChanges();
            }
            //-

            //+ Step Info
            if (Step_List != null && Step_List.Count > 0)
            {
                if (m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                //+ CAN 설정 관련 Column이 없을 경우 생성
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_USE"))
                {
                    DataColumn n_Col = new DataColumn("CAN_USE");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_File"))
                {
                    DataColumn n_Col = new DataColumn("CAN_File");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("CAN_INDEX"))
                {
                    DataColumn n_Col = new DataColumn("CAN_INDEX");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }
                //-

                //+ AUX 설정 관련 Column이 없을 경우 생성
                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_USE"))
                {
                    DataColumn n_Col = new DataColumn("AUX_USE");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_File"))
                {
                    DataColumn n_Col = new DataColumn("AUX_File");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_V_INDEX"))
                {
                    DataColumn n_Col = new DataColumn("AUX_V_INDEX");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }

                if (!m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Contains("AUX_T_INDEX"))
                {
                    DataColumn n_Col = new DataColumn("AUX_T_INDEX");
                    m_dsRecipe.Tables[m_sTable_NM_Step].Columns.Add(n_Col);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }
                //-

                for (int i = 0; i < Step_List.Count; i++)
                {
                    Step_Info n_StepVal = Step_List[i];

                    DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_Step].NewRow();

                    //Step_No
                    n_RowNew["Step_No"] = n_StepVal.Step_No.ToString();

                    //Step_Type
                    n_RowNew["Step_Type"] = n_StepVal.Step_Type.ToString();

                    //Step_Mode
                    n_RowNew["Step_Mode"] = n_StepVal.Step_Mode.ToString();

                    //Work_CV
                    n_RowNew["Work_CV"] = n_StepVal.Work_CV.ToString();

                    //Work_CC
                    n_RowNew["Work_CC"] = n_StepVal.Work_CC.ToString();

                    //Work_CP
                    n_RowNew["Work_CP"] = n_StepVal.Work_CP.ToString();

                    //Work_CR
                    n_RowNew["Work_CR"] = n_StepVal.Work_CR.ToString();

                    //Work_Pattern
                    n_RowNew["Work_Pattern"] = n_StepVal.Work_Pattern;

                    //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
                    // ACIA Use
                    n_RowNew["ACIA_Use"] = n_StepVal.ACIA_Use.ToString();

                    // ACIA Type
                    n_RowNew["ACIA_Type"] = n_StepVal.ACIA_Type.ToString();

                    //+ MBT
                    //ACIA_Start_Delay
                    n_RowNew["MBT_Start_Signal"] = n_StepVal.MBT_Start_Signal.ToString();

                    //ACIA_Current
                    n_RowNew["MBT_End_Signal"] = n_StepVal.MBT_End_Signal.ToString();

                    //ACIA_Range
                    n_RowNew["MBT_I_Range"] = n_StepVal.MBT_I_Range.ToString();

                    //ACIA_Density
                    n_RowNew["MBT_Density"] = n_StepVal.MBT_Density.ToString();

                    //ACIA_Delay
                    n_RowNew["MBT_Delay"] = n_StepVal.MBT_Delay.ToString();

                    //ACIA_Delay
                    n_RowNew["MBT_Skip_Cycle"] = n_StepVal.MBT_Skip_Cycle.ToString();
                    //-

                    //+ MxZ
                    //ACIA_Delay
                    n_RowNew["MxZ_Start_Delay"] = n_StepVal.MxZ_Start_Delay.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Current"] = n_StepVal.MxZ_Current.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Density"] = n_StepVal.MxZ_Density.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Delay"] = n_StepVal.MxZ_Delay.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Range_Signal"] = n_StepVal.MxZ_Range_Signal.ToString();

                    //ACIA_Delay
                    n_RowNew["MxZ_Single_Signal"] = n_StepVal.MxZ_Single_Signal.ToString();
                    //-
                    //-

                    //Cut_Volt_Use
                    n_RowNew["Cut_Volt_Use"] = n_StepVal.Cut_Volt_Use.ToString();

                    //Cut_Volt
                    n_RowNew["Cut_Volt"] = n_StepVal.Cut_Volt.ToString();

                    //Cut_Curr_Use
                    n_RowNew["Cut_Curr_Use"] = n_StepVal.Cut_Curr_Use.ToString();

                    //Cut_Curr
                    n_RowNew["Cut_Curr"] = n_StepVal.Cut_Curr.ToString();

                    //Cut_Time_Use
                    n_RowNew["Cut_Time_Use"] = n_StepVal.Cut_Time_Use.ToString();

                    //Cut_Time_Hour
                    n_RowNew["Cut_Time_Hour"] = n_StepVal.Cut_Time_Hour.ToString();

                    //Cut_Time_Min
                    n_RowNew["Cut_Time_Min"] = n_StepVal.Cut_Time_Min.ToString();

                    //Cut_Time_Sec
                    n_RowNew["Cut_Time_Sec"] = n_StepVal.Cut_Time_Sec.ToString();

                    //Cut_Capacity_Use
                    n_RowNew["Cut_Capacity_Use"] = n_StepVal.Cut_Capacity_Use.ToString();

                    //Cut_Capacity_Q
                    n_RowNew["Cut_Capacity_Type"] = n_StepVal.Cut_Capacity_Type.ToString();

                    //Cut_Capacity_E
                    n_RowNew["Cut_Capacity"] = n_StepVal.Cut_Capacity.ToString();

                    //Cut_SOC_DOD_Type
                    n_RowNew["Cut_SOC_DOD_Type"] = n_StepVal.Cut_SOC_DOD_Type.ToString();

                    //Cut_SOC_DOD_Use
                    n_RowNew["Cut_SOC_DOD_Use"] = n_StepVal.Cut_SOC_DOD_Use.ToString();

                    //Cut_No_SOC_DOD
                    n_RowNew["Cut_No_SOC_DOD"] = n_StepVal.Cut_No_SOC_DOD.ToString();

                    //Cut_Per_SOC_DOD
                    n_RowNew["Cut_Per_SOC_DOD"] = n_StepVal.Cut_Per_SOC_DOD.ToString();

                    //Cycle_Cnt
                    n_RowNew["Cycle_Cnt"] = n_StepVal.Cycle_Cnt.ToString();

                    //Logging_Time_Use
                    n_RowNew["Logging_Time_Use"] = n_StepVal.Logging_Time_Use.ToString();

                    //Logging_Time
                    n_RowNew["Logging_Time"] = n_StepVal.Logging_Time.ToString();

                    //Logging_Time_Volt_Use
                    n_RowNew["Logging_Time_Volt_Use"] = n_StepVal.Logging_Time_Volt_Use.ToString();

                    //Logging_Time_Volt
                    n_RowNew["Logging_Time_Volt"] = n_StepVal.Logging_Time_Volt.ToString();

                    //Logging_Time_Curr_Use
                    n_RowNew["Logging_Time_Curr_Use"] = n_StepVal.Logging_Time_Curr_Use.ToString();

                    //Logging_Time_Curr
                    n_RowNew["Logging_Time_Curr"] = n_StepVal.Logging_Time_Curr.ToString();

                    //Logging_Time_Temp_Use
                    n_RowNew["Logging_Time_Temp_Use"] = n_StepVal.Logging_Time_Temp_Use.ToString();

                    //Logging_Time_Temp
                    n_RowNew["Logging_Time_Temp"] = n_StepVal.Logging_Time_Temp.ToString();

                    //+ Move Step
                    // Move Step Volt
                    n_RowNew["Move_Step_Volt"] = n_StepVal.Move_Step_Volt.ToString();

                    // Move Step Curr
                    n_RowNew["Move_Step_Curr"] = n_StepVal.Move_Step_Curr.ToString();

                    // Move Step Time
                    n_RowNew["Move_Step_Time"] = n_StepVal.Move_Step_Time.ToString();

                    // Move Step Capa
                    n_RowNew["Move_Step_Capa"] = n_StepVal.Move_Step_Capa.ToString();

                    // Move Step Volt
                    n_RowNew["Move_Step_SOC_DOD"] = n_StepVal.Move_Step_SOC_DOD.ToString();
                    //-

                    //+ CAN Use
                    // CAN_USE

                    n_RowNew["CAN_USE"] = n_StepVal.CAN_USE.ToString();
                    n_RowNew["CAN_File"] = n_StepVal.CAN_File;

                    // CAN_INDEX
                    if (n_StepVal.CAN_INDEX != null && n_StepVal.CAN_INDEX.Count > 0)
                    {
                        n_RowNew["CAN_INDEX"] = string.Join(",", n_StepVal.CAN_INDEX.ConvertAll<string>(x => x.ToString()).ToArray());
                    }
                    else
                    {
                        n_RowNew["CAN_INDEX"] = "";
                    }
                    //-

                    //+ AUX Use
                    // AUX_USE
                    n_RowNew["AUX_USE"] = n_StepVal.AUX_USE.ToString();
                    n_RowNew["AUX_File"] = n_StepVal.AUX_File;

                    // AUX_V_INDEX
                    if (n_StepVal.AUX_V_INDEX != null && n_StepVal.AUX_V_INDEX.Count > 0)
                    {
                        n_RowNew["AUX_V_INDEX"] = string.Join(",", n_StepVal.AUX_V_INDEX.ConvertAll<string>(x => x.ToString()).ToArray());
                    }
                    else
                    {
                        n_RowNew["AUX_V_INDEX"] = "";
                    }

                    // AUX_T_INDEX
                    if (n_StepVal.AUX_T_INDEX != null && n_StepVal.AUX_T_INDEX.Count > 0)
                    {
                        n_RowNew["AUX_T_INDEX"] = string.Join(",", n_StepVal.AUX_T_INDEX.ConvertAll<string>(x => x.ToString()).ToArray());
                    }
                    else
                    {
                        n_RowNew["AUX_T_INDEX"] = "";
                    }
                    //-

                    m_dsRecipe.Tables[m_sTable_NM_Step].Rows.Add(n_RowNew);
                    m_dsRecipe.Tables[m_sTable_NM_Step].AcceptChanges();
                }
            }
            //-

            //+ MDBC_Info
            if (MDBC_List != null && MDBC_List.Count > 0)
            {
                if (!m_dsRecipe.Tables.Contains(m_sTable_NM_MDBC))
                {
                    DataTable n_dtMDBC_Info = new DataTable(m_sTable_NM_MDBC);

                    DataColumn[] n_Cols =
                    {
                          new DataColumn("File_Name")
                        , new DataColumn("Step_Index")
                        , new DataColumn("Signal_Name")
                        , new DataColumn("Signal_Addr")
                        , new DataColumn("Signal_SBit")
                        , new DataColumn("Signal_Size")
                        , new DataColumn("Signal_ByteOrder")
                        , new DataColumn("Signal_Type")
                        , new DataColumn("Signal_Factor")
                        , new DataColumn("Signal_Offset")
                        , new DataColumn("Signal_Min")
                        , new DataColumn("Signal_Max")
                        , new DataColumn("Signal_Unit")
                        , new DataColumn("Signal_Comment")
                        , new DataColumn("CAN_Safty_Upper")
                        , new DataColumn("CAN_Safty_Lower")
                        , new DataColumn("CAN_Cut_Upper")
                        , new DataColumn("CAN_Cut_Lower")
                        , new DataColumn("CODE_NO")
                        , new DataColumn("CODE_Name")
                        , new DataColumn("CODE_Desc")
                    };

                    n_dtMDBC_Info.Columns.AddRange(n_Cols);
                    n_dtMDBC_Info.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dtMDBC_Info);
                    m_dsRecipe.AcceptChanges();
                }

                if (m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_MDBC].AcceptChanges();
                }

                List<int> n_iKeys = MDBC_List.Keys.ToList();

                for (int i = 0; i < n_iKeys.Count; i++)
                {
                    for (int k = 0; k < MDBC_List[n_iKeys[i]].Count; k++)
                    {
                        MDBC_Info n_MDBCVal = MDBC_List[n_iKeys[i]][k];

                        DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_MDBC].NewRow();

                        n_RowNew["File_Name"] = n_MDBCVal.File_Name;                      // File_Name
                        n_RowNew["Step_Index"] = n_MDBCVal.Step_Index;                     // Step_Index
                        n_RowNew["CAN_Use"] = n_MDBCVal.CAN_Use;                        // CAN_Use
                        n_RowNew["Signal_Name"] = n_MDBCVal.Signal_Name;                    // Signal_Name
                        n_RowNew["Signal_Addr"] = n_MDBCVal.Signal_Addr;                    // Signal_Addr
                        n_RowNew["Signal_SBit"] = n_MDBCVal.Signal_SBit.ToString();         // Signal_SBit
                        n_RowNew["Signal_Size"] = n_MDBCVal.Signal_Size.ToString();         // Signal_Size
                        n_RowNew["Signal_ByteOrder"] = n_MDBCVal.Signal_ByteOrder;               // Signal_ByteOrder
                        n_RowNew["Signal_Type"] = n_MDBCVal.Signal_Type;                    // Signal_Type
                        n_RowNew["Signal_Factor"] = n_MDBCVal.Signal_Factor.ToString();       // Signal_Factor
                        n_RowNew["Signal_Offset"] = n_MDBCVal.Signal_Offset.ToString();       // Signal_Offset
                        n_RowNew["Signal_Min"] = n_MDBCVal.Signal_Min.ToString();          // Signal_Min
                        n_RowNew["Signal_Max"] = n_MDBCVal.Signal_Max.ToString();          // Signal_Max
                        n_RowNew["Signal_Unit"] = n_MDBCVal.Signal_Unit.ToString();         // Signal_Unit
                        n_RowNew["Signal_Comment"] = n_MDBCVal.Signal_Comment;                 // Signal_Comment

                        n_RowNew["CAN_Safty_Upper"] = n_MDBCVal.CAN_Safty_Upper.ToString();     // CAN_Safty_Upper
                        n_RowNew["CAN_Safty_Lower"] = n_MDBCVal.CAN_Safty_Lower.ToString();     // CAN_Safty_Lower
                        n_RowNew["CAN_Cut_Upper"] = n_MDBCVal.CAN_Cut_Upper.ToString();       // CAN_Cut_Upper
                        n_RowNew["CAN_Cut_Lower"] = n_MDBCVal.CAN_Cut_Lower.ToString();       // CAN_Cut_Lower

                        n_RowNew["CODE_NO"] = n_MDBCVal.CODE_NO.ToString();             // CODE_NO
                        n_RowNew["CODE_Name"] = n_MDBCVal.CODE_Name;                      // CODE_Name
                        n_RowNew["CODE_Desc"] = n_MDBCVal.CODE_Desc;                      // CODE_Desc

                        m_dsRecipe.Tables[m_sTable_NM_MDBC].Rows.Add(n_RowNew);
                        m_dsRecipe.Tables[m_sTable_NM_MDBC].AcceptChanges();
                    }
                }
            }
            //-

            //+ AUX Voltage Info
            if (AUX_Volt_List != null && AUX_Volt_List.Count > 0)
            {
                if (!m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_V))
                {
                    DataTable n_dtAUX_V_Info = new DataTable(m_sTable_NM_AUX_V);

                    DataColumn[] n_Cols =
                    {
                          new DataColumn("AUX_V_Use")
                        , new DataColumn("AUX_V_File")
                        , new DataColumn("AUX_V_Step_Index")
                        , new DataColumn("AUX_V_Index")
                        , new DataColumn("AUX_V_Name")
                        , new DataColumn("AUX_V_Upper")
                        , new DataColumn("AUX_V_Lower")
                        , new DataColumn("AUX_V_Step")
                    };

                    n_dtAUX_V_Info.Columns.AddRange(n_Cols);
                    n_dtAUX_V_Info.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dtAUX_V_Info);
                    m_dsRecipe.AcceptChanges();
                }

                if (m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_AUX_V].AcceptChanges();
                }

                List<int> n_Keys_List = AUX_Volt_List.Keys.ToList();
                for (int i = 0; i < n_Keys_List.Count; i++)
                {
                    for (int k = 0; k < AUX_Volt_List[n_Keys_List[i]].Count; k++)
                    {
                        AUX_Volt_Recipe n_AUX_V_Info = AUX_Volt_List[n_Keys_List[i]][k];

                        DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_AUX_V].NewRow();

                        n_RowNew["AUX_V_Use"] = n_AUX_V_Info.AUX_V_Recipe_Use.ToString();
                        n_RowNew["AUX_V_File"] = n_AUX_V_Info.AUX_V_Recipe_File;
                        n_RowNew["AUX_V_Step_Index"] = n_AUX_V_Info.AUX_V_Recipe_Step_Index.ToString();
                        n_RowNew["AUX_V_Index"] = n_AUX_V_Info.AUX_V_Recipe_Idx.ToString();
                        n_RowNew["AUX_V_Name"] = n_AUX_V_Info.AUX_V_Recipe_Name;
                        n_RowNew["AUX_V_Upper"] = n_AUX_V_Info.AUX_V_Recipe_Upper.ToString();
                        n_RowNew["AUX_V_Lower"] = n_AUX_V_Info.AUX_V_Recipe_Lower.ToString();
                        n_RowNew["AUX_V_Step"] = n_AUX_V_Info.AUX_V_Recipe_Step.ToString();

                        m_dsRecipe.Tables[m_sTable_NM_AUX_V].Rows.Add(n_RowNew);
                        m_dsRecipe.Tables[m_sTable_NM_AUX_V].AcceptChanges();
                    }
                }
            }
            //-

            //+ AUX Temperature Info
            if (AUX_Temp_List != null && AUX_Temp_List.Count > 0)
            {
                if (!m_dsRecipe.Tables.Contains(m_sTable_NM_AUX_T))
                {
                    DataTable n_dtAUX_T_Info = new DataTable(m_sTable_NM_AUX_T);

                    DataColumn[] n_Cols =
                    {
                          new DataColumn("AUX_T_Use")
                        , new DataColumn("AUX_T_File")
                        , new DataColumn("AUX_T_Step_Index")
                        , new DataColumn("AUX_T_Index")
                        , new DataColumn("AUX_T_Name")
                        , new DataColumn("AUX_T_Upper")
                        , new DataColumn("AUX_T_Lower")
                        , new DataColumn("AUX_T_Step")
                    };

                    n_dtAUX_T_Info.Columns.AddRange(n_Cols);
                    n_dtAUX_T_Info.AcceptChanges();

                    m_dsRecipe.Tables.Add(n_dtAUX_T_Info);
                    m_dsRecipe.AcceptChanges();
                }

                if (m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Count > 0)
                {
                    m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Clear();
                    m_dsRecipe.Tables[m_sTable_NM_AUX_T].AcceptChanges();
                }

                List<int> n_Keys_List = AUX_Temp_List.Keys.ToList();
                for (int i = 0; i < n_Keys_List.Count; i++)
                {
                    for (int k = 0; k < AUX_Temp_List[n_Keys_List[i]].Count; k++)
                    {
                        AUX_Temp_Recipe n_AUX_T_Info = AUX_Temp_List[n_Keys_List[i]][k];

                        DataRow n_RowNew = m_dsRecipe.Tables[m_sTable_NM_AUX_T].NewRow();

                        n_RowNew["AUX_T_Use"] = n_AUX_T_Info.AUX_T_Recipe_Use.ToString();
                        n_RowNew["AUX_T_File"] = n_AUX_T_Info.AUX_T_Recipe_File;
                        n_RowNew["AUX_T_Step_Index"] = n_AUX_T_Info.AUX_T_Recipe_Step_Index.ToString();
                        n_RowNew["AUX_T_Index"] = n_AUX_T_Info.AUX_T_Recipe_Idx.ToString();
                        n_RowNew["AUX_T_Name"] = n_AUX_T_Info.AUX_T_Recipe_Name;
                        n_RowNew["AUX_T_Upper"] = n_AUX_T_Info.AUX_T_Recipe_Upper.ToString();
                        n_RowNew["AUX_T_Lower"] = n_AUX_T_Info.AUX_T_Recipe_Lower.ToString();
                        n_RowNew["AUX_T_Step"] = n_AUX_T_Info.AUX_T_Recipe_Step.ToString();

                        m_dsRecipe.Tables[m_sTable_NM_AUX_T].Rows.Add(n_RowNew);
                        m_dsRecipe.Tables[m_sTable_NM_AUX_T].AcceptChanges();
                    }
                }
            }
            //-
            m_dsRecipe.WriteXml(n_sFile_Path);
        }

        //+ 사용 안함
        private void Init_Table()
        {
            //+ Basic Info
            DataTable n_Basic_Info = new DataTable("Basic_Info");
            DataColumn[] n_Basic_Col = new DataColumn[]
            {
                new DataColumn("Group_Name", typeof(string)),
                new DataColumn("Schedule_Name", typeof(string)),
                new DataColumn("Cycle_Count", typeof(string)),
            };
            n_Basic_Info.Columns.AddRange(n_Basic_Col);
            n_Basic_Info.AcceptChanges();
            //-

            //+ Safety_Info
            DataTable n_Safety_Info = new DataTable("Safety_Info");
            DataColumn[] n_Safety_Col = new DataColumn[]
            {
                new DataColumn("Volt_Min", typeof(string)),
                new DataColumn("Volt_Max", typeof(string)),
                new DataColumn("Curr_Min", typeof(string)),
                new DataColumn("Cruu_Max", typeof(string)),
                new DataColumn("Temp_Min", typeof(string)),
                new DataColumn("Temp_Max", typeof(string)),
                new DataColumn("DaqV_Min", typeof(string)),
                new DataColumn("DaqV_Max", typeof(string)),
                new DataColumn("DaqT_Min", typeof(string)),
                new DataColumn("DaqT_Max", typeof(string)),
                new DataColumn("BMSs_Min", typeof(string)),
                new DataColumn("BMSs_Max", typeof(string)),
                new DataColumn("BMSv_Min", typeof(string)),
                new DataColumn("BMSv_Max", typeof(string)),
                new DataColumn("BMSt_Min", typeof(string)),
                new DataColumn("BMSt_Max", typeof(string))
            };
            n_Safety_Info.Columns.AddRange(n_Safety_Col);
            n_Safety_Info.AcceptChanges();
            //-

            //+ Step_Info
            DataTable n_Step_Info = new DataTable("Step_Info");
            DataColumn[] n_Step_Col = new DataColumn[]
            {
                new DataColumn("Step_No",           typeof(string)),
                new DataColumn("Step_Type",         typeof(string)),
                new DataColumn("Step_Mode",         typeof(string)),
                new DataColumn("Work_CV",           typeof(string)),
                new DataColumn("Work_CC",           typeof(string)),
                new DataColumn("Work_Pattern",      typeof(string)),
                new DataColumn("ACIA_Start_Delay",  typeof(string)),
                new DataColumn("ACIA_Current",      typeof(string)),
                new DataColumn("ACIA_Range",        typeof(string)),
                new DataColumn("ACIA_Density",      typeof(string)),
                new DataColumn("ACIA_Delay",        typeof(string)),
                new DataColumn("Cut_Volt",          typeof(string)),
                new DataColumn("Cut_Curr",          typeof(string)),
                new DataColumn("Cut_Time_Hour",     typeof(string)),
                new DataColumn("Cut_Time_Min",      typeof(string)),
                new DataColumn("Cut_Time_Sec",      typeof(string)),
                new DataColumn("Cut_Capacity",      typeof(string)),
                new DataColumn("Cut_No_SOC_DOD",    typeof(string)),
                new DataColumn("Cut_Per_SOC_DOD",   typeof(string)),
                new DataColumn("Cycle_Log_Time",    typeof(string))
            };
            n_Step_Info.Columns.AddRange(n_Step_Col);
            n_Step_Info.AcceptChanges();
            //-

            //+ Safety_Info
            DataTable n_MDBC_Info = new DataTable("MDBC_Info");
            DataColumn[] n_MDBC_Col = new DataColumn[]
            {
                new DataColumn("CAN_USE",           typeof(string)),
                new DataColumn("CAN_MDBC_Path",     typeof(string)),
                new DataColumn("CAN_Safty_Upper",   typeof(string)),
                new DataColumn("CAN_Safty_Lower",   typeof(string)),
                new DataColumn("CAN_Cut_Upper",     typeof(string)),
                new DataColumn("CAN_Cut_Lower",     typeof(string)),
                new DataColumn("CODE_NO",           typeof(string)),
                new DataColumn("CODE_Name",         typeof(string)),
                new DataColumn("CODE_Desc",         typeof(string))
            };
            n_MDBC_Info.Columns.AddRange(n_MDBC_Col);
            n_MDBC_Info.AcceptChanges();
            //-

            m_dsRecipe = new DataSet("Recipe_Data");

            m_dsRecipe.Tables.Add(n_Basic_Info);
            m_dsRecipe.Tables.Add(n_Safety_Info);
            m_dsRecipe.Tables.Add(n_Step_Info);
            m_dsRecipe.Tables.Add(n_MDBC_Info);

            m_dsRecipe.AcceptChanges();
        }
        //-
    }
}