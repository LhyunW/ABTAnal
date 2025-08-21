
namespace ABT_Analyzer
{
    partial class MainFrame
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrame));
            this.sts_Main = new System.Windows.Forms.StatusStrip();
            this.ts_Main = new System.Windows.Forms.ToolStrip();
            this.tbt_Open_Work = new System.Windows.Forms.ToolStripButton();
            this.tbt_Splite_01 = new System.Windows.Forms.ToolStripSeparator();
            this.tbt_Schedule_View = new System.Windows.Forms.ToolStripButton();
            this.tlp_Load_Status = new System.Windows.Forms.TableLayoutPanel();
            this.lb_Status_CH = new System.Windows.Forms.Label();
            this.prog_CH = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.pn_Load_Status = new System.Windows.Forms.Panel();
            this.pn_Base_Frame = new System.Windows.Forms.Panel();
            this.spc_Base = new System.Windows.Forms.SplitContainer();
            this.tlp_Work_List = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Date_List = new System.Windows.Forms.GroupBox();
            this.lv_Date_List = new System.Windows.Forms.ListView();
            this.D_Col_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.D_Col_Date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grb_Work_List = new System.Windows.Forms.GroupBox();
            this.lv_Work_List = new System.Windows.Forms.ListView();
            this.S_Col_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.S_Col_Work_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grb_Schedule_List = new System.Windows.Forms.GroupBox();
            this.lv_Schedule_List = new System.Windows.Forms.ListView();
            this.W_Col_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.W_Col_Schedule_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tbc_Work_Data = new System.Windows.Forms.TabControl();
            this.tbp_Result = new System.Windows.Forms.TabPage();
            this.tbp_Cycler = new System.Windows.Forms.TabPage();
            this.tbp_ACIA = new System.Windows.Forms.TabPage();
            this.tbp_DAQ = new System.Windows.Forms.TabPage();
            this.MainMenu = new System.Windows.Forms.MenuStrip();
            this.menu_File = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_File_Path = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menu_File_Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleViewSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_View = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_View_Res = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_View_Cyc = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_View_ACI = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_View_DAQ = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_Info = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_Info_App = new System.Windows.Forms.ToolStripMenuItem();
            this.tlp_Work_List_Base = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Work_List_Refresh = new System.Windows.Forms.Button();
            this.ts_Main.SuspendLayout();
            this.tlp_Load_Status.SuspendLayout();
            this.pn_Load_Status.SuspendLayout();
            this.pn_Base_Frame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spc_Base)).BeginInit();
            this.spc_Base.Panel1.SuspendLayout();
            this.spc_Base.Panel2.SuspendLayout();
            this.spc_Base.SuspendLayout();
            this.tlp_Work_List.SuspendLayout();
            this.grb_Date_List.SuspendLayout();
            this.grb_Work_List.SuspendLayout();
            this.grb_Schedule_List.SuspendLayout();
            this.tbc_Work_Data.SuspendLayout();
            this.MainMenu.SuspendLayout();
            this.tlp_Work_List_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // sts_Main
            // 
            this.sts_Main.Location = new System.Drawing.Point(5, 834);
            this.sts_Main.Name = "sts_Main";
            this.sts_Main.Size = new System.Drawing.Size(1374, 22);
            this.sts_Main.TabIndex = 2;
            this.sts_Main.Text = "statusStrip1";
            // 
            // ts_Main
            // 
            this.ts_Main.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ts_Main.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.ts_Main.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tbt_Open_Work,
            this.tbt_Splite_01,
            this.tbt_Schedule_View});
            this.ts_Main.Location = new System.Drawing.Point(0, 24);
            this.ts_Main.Name = "ts_Main";
            this.ts_Main.Size = new System.Drawing.Size(1374, 39);
            this.ts_Main.TabIndex = 31;
            this.ts_Main.Text = "toolStrip1";
            // 
            // tbt_Open_Work
            // 
            this.tbt_Open_Work.AutoSize = false;
            this.tbt_Open_Work.Image = global::ABT_Analyzer.Properties.Resources.Work_Open;
            this.tbt_Open_Work.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbt_Open_Work.Name = "tbt_Open_Work";
            this.tbt_Open_Work.Size = new System.Drawing.Size(150, 36);
            this.tbt_Open_Work.Text = "Open Work";
            this.tbt_Open_Work.Click += new System.EventHandler(this.tbt_Open_Work_Click);
            // 
            // tbt_Splite_01
            // 
            this.tbt_Splite_01.Name = "tbt_Splite_01";
            this.tbt_Splite_01.Size = new System.Drawing.Size(6, 39);
            // 
            // tbt_Schedule_View
            // 
            this.tbt_Schedule_View.AutoSize = false;
            this.tbt_Schedule_View.Image = global::ABT_Analyzer.Properties.Resources.Recipe_View;
            this.tbt_Schedule_View.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbt_Schedule_View.Name = "tbt_Schedule_View";
            this.tbt_Schedule_View.Size = new System.Drawing.Size(150, 36);
            this.tbt_Schedule_View.Text = "Schedule View";
            this.tbt_Schedule_View.Click += new System.EventHandler(this.tbt_Schedule_View_Click);
            // 
            // tlp_Load_Status
            // 
            this.tlp_Load_Status.ColumnCount = 3;
            this.tlp_Load_Status.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Load_Status.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 500F));
            this.tlp_Load_Status.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Load_Status.Controls.Add(this.lb_Status_CH, 1, 1);
            this.tlp_Load_Status.Controls.Add(this.prog_CH, 1, 3);
            this.tlp_Load_Status.Controls.Add(this.label1, 1, 2);
            this.tlp_Load_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Load_Status.Location = new System.Drawing.Point(20, 20);
            this.tlp_Load_Status.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Load_Status.Name = "tlp_Load_Status";
            this.tlp_Load_Status.RowCount = 5;
            this.tlp_Load_Status.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Load_Status.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Load_Status.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Load_Status.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Load_Status.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Load_Status.Size = new System.Drawing.Size(1334, 789);
            this.tlp_Load_Status.TabIndex = 0;
            // 
            // lb_Status_CH
            // 
            this.lb_Status_CH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_Status_CH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Status_CH.Location = new System.Drawing.Point(422, 325);
            this.lb_Status_CH.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lb_Status_CH.Name = "lb_Status_CH";
            this.lb_Status_CH.Size = new System.Drawing.Size(490, 38);
            this.lb_Status_CH.TabIndex = 3;
            this.lb_Status_CH.Text = "CH : Total - 0, Progress - 0";
            this.lb_Status_CH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_Status_CH.Visible = false;
            // 
            // prog_CH
            // 
            this.prog_CH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prog_CH.Location = new System.Drawing.Point(422, 425);
            this.prog_CH.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.prog_CH.Name = "prog_CH";
            this.prog_CH.Size = new System.Drawing.Size(490, 38);
            this.prog_CH.TabIndex = 4;
            this.prog_CH.Visible = false;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(422, 375);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(490, 38);
            this.label1.TabIndex = 5;
            this.label1.Text = "잠시만 기다려 주세요.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pn_Load_Status
            // 
            this.pn_Load_Status.Controls.Add(this.tlp_Load_Status);
            this.pn_Load_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn_Load_Status.Location = new System.Drawing.Point(5, 5);
            this.pn_Load_Status.Name = "pn_Load_Status";
            this.pn_Load_Status.Padding = new System.Windows.Forms.Padding(20);
            this.pn_Load_Status.Size = new System.Drawing.Size(1374, 829);
            this.pn_Load_Status.TabIndex = 30;
            this.pn_Load_Status.Visible = false;
            // 
            // pn_Base_Frame
            // 
            this.pn_Base_Frame.Controls.Add(this.spc_Base);
            this.pn_Base_Frame.Controls.Add(this.ts_Main);
            this.pn_Base_Frame.Controls.Add(this.MainMenu);
            this.pn_Base_Frame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn_Base_Frame.Location = new System.Drawing.Point(5, 5);
            this.pn_Base_Frame.Name = "pn_Base_Frame";
            this.pn_Base_Frame.Size = new System.Drawing.Size(1374, 829);
            this.pn_Base_Frame.TabIndex = 33;
            // 
            // spc_Base
            // 
            this.spc_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spc_Base.Location = new System.Drawing.Point(0, 63);
            this.spc_Base.Margin = new System.Windows.Forms.Padding(0);
            this.spc_Base.Name = "spc_Base";
            // 
            // spc_Base.Panel1
            // 
            this.spc_Base.Panel1.Controls.Add(this.tlp_Work_List);
            this.spc_Base.Panel1MinSize = 260;
            // 
            // spc_Base.Panel2
            // 
            this.spc_Base.Panel2.Controls.Add(this.tbc_Work_Data);
            this.spc_Base.Panel2MinSize = 900;
            this.spc_Base.Size = new System.Drawing.Size(1374, 766);
            this.spc_Base.SplitterDistance = 280;
            this.spc_Base.TabIndex = 33;
            // 
            // tlp_Work_List
            // 
            this.tlp_Work_List.ColumnCount = 1;
            this.tlp_Work_List.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_List.Controls.Add(this.grb_Date_List, 0, 2);
            this.tlp_Work_List.Controls.Add(this.grb_Work_List, 0, 0);
            this.tlp_Work_List.Controls.Add(this.grb_Schedule_List, 0, 1);
            this.tlp_Work_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Work_List.Location = new System.Drawing.Point(0, 0);
            this.tlp_Work_List.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Work_List.Name = "tlp_Work_List";
            this.tlp_Work_List.RowCount = 3;
            this.tlp_Work_List.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlp_Work_List.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlp_Work_List.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_List.Size = new System.Drawing.Size(280, 766);
            this.tlp_Work_List.TabIndex = 32;
            // 
            // grb_Date_List
            // 
            this.grb_Date_List.Controls.Add(this.lv_Date_List);
            this.grb_Date_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Date_List.Location = new System.Drawing.Point(5, 505);
            this.grb_Date_List.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Date_List.Name = "grb_Date_List";
            this.grb_Date_List.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Date_List.Size = new System.Drawing.Size(270, 256);
            this.grb_Date_List.TabIndex = 34;
            this.grb_Date_List.TabStop = false;
            this.grb_Date_List.Text = "Work Date List";
            // 
            // lv_Date_List
            // 
            this.lv_Date_List.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Date_List.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.D_Col_No,
            this.D_Col_Date});
            this.lv_Date_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Date_List.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lv_Date_List.FullRowSelect = true;
            this.lv_Date_List.GridLines = true;
            this.lv_Date_List.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Date_List.HideSelection = false;
            this.lv_Date_List.Location = new System.Drawing.Point(5, 20);
            this.lv_Date_List.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Date_List.MultiSelect = false;
            this.lv_Date_List.Name = "lv_Date_List";
            this.lv_Date_List.Size = new System.Drawing.Size(260, 231);
            this.lv_Date_List.TabIndex = 29;
            this.lv_Date_List.Tag = "BD";
            this.lv_Date_List.UseCompatibleStateImageBehavior = false;
            this.lv_Date_List.View = System.Windows.Forms.View.Details;
            this.lv_Date_List.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_Date_List_MouseDoubleClick);
            // 
            // D_Col_No
            // 
            this.D_Col_No.Text = "No.";
            // 
            // D_Col_Date
            // 
            this.D_Col_Date.Text = "Work Date";
            this.D_Col_Date.Width = 160;
            // 
            // grb_Work_List
            // 
            this.grb_Work_List.Controls.Add(this.tlp_Work_List_Base);
            this.grb_Work_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Work_List.Location = new System.Drawing.Point(5, 5);
            this.grb_Work_List.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Work_List.Name = "grb_Work_List";
            this.grb_Work_List.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Work_List.Size = new System.Drawing.Size(270, 240);
            this.grb_Work_List.TabIndex = 32;
            this.grb_Work_List.TabStop = false;
            this.grb_Work_List.Text = "Work List";
            // 
            // lv_Work_List
            // 
            this.lv_Work_List.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Work_List.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.S_Col_No,
            this.S_Col_Work_Name});
            this.lv_Work_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Work_List.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lv_Work_List.FullRowSelect = true;
            this.lv_Work_List.GridLines = true;
            this.lv_Work_List.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Work_List.HideSelection = false;
            this.lv_Work_List.Location = new System.Drawing.Point(0, 35);
            this.lv_Work_List.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Work_List.MultiSelect = false;
            this.lv_Work_List.Name = "lv_Work_List";
            this.lv_Work_List.Size = new System.Drawing.Size(260, 180);
            this.lv_Work_List.TabIndex = 29;
            this.lv_Work_List.Tag = "BD";
            this.lv_Work_List.UseCompatibleStateImageBehavior = false;
            this.lv_Work_List.View = System.Windows.Forms.View.Details;
            this.lv_Work_List.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_Work_List_MouseDoubleClick);
            // 
            // S_Col_No
            // 
            this.S_Col_No.Text = "No.";
            // 
            // S_Col_Work_Name
            // 
            this.S_Col_Work_Name.Text = "Work Name";
            this.S_Col_Work_Name.Width = 160;
            // 
            // grb_Schedule_List
            // 
            this.grb_Schedule_List.Controls.Add(this.lv_Schedule_List);
            this.grb_Schedule_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Schedule_List.Location = new System.Drawing.Point(5, 255);
            this.grb_Schedule_List.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Schedule_List.Name = "grb_Schedule_List";
            this.grb_Schedule_List.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Schedule_List.Size = new System.Drawing.Size(270, 240);
            this.grb_Schedule_List.TabIndex = 31;
            this.grb_Schedule_List.TabStop = false;
            this.grb_Schedule_List.Text = "Schedule List";
            // 
            // lv_Schedule_List
            // 
            this.lv_Schedule_List.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Schedule_List.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.W_Col_No,
            this.W_Col_Schedule_Name});
            this.lv_Schedule_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Schedule_List.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lv_Schedule_List.FullRowSelect = true;
            this.lv_Schedule_List.GridLines = true;
            this.lv_Schedule_List.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Schedule_List.HideSelection = false;
            this.lv_Schedule_List.Location = new System.Drawing.Point(5, 20);
            this.lv_Schedule_List.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Schedule_List.MultiSelect = false;
            this.lv_Schedule_List.Name = "lv_Schedule_List";
            this.lv_Schedule_List.Size = new System.Drawing.Size(260, 215);
            this.lv_Schedule_List.TabIndex = 29;
            this.lv_Schedule_List.Tag = "BD";
            this.lv_Schedule_List.UseCompatibleStateImageBehavior = false;
            this.lv_Schedule_List.View = System.Windows.Forms.View.Details;
            this.lv_Schedule_List.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lv_Sche_List_MouseDoubleClick);
            // 
            // W_Col_No
            // 
            this.W_Col_No.Text = "No.";
            // 
            // W_Col_Schedule_Name
            // 
            this.W_Col_Schedule_Name.Text = "Schedule Name";
            this.W_Col_Schedule_Name.Width = 160;
            // 
            // tbc_Work_Data
            // 
            this.tbc_Work_Data.Controls.Add(this.tbp_Result);
            this.tbc_Work_Data.Controls.Add(this.tbp_Cycler);
            this.tbc_Work_Data.Controls.Add(this.tbp_ACIA);
            this.tbc_Work_Data.Controls.Add(this.tbp_DAQ);
            this.tbc_Work_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_Work_Data.ItemSize = new System.Drawing.Size(150, 25);
            this.tbc_Work_Data.Location = new System.Drawing.Point(0, 0);
            this.tbc_Work_Data.Margin = new System.Windows.Forms.Padding(0);
            this.tbc_Work_Data.Name = "tbc_Work_Data";
            this.tbc_Work_Data.Padding = new System.Drawing.Point(0, 0);
            this.tbc_Work_Data.SelectedIndex = 0;
            this.tbc_Work_Data.Size = new System.Drawing.Size(1090, 766);
            this.tbc_Work_Data.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tbc_Work_Data.TabIndex = 1;
            // 
            // tbp_Result
            // 
            this.tbp_Result.Location = new System.Drawing.Point(4, 29);
            this.tbp_Result.Margin = new System.Windows.Forms.Padding(0);
            this.tbp_Result.Name = "tbp_Result";
            this.tbp_Result.Size = new System.Drawing.Size(1082, 733);
            this.tbp_Result.TabIndex = 3;
            this.tbp_Result.Text = "Result";
            this.tbp_Result.UseVisualStyleBackColor = true;
            // 
            // tbp_Cycler
            // 
            this.tbp_Cycler.Location = new System.Drawing.Point(4, 29);
            this.tbp_Cycler.Margin = new System.Windows.Forms.Padding(0);
            this.tbp_Cycler.Name = "tbp_Cycler";
            this.tbp_Cycler.Size = new System.Drawing.Size(1082, 733);
            this.tbp_Cycler.TabIndex = 0;
            this.tbp_Cycler.Text = "Cycler Data";
            this.tbp_Cycler.UseVisualStyleBackColor = true;
            // 
            // tbp_ACIA
            // 
            this.tbp_ACIA.Location = new System.Drawing.Point(4, 29);
            this.tbp_ACIA.Margin = new System.Windows.Forms.Padding(0);
            this.tbp_ACIA.Name = "tbp_ACIA";
            this.tbp_ACIA.Size = new System.Drawing.Size(1082, 733);
            this.tbp_ACIA.TabIndex = 1;
            this.tbp_ACIA.Text = "ACIA Data";
            this.tbp_ACIA.UseVisualStyleBackColor = true;
            // 
            // tbp_DAQ
            // 
            this.tbp_DAQ.Location = new System.Drawing.Point(4, 29);
            this.tbp_DAQ.Name = "tbp_DAQ";
            this.tbp_DAQ.Padding = new System.Windows.Forms.Padding(3);
            this.tbp_DAQ.Size = new System.Drawing.Size(1082, 733);
            this.tbp_DAQ.TabIndex = 2;
            this.tbp_DAQ.Text = "DAQ Data";
            this.tbp_DAQ.UseVisualStyleBackColor = true;
            // 
            // MainMenu
            // 
            this.MainMenu.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenu.GripMargin = new System.Windows.Forms.Padding(0);
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_File,
            this.scheduleViewToolStripMenuItem,
            this.menu_View,
            this.menu_Info});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Padding = new System.Windows.Forms.Padding(0);
            this.MainMenu.Size = new System.Drawing.Size(1374, 24);
            this.MainMenu.TabIndex = 34;
            this.MainMenu.Text = "menuStrip1";
            // 
            // menu_File
            // 
            this.menu_File.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_File_Path,
            this.toolStripSeparator1,
            this.menu_File_Exit});
            this.menu_File.Name = "menu_File";
            this.menu_File.Size = new System.Drawing.Size(56, 24);
            this.menu_File.Tag = "1";
            this.menu_File.Text = "File (&F)";
            // 
            // menu_File_Path
            // 
            this.menu_File_Path.Name = "menu_File_Path";
            this.menu_File_Path.Size = new System.Drawing.Size(210, 22);
            this.menu_File_Path.Tag = "1-1";
            this.menu_File_Path.Text = "Data Folder Path Set (&D)";
            this.menu_File_Path.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(207, 6);
            // 
            // menu_File_Exit
            // 
            this.menu_File_Exit.Name = "menu_File_Exit";
            this.menu_File_Exit.Size = new System.Drawing.Size(210, 22);
            this.menu_File_Exit.Tag = "1-2";
            this.menu_File_Exit.Text = "Exit (&X)";
            this.menu_File_Exit.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // scheduleViewToolStripMenuItem
            // 
            this.scheduleViewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scheduleViewSToolStripMenuItem});
            this.scheduleViewToolStripMenuItem.Name = "scheduleViewToolStripMenuItem";
            this.scheduleViewToolStripMenuItem.Size = new System.Drawing.Size(121, 24);
            this.scheduleViewToolStripMenuItem.Tag = "2";
            this.scheduleViewToolStripMenuItem.Text = "Schedule View (&S)";
            // 
            // scheduleViewSToolStripMenuItem
            // 
            this.scheduleViewSToolStripMenuItem.Name = "scheduleViewSToolStripMenuItem";
            this.scheduleViewSToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.scheduleViewSToolStripMenuItem.Tag = "2-1";
            this.scheduleViewSToolStripMenuItem.Text = "Schedule View (&S)";
            this.scheduleViewSToolStripMenuItem.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // menu_View
            // 
            this.menu_View.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_View_Res,
            this.menu_View_Cyc,
            this.menu_View_ACI,
            this.menu_View_DAQ});
            this.menu_View.Name = "menu_View";
            this.menu_View.Size = new System.Drawing.Size(97, 24);
            this.menu_View.Tag = "3";
            this.menu_View.Text = "Data View (&V)";
            // 
            // menu_View_Res
            // 
            this.menu_View_Res.Name = "menu_View_Res";
            this.menu_View_Res.Size = new System.Drawing.Size(157, 22);
            this.menu_View_Res.Tag = "3-1";
            this.menu_View_Res.Text = "Result Data (&R)";
            this.menu_View_Res.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // menu_View_Cyc
            // 
            this.menu_View_Cyc.Name = "menu_View_Cyc";
            this.menu_View_Cyc.Size = new System.Drawing.Size(157, 22);
            this.menu_View_Cyc.Tag = "3-2";
            this.menu_View_Cyc.Text = "Cycler Data (&C)";
            this.menu_View_Cyc.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // menu_View_ACI
            // 
            this.menu_View_ACI.Name = "menu_View_ACI";
            this.menu_View_ACI.Size = new System.Drawing.Size(157, 22);
            this.menu_View_ACI.Tag = "3-3";
            this.menu_View_ACI.Text = "ACIA Data (&A)";
            this.menu_View_ACI.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // menu_View_DAQ
            // 
            this.menu_View_DAQ.Name = "menu_View_DAQ";
            this.menu_View_DAQ.Size = new System.Drawing.Size(157, 22);
            this.menu_View_DAQ.Tag = "3-4";
            this.menu_View_DAQ.Text = "DAQ Data (&D)";
            this.menu_View_DAQ.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // menu_Info
            // 
            this.menu_Info.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_Info_App});
            this.menu_Info.Name = "menu_Info";
            this.menu_Info.Size = new System.Drawing.Size(75, 24);
            this.menu_Info.Tag = "4";
            this.menu_Info.Text = "About (&A)";
            // 
            // menu_Info_App
            // 
            this.menu_Info_App.Name = "menu_Info_App";
            this.menu_Info_App.Size = new System.Drawing.Size(248, 22);
            this.menu_Info_App.Tag = "4-1";
            this.menu_Info_App.Text = "ABT v2 Analyzer Information (&I)";
            this.menu_Info_App.Click += new System.EventHandler(this.MainMenu_Click);
            // 
            // tlp_Work_List_Base
            // 
            this.tlp_Work_List_Base.ColumnCount = 1;
            this.tlp_Work_List_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_List_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Work_List_Base.Controls.Add(this.bt_Work_List_Refresh, 0, 0);
            this.tlp_Work_List_Base.Controls.Add(this.lv_Work_List, 0, 1);
            this.tlp_Work_List_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Work_List_Base.Location = new System.Drawing.Point(5, 20);
            this.tlp_Work_List_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Work_List_Base.Name = "tlp_Work_List_Base";
            this.tlp_Work_List_Base.RowCount = 2;
            this.tlp_Work_List_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlp_Work_List_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Work_List_Base.Size = new System.Drawing.Size(260, 215);
            this.tlp_Work_List_Base.TabIndex = 0;
            // 
            // bt_Work_List_Refresh
            // 
            this.bt_Work_List_Refresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Work_List_Refresh.Location = new System.Drawing.Point(0, 0);
            this.bt_Work_List_Refresh.Margin = new System.Windows.Forms.Padding(0);
            this.bt_Work_List_Refresh.Name = "bt_Work_List_Refresh";
            this.bt_Work_List_Refresh.Size = new System.Drawing.Size(260, 35);
            this.bt_Work_List_Refresh.TabIndex = 0;
            this.bt_Work_List_Refresh.Text = "Work List Refresh";
            this.bt_Work_List_Refresh.UseVisualStyleBackColor = true;
            this.bt_Work_List_Refresh.Click += new System.EventHandler(this.bt_Work_List_Refresh_Click);
            // 
            // MainFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1384, 861);
            this.Controls.Add(this.pn_Base_Frame);
            this.Controls.Add(this.pn_Load_Status);
            this.Controls.Add(this.sts_Main);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MainMenu;
            this.MinimumSize = new System.Drawing.Size(1400, 900);
            this.Name = "MainFrame";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "ABTProV2 Analyzer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrame_FormClosing);
            this.Load += new System.EventHandler(this.MainFrame_Load);
            this.ts_Main.ResumeLayout(false);
            this.ts_Main.PerformLayout();
            this.tlp_Load_Status.ResumeLayout(false);
            this.pn_Load_Status.ResumeLayout(false);
            this.pn_Base_Frame.ResumeLayout(false);
            this.pn_Base_Frame.PerformLayout();
            this.spc_Base.Panel1.ResumeLayout(false);
            this.spc_Base.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spc_Base)).EndInit();
            this.spc_Base.ResumeLayout(false);
            this.tlp_Work_List.ResumeLayout(false);
            this.grb_Date_List.ResumeLayout(false);
            this.grb_Work_List.ResumeLayout(false);
            this.grb_Schedule_List.ResumeLayout(false);
            this.tbc_Work_Data.ResumeLayout(false);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.tlp_Work_List_Base.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip sts_Main;
        private System.Windows.Forms.ToolStrip ts_Main;
        private System.Windows.Forms.ToolStripButton tbt_Open_Work;
        private System.Windows.Forms.ToolStripSeparator tbt_Splite_01;
        private System.Windows.Forms.ToolStripButton tbt_Schedule_View;
        private System.Windows.Forms.TableLayoutPanel tlp_Load_Status;
        private System.Windows.Forms.Label lb_Status_CH;
        private System.Windows.Forms.ProgressBar prog_CH;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pn_Load_Status;
        private System.Windows.Forms.Panel pn_Base_Frame;
        private System.Windows.Forms.SplitContainer spc_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_Work_List;
        private System.Windows.Forms.GroupBox grb_Work_List;
        private System.Windows.Forms.ListView lv_Work_List;
        private System.Windows.Forms.ColumnHeader S_Col_No;
        private System.Windows.Forms.ColumnHeader S_Col_Work_Name;
        private System.Windows.Forms.GroupBox grb_Schedule_List;
        private System.Windows.Forms.ListView lv_Schedule_List;
        private System.Windows.Forms.ColumnHeader W_Col_No;
        private System.Windows.Forms.ColumnHeader W_Col_Schedule_Name;
        private System.Windows.Forms.TabControl tbc_Work_Data;
        private System.Windows.Forms.TabPage tbp_Cycler;
        private System.Windows.Forms.TabPage tbp_ACIA;
        private System.Windows.Forms.TabPage tbp_DAQ;
        private System.Windows.Forms.TabPage tbp_Result;
        private System.Windows.Forms.GroupBox grb_Date_List;
        private System.Windows.Forms.ListView lv_Date_List;
        private System.Windows.Forms.ColumnHeader D_Col_No;
        private System.Windows.Forms.ColumnHeader D_Col_Date;
        private System.Windows.Forms.MenuStrip MainMenu;
        private System.Windows.Forms.ToolStripMenuItem menu_File;
        private System.Windows.Forms.ToolStripMenuItem menu_File_Path;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menu_File_Exit;
        private System.Windows.Forms.ToolStripMenuItem menu_View;
        private System.Windows.Forms.ToolStripMenuItem menu_View_Res;
        private System.Windows.Forms.ToolStripMenuItem menu_View_Cyc;
        private System.Windows.Forms.ToolStripMenuItem menu_View_ACI;
        private System.Windows.Forms.ToolStripMenuItem menu_View_DAQ;
        private System.Windows.Forms.ToolStripMenuItem menu_Info;
        private System.Windows.Forms.ToolStripMenuItem menu_Info_App;
        private System.Windows.Forms.ToolStripMenuItem scheduleViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleViewSToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tlp_Work_List_Base;
        private System.Windows.Forms.Button bt_Work_List_Refresh;
    }
}

