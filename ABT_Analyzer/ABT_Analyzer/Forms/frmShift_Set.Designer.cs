
namespace ABT_Analyzer
{
    partial class frmShift_Set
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShift_Set));
            this.tlp_Shift_Val_Base = new System.Windows.Forms.TableLayoutPanel();
            this.lb_T_Simultaneous_Input = new System.Windows.Forms.Label();
            this.lb_T_Input_Y = new System.Windows.Forms.Label();
            this.lb_T_Input_X = new System.Windows.Forms.Label();
            this.chb_Simultaneous = new System.Windows.Forms.CheckBox();
            this.nud_Input_X = new System.Windows.Forms.NumericUpDown();
            this.nud_Input_Y = new System.Windows.Forms.NumericUpDown();
            this.grb_Shift_Value = new System.Windows.Forms.GroupBox();
            this.tlp_Shift_Base = new System.Windows.Forms.TableLayoutPanel();
            this.tlp_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.bt_Accept = new System.Windows.Forms.Button();
            this.tlp_Shift_Val_Base.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Input_X)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Input_Y)).BeginInit();
            this.grb_Shift_Value.SuspendLayout();
            this.tlp_Shift_Base.SuspendLayout();
            this.tlp_Cmd.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Shift_Val_Base
            // 
            this.tlp_Shift_Val_Base.ColumnCount = 2;
            this.tlp_Shift_Val_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Shift_Val_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Shift_Val_Base.Controls.Add(this.lb_T_Simultaneous_Input, 0, 0);
            this.tlp_Shift_Val_Base.Controls.Add(this.lb_T_Input_Y, 0, 2);
            this.tlp_Shift_Val_Base.Controls.Add(this.lb_T_Input_X, 0, 1);
            this.tlp_Shift_Val_Base.Controls.Add(this.chb_Simultaneous, 1, 0);
            this.tlp_Shift_Val_Base.Controls.Add(this.nud_Input_X, 1, 1);
            this.tlp_Shift_Val_Base.Controls.Add(this.nud_Input_Y, 1, 2);
            this.tlp_Shift_Val_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Shift_Val_Base.Location = new System.Drawing.Point(5, 20);
            this.tlp_Shift_Val_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Shift_Val_Base.Name = "tlp_Shift_Val_Base";
            this.tlp_Shift_Val_Base.RowCount = 3;
            this.tlp_Shift_Val_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Shift_Val_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Shift_Val_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlp_Shift_Val_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tlp_Shift_Val_Base.Size = new System.Drawing.Size(314, 106);
            this.tlp_Shift_Val_Base.TabIndex = 0;
            // 
            // lb_T_Simultaneous_Input
            // 
            this.lb_T_Simultaneous_Input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Simultaneous_Input.Location = new System.Drawing.Point(5, 5);
            this.lb_T_Simultaneous_Input.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Simultaneous_Input.Name = "lb_T_Simultaneous_Input";
            this.lb_T_Simultaneous_Input.Size = new System.Drawing.Size(147, 25);
            this.lb_T_Simultaneous_Input.TabIndex = 8;
            this.lb_T_Simultaneous_Input.Text = "Simultaneous input";
            this.lb_T_Simultaneous_Input.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Input_Y
            // 
            this.lb_T_Input_Y.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Input_Y.Location = new System.Drawing.Point(5, 75);
            this.lb_T_Input_Y.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Input_Y.Name = "lb_T_Input_Y";
            this.lb_T_Input_Y.Size = new System.Drawing.Size(147, 26);
            this.lb_T_Input_Y.TabIndex = 10;
            this.lb_T_Input_Y.Text = "Shift Im Value";
            this.lb_T_Input_Y.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Input_X
            // 
            this.lb_T_Input_X.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Input_X.Location = new System.Drawing.Point(5, 40);
            this.lb_T_Input_X.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Input_X.Name = "lb_T_Input_X";
            this.lb_T_Input_X.Size = new System.Drawing.Size(147, 25);
            this.lb_T_Input_X.TabIndex = 9;
            this.lb_T_Input_X.Text = "Shift Re Value";
            this.lb_T_Input_X.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chb_Simultaneous
            // 
            this.chb_Simultaneous.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chb_Simultaneous.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chb_Simultaneous.Location = new System.Drawing.Point(162, 5);
            this.chb_Simultaneous.Margin = new System.Windows.Forms.Padding(5);
            this.chb_Simultaneous.Name = "chb_Simultaneous";
            this.chb_Simultaneous.Size = new System.Drawing.Size(147, 25);
            this.chb_Simultaneous.TabIndex = 11;
            this.chb_Simultaneous.UseVisualStyleBackColor = true;
            // 
            // nud_Input_X
            // 
            this.nud_Input_X.DecimalPlaces = 2;
            this.nud_Input_X.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Input_X.Font = new System.Drawing.Font("Tahoma", 11F);
            this.nud_Input_X.Location = new System.Drawing.Point(162, 40);
            this.nud_Input_X.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Input_X.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Input_X.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Input_X.Name = "nud_Input_X";
            this.nud_Input_X.Size = new System.Drawing.Size(147, 25);
            this.nud_Input_X.TabIndex = 12;
            this.nud_Input_X.Tag = "X";
            this.nud_Input_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Input_X.ValueChanged += new System.EventHandler(this.Shift_ValueChanged);
            // 
            // nud_Input_Y
            // 
            this.nud_Input_Y.DecimalPlaces = 2;
            this.nud_Input_Y.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_Input_Y.Font = new System.Drawing.Font("Tahoma", 11F);
            this.nud_Input_Y.Location = new System.Drawing.Point(162, 75);
            this.nud_Input_Y.Margin = new System.Windows.Forms.Padding(5);
            this.nud_Input_Y.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nud_Input_Y.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.nud_Input_Y.Name = "nud_Input_Y";
            this.nud_Input_Y.Size = new System.Drawing.Size(147, 25);
            this.nud_Input_Y.TabIndex = 13;
            this.nud_Input_Y.Tag = "Y";
            this.nud_Input_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nud_Input_Y.ValueChanged += new System.EventHandler(this.Shift_ValueChanged);
            // 
            // grb_Shift_Value
            // 
            this.grb_Shift_Value.Controls.Add(this.tlp_Shift_Val_Base);
            this.grb_Shift_Value.Location = new System.Drawing.Point(5, 5);
            this.grb_Shift_Value.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Shift_Value.Name = "grb_Shift_Value";
            this.grb_Shift_Value.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Shift_Value.Size = new System.Drawing.Size(324, 131);
            this.grb_Shift_Value.TabIndex = 7;
            this.grb_Shift_Value.TabStop = false;
            this.grb_Shift_Value.Text = "Graph Shift Draw Value Set";
            // 
            // tlp_Shift_Base
            // 
            this.tlp_Shift_Base.ColumnCount = 1;
            this.tlp_Shift_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Shift_Base.Controls.Add(this.grb_Shift_Value, 0, 0);
            this.tlp_Shift_Base.Controls.Add(this.tlp_Cmd, 0, 1);
            this.tlp_Shift_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Shift_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Shift_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Shift_Base.Name = "tlp_Shift_Base";
            this.tlp_Shift_Base.RowCount = 2;
            this.tlp_Shift_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Shift_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Shift_Base.Size = new System.Drawing.Size(334, 191);
            this.tlp_Shift_Base.TabIndex = 8;
            // 
            // tlp_Cmd
            // 
            this.tlp_Cmd.ColumnCount = 3;
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd.Controls.Add(this.bt_Cancel, 2, 0);
            this.tlp_Cmd.Controls.Add(this.bt_Accept, 1, 0);
            this.tlp_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Cmd.Location = new System.Drawing.Point(5, 146);
            this.tlp_Cmd.Margin = new System.Windows.Forms.Padding(5);
            this.tlp_Cmd.Name = "tlp_Cmd";
            this.tlp_Cmd.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Cmd.RowCount = 1;
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlp_Cmd.Size = new System.Drawing.Size(324, 40);
            this.tlp_Cmd.TabIndex = 8;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Location = new System.Drawing.Point(199, 5);
            this.bt_Cancel.Margin = new System.Windows.Forms.Padding(0);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(120, 30);
            this.bt_Cancel.TabIndex = 0;
            this.bt_Cancel.Text = "Cancel";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            // 
            // bt_Accept
            // 
            this.bt_Accept.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bt_Accept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Accept.Location = new System.Drawing.Point(79, 5);
            this.bt_Accept.Margin = new System.Windows.Forms.Padding(0);
            this.bt_Accept.Name = "bt_Accept";
            this.bt_Accept.Size = new System.Drawing.Size(120, 30);
            this.bt_Accept.TabIndex = 1;
            this.bt_Accept.Text = "Accept";
            this.bt_Accept.UseVisualStyleBackColor = true;
            // 
            // frmShift_Set
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(334, 191);
            this.Controls.Add(this.tlp_Shift_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmShift_Set";
            this.Text = "ABTProV2 Analyzer - Graph Shift";
            this.tlp_Shift_Val_Base.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Input_X)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Input_Y)).EndInit();
            this.grb_Shift_Value.ResumeLayout(false);
            this.tlp_Shift_Base.ResumeLayout(false);
            this.tlp_Cmd.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Shift_Val_Base;
        private System.Windows.Forms.GroupBox grb_Shift_Value;
        private System.Windows.Forms.Label lb_T_Simultaneous_Input;
        private System.Windows.Forms.Label lb_T_Input_Y;
        private System.Windows.Forms.Label lb_T_Input_X;
        private System.Windows.Forms.TableLayoutPanel tlp_Shift_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_Cmd;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.Button bt_Accept;
        private System.Windows.Forms.CheckBox chb_Simultaneous;
        private System.Windows.Forms.NumericUpDown nud_Input_X;
        private System.Windows.Forms.NumericUpDown nud_Input_Y;
    }
}