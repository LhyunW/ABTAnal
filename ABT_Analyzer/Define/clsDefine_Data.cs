using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Drawing;

namespace ABT_Analyzer
{
    public static class Menu_Type
    {
        public const string File_Path  = "1-1";
        public const string File_Exit  = "1-2";
        public const string View_Sch   = "2-1";
        public const string View_Res   = "3-1";
        public const string View_Cyc   = "3-2";
        public const string View_ACI   = "3-3";
        public const string View_DAQ   = "3-4";
        public const string Info_APP   = "4-1";
    }

    public enum TabPage_Type
    {
        Res = 0,
        Cyc = 1,
        ACI = 2,
        DAQ = 3
    }

    public enum Data_Type
    {
        NON = -1,   // Undefine Data
        CYC = 1,    // Cycler(Charge/Discharge) Data
        ACI = 2,    // ACIA Data
        INS = 3,    // Insulatetester Data
        CAN = 4,    // CAN Data
        RES = 5,    // Result Data
        SCH = 6     // Schedule Data
    }

    public enum Res_Type
    {
        Raw_Data = 0,
        End_Data = 1
    }

    public enum Cyc_Type
    {
        Raw_Data = 0,
        End_Data = 1
    }

    public enum ACIA_Graph_Type
    {
        Nyquist     = 0,
        Bode_Z      = 1,
        Bode_phase  = 2
    }

    public struct Define_File
    {
        public string       CH_NAME;
        public string       FileExtention;
        public Data_Type    DataType;

        public FileInfo     File_Info;

        public void Reset_Value()
        {
            CH_NAME = string.Empty;
            FileExtention = string.Empty;
            DataType = Data_Type.NON;

            File_Info = null;
        }
    }

    public struct ACIA_Meas_Info
    {
        public string Model;
        public string Serial_No;

        public string Time_Start;
        public string Time_End;
        public string Duration;

        public string Alter_Curr;
        public string Skip_Cycle;
        public string Max_Delay;
        public string Cable_Type;

        public string RS;
        public string RST;
        public string Cdl;
        public string Appr_Start;
        public string Appr_End;

        public void Value_Reset()
        {
            Model        = string.Empty;
            Serial_No    = string.Empty;

            Time_Start   = string.Empty;
            Time_End     = string.Empty;
            Duration     = string.Empty;

            Alter_Curr   = string.Empty;
            Skip_Cycle   = string.Empty;
            Max_Delay    = string.Empty;
            Cable_Type   = string.Empty;

            RS           = string.Empty;
            RST          = string.Empty;
            Cdl          = string.Empty;
            Appr_Start   = string.Empty;
            Appr_End     = string.Empty;
        }
    }

    public enum STEP_TYPE
    {
        //NONE            = -1,
        //CYCLE_START     = 0,
        //CHARGE          = 1,
        //DISCHARGE       = 2,
        //REST            = 3,
        //ACIA            = 4,
        //INSULATE        = 5,
        //CYCLE_END       = 6

        //NONE            = -1,
        //CYCLE_START     = 0,
        //CHARGE          = 1,
        //DISCHARGE       = 2,
        //PATTERN         = 3,
        //OCV             = 4,
        //REST            = 5,
        //ACIA            = 6,
        //INSULATE        = 7,
        //CYCLE_END       = 8

        NONE = -1,
        CYCLE_START = 0,
        CHARGE = 1,
        DISCHARGE = 2,
        PATTERN = 3,
        OCV = 4,
        REST = 5,
        ACIA = 6,
        INSULATE = 7,
        CYCLE_END = 8,
        WORK_END = 9
    }

    public enum STEP_MODE
    {
        NONE = -1,
        CCCV = 0,
        CC = 1,
        CP = 2,
        CR = 3,
        CV = 4
    }

    public enum CAPACITY_TYPE
    {
        CAPACITY = 0,
        ENERGY = 1
    }

    public struct Step_Info
    {
        //+ 기본 Step 정보
        public int Step_No;
        public int Step_Type;
        public int Step_Mode;
        //-

        //+ 충/방전 작업 설정 값
        public float Work_CV;
        public float Work_CC;
        public float Work_CP;
        public float Work_CR;
        //public float Work_CCCV;  // ghbaik
        public string Work_Pattern;
        //-

        //+ ACIA 작업 설정 값
        public bool ACIA_Use;
        public int ACIA_Type;   // 0: MBT, 1: MxZ
        //+ MBT
        public double MBT_Start_Signal;
        public double MBT_End_Signal;
        public double MBT_I_Range;
        public int MBT_Density;
        public int MBT_Delay;
        public int MBT_Skip_Cycle;
        //-

        //+ MxZ
        public int MxZ_Start_Delay;
        public double MxZ_Current;
        public int MxZ_Density;
        public int MxZ_Delay;
        public int MxZ_Range_Signal;
        public double MxZ_Single_Signal;
        //-
        //-

        //+ Insulate 작업 설정 값

        //-

        //+ 작업 종료 조건 설정 값
        public bool Cut_Volt_Use;
        public float Cut_Volt;
        public bool Cut_Curr_Use;
        public float Cut_Curr;
        public bool Cut_Time_Use;
        public int Cut_Time;
        public int Cut_Time_Hour;
        public int Cut_Time_Min;
        public int Cut_Time_Sec;
        public bool Cut_Capacity_Use;
        public int Cut_Capacity_Type;
        public float Cut_Capacity;
        public int Cut_SOC_DOD_Type;
        public bool Cut_SOC_DOD_Use;
        public int Cut_No_SOC_DOD;
        public int Cut_Per_SOC_DOD;
        //-

        //+ Cycle 횟수 설정 값
        public int Cycle_Cnt;
        //-

        //+ 기록 조건 설정 값
        public bool Logging_Time_Use;
        public int Logging_Time;           // ms

        public bool Logging_Time_Volt_Use;  // 전압의 큰 변위가 발생 했을 시 Logging Time 사용 유무
        public int Logging_Time_Volt;      // 전압의 큰 변위가 발생 했을 시 Logging Time (ms)
        public bool Logging_Time_Curr_Use;  // 전류의 큰 변위가 발생 했을 시 Logging Time 사용 유무
        public int Logging_Time_Curr;      // 전류의 큰 변위가 발생 했을 시 Logging Time (ms)
        public bool Logging_Time_Temp_Use;  // 온도의 큰 변위가 발생 했을 시 Logging Time 사용 유무
        public int Logging_Time_Temp;      // 온도의 큰 변위가 발생 했을 시 Logging Time (ms)
        //-

        //+ Cut-Off 조건으로 이동 Step 설정
        public int Move_Step_Volt;
        public int Move_Step_Curr;
        public int Move_Step_Time;
        public int Move_Step_Capa;
        public int Move_Step_SOC_DOD;
        //-

        //+ CAN 조건 사용 여부 설정
        public bool CAN_USE;
        public string CAN_File;
        public List<int> CAN_INDEX;
        //-

        //+ CAN 조건 사용 여부 설정
        public bool AUX_USE;
        public string AUX_File;
        public List<int> AUX_V_INDEX;
        public List<int> AUX_T_INDEX;
        //-

        public void Reset()
        {
            //+ 기본 Step 정보
            Step_No = 0;
            Step_Type = -1;
            Step_Mode = -1;
            //-

            //+ 충/방전 작업 설정 값
            Work_CV = 0;
            Work_CC = 0;
            Work_CP = 0;
            Work_CR = 0;
            Work_Pattern = "";
            //-

            //+ ACIA 작업 설정 값
            //+ [Revision By LBG] 22.05.02 : ACIA의 MBT와 MxZ로 분리
            //+ MBT
            MBT_Start_Signal = 0;
            MBT_End_Signal = 0;
            MBT_I_Range = 0;
            MBT_Density = 0;
            MBT_Delay = 0;
            MBT_Skip_Cycle = 0;
            //-

            //+ MxZ
            MxZ_Start_Delay = 0;
            MxZ_Current = 0;
            MxZ_Density = 0;
            MxZ_Delay = 0;
            MxZ_Range_Signal = 0;
            MxZ_Single_Signal = 0;
            //-

            //+ Insulate 작업 설정 값

            //-

            //+ 작업 종료 조건 설정 값
            Cut_Volt_Use = false;
            Cut_Volt = 0;
            Cut_Curr_Use = false;
            Cut_Curr = 0;
            Cut_Time_Use = false;
            Cut_Time = 0;
            Cut_Time_Hour = 0;
            Cut_Time_Min = 0;
            Cut_Time_Sec = 0;
            Cut_Capacity_Use = false;
            Cut_Capacity_Type = 0;
            Cut_Capacity = 0;
            Cut_SOC_DOD_Type = 0;
            Cut_SOC_DOD_Use = false;
            Cut_No_SOC_DOD = 0;
            Cut_Per_SOC_DOD = 0;
            //-

            //+ Cycle 횟수 설정 값
            Cycle_Cnt = -1;
            //-

            //+ 기록 조건 설정 값
            Logging_Time_Use = false;
            Logging_Time = 0;        // ms

            Logging_Time_Volt_Use = false;    // 전압의 큰 변위가 발생 했을 시 Logging Time 사용 유무
            Logging_Time_Volt = 0;        // 전압의 큰 변위가 발생 했을 시 Logging Time (ms)
            Logging_Time_Curr_Use = false;    // 전류의 큰 변위가 발생 했을 시 Logging Time 사용 유무
            Logging_Time_Curr = 0;        // 전류의 큰 변위가 발생 했을 시 Logging Time (ms)
            Logging_Time_Temp_Use = false;    // 온도의 큰 변위가 발생 했을 시 Logging Time 사용 유무
            Logging_Time_Temp = 0;        // 온도의 큰 변위가 발생 했을 시 Logging Time (ms)
            //-

            //+ Cut-Off 조건 별로 Step 이동 정의
            Move_Step_Volt = -1;      // -99일 경우 Next Step, -9일 경우 End
            Move_Step_Curr = -1;
            Move_Step_Time = -1;
            Move_Step_Capa = -1;
            Move_Step_SOC_DOD = -1;
            //-

            //+ CAN 조건 사용 여부 설정
            CAN_USE = false;
            CAN_INDEX = new List<int>();
            //-

            //+ AUX 조건 사용 여부 설정
            AUX_USE = false;
            AUX_V_INDEX = new List<int>(); ;
            AUX_T_INDEX = new List<int>(); ;
            //-
        }
    }

    public struct MDBC_Info
    {
        public bool CAN_Use;
        public string File_Name;
        public int Step_Index;
        public string Signal_Name;                // Signal Name
        public int Signal_Addr;                // Signal Address
        public int Signal_SBit;                // Signal Start Bit
        public int Signal_Size;                // Signal Size
        public string Signal_ByteOrder;           // Signal Byte Order (0 : Little [L], 1 : Big [B])
        public string Signal_Type;                // Signal Value Type ( Unsigned : U, Signed : S)
        public int Signal_Factor;              // Signal Factor
        public int Signal_Offset;              // Signal Offset
        public int Signal_Min;                 // Signal Min
        public int Signal_Max;                 // Signal Max
        public string Signal_Unit;                // Signal Unit
        public string Signal_Comment;             // Signal Description
        public string Signal_Value;               // Signal Value

        public float CAN_Safty_Upper;
        public float CAN_Safty_Lower;
        public float CAN_Cut_Upper;
        public float CAN_Cut_Lower;

        public int CODE_NO;
        public string CODE_Name;
        public string CODE_Desc;

        public void Reset()
        {
            File_Name = string.Empty;
            Step_Index = -1;
            Signal_Name = string.Empty;
            Signal_Addr = -1;
            Signal_SBit = -1;
            Signal_Size = -1;
            Signal_ByteOrder = string.Empty;
            Signal_Type = string.Empty;
            Signal_Factor = -1;
            Signal_Offset = -1;
            Signal_Min = -1;
            Signal_Max = -1;
            Signal_Unit = string.Empty;
            Signal_Comment = string.Empty;
            Signal_Value = string.Empty;

            CAN_Safty_Upper = -1;
            CAN_Safty_Lower = -1;
            CAN_Cut_Upper = -1;
            CAN_Cut_Lower = -1;

            CODE_NO = -1;
            CODE_Name = string.Empty;
            CODE_Desc = string.Empty;
        }
    }

    public struct CAN_CODE_INFO
    {
        public string Code_No;
        public string Code_Name;
        public string Code_Desc;

        public void Reset()
        {
            Code_No = string.Empty;
            Code_Name = string.Empty;
            Code_Desc = string.Empty;
        }
    }

    public static class AUX_Set_Table
    {
        public const string m_tb_Name_Volt = "AUX_Info_Volt";
        public const string m_tb_Name_Temp = "AUX_Info_Temp";
    }

    public struct AUX_Info_Volt
    {
        public int AUX_V_Idx;
        public string AUX_V_Name;
        public float AUX_V_Upper;
        public float AUX_V_Lower;

        public void Reset()
        {
            AUX_V_Idx = -1;
            AUX_V_Name = string.Empty;
            AUX_V_Upper = -1;
            AUX_V_Lower = -1;
        }
    }

    public struct AUX_Info_Temp
    {
        public int AUX_T_Idx;
        public string AUX_T_Name;
        public float AUX_T_Upper;
        public float AUX_T_Lower;

        public void Reset()
        {
            AUX_T_Idx = -1;
            AUX_T_Name = string.Empty;
            AUX_T_Upper = -1;
            AUX_T_Lower = -1;
        }
    }

    public struct AUX_Volt_Recipe
    {
        public bool AUX_V_Recipe_Use;
        public string AUX_V_Recipe_File;
        public int AUX_V_Recipe_Step_Index;
        public int AUX_V_Recipe_Idx;
        public string AUX_V_Recipe_Name;
        public float AUX_V_Recipe_Upper;
        public float AUX_V_Recipe_Lower;
        public int AUX_V_Recipe_Step;

        public void Reset()
        {
            AUX_V_Recipe_Use = false;
            AUX_V_Recipe_File = string.Empty;
            AUX_V_Recipe_Step_Index = -1;
            AUX_V_Recipe_Idx = -1;
            AUX_V_Recipe_Name = string.Empty;
            AUX_V_Recipe_Upper = -1;
            AUX_V_Recipe_Lower = -1;
            AUX_V_Recipe_Step = -1;
        }
    }

    public struct AUX_Temp_Recipe
    {
        public bool AUX_T_Recipe_Use;
        public string AUX_T_Recipe_File;
        public int AUX_T_Recipe_Step_Index;
        public int AUX_T_Recipe_Idx;
        public string AUX_T_Recipe_Name;
        public float AUX_T_Recipe_Upper;
        public float AUX_T_Recipe_Lower;
        public int AUX_T_Recipe_Step;

        public void Reset()
        {
            AUX_T_Recipe_Use = false;
            AUX_T_Recipe_File = string.Empty;
            AUX_T_Recipe_Step_Index = -1;
            AUX_T_Recipe_Idx = -1;
            AUX_T_Recipe_Name = string.Empty;
            AUX_T_Recipe_Upper = -1;
            AUX_T_Recipe_Lower = -1;
            AUX_T_Recipe_Step = -1;
        }
    }
}
