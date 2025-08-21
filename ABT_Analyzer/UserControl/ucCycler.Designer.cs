
namespace ABT_Analyzer
{
    partial class ucCycler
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.ts_Cycler_Graph = new System.Windows.Forms.ToolStrip();
            this.tss_Export_Chart_Data = new System.Windows.Forms.ToolStripSeparator();
            this.tss_Chart_Setting = new System.Windows.Forms.ToolStripSeparator();
            this.spc_Cycler = new System.Windows.Forms.SplitContainer();
            this.tlp_Info_Base = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Data_Search = new System.Windows.Forms.GroupBox();
            this.tlp_Search_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.dtp_Search_Start = new System.Windows.Forms.DateTimePicker();
            this.dtp_Search_End = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.lb_T_Search_Time_End = new System.Windows.Forms.Label();
            this.lb_T_Search_Time_Start = new System.Windows.Forms.Label();
            this.grb_Cycler_End = new System.Windows.Forms.GroupBox();
            this.dgv_Data_End = new System.Windows.Forms.DataGridView();
            this.tlp_Data_Base = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Cycler_Graph = new System.Windows.Forms.GroupBox();
            this.Graph_RawData = new ScottPlot.FormsPlot();
            this.tlp_Graph_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.chb_AutoFit = new System.Windows.Forms.CheckBox();
            this.chb_Volt = new System.Windows.Forms.CheckBox();
            this.chb_Curr = new System.Windows.Forms.CheckBox();
            this.chb_Capa = new System.Windows.Forms.CheckBox();
            this.grb_Cycler_Raw = new System.Windows.Forms.GroupBox();
            this.dgv_Data_Raw = new System.Windows.Forms.DataGridView();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tlp_Raw_Data_Base = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Init = new System.Windows.Forms.Button();
            this.bt_Search = new System.Windows.Forms.Button();
            this.tsb_Export_Chart_Image = new System.Windows.Forms.ToolStripButton();
            this.tsb_Copy_Chart_Image = new System.Windows.Forms.ToolStripButton();
            this.tsb_Export_Chart_Data = new System.Windows.Forms.ToolStripButton();
            this.tsb_Chart_Set = new System.Windows.Forms.ToolStripButton();
            this.tsb_RawData_Sel_Save = new System.Windows.Forms.ToolStripButton();
            this.tsb_RawData_Sel_Copy = new System.Windows.Forms.ToolStripButton();
            this.ts_Cycler_Graph.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spc_Cycler)).BeginInit();
            this.spc_Cycler.Panel1.SuspendLayout();
            this.spc_Cycler.Panel2.SuspendLayout();
            this.spc_Cycler.SuspendLayout();
            this.tlp_Info_Base.SuspendLayout();
            this.grb_Data_Search.SuspendLayout();
            this.tlp_Search_Cmd.SuspendLayout();
            this.grb_Cycler_End.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_End)).BeginInit();
            this.tlp_Data_Base.SuspendLayout();
            this.grb_Cycler_Graph.SuspendLayout();
            this.tlp_Graph_Cmd.SuspendLayout();
            this.grb_Cycler_Raw.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_Raw)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.tlp_Raw_Data_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // ts_Cycler_Graph
            // 
            this.ts_Cycler_Graph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ts_Cycler_Graph.GripMargin = new System.Windows.Forms.Padding(0);
            this.ts_Cycler_Graph.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ts_Cycler_Graph.ImageScalingSize = new System.Drawing.Size(36, 36);
            this.ts_Cycler_Graph.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsb_Export_Chart_Image,
            this.tsb_Copy_Chart_Image,
            this.tss_Export_Chart_Data,
            this.tsb_Export_Chart_Data,
            this.tss_Chart_Setting,
            this.tsb_Chart_Set});
            this.ts_Cycler_Graph.Location = new System.Drawing.Point(0, 0);
            this.ts_Cycler_Graph.Name = "ts_Cycler_Graph";
            this.ts_Cycler_Graph.Size = new System.Drawing.Size(240, 47);
            this.ts_Cycler_Graph.TabIndex = 33;
            // 
            // tss_Export_Chart_Data
            // 
            this.tss_Export_Chart_Data.Name = "tss_Export_Chart_Data";
            this.tss_Export_Chart_Data.Size = new System.Drawing.Size(6, 47);
            // 
            // tss_Chart_Setting
            // 
            this.tss_Chart_Setting.Name = "tss_Chart_Setting";
            this.tss_Chart_Setting.Size = new System.Drawing.Size(6, 47);
            // 
            // spc_Cycler
            // 
            this.spc_Cycler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spc_Cycler.Location = new System.Drawing.Point(0, 0);
            this.spc_Cycler.Margin = new System.Windows.Forms.Padding(0);
            this.spc_Cycler.Name = "spc_Cycler";
            this.spc_Cycler.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spc_Cycler.Panel1
            // 
            this.spc_Cycler.Panel1.Controls.Add(this.tlp_Info_Base);
            this.spc_Cycler.Panel1MinSize = 300;
            // 
            // spc_Cycler.Panel2
            // 
            this.spc_Cycler.Panel2.Controls.Add(this.tlp_Data_Base);
            this.spc_Cycler.Panel2MinSize = 300;
            this.spc_Cycler.Size = new System.Drawing.Size(1300, 817);
            this.spc_Cycler.SplitterDistance = 402;
            this.spc_Cycler.SplitterWidth = 5;
            this.spc_Cycler.TabIndex = 34;
            // 
            // tlp_Info_Base
            // 
            this.tlp_Info_Base.ColumnCount = 1;
            this.tlp_Info_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Info_Base.Controls.Add(this.grb_Data_Search, 0, 1);
            this.tlp_Info_Base.Controls.Add(this.grb_Cycler_End, 0, 0);
            this.tlp_Info_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Info_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Info_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Info_Base.Name = "tlp_Info_Base";
            this.tlp_Info_Base.RowCount = 2;
            this.tlp_Info_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Info_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tlp_Info_Base.Size = new System.Drawing.Size(1300, 402);
            this.tlp_Info_Base.TabIndex = 3;
            // 
            // grb_Data_Search
            // 
            this.grb_Data_Search.Controls.Add(this.tlp_Search_Cmd);
            this.grb_Data_Search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Data_Search.Location = new System.Drawing.Point(5, 337);
            this.grb_Data_Search.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Data_Search.Name = "grb_Data_Search";
            this.grb_Data_Search.Padding = new System.Windows.Forms.Padding(0);
            this.grb_Data_Search.Size = new System.Drawing.Size(1290, 60);
            this.grb_Data_Search.TabIndex = 1;
            this.grb_Data_Search.TabStop = false;
            this.grb_Data_Search.Text = "Data Search / Initialize";
            // 
            // tlp_Search_Cmd
            // 
            this.tlp_Search_Cmd.ColumnCount = 8;
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Search_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Search_Cmd.Controls.Add(this.bt_Init, 6, 0);
            this.tlp_Search_Cmd.Controls.Add(this.dtp_Search_Start, 1, 0);
            this.tlp_Search_Cmd.Controls.Add(this.dtp_Search_End, 4, 0);
            this.tlp_Search_Cmd.Controls.Add(this.label3, 2, 0);
            this.tlp_Search_Cmd.Controls.Add(this.lb_T_Search_Time_End, 3, 0);
            this.tlp_Search_Cmd.Controls.Add(this.bt_Search, 7, 0);
            this.tlp_Search_Cmd.Controls.Add(this.lb_T_Search_Time_Start, 0, 0);
            this.tlp_Search_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Search_Cmd.Location = new System.Drawing.Point(0, 15);
            this.tlp_Search_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Search_Cmd.Name = "tlp_Search_Cmd";
            this.tlp_Search_Cmd.RowCount = 1;
            this.tlp_Search_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Search_Cmd.Size = new System.Drawing.Size(1290, 45);
            this.tlp_Search_Cmd.TabIndex = 0;
            // 
            // dtp_Search_Start
            // 
            this.dtp_Search_Start.CalendarFont = new System.Drawing.Font("Tahoma", 12F);
            this.dtp_Search_Start.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_Search_Start.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtp_Search_Start.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtp_Search_Start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_Search_Start.Location = new System.Drawing.Point(155, 12);
            this.dtp_Search_Start.Margin = new System.Windows.Forms.Padding(5, 12, 5, 5);
            this.dtp_Search_Start.Name = "dtp_Search_Start";
            this.dtp_Search_Start.Size = new System.Drawing.Size(190, 22);
            this.dtp_Search_Start.TabIndex = 32;
            // 
            // dtp_Search_End
            // 
            this.dtp_Search_End.CalendarFont = new System.Drawing.Font("Tahoma", 12F);
            this.dtp_Search_End.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_Search_End.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtp_Search_End.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtp_Search_End.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_Search_End.Location = new System.Drawing.Point(555, 12);
            this.dtp_Search_End.Margin = new System.Windows.Forms.Padding(5, 12, 5, 5);
            this.dtp_Search_End.Name = "dtp_Search_End";
            this.dtp_Search_End.Size = new System.Drawing.Size(190, 22);
            this.dtp_Search_End.TabIndex = 33;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(355, 6);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 33);
            this.label3.TabIndex = 39;
            this.label3.Text = "~";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Search_Time_End
            // 
            this.lb_T_Search_Time_End.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Search_Time_End.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Search_Time_End.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lb_T_Search_Time_End.Location = new System.Drawing.Point(405, 5);
            this.lb_T_Search_Time_End.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Search_Time_End.Name = "lb_T_Search_Time_End";
            this.lb_T_Search_Time_End.Size = new System.Drawing.Size(140, 35);
            this.lb_T_Search_Time_End.TabIndex = 39;
            this.lb_T_Search_Time_End.Text = "Search End Time";
            this.lb_T_Search_Time_End.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Search_Time_Start
            // 
            this.lb_T_Search_Time_Start.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Search_Time_Start.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Search_Time_Start.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lb_T_Search_Time_Start.Location = new System.Drawing.Point(5, 5);
            this.lb_T_Search_Time_Start.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Search_Time_Start.Name = "lb_T_Search_Time_Start";
            this.lb_T_Search_Time_Start.Size = new System.Drawing.Size(140, 35);
            this.lb_T_Search_Time_Start.TabIndex = 38;
            this.lb_T_Search_Time_Start.Text = "Search Start Time";
            this.lb_T_Search_Time_Start.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grb_Cycler_End
            // 
            this.grb_Cycler_End.Controls.Add(this.dgv_Data_End);
            this.grb_Cycler_End.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Cycler_End.Location = new System.Drawing.Point(5, 6);
            this.grb_Cycler_End.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Cycler_End.Name = "grb_Cycler_End";
            this.grb_Cycler_End.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Cycler_End.Size = new System.Drawing.Size(1290, 320);
            this.grb_Cycler_End.TabIndex = 2;
            this.grb_Cycler_End.TabStop = false;
            this.grb_Cycler_End.Text = "Step End Data";
            // 
            // dgv_Data_End
            // 
            this.dgv_Data_End.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Data_End.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Data_End.Location = new System.Drawing.Point(5, 21);
            this.dgv_Data_End.Name = "dgv_Data_End";
            this.dgv_Data_End.ReadOnly = true;
            this.dgv_Data_End.RowTemplate.Height = 23;
            this.dgv_Data_End.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Data_End.Size = new System.Drawing.Size(1280, 293);
            this.dgv_Data_End.TabIndex = 31;
            this.dgv_Data_End.DataSourceChanged += new System.EventHandler(this.dgv_Data_End_DataSourceChanged);
            this.dgv_Data_End.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_Data_End_CellMouseClick);
            // 
            // tlp_Data_Base
            // 
            this.tlp_Data_Base.ColumnCount = 2;
            this.tlp_Data_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Data_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Data_Base.Controls.Add(this.grb_Cycler_Graph, 0, 0);
            this.tlp_Data_Base.Controls.Add(this.grb_Cycler_Raw, 1, 0);
            this.tlp_Data_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Data_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Data_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Data_Base.Name = "tlp_Data_Base";
            this.tlp_Data_Base.RowCount = 1;
            this.tlp_Data_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Data_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 410F));
            this.tlp_Data_Base.Size = new System.Drawing.Size(1300, 410);
            this.tlp_Data_Base.TabIndex = 2;
            // 
            // grb_Cycler_Graph
            // 
            this.grb_Cycler_Graph.Controls.Add(this.Graph_RawData);
            this.grb_Cycler_Graph.Controls.Add(this.tlp_Graph_Cmd);
            this.grb_Cycler_Graph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Cycler_Graph.Location = new System.Drawing.Point(5, 6);
            this.grb_Cycler_Graph.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Cycler_Graph.Name = "grb_Cycler_Graph";
            this.grb_Cycler_Graph.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Cycler_Graph.Size = new System.Drawing.Size(640, 398);
            this.grb_Cycler_Graph.TabIndex = 1;
            this.grb_Cycler_Graph.TabStop = false;
            this.grb_Cycler_Graph.Text = "Charge / Discharge Graph";
            // 
            // Graph_RawData
            // 
            this.Graph_RawData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Graph_RawData.Location = new System.Drawing.Point(5, 68);
            this.Graph_RawData.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Graph_RawData.Name = "Graph_RawData";
            this.Graph_RawData.Size = new System.Drawing.Size(630, 324);
            this.Graph_RawData.TabIndex = 35;
            // 
            // tlp_Graph_Cmd
            // 
            this.tlp_Graph_Cmd.ColumnCount = 7;
            this.tlp_Graph_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Graph_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tlp_Graph_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlp_Graph_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tlp_Graph_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlp_Graph_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlp_Graph_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlp_Graph_Cmd.Controls.Add(this.chb_AutoFit, 2, 0);
            this.tlp_Graph_Cmd.Controls.Add(this.chb_Volt, 4, 0);
            this.tlp_Graph_Cmd.Controls.Add(this.ts_Cycler_Graph, 0, 0);
            this.tlp_Graph_Cmd.Controls.Add(this.chb_Curr, 5, 0);
            this.tlp_Graph_Cmd.Controls.Add(this.chb_Capa, 6, 0);
            this.tlp_Graph_Cmd.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_Graph_Cmd.Location = new System.Drawing.Point(5, 21);
            this.tlp_Graph_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Graph_Cmd.Name = "tlp_Graph_Cmd";
            this.tlp_Graph_Cmd.RowCount = 1;
            this.tlp_Graph_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Graph_Cmd.Size = new System.Drawing.Size(630, 47);
            this.tlp_Graph_Cmd.TabIndex = 34;
            // 
            // chb_AutoFit
            // 
            this.chb_AutoFit.AutoSize = true;
            this.chb_AutoFit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_AutoFit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_AutoFit.Location = new System.Drawing.Point(247, 0);
            this.chb_AutoFit.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.chb_AutoFit.Name = "chb_AutoFit";
            this.chb_AutoFit.Size = new System.Drawing.Size(78, 47);
            this.chb_AutoFit.TabIndex = 11;
            this.chb_AutoFit.Text = "Auto Fit";
            this.chb_AutoFit.UseVisualStyleBackColor = true;
            this.chb_AutoFit.CheckedChanged += new System.EventHandler(this.chb_AutoFit_CheckedChanged);
            // 
            // chb_Volt
            // 
            this.chb_Volt.AutoSize = true;
            this.chb_Volt.Checked = true;
            this.chb_Volt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_Volt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Volt.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Volt.Location = new System.Drawing.Point(332, 0);
            this.chb_Volt.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.chb_Volt.Name = "chb_Volt";
            this.chb_Volt.Size = new System.Drawing.Size(98, 47);
            this.chb_Volt.TabIndex = 1;
            this.chb_Volt.Text = "Voltage(V)";
            this.chb_Volt.UseVisualStyleBackColor = true;
            this.chb_Volt.CheckedChanged += new System.EventHandler(this.chb_Volt_CheckedChanged);
            // 
            // chb_Curr
            // 
            this.chb_Curr.AutoSize = true;
            this.chb_Curr.Checked = true;
            this.chb_Curr.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_Curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Curr.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Curr.Location = new System.Drawing.Point(432, 0);
            this.chb_Curr.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.chb_Curr.Name = "chb_Curr";
            this.chb_Curr.Size = new System.Drawing.Size(98, 47);
            this.chb_Curr.TabIndex = 2;
            this.chb_Curr.Text = "Current(A)";
            this.chb_Curr.UseVisualStyleBackColor = true;
            this.chb_Curr.CheckedChanged += new System.EventHandler(this.chb_Curr_CheckedChanged);
            // 
            // chb_Capa
            // 
            this.chb_Capa.AutoSize = true;
            this.chb_Capa.Checked = true;
            this.chb_Capa.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_Capa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Capa.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chb_Capa.Location = new System.Drawing.Point(532, 0);
            this.chb_Capa.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.chb_Capa.Name = "chb_Capa";
            this.chb_Capa.Size = new System.Drawing.Size(98, 47);
            this.chb_Capa.TabIndex = 3;
            this.chb_Capa.Text = "Capacity(Ah)";
            this.chb_Capa.UseVisualStyleBackColor = true;
            this.chb_Capa.CheckedChanged += new System.EventHandler(this.chb_Capa_CheckedChanged);
            // 
            // grb_Cycler_Raw
            // 
            this.grb_Cycler_Raw.Controls.Add(this.tlp_Raw_Data_Base);
            this.grb_Cycler_Raw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Cycler_Raw.Location = new System.Drawing.Point(655, 6);
            this.grb_Cycler_Raw.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Cycler_Raw.Name = "grb_Cycler_Raw";
            this.grb_Cycler_Raw.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Cycler_Raw.Size = new System.Drawing.Size(640, 398);
            this.grb_Cycler_Raw.TabIndex = 1;
            this.grb_Cycler_Raw.TabStop = false;
            this.grb_Cycler_Raw.Text = "Charge / Discharge Raw Data";
            // 
            // dgv_Data_Raw
            // 
            this.dgv_Data_Raw.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Data_Raw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Data_Raw.Location = new System.Drawing.Point(3, 48);
            this.dgv_Data_Raw.Name = "dgv_Data_Raw";
            this.dgv_Data_Raw.ReadOnly = true;
            this.dgv_Data_Raw.RowTemplate.Height = 23;
            this.dgv_Data_Raw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Data_Raw.Size = new System.Drawing.Size(624, 320);
            this.dgv_Data_Raw.TabIndex = 32;
            this.dgv_Data_Raw.DataSourceChanged += new System.EventHandler(this.dgv_Data_Raw_DataSourceChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStrip1.GripMargin = new System.Windows.Forms.Padding(0);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(36, 36);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsb_RawData_Sel_Save,
            this.tsb_RawData_Sel_Copy});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(630, 45);
            this.toolStrip1.TabIndex = 34;
            // 
            // tlp_Raw_Data_Base
            // 
            this.tlp_Raw_Data_Base.ColumnCount = 1;
            this.tlp_Raw_Data_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Raw_Data_Base.Controls.Add(this.toolStrip1, 0, 0);
            this.tlp_Raw_Data_Base.Controls.Add(this.dgv_Data_Raw, 0, 1);
            this.tlp_Raw_Data_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Raw_Data_Base.Location = new System.Drawing.Point(5, 21);
            this.tlp_Raw_Data_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Raw_Data_Base.Name = "tlp_Raw_Data_Base";
            this.tlp_Raw_Data_Base.RowCount = 2;
            this.tlp_Raw_Data_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_Raw_Data_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Raw_Data_Base.Size = new System.Drawing.Size(630, 371);
            this.tlp_Raw_Data_Base.TabIndex = 35;
            // 
            // bt_Init
            // 
            this.bt_Init.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Init.Image = global::ABT_Analyzer.Properties.Resources.Initialize;
            this.bt_Init.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bt_Init.Location = new System.Drawing.Point(993, 3);
            this.bt_Init.Name = "bt_Init";
            this.bt_Init.Size = new System.Drawing.Size(144, 39);
            this.bt_Init.TabIndex = 36;
            this.bt_Init.Text = "Initialize";
            this.bt_Init.UseVisualStyleBackColor = true;
            this.bt_Init.Click += new System.EventHandler(this.bt_Init_Click);
            // 
            // bt_Search
            // 
            this.bt_Search.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.bt_Search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Search.Image = global::ABT_Analyzer.Properties.Resources.Search;
            this.bt_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bt_Search.Location = new System.Drawing.Point(1143, 3);
            this.bt_Search.Name = "bt_Search";
            this.bt_Search.Size = new System.Drawing.Size(144, 39);
            this.bt_Search.TabIndex = 33;
            this.bt_Search.Text = "Search";
            this.bt_Search.UseVisualStyleBackColor = true;
            this.bt_Search.Click += new System.EventHandler(this.bt_Search_Click);
            // 
            // tsb_Export_Chart_Image
            // 
            this.tsb_Export_Chart_Image.AutoSize = false;
            this.tsb_Export_Chart_Image.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Export_Chart_Image.Image = global::ABT_Analyzer.Properties.Resources.Export_Chart;
            this.tsb_Export_Chart_Image.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Export_Chart_Image.Margin = new System.Windows.Forms.Padding(0);
            this.tsb_Export_Chart_Image.Name = "tsb_Export_Chart_Image";
            this.tsb_Export_Chart_Image.Size = new System.Drawing.Size(50, 36);
            this.tsb_Export_Chart_Image.Text = "Export Chart Image";
            this.tsb_Export_Chart_Image.Click += new System.EventHandler(this.tsb_Export_Chart_Click);
            // 
            // tsb_Copy_Chart_Image
            // 
            this.tsb_Copy_Chart_Image.AutoSize = false;
            this.tsb_Copy_Chart_Image.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Copy_Chart_Image.Image = global::ABT_Analyzer.Properties.Resources.Copy_Chart;
            this.tsb_Copy_Chart_Image.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Copy_Chart_Image.Margin = new System.Windows.Forms.Padding(0);
            this.tsb_Copy_Chart_Image.Name = "tsb_Copy_Chart_Image";
            this.tsb_Copy_Chart_Image.Size = new System.Drawing.Size(50, 36);
            this.tsb_Copy_Chart_Image.Text = "Copy Chart Image";
            this.tsb_Copy_Chart_Image.Click += new System.EventHandler(this.tsb_Copy_Chart_Click);
            // 
            // tsb_Export_Chart_Data
            // 
            this.tsb_Export_Chart_Data.AutoSize = false;
            this.tsb_Export_Chart_Data.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Export_Chart_Data.Image = global::ABT_Analyzer.Properties.Resources.Work_Export;
            this.tsb_Export_Chart_Data.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Export_Chart_Data.Margin = new System.Windows.Forms.Padding(0);
            this.tsb_Export_Chart_Data.Name = "tsb_Export_Chart_Data";
            this.tsb_Export_Chart_Data.Size = new System.Drawing.Size(50, 36);
            this.tsb_Export_Chart_Data.Text = "Export Chart Data";
            this.tsb_Export_Chart_Data.Click += new System.EventHandler(this.tsb_Export_Data_Click);
            // 
            // tsb_Chart_Set
            // 
            this.tsb_Chart_Set.AutoSize = false;
            this.tsb_Chart_Set.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Chart_Set.Image = global::ABT_Analyzer.Properties.Resources.Chart_Setting;
            this.tsb_Chart_Set.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Chart_Set.Name = "tsb_Chart_Set";
            this.tsb_Chart_Set.Size = new System.Drawing.Size(50, 36);
            this.tsb_Chart_Set.Text = "Chart Legend Setting";
            this.tsb_Chart_Set.Click += new System.EventHandler(this.tsb_Chart_Set_Click);
            // 
            // tsb_RawData_Sel_Save
            // 
            this.tsb_RawData_Sel_Save.AutoSize = false;
            this.tsb_RawData_Sel_Save.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_RawData_Sel_Save.Image = global::ABT_Analyzer.Properties.Resources.Select_Save;
            this.tsb_RawData_Sel_Save.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_RawData_Sel_Save.Margin = new System.Windows.Forms.Padding(0);
            this.tsb_RawData_Sel_Save.Name = "tsb_RawData_Sel_Save";
            this.tsb_RawData_Sel_Save.Size = new System.Drawing.Size(50, 36);
            this.tsb_RawData_Sel_Save.Text = "Export Raw Data";
            this.tsb_RawData_Sel_Save.Click += new System.EventHandler(this.tsb_RawData_Sel_Save_Click);
            // 
            // tsb_RawData_Sel_Copy
            // 
            this.tsb_RawData_Sel_Copy.AutoSize = false;
            this.tsb_RawData_Sel_Copy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_RawData_Sel_Copy.Image = global::ABT_Analyzer.Properties.Resources.Select_Copy;
            this.tsb_RawData_Sel_Copy.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_RawData_Sel_Copy.Margin = new System.Windows.Forms.Padding(0);
            this.tsb_RawData_Sel_Copy.Name = "tsb_RawData_Sel_Copy";
            this.tsb_RawData_Sel_Copy.Size = new System.Drawing.Size(50, 36);
            this.tsb_RawData_Sel_Copy.Text = "Copy Raw Data";
            this.tsb_RawData_Sel_Copy.Click += new System.EventHandler(this.tsb_RawData_Sel_Copy_Click);
            // 
            // ucCycler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.spc_Cycler);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ucCycler";
            this.Size = new System.Drawing.Size(1300, 817);
            this.Load += new System.EventHandler(this.ucCharger_Load);
            this.ts_Cycler_Graph.ResumeLayout(false);
            this.ts_Cycler_Graph.PerformLayout();
            this.spc_Cycler.Panel1.ResumeLayout(false);
            this.spc_Cycler.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spc_Cycler)).EndInit();
            this.spc_Cycler.ResumeLayout(false);
            this.tlp_Info_Base.ResumeLayout(false);
            this.grb_Data_Search.ResumeLayout(false);
            this.tlp_Search_Cmd.ResumeLayout(false);
            this.grb_Cycler_End.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_End)).EndInit();
            this.tlp_Data_Base.ResumeLayout(false);
            this.grb_Cycler_Graph.ResumeLayout(false);
            this.tlp_Graph_Cmd.ResumeLayout(false);
            this.tlp_Graph_Cmd.PerformLayout();
            this.grb_Cycler_Raw.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_Raw)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tlp_Raw_Data_Base.ResumeLayout(false);
            this.tlp_Raw_Data_Base.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStrip ts_Cycler_Graph;
        private System.Windows.Forms.SplitContainer spc_Cycler;
        private System.Windows.Forms.GroupBox grb_Cycler_Graph;
        private System.Windows.Forms.GroupBox grb_Cycler_Raw;
        private System.Windows.Forms.ToolStripButton tsb_Export_Chart_Image;
        private System.Windows.Forms.ToolStripButton tsb_Export_Chart_Data;
        private System.Windows.Forms.DataGridView dgv_Data_Raw;
        private System.Windows.Forms.ToolStripButton tsb_Copy_Chart_Image;
        private System.Windows.Forms.ToolStripSeparator tss_Export_Chart_Data;
        private System.Windows.Forms.ToolStripSeparator tss_Chart_Setting;
        private System.Windows.Forms.ToolStripButton tsb_Chart_Set;
        private ScottPlot.FormsPlot Graph_RawData;
        private System.Windows.Forms.TableLayoutPanel tlp_Graph_Cmd;
        private System.Windows.Forms.CheckBox chb_AutoFit;
        private System.Windows.Forms.CheckBox chb_Volt;
        private System.Windows.Forms.CheckBox chb_Curr;
        private System.Windows.Forms.CheckBox chb_Capa;
        private System.Windows.Forms.GroupBox grb_Data_Search;
        private System.Windows.Forms.TableLayoutPanel tlp_Info_Base;
        private System.Windows.Forms.GroupBox grb_Cycler_End;
        private System.Windows.Forms.DataGridView dgv_Data_End;
        private System.Windows.Forms.TableLayoutPanel tlp_Data_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_Search_Cmd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lb_T_Search_Time_End;
        private System.Windows.Forms.Button bt_Search;
        private System.Windows.Forms.Label lb_T_Search_Time_Start;
        private System.Windows.Forms.DateTimePicker dtp_Search_Start;
        private System.Windows.Forms.DateTimePicker dtp_Search_End;
        private System.Windows.Forms.Button bt_Init;
        private System.Windows.Forms.TableLayoutPanel tlp_Raw_Data_Base;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsb_RawData_Sel_Save;
        private System.Windows.Forms.ToolStripButton tsb_RawData_Sel_Copy;
    }
}
