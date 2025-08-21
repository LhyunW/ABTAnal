
namespace ABT_Analyzer
{
    partial class frmSchedule_Viewer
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "1. 전압 (V)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "2. 전류 (A)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "3. 온도 (℃)",
            "0.0",
            "~",
            "0.0"}, -1);
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "4. DAQ - 전압 (V)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem5 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "5. DAQ - 온도 (℃)",
            "0.0",
            "~",
            "0.0"}, -1);
            System.Windows.Forms.ListViewItem listViewItem6 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "6. BMS - SOC (%)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem7 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "7. BMS - 전압 (V)",
            "0.000",
            "~",
            "0.000"}, -1);
            System.Windows.Forms.ListViewItem listViewItem8 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "8. BMS - 온도 (℃)",
            "0.0",
            "~",
            "0.0"}, -1);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSchedule_Viewer));
            this.grb_Schedule_Step = new System.Windows.Forms.GroupBox();
            this.lv_Recipe_Step = new System.Windows.Forms.ListView();
            this.lv_Header_Step_No = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Cond = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_CutOff = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Logging = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Step_Move = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Schedule_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_Schedule_Bottum = new System.Windows.Forms.TableLayoutPanel();
            this.bt_View_Can = new System.Windows.Forms.Button();
            this.bt_View_Aux = new System.Windows.Forms.Button();
            this.bt_Close = new System.Windows.Forms.Button();
            this.grb_Schedule_Safty = new System.Windows.Forms.GroupBox();
            this.lv_Recipe_Safty = new System.Windows.Forms.ListView();
            this.lv_Header_Safty_Use = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Min = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Range = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lv_Header_Safty_Max = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlp_Schedule_Top = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_FilePath = new System.Windows.Forms.Label();
            this.lb_V_FilePath = new System.Windows.Forms.Label();
            this.grb_Schedule_Step.SuspendLayout();
            this.tlp_Schedule_Base.SuspendLayout();
            this.tlp_Schedule_Bottum.SuspendLayout();
            this.grb_Schedule_Safty.SuspendLayout();
            this.tlp_Schedule_Top.SuspendLayout();
            this.SuspendLayout();
            // 
            // grb_Schedule_Step
            // 
            this.grb_Schedule_Step.Controls.Add(this.lv_Recipe_Step);
            this.grb_Schedule_Step.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Schedule_Step.Location = new System.Drawing.Point(5, 265);
            this.grb_Schedule_Step.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Schedule_Step.Name = "grb_Schedule_Step";
            this.grb_Schedule_Step.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Schedule_Step.Size = new System.Drawing.Size(764, 341);
            this.grb_Schedule_Step.TabIndex = 3;
            this.grb_Schedule_Step.TabStop = false;
            this.grb_Schedule_Step.Text = "Step Infomation";
            // 
            // lv_Recipe_Step
            // 
            this.lv_Recipe_Step.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Step.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Step_No,
            this.lv_Header_Step_Type,
            this.lv_Header_Step_Mode,
            this.lv_Header_Step_Cond,
            this.lv_Header_Step_CutOff,
            this.lv_Header_Step_Logging,
            this.lv_Header_Step_Move});
            this.lv_Recipe_Step.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Step.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_Recipe_Step.FullRowSelect = true;
            this.lv_Recipe_Step.GridLines = true;
            this.lv_Recipe_Step.HideSelection = false;
            this.lv_Recipe_Step.Location = new System.Drawing.Point(5, 20);
            this.lv_Recipe_Step.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Recipe_Step.MultiSelect = false;
            this.lv_Recipe_Step.Name = "lv_Recipe_Step";
            this.lv_Recipe_Step.Size = new System.Drawing.Size(754, 316);
            this.lv_Recipe_Step.TabIndex = 4;
            this.lv_Recipe_Step.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Step.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_Step_No
            // 
            this.lv_Header_Step_No.Text = "No";
            this.lv_Header_Step_No.Width = 40;
            // 
            // lv_Header_Step_Type
            // 
            this.lv_Header_Step_Type.Text = "Type";
            this.lv_Header_Step_Type.Width = 80;
            // 
            // lv_Header_Step_Mode
            // 
            this.lv_Header_Step_Mode.Text = "Mode";
            // 
            // lv_Header_Step_Cond
            // 
            this.lv_Header_Step_Cond.Text = "Operating Condition";
            this.lv_Header_Step_Cond.Width = 120;
            // 
            // lv_Header_Step_CutOff
            // 
            this.lv_Header_Step_CutOff.Text = "Cut-Off Condition";
            this.lv_Header_Step_CutOff.Width = 120;
            // 
            // lv_Header_Step_Logging
            // 
            this.lv_Header_Step_Logging.Text = "Logging Condition";
            this.lv_Header_Step_Logging.Width = 70;
            // 
            // lv_Header_Step_Move
            // 
            this.lv_Header_Step_Move.Text = "Cut-Off Move Step";
            this.lv_Header_Step_Move.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Step_Move.Width = 100;
            // 
            // tlp_Schedule_Base
            // 
            this.tlp_Schedule_Base.ColumnCount = 1;
            this.tlp_Schedule_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Base.Controls.Add(this.tlp_Schedule_Bottum, 0, 3);
            this.tlp_Schedule_Base.Controls.Add(this.grb_Schedule_Safty, 0, 1);
            this.tlp_Schedule_Base.Controls.Add(this.tlp_Schedule_Top, 0, 0);
            this.tlp_Schedule_Base.Controls.Add(this.grb_Schedule_Step, 0, 2);
            this.tlp_Schedule_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Schedule_Base.Location = new System.Drawing.Point(5, 5);
            this.tlp_Schedule_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Schedule_Base.Name = "tlp_Schedule_Base";
            this.tlp_Schedule_Base.RowCount = 4;
            this.tlp_Schedule_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Schedule_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tlp_Schedule_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Schedule_Base.Size = new System.Drawing.Size(774, 651);
            this.tlp_Schedule_Base.TabIndex = 4;
            // 
            // tlp_Schedule_Bottum
            // 
            this.tlp_Schedule_Bottum.ColumnCount = 4;
            this.tlp_Schedule_Bottum.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Schedule_Bottum.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Schedule_Bottum.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Bottum.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlp_Schedule_Bottum.Controls.Add(this.bt_View_Can, 0, 0);
            this.tlp_Schedule_Bottum.Controls.Add(this.bt_View_Aux, 1, 0);
            this.tlp_Schedule_Bottum.Controls.Add(this.bt_Close, 3, 0);
            this.tlp_Schedule_Bottum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Schedule_Bottum.Location = new System.Drawing.Point(0, 611);
            this.tlp_Schedule_Bottum.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Schedule_Bottum.Name = "tlp_Schedule_Bottum";
            this.tlp_Schedule_Bottum.RowCount = 1;
            this.tlp_Schedule_Bottum.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Bottum.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlp_Schedule_Bottum.Size = new System.Drawing.Size(774, 40);
            this.tlp_Schedule_Bottum.TabIndex = 5;
            // 
            // bt_View_Can
            // 
            this.bt_View_Can.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_View_Can.Location = new System.Drawing.Point(3, 3);
            this.bt_View_Can.Name = "bt_View_Can";
            this.bt_View_Can.Size = new System.Drawing.Size(144, 34);
            this.bt_View_Can.TabIndex = 5;
            this.bt_View_Can.Text = "CAN Setting View";
            this.bt_View_Can.UseVisualStyleBackColor = true;
            this.bt_View_Can.Visible = false;
            this.bt_View_Can.Click += new System.EventHandler(this.bt_View_Can_Click);
            // 
            // bt_View_Aux
            // 
            this.bt_View_Aux.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_View_Aux.Location = new System.Drawing.Point(153, 3);
            this.bt_View_Aux.Name = "bt_View_Aux";
            this.bt_View_Aux.Size = new System.Drawing.Size(144, 34);
            this.bt_View_Aux.TabIndex = 6;
            this.bt_View_Aux.Text = "AUX Setting View";
            this.bt_View_Aux.UseVisualStyleBackColor = true;
            this.bt_View_Aux.Visible = false;
            this.bt_View_Aux.Click += new System.EventHandler(this.bt_View_Aux_Click);
            // 
            // bt_Close
            // 
            this.bt_Close.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Close.Location = new System.Drawing.Point(627, 3);
            this.bt_Close.Name = "bt_Close";
            this.bt_Close.Size = new System.Drawing.Size(144, 34);
            this.bt_Close.TabIndex = 7;
            this.bt_Close.Text = "Close";
            this.bt_Close.UseVisualStyleBackColor = true;
            this.bt_Close.Click += new System.EventHandler(this.bt_Close_Click);
            // 
            // grb_Schedule_Safty
            // 
            this.grb_Schedule_Safty.Controls.Add(this.lv_Recipe_Safty);
            this.grb_Schedule_Safty.Location = new System.Drawing.Point(5, 45);
            this.grb_Schedule_Safty.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Schedule_Safty.Name = "grb_Schedule_Safty";
            this.grb_Schedule_Safty.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Schedule_Safty.Size = new System.Drawing.Size(764, 210);
            this.grb_Schedule_Safty.TabIndex = 6;
            this.grb_Schedule_Safty.TabStop = false;
            this.grb_Schedule_Safty.Text = "Safety Condition";
            // 
            // lv_Recipe_Safty
            // 
            this.lv_Recipe_Safty.BackColor = System.Drawing.Color.AliceBlue;
            this.lv_Recipe_Safty.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lv_Header_Safty_Use,
            this.lv_Header_Safty_Type,
            this.lv_Header_Safty_Min,
            this.lv_Header_Safty_Range,
            this.lv_Header_Safty_Max});
            this.lv_Recipe_Safty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_Recipe_Safty.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lv_Recipe_Safty.FullRowSelect = true;
            this.lv_Recipe_Safty.GridLines = true;
            this.lv_Recipe_Safty.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lv_Recipe_Safty.HideSelection = false;
            listViewItem1.Checked = true;
            listViewItem1.StateImageIndex = 1;
            listViewItem2.Checked = true;
            listViewItem2.StateImageIndex = 1;
            listViewItem3.StateImageIndex = 0;
            listViewItem4.StateImageIndex = 0;
            listViewItem5.StateImageIndex = 0;
            listViewItem6.StateImageIndex = 0;
            listViewItem7.StateImageIndex = 0;
            listViewItem8.StateImageIndex = 0;
            this.lv_Recipe_Safty.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4,
            listViewItem5,
            listViewItem6,
            listViewItem7,
            listViewItem8});
            this.lv_Recipe_Safty.Location = new System.Drawing.Point(5, 20);
            this.lv_Recipe_Safty.Margin = new System.Windows.Forms.Padding(0);
            this.lv_Recipe_Safty.MultiSelect = false;
            this.lv_Recipe_Safty.Name = "lv_Recipe_Safty";
            this.lv_Recipe_Safty.Size = new System.Drawing.Size(754, 185);
            this.lv_Recipe_Safty.TabIndex = 1;
            this.lv_Recipe_Safty.UseCompatibleStateImageBehavior = false;
            this.lv_Recipe_Safty.View = System.Windows.Forms.View.Details;
            // 
            // lv_Header_Safty_Use
            // 
            this.lv_Header_Safty_Use.Text = "Availability";
            this.lv_Header_Safty_Use.Width = 80;
            // 
            // lv_Header_Safty_Type
            // 
            this.lv_Header_Safty_Type.Text = "Condition Type";
            this.lv_Header_Safty_Type.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Type.Width = 180;
            // 
            // lv_Header_Safty_Min
            // 
            this.lv_Header_Safty_Min.Text = "Min";
            this.lv_Header_Safty_Min.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Min.Width = 80;
            // 
            // lv_Header_Safty_Range
            // 
            this.lv_Header_Safty_Range.Text = "";
            this.lv_Header_Safty_Range.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Range.Width = 40;
            // 
            // lv_Header_Safty_Max
            // 
            this.lv_Header_Safty_Max.Text = "Max";
            this.lv_Header_Safty_Max.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lv_Header_Safty_Max.Width = 80;
            // 
            // tlp_Schedule_Top
            // 
            this.tlp_Schedule_Top.ColumnCount = 2;
            this.tlp_Schedule_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlp_Schedule_Top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Top.Controls.Add(this.lb_T_FilePath, 0, 0);
            this.tlp_Schedule_Top.Controls.Add(this.lb_V_FilePath, 1, 0);
            this.tlp_Schedule_Top.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Schedule_Top.Location = new System.Drawing.Point(0, 0);
            this.tlp_Schedule_Top.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Schedule_Top.Name = "tlp_Schedule_Top";
            this.tlp_Schedule_Top.RowCount = 1;
            this.tlp_Schedule_Top.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Schedule_Top.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Schedule_Top.Size = new System.Drawing.Size(774, 40);
            this.tlp_Schedule_Top.TabIndex = 5;
            // 
            // lb_T_FilePath
            // 
            this.lb_T_FilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_FilePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_FilePath.Location = new System.Drawing.Point(5, 5);
            this.lb_T_FilePath.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_FilePath.Name = "lb_T_FilePath";
            this.lb_T_FilePath.Size = new System.Drawing.Size(190, 30);
            this.lb_T_FilePath.TabIndex = 0;
            this.lb_T_FilePath.Text = "Schedule File Path";
            this.lb_T_FilePath.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_V_FilePath
            // 
            this.lb_V_FilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_V_FilePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_FilePath.Location = new System.Drawing.Point(205, 5);
            this.lb_V_FilePath.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_FilePath.Name = "lb_V_FilePath";
            this.lb_V_FilePath.Size = new System.Drawing.Size(564, 30);
            this.lb_V_FilePath.TabIndex = 1;
            this.lb_V_FilePath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmSchedule_Viewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 661);
            this.Controls.Add(this.tlp_Schedule_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 700);
            this.Name = "frmSchedule_Viewer";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "ABTProV2 Analyzer - Schedule Viewer";
            this.Load += new System.EventHandler(this.frmSchedule_Viewer_Load);
            this.grb_Schedule_Step.ResumeLayout(false);
            this.tlp_Schedule_Base.ResumeLayout(false);
            this.tlp_Schedule_Bottum.ResumeLayout(false);
            this.grb_Schedule_Safty.ResumeLayout(false);
            this.tlp_Schedule_Top.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grb_Schedule_Step;
        private System.Windows.Forms.TableLayoutPanel tlp_Schedule_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_Schedule_Top;
        private System.Windows.Forms.Label lb_T_FilePath;
        private System.Windows.Forms.Label lb_V_FilePath;
        private System.Windows.Forms.GroupBox grb_Schedule_Safty;
        private System.Windows.Forms.ListView lv_Recipe_Step;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_No;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Mode;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Cond;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_CutOff;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Logging;
        private System.Windows.Forms.ColumnHeader lv_Header_Step_Move;
        private System.Windows.Forms.ListView lv_Recipe_Safty;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Use;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Type;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Min;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Range;
        private System.Windows.Forms.ColumnHeader lv_Header_Safty_Max;
        private System.Windows.Forms.TableLayoutPanel tlp_Schedule_Bottum;
        private System.Windows.Forms.Button bt_View_Can;
        private System.Windows.Forms.Button bt_View_Aux;
        private System.Windows.Forms.Button bt_Close;
    }
}