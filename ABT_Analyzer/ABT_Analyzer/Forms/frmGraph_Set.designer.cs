
namespace ABT_Analyzer
{
    partial class frmGraph_Set
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGraph_Set));
            this.tlp_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Save = new System.Windows.Forms.Button();
            this.bt_Close = new System.Windows.Forms.Button();
            this.grb_Edit = new System.Windows.Forms.GroupBox();
            this.tlp_Edit = new System.Windows.Forms.TableLayoutPanel();
            this.lb_V_Capa_Color = new System.Windows.Forms.Label();
            this.nud_Capa_Max = new System.Windows.Forms.NumericUpDown();
            this.nud_Capa_Min = new System.Windows.Forms.NumericUpDown();
            this.lb_V_Curr_Color = new System.Windows.Forms.Label();
            this.nud_Curr_Min = new System.Windows.Forms.NumericUpDown();
            this.lb_V_Volt_Color = new System.Windows.Forms.Label();
            this.nud_Volt_Max = new System.Windows.Forms.NumericUpDown();
            this.lb_T_Capa_Color = new System.Windows.Forms.Label();
            this.lb_T_Capa_Max = new System.Windows.Forms.Label();
            this.lb_T_Capa_Min = new System.Windows.Forms.Label();
            this.lb_T_Curr_Color = new System.Windows.Forms.Label();
            this.lb_T_Curr_Max = new System.Windows.Forms.Label();
            this.lb_T_Curr_Min = new System.Windows.Forms.Label();
            this.lb_T_Volt_Color = new System.Windows.Forms.Label();
            this.lb_T_Volt_Max = new System.Windows.Forms.Label();
            this.lb_T_Volt_Min = new System.Windows.Forms.Label();
            this.lb_T_Grid_Use = new System.Windows.Forms.Label();
            this.chb_Grid_Use = new System.Windows.Forms.CheckBox();
            this.nud_Volt_Min = new System.Windows.Forms.NumericUpDown();
            this.nud_Curr_Max = new System.Windows.Forms.NumericUpDown();
            this.tlp_Base.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.grb_Edit.SuspendLayout();
            this.tlp_Edit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Capa_Max)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Capa_Min)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Curr_Min)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Volt_Max)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Volt_Min)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Curr_Max)).BeginInit();
            this.SuspendLayout();
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this.tlp_Base.Controls.Add(this.grb_Edit, 0, 0);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(5, 5);
            this.tlp_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.RowCount = 2;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Base.Size = new System.Drawing.Size(324, 431);
            this.tlp_Base.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.bt_Save, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.bt_Close, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 391);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(324, 40);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // bt_Save
            // 
            this.bt_Save.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bt_Save.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Save.Location = new System.Drawing.Point(3, 4);
            this.bt_Save.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.bt_Save.Name = "bt_Save";
            this.bt_Save.Size = new System.Drawing.Size(156, 32);
            this.bt_Save.TabIndex = 0;
            this.bt_Save.Text = "Apply";
            this.bt_Save.UseVisualStyleBackColor = true;
            this.bt_Save.Click += new System.EventHandler(this.bt_Save_Click);
            // 
            // bt_Close
            // 
            this.bt_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Close.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Close.Location = new System.Drawing.Point(165, 4);
            this.bt_Close.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.bt_Close.Name = "bt_Close";
            this.bt_Close.Size = new System.Drawing.Size(156, 32);
            this.bt_Close.TabIndex = 1;
            this.bt_Close.Text = "Close";
            this.bt_Close.UseVisualStyleBackColor = true;
            this.bt_Close.Click += new System.EventHandler(this.bt_Close_Click);
            // 
            // grb_Edit
            // 
            this.grb_Edit.Controls.Add(this.tlp_Edit);
            this.grb_Edit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Edit.Location = new System.Drawing.Point(5, 6);
            this.grb_Edit.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Edit.Name = "grb_Edit";
            this.grb_Edit.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Edit.Size = new System.Drawing.Size(314, 379);
            this.grb_Edit.TabIndex = 1;
            this.grb_Edit.TabStop = false;
            this.grb_Edit.Text = "Trend Graph Setting";
            // 
            // tlp_Edit
            // 
            this.tlp_Edit.ColumnCount = 2;
            this.tlp_Edit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Edit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Edit.Controls.Add(this.lb_V_Capa_Color, 1, 9);
            this.tlp_Edit.Controls.Add(this.nud_Capa_Max, 1, 8);
            this.tlp_Edit.Controls.Add(this.nud_Capa_Min, 1, 7);
            this.tlp_Edit.Controls.Add(this.lb_V_Curr_Color, 1, 6);
            this.tlp_Edit.Controls.Add(this.nud_Curr_Min, 1, 4);
            this.tlp_Edit.Controls.Add(this.lb_V_Volt_Color, 1, 3);
            this.tlp_Edit.Controls.Add(this.nud_Volt_Max, 1, 2);
            this.tlp_Edit.Controls.Add(this.lb_T_Capa_Color, 0, 9);
            this.tlp_Edit.Controls.Add(this.lb_T_Capa_Max, 0, 8);
            this.tlp_Edit.Controls.Add(this.lb_T_Capa_Min, 0, 7);
            this.tlp_Edit.Controls.Add(this.lb_T_Curr_Color, 0, 6);
            this.tlp_Edit.Controls.Add(this.lb_T_Curr_Max, 0, 5);
            this.tlp_Edit.Controls.Add(this.lb_T_Curr_Min, 0, 4);
            this.tlp_Edit.Controls.Add(this.lb_T_Volt_Color, 0, 3);
            this.tlp_Edit.Controls.Add(this.lb_T_Volt_Max, 0, 2);
            this.tlp_Edit.Controls.Add(this.lb_T_Volt_Min, 0, 1);
            this.tlp_Edit.Controls.Add(this.lb_T_Grid_Use, 0, 0);
            this.tlp_Edit.Controls.Add(this.chb_Grid_Use, 1, 0);
            this.tlp_Edit.Controls.Add(this.nud_Volt_Min, 1, 1);
            this.tlp_Edit.Controls.Add(this.nud_Curr_Max, 1, 5);
            this.tlp_Edit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Edit.Location = new System.Drawing.Point(5, 22);
            this.tlp_Edit.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Edit.Name = "tlp_Edit";
            this.tlp_Edit.RowCount = 10;
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tlp_Edit.Size = new System.Drawing.Size(304, 351);
            this.tlp_Edit.TabIndex = 0;
            // 
            // lb_V_Capa_Color
            // 
            this.lb_V_Capa_Color.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_V_Capa_Color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Capa_Color.Location = new System.Drawing.Point(155, 318);
            this.lb_V_Capa_Color.Margin = new System.Windows.Forms.Padding(3);
            this.lb_V_Capa_Color.Name = "lb_V_Capa_Color";
            this.lb_V_Capa_Color.Size = new System.Drawing.Size(146, 30);
            this.lb_V_Capa_Color.TabIndex = 1;
            this.lb_V_Capa_Color.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_V_Capa_Color.DoubleClick += new System.EventHandler(this.lb_V_Capa_Color_DoubleClick);
            // 
            // nud_Capa_Max
            // 
            this.nud_Capa_Max.DecimalPlaces = 1;
            this.nud_Capa_Max.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Capa_Max.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Capa_Max.Location = new System.Drawing.Point(157, 285);
            this.nud_Capa_Max.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Capa_Max.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Capa_Max.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Capa_Max.Name = "nud_Capa_Max";
            this.nud_Capa_Max.Size = new System.Drawing.Size(142, 25);
            this.nud_Capa_Max.TabIndex = 4;
            this.nud_Capa_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Capa_Min
            // 
            this.nud_Capa_Min.DecimalPlaces = 1;
            this.nud_Capa_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Capa_Min.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Capa_Min.Location = new System.Drawing.Point(157, 250);
            this.nud_Capa_Min.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Capa_Min.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Capa_Min.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Capa_Min.Name = "nud_Capa_Min";
            this.nud_Capa_Min.Size = new System.Drawing.Size(142, 25);
            this.nud_Capa_Min.TabIndex = 4;
            this.nud_Capa_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_V_Curr_Color
            // 
            this.lb_V_Curr_Color.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_V_Curr_Color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Curr_Color.Location = new System.Drawing.Point(155, 213);
            this.lb_V_Curr_Color.Margin = new System.Windows.Forms.Padding(3);
            this.lb_V_Curr_Color.Name = "lb_V_Curr_Color";
            this.lb_V_Curr_Color.Size = new System.Drawing.Size(146, 29);
            this.lb_V_Curr_Color.TabIndex = 2;
            this.lb_V_Curr_Color.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_V_Curr_Color.DoubleClick += new System.EventHandler(this.lb_V_Curr_Color_DoubleClick);
            // 
            // nud_Curr_Min
            // 
            this.nud_Curr_Min.DecimalPlaces = 1;
            this.nud_Curr_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Curr_Min.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Curr_Min.Location = new System.Drawing.Point(157, 145);
            this.nud_Curr_Min.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Curr_Min.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Curr_Min.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Curr_Min.Name = "nud_Curr_Min";
            this.nud_Curr_Min.Size = new System.Drawing.Size(142, 25);
            this.nud_Curr_Min.TabIndex = 4;
            this.nud_Curr_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_V_Volt_Color
            // 
            this.lb_V_Volt_Color.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_V_Volt_Color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Volt_Color.Location = new System.Drawing.Point(155, 108);
            this.lb_V_Volt_Color.Margin = new System.Windows.Forms.Padding(3);
            this.lb_V_Volt_Color.Name = "lb_V_Volt_Color";
            this.lb_V_Volt_Color.Size = new System.Drawing.Size(146, 29);
            this.lb_V_Volt_Color.TabIndex = 1;
            this.lb_V_Volt_Color.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_V_Volt_Color.DoubleClick += new System.EventHandler(this.lb_V_Volt_Color_DoubleClick);
            // 
            // nud_Volt_Max
            // 
            this.nud_Volt_Max.DecimalPlaces = 1;
            this.nud_Volt_Max.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Volt_Max.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Volt_Max.Location = new System.Drawing.Point(157, 75);
            this.nud_Volt_Max.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Volt_Max.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Volt_Max.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Volt_Max.Name = "nud_Volt_Max";
            this.nud_Volt_Max.Size = new System.Drawing.Size(142, 25);
            this.nud_Volt_Max.TabIndex = 4;
            this.nud_Volt_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lb_T_Capa_Color
            // 
            this.lb_T_Capa_Color.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Capa_Color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Capa_Color.Location = new System.Drawing.Point(3, 318);
            this.lb_T_Capa_Color.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Capa_Color.Name = "lb_T_Capa_Color";
            this.lb_T_Capa_Color.Size = new System.Drawing.Size(146, 30);
            this.lb_T_Capa_Color.TabIndex = 1;
            this.lb_T_Capa_Color.Text = "Capacity Color";
            this.lb_T_Capa_Color.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Capa_Max
            // 
            this.lb_T_Capa_Max.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Capa_Max.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Capa_Max.Location = new System.Drawing.Point(3, 283);
            this.lb_T_Capa_Max.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Capa_Max.Name = "lb_T_Capa_Max";
            this.lb_T_Capa_Max.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Capa_Max.TabIndex = 1;
            this.lb_T_Capa_Max.Text = "Capacity Max";
            this.lb_T_Capa_Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Capa_Min
            // 
            this.lb_T_Capa_Min.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Capa_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Capa_Min.Location = new System.Drawing.Point(3, 248);
            this.lb_T_Capa_Min.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Capa_Min.Name = "lb_T_Capa_Min";
            this.lb_T_Capa_Min.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Capa_Min.TabIndex = 1;
            this.lb_T_Capa_Min.Text = "Capacity Min";
            this.lb_T_Capa_Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Curr_Color
            // 
            this.lb_T_Curr_Color.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Curr_Color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Curr_Color.Location = new System.Drawing.Point(3, 213);
            this.lb_T_Curr_Color.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Curr_Color.Name = "lb_T_Curr_Color";
            this.lb_T_Curr_Color.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Curr_Color.TabIndex = 1;
            this.lb_T_Curr_Color.Text = "Current Color";
            this.lb_T_Curr_Color.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Curr_Max
            // 
            this.lb_T_Curr_Max.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Curr_Max.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Curr_Max.Location = new System.Drawing.Point(3, 178);
            this.lb_T_Curr_Max.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Curr_Max.Name = "lb_T_Curr_Max";
            this.lb_T_Curr_Max.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Curr_Max.TabIndex = 1;
            this.lb_T_Curr_Max.Text = "Current Max";
            this.lb_T_Curr_Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Curr_Min
            // 
            this.lb_T_Curr_Min.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Curr_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Curr_Min.Location = new System.Drawing.Point(3, 143);
            this.lb_T_Curr_Min.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Curr_Min.Name = "lb_T_Curr_Min";
            this.lb_T_Curr_Min.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Curr_Min.TabIndex = 1;
            this.lb_T_Curr_Min.Text = "Current Min";
            this.lb_T_Curr_Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Volt_Color
            // 
            this.lb_T_Volt_Color.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Volt_Color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Volt_Color.Location = new System.Drawing.Point(3, 108);
            this.lb_T_Volt_Color.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Volt_Color.Name = "lb_T_Volt_Color";
            this.lb_T_Volt_Color.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Volt_Color.TabIndex = 1;
            this.lb_T_Volt_Color.Text = "Voltage Color";
            this.lb_T_Volt_Color.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Volt_Max
            // 
            this.lb_T_Volt_Max.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Volt_Max.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Volt_Max.Location = new System.Drawing.Point(3, 73);
            this.lb_T_Volt_Max.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Volt_Max.Name = "lb_T_Volt_Max";
            this.lb_T_Volt_Max.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Volt_Max.TabIndex = 1;
            this.lb_T_Volt_Max.Text = "Voltage Max";
            this.lb_T_Volt_Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Volt_Min
            // 
            this.lb_T_Volt_Min.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Volt_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Volt_Min.Location = new System.Drawing.Point(3, 38);
            this.lb_T_Volt_Min.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Volt_Min.Name = "lb_T_Volt_Min";
            this.lb_T_Volt_Min.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Volt_Min.TabIndex = 1;
            this.lb_T_Volt_Min.Text = "Voltage Min";
            this.lb_T_Volt_Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Grid_Use
            // 
            this.lb_T_Grid_Use.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Grid_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Grid_Use.Location = new System.Drawing.Point(3, 3);
            this.lb_T_Grid_Use.Margin = new System.Windows.Forms.Padding(3);
            this.lb_T_Grid_Use.Name = "lb_T_Grid_Use";
            this.lb_T_Grid_Use.Size = new System.Drawing.Size(146, 29);
            this.lb_T_Grid_Use.TabIndex = 0;
            this.lb_T_Grid_Use.Text = "Grid Enable";
            this.lb_T_Grid_Use.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chb_Grid_Use
            // 
            this.chb_Grid_Use.AutoSize = true;
            this.chb_Grid_Use.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Grid_Use.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Grid_Use.Location = new System.Drawing.Point(155, 3);
            this.chb_Grid_Use.Name = "chb_Grid_Use";
            this.chb_Grid_Use.Size = new System.Drawing.Size(146, 29);
            this.chb_Grid_Use.TabIndex = 2;
            this.chb_Grid_Use.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Grid_Use.UseVisualStyleBackColor = true;
            // 
            // nud_Volt_Min
            // 
            this.nud_Volt_Min.DecimalPlaces = 1;
            this.nud_Volt_Min.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Volt_Min.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Volt_Min.Location = new System.Drawing.Point(157, 40);
            this.nud_Volt_Min.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Volt_Min.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Volt_Min.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Volt_Min.Name = "nud_Volt_Min";
            this.nud_Volt_Min.Size = new System.Drawing.Size(142, 25);
            this.nud_Volt_Min.TabIndex = 3;
            this.nud_Volt_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // nud_Curr_Max
            // 
            this.nud_Curr_Max.DecimalPlaces = 1;
            this.nud_Curr_Max.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Curr_Max.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.nud_Curr_Max.Location = new System.Drawing.Point(157, 180);
            this.nud_Curr_Max.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Curr_Max.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Curr_Max.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Curr_Max.Name = "nud_Curr_Max";
            this.nud_Curr_Max.Size = new System.Drawing.Size(142, 25);
            this.nud_Curr_Max.TabIndex = 5;
            this.nud_Curr_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmGraph_Set
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(334, 441);
            this.ControlBox = false;
            this.Controls.Add(this.tlp_Base);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmGraph_Set";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "ABTProV2 Analyzer - Trend Graph Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmGraph_RealTime_Set_FormClosing);
            this.Load += new System.EventHandler(this.frmGraph_RealTime_Set_Load);
            this.tlp_Base.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.grb_Edit.ResumeLayout(false);
            this.tlp_Edit.ResumeLayout(false);
            this.tlp_Edit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Capa_Max)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Capa_Min)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Curr_Min)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Volt_Max)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Volt_Min)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Curr_Max)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button bt_Save;
        private System.Windows.Forms.Button bt_Close;
        private System.Windows.Forms.GroupBox grb_Edit;
        private System.Windows.Forms.TableLayoutPanel tlp_Edit;
        private System.Windows.Forms.Label lb_V_Capa_Color;
        private System.Windows.Forms.NumericUpDown nud_Capa_Max;
        private System.Windows.Forms.NumericUpDown nud_Capa_Min;
        private System.Windows.Forms.Label lb_V_Curr_Color;
        private System.Windows.Forms.NumericUpDown nud_Curr_Min;
        private System.Windows.Forms.Label lb_V_Volt_Color;
        private System.Windows.Forms.NumericUpDown nud_Volt_Max;
        private System.Windows.Forms.Label lb_T_Capa_Color;
        private System.Windows.Forms.Label lb_T_Capa_Max;
        private System.Windows.Forms.Label lb_T_Capa_Min;
        private System.Windows.Forms.Label lb_T_Curr_Color;
        private System.Windows.Forms.Label lb_T_Curr_Max;
        private System.Windows.Forms.Label lb_T_Curr_Min;
        private System.Windows.Forms.Label lb_T_Volt_Color;
        private System.Windows.Forms.Label lb_T_Volt_Max;
        private System.Windows.Forms.Label lb_T_Volt_Min;
        private System.Windows.Forms.Label lb_T_Grid_Use;
        private System.Windows.Forms.CheckBox chb_Grid_Use;
        private System.Windows.Forms.NumericUpDown nud_Volt_Min;
        private System.Windows.Forms.NumericUpDown nud_Curr_Max;
    }
}