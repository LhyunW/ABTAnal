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
    public partial class frmSchedule_Viewer : Form
    {
        string m_sLoadRecipe_Path;

        clsRecipeData m_CurRecipeData;

        Dictionary<int, List<MDBC_Info>> m_Cur_CAN;

        Dictionary<int, List<AUX_Volt_Recipe>> m_Cur_AUX_V_Val;
        Dictionary<int, List<AUX_Temp_Recipe>> m_Cur_AUX_T_Val;

        public frmSchedule_Viewer(string n_sLoadRecipe_Path)
        {
            InitializeComponent();

            m_sLoadRecipe_Path = n_sLoadRecipe_Path;
        }

        private void frmSchedule_Viewer_Load(object sender, EventArgs e)
        {
            lb_V_FilePath.Text = m_sLoadRecipe_Path;
            Load_Recipe_Info();
        }

        private void Load_Recipe_Info()
        {
            if (m_CurRecipeData != null)
            {
                m_CurRecipeData = null;
            }

            m_CurRecipeData = new clsRecipeData(m_sLoadRecipe_Path);

            Display_Safety(m_CurRecipeData);
            Display_Step(m_CurRecipeData);

            if (m_Cur_CAN == null)
            {
                m_Cur_CAN = m_CurRecipeData.MDBC_List;
            }

            if (m_Cur_AUX_V_Val == null)
            {
                m_Cur_AUX_V_Val = m_CurRecipeData.AUX_Volt_List;
            }

            if (m_Cur_AUX_T_Val == null)
            {
                m_Cur_AUX_T_Val = m_CurRecipeData.AUX_Temp_List;
            }
        }

        private void Display_Safety(clsRecipeData n_RecipeData)
        {
            for (int i = 0; i < lv_Recipe_Safty.Items.Count; i++)
            {
                ListViewItem n_Item = lv_Recipe_Safty.Items[i];

                switch (i)
                {
                    case 0:
                        n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Volt_Min.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Volt_Max.ToString("0.000");
                        break;
                    case 1:
                        n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Curr_Min.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Curr_Max.ToString("0.000");
                        break;
                    case 2:
                        if(n_RecipeData.Temp_Use)   {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";        }
                        else                        {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Not Use";    }
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.Temp_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.Temp_Max.ToString("0.0");
                        break;
                    case 3:
                        if(n_RecipeData.DaqV_Use)   {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";        }
                        else                        {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Not Use";    }
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.DaqV_Min.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.DaqV_Max.ToString("0.000");
                        break;
                    case 4:
                        if(n_RecipeData.DaqT_Use)   {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";        }
                        else                        {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Not Use";    }
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.DaqT_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.DaqT_Max.ToString("0.0");
                        break;
                    case 5:
                        if(n_RecipeData.BMSs_Use)   {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";        }
                        else                        {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Not Use";    }
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSs_Min.ToString("0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSs_Max.ToString("0");
                        break;
                    case 6:
                        if(n_RecipeData.BMSv_Use)   {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";        }
                        else                        {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Not Use";    }
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSv_Min.ToString("0.000");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSv_Max.ToString("0.000");
                        break;
                    case 7:
                        if(n_RecipeData.BMSt_Use)   {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Use";        }
                        else                        {   n_Item.SubItems[lv_Header_Safty_Use.Index].Text = "Not Use";    }
                        n_Item.SubItems[lv_Header_Safty_Min.Index].Text = n_RecipeData.BMSt_Min.ToString("0.0");
                        n_Item.SubItems[lv_Header_Safty_Max.Index].Text = n_RecipeData.BMSt_Max.ToString("0.0");
                        break;
                }
            }
        }

        private void Display_Init_Step()
        {
            if (lv_Recipe_Step.Items.Count > 0)
            {
                lv_Recipe_Step.Items.Clear();
            }
        }

        private void Display_Step(clsRecipeData n_RecipeData)
        {
            if (lv_Recipe_Step.Items.Count > 0)
            {
                lv_Recipe_Step.Items.Clear();
            }

            if (n_RecipeData.Step_List.Count > 0)
            {
                lv_Recipe_Step.BeginUpdate();
                for (int i = 0; i < n_RecipeData.Step_List.Count; i++)
                {
                    Step_Info n_StepInfo = n_RecipeData.Step_List[i];

                    //+ 1. Step 번호
                    ListViewItem n_Item = new ListViewItem(n_StepInfo.Step_No.ToString());
                    //-

                    //+ 2. Step Type
                    string n_StepBuf = string.Empty;
                    switch ((STEP_TYPE)n_StepInfo.Step_Type)
                    {
                        case STEP_TYPE.CYCLE_START:
                            n_StepBuf = "Cycle Start";
                            break;
                        case STEP_TYPE.CHARGE:
                            n_StepBuf = "Charge";
                            break;
                        case STEP_TYPE.DISCHARGE:
                            n_StepBuf = "Discharge";
                            break;
                        case STEP_TYPE.PATTERN:
                            n_StepBuf = "Pattern";
                            break;
                        case STEP_TYPE.OCV:
                            n_StepBuf = "OCV";
                            break;
                        case STEP_TYPE.REST:
                            n_StepBuf = "Rest";
                            break;
                        case STEP_TYPE.ACIA:
                            n_StepBuf = "ACIA";
                            break;
                        case STEP_TYPE.INSULATE:
                            n_StepBuf = "Insulate";
                            break;
                        case STEP_TYPE.CYCLE_END:
                            n_StepBuf = "Cycle End";
                            break;
                        case STEP_TYPE.WORK_END:
                            n_StepBuf = "Schedule End";
                            break;
                    }
                    n_Item.SubItems.Add(n_StepBuf);
                    n_StepBuf = string.Empty;
                    //-

                    //+ 3. Step Mode + 4. 공정 조건
                    string n_sWork_Option = string.Empty;

                    switch ((STEP_MODE)n_StepInfo.Step_Mode)
                    {
                        case STEP_MODE.CCCV:
                            n_StepBuf = "CC/CV";
                            n_sWork_Option = string.Format("V={0}(V), I={1}(A)", n_StepInfo.Work_CV, n_StepInfo.Work_CC);
                            break;
                        case STEP_MODE.CC:
                            n_StepBuf = "CC";
                            n_sWork_Option = string.Format("I={0}(A)", n_StepInfo.Work_CC);
                            break;
                        case STEP_MODE.CP:
                            n_StepBuf = "CP";
                            n_sWork_Option = string.Format("P={0}(W)", n_StepInfo.Work_CP);
                            break;
                        case STEP_MODE.CR:
                            n_StepBuf = "CR";
                            n_sWork_Option = string.Format("R={0}(Ω)", n_StepInfo.Work_CR);
                            break;
                        case STEP_MODE.CV:
                            n_StepBuf = "CV";
                            n_sWork_Option = string.Format("V={0}(V)", n_StepInfo.Work_CV);
                            break;
                    }

                    if ((STEP_TYPE)n_StepInfo.Step_Type == STEP_TYPE.REST
                        || (STEP_TYPE)n_StepInfo.Step_Type == STEP_TYPE.PATTERN
                        || (STEP_TYPE)n_StepInfo.Step_Type == STEP_TYPE.OCV)
                    {
                        n_StepBuf = string.Empty;
                    }

                    if (n_StepInfo.ACIA_Use)
                    {
                        //ACIA
                        if ((STEP_TYPE)n_StepInfo.Step_Type == STEP_TYPE.ACIA || (STEP_TYPE)n_StepInfo.Step_Type == STEP_TYPE.REST)
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sWork_Option = string.Format("I-Range: {0}, Density: {1}", n_StepInfo.MBT_I_Range, n_StepInfo.MBT_Density);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                n_sWork_Option = string.Format("Test Current: {0}, Density: {1}", n_StepInfo.MxZ_Current, n_StepInfo.MxZ_Density);
                            }
                        }
                        else
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sWork_Option += string.Format(", ACIA(I-Range: {0}, Density: {1})", n_StepInfo.MBT_I_Range, n_StepInfo.MBT_Density);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                n_sWork_Option += string.Format(", ACIA(Test Current: {0}, Density: {1})", n_StepInfo.MxZ_Current, n_StepInfo.MxZ_Density);
                            }
                        }
                    }

                    n_Item.SubItems.Add(n_StepBuf);
                    n_StepBuf = string.Empty;

                    if (n_StepInfo.Step_Type == (int)STEP_TYPE.PATTERN)
                    {
                        FileInfo n_FileInfo = new FileInfo(n_StepInfo.Work_Pattern);
                        n_sWork_Option = n_FileInfo.Name;
                    }

                    n_Item.SubItems.Add(n_sWork_Option);
                    //-

                    //+ 5. 종료 조건
                    bool n_bAdding = false;
                    string n_sCutOffText = string.Empty;

                    //Cut_Volt
                    if (n_StepInfo.Cut_Volt_Use)
                    {
                        if (n_StepInfo.Step_Type == (int)STEP_TYPE.CHARGE)
                        {
                            n_sCutOffText = string.Format("V≥{0}(V)", n_StepInfo.Cut_Volt);
                        }
                        else if (n_StepInfo.Step_Type == (int)STEP_TYPE.DISCHARGE)
                        {
                            n_sCutOffText = string.Format("V≤{0}(V)", n_StepInfo.Cut_Volt);
                        }

                        n_bAdding = true;
                    }

                    //Cut_Curr
                    if (n_StepInfo.Cut_Curr_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        n_sCutOffText += string.Format("I≤{0}(A)", n_StepInfo.Cut_Curr);

                        n_bAdding = true;
                    }

                    //Cut_Time
                    if (n_StepInfo.Cut_Time_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        n_sCutOffText += string.Format("Δt≤{0}(sec)", n_StepInfo.Cut_Time);

                        n_bAdding = true;
                    }

                    //Cut_Capacity
                    if (n_StepInfo.Cut_Capacity_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        string n_Unit = string.Empty;

                        if (n_StepInfo.Cut_Capacity_Type == (int)CAPACITY_TYPE.CAPACITY)
                        {
                            n_Unit = "(Ah)";
                        }
                        else if (n_StepInfo.Cut_Capacity_Type == (int)CAPACITY_TYPE.ENERGY)
                        {
                            n_Unit = "(Wh)";
                        }

                        n_sCutOffText += string.Format("Capacity≥{0}{1}", n_StepInfo.Cut_Capacity, n_Unit);

                        n_bAdding = true;
                    }

                    if (n_StepInfo.Cut_SOC_DOD_Use)
                    {
                        if (n_bAdding)
                        {
                            n_sCutOffText = n_sCutOffText + ", ";
                        }

                        //if (n_StepInfo.Step_Type == (int)STEP_TYPE.CHARGE)
                        if (n_StepInfo.Cut_SOC_DOD_Type == 0) // DOD
                        {
                            n_sCutOffText += string.Format("DOD : Step {0}의 {1}%", n_StepInfo.Cut_No_SOC_DOD, n_StepInfo.Cut_Per_SOC_DOD);
                        }
                        //else if (n_StepInfo.Step_Type == (int)STEP_TYPE.DISCHARGE)
                        else if (n_StepInfo.Cut_SOC_DOD_Type == 1)
                        {
                            n_sCutOffText += string.Format("SOC : Step {0}의 {1}(%)", n_StepInfo.Cut_No_SOC_DOD, n_StepInfo.Cut_Per_SOC_DOD);
                        }
                    }

                    //ACIA
                    if (n_StepInfo.ACIA_Use)
                    {
                        if ((STEP_TYPE)n_StepInfo.Step_Type == STEP_TYPE.ACIA)
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sCutOffText = string.Format("Start Freq.: {0}㎐, End Freq.: {1}㎐", n_StepInfo.MBT_Start_Signal, n_StepInfo.MBT_End_Signal);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                if (n_StepInfo.MxZ_Range_Signal == 0)    // Single Signal
                                {
                                    n_sCutOffText = "Range Freq.: 4000㎐ ~ 1㎐";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 1)    // Single Signal
                                {
                                    n_sCutOffText = "Range Freq.: 4000㎐ ~ 0.1㎐";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 2)    // Single Signal
                                {
                                    n_sCutOffText = string.Format("Single Freq.: {0}㎐", n_StepInfo.MxZ_Single_Signal);
                                }
                            }
                        }
                        else
                        {
                            if (n_StepInfo.ACIA_Type == 0)       // MBT
                            {
                                n_sCutOffText += string.Format(", ACIA(Start Freq.: {0}㎐, End Freq.: {1}㎐)", n_StepInfo.MBT_Start_Signal, n_StepInfo.MBT_End_Signal);
                            }
                            else if (n_StepInfo.ACIA_Type == 1)  // MxZ
                            {
                                if (n_StepInfo.MxZ_Range_Signal == 0)    // Single Signal
                                {
                                    n_sCutOffText += ", ACIA(Range Freq.: 4000㎐ ~ 1㎐)";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 1)    // Single Signal
                                {
                                    n_sCutOffText += ", ACIA(Range Freq.: 4000㎐ ~ 0.1㎐)";
                                }
                                else if (n_StepInfo.MxZ_Range_Signal == 2)    // Single Signal
                                {
                                    n_sCutOffText += string.Format(", ACIA(Single Freq.: {0}㎐)", n_StepInfo.MxZ_Single_Signal);
                                }
                            }
                        }
                    }

                    //n_Item.SubItems.Add(n_sCutOffText);
                    //-

                    //+ 6.1. Cycle 횟수
                    if ((STEP_TYPE)n_StepInfo.Step_Type == STEP_TYPE.CYCLE_END)
                    {
                        n_sCutOffText = "Cycle Count : " + n_StepInfo.Cycle_Cnt.ToString();
                    }
                    //-

                    n_Item.SubItems.Add(n_sCutOffText);

                    //+ 6.2. 기록 조건
                    if ((STEP_TYPE)n_StepInfo.Step_Type != STEP_TYPE.CYCLE_START
                        && (STEP_TYPE)n_StepInfo.Step_Type != STEP_TYPE.CYCLE_END
                        && (STEP_TYPE)n_StepInfo.Step_Type != STEP_TYPE.WORK_END)
                    {
                        if (n_StepInfo.Logging_Time_Use)
                        {
                            n_Item.SubItems.Add("Δt=" + n_StepInfo.Logging_Time.ToString() + " (㎳)");
                        }
                        else
                        {
                            n_Item.SubItems.Add("None");
                        }
                    }
                    else
                    {
                        n_Item.SubItems.Add("");
                    }
                    //-

                    //+ Move Step 조건
                    string n_sMoveStep = string.Empty;

                    if (n_StepInfo.Move_Step_Volt > -1)
                    {
                        n_sMoveStep = "V:" + (n_StepInfo.Move_Step_Volt + 1).ToString();
                    }

                    if (n_StepInfo.Move_Step_Curr > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", A:" + (n_StepInfo.Move_Step_Curr + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "A:" + (n_StepInfo.Move_Step_Curr + 1).ToString();
                        }
                    }

                    if (n_StepInfo.Move_Step_Time > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", T:" + (n_StepInfo.Move_Step_Time + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "T:" + (n_StepInfo.Move_Step_Time + 1).ToString();
                        }
                    }

                    if (n_StepInfo.Move_Step_Capa > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", C:" + (n_StepInfo.Move_Step_Capa + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "C:" + (n_StepInfo.Move_Step_Capa + 1).ToString();
                        }
                    }

                    if (n_StepInfo.Move_Step_SOC_DOD > -1)
                    {
                        if (!n_sMoveStep.Equals(string.Empty))
                        {
                            n_sMoveStep += ", S&D:" + (n_StepInfo.Move_Step_SOC_DOD + 1).ToString();
                        }
                        else
                        {
                            n_sMoveStep = "S&D:" + (n_StepInfo.Move_Step_SOC_DOD + 1).ToString();
                        }
                    }

                    if (n_sMoveStep.Length <= 0)
                    {
                        n_sMoveStep = "Next Step";
                    }

                    if (n_StepInfo.Step_Type != (int)STEP_TYPE.CYCLE_START
                        && n_StepInfo.Step_Type != (int)STEP_TYPE.CYCLE_END
                        && n_StepInfo.Step_Type != (int)STEP_TYPE.WORK_END)
                    {
                        n_Item.SubItems.Add(n_sMoveStep);
                    }
                    else
                    {
                        n_Item.SubItems.Add("");
                    }
                    //-

                    lv_Recipe_Step.Items.Add(n_Item);
                }

                ColumnSizeAutoChange(lv_Recipe_Step);

                lv_Recipe_Step.EndUpdate();
            }
        }

        private void ColumnSizeAutoChange(ListView n_ListView)
        {
            n_ListView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            ListView.ColumnHeaderCollection n_Item_CC = n_ListView.Columns;

            for (int i = 0; i < n_Item_CC.Count; i++)
            {
                int n_iCol_Width = TextRenderer.MeasureText(n_Item_CC[i].Text, n_ListView.Font).Width + 10;

                if (n_iCol_Width > n_Item_CC[i].Width)
                {
                    n_Item_CC[i].Width = n_iCol_Width;
                }
            }
        }

        private void bt_View_Can_Click(object sender, EventArgs e)
        {
        }

        private void bt_View_Aux_Click(object sender, EventArgs e)
        {
        }

        private void bt_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
