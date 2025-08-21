
namespace ABT_Analyzer
{
    partial class frmSel_GraphLine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSel_GraphLine));
            this.grb_Shift_Value = new System.Windows.Forms.GroupBox();
            this.flp_Grap_Check_Base = new System.Windows.Forms.FlowLayoutPanel();
            this.tlp_Cmd = new System.Windows.Forms.TableLayoutPanel();
            this.bt_Deselected_All = new System.Windows.Forms.Button();
            this.bt_Selected_All = new System.Windows.Forms.Button();
            this.bt_Accept = new System.Windows.Forms.Button();
            this.bt_Cancel = new System.Windows.Forms.Button();
            this.tlp_Select_Line_Base = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Shift_Value.SuspendLayout();
            this.tlp_Cmd.SuspendLayout();
            this.tlp_Select_Line_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // grb_Shift_Value
            // 
            this.grb_Shift_Value.Controls.Add(this.flp_Grap_Check_Base);
            this.grb_Shift_Value.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Shift_Value.Location = new System.Drawing.Point(10, 10);
            this.grb_Shift_Value.Margin = new System.Windows.Forms.Padding(5);
            this.grb_Shift_Value.Name = "grb_Shift_Value";
            this.grb_Shift_Value.Padding = new System.Windows.Forms.Padding(5);
            this.grb_Shift_Value.Size = new System.Drawing.Size(564, 291);
            this.grb_Shift_Value.TabIndex = 8;
            this.grb_Shift_Value.TabStop = false;
            this.grb_Shift_Value.Text = "Selected Graph Line View";
            // 
            // flp_Grap_Check_Base
            // 
            this.flp_Grap_Check_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_Grap_Check_Base.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flp_Grap_Check_Base.Location = new System.Drawing.Point(5, 20);
            this.flp_Grap_Check_Base.Margin = new System.Windows.Forms.Padding(0);
            this.flp_Grap_Check_Base.Name = "flp_Grap_Check_Base";
            this.flp_Grap_Check_Base.Size = new System.Drawing.Size(554, 266);
            this.flp_Grap_Check_Base.TabIndex = 2;
            // 
            // tlp_Cmd
            // 
            this.tlp_Cmd.ColumnCount = 5;
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlp_Cmd.Controls.Add(this.bt_Deselected_All, 0, 0);
            this.tlp_Cmd.Controls.Add(this.bt_Selected_All, 0, 0);
            this.tlp_Cmd.Controls.Add(this.bt_Accept, 3, 0);
            this.tlp_Cmd.Controls.Add(this.bt_Cancel, 4, 0);
            this.tlp_Cmd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Cmd.Location = new System.Drawing.Point(5, 306);
            this.tlp_Cmd.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Cmd.Name = "tlp_Cmd";
            this.tlp_Cmd.RowCount = 1;
            this.tlp_Cmd.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Cmd.Size = new System.Drawing.Size(574, 50);
            this.tlp_Cmd.TabIndex = 1;
            // 
            // bt_Deselected_All
            // 
            this.bt_Deselected_All.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Deselected_All.Location = new System.Drawing.Point(125, 5);
            this.bt_Deselected_All.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Deselected_All.Name = "bt_Deselected_All";
            this.bt_Deselected_All.Size = new System.Drawing.Size(110, 40);
            this.bt_Deselected_All.TabIndex = 3;
            this.bt_Deselected_All.Text = "Deselected All";
            this.bt_Deselected_All.UseVisualStyleBackColor = true;
            this.bt_Deselected_All.Click += new System.EventHandler(this.bt_Deselected_All_Click);
            // 
            // bt_Selected_All
            // 
            this.bt_Selected_All.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Selected_All.Location = new System.Drawing.Point(5, 5);
            this.bt_Selected_All.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Selected_All.Name = "bt_Selected_All";
            this.bt_Selected_All.Size = new System.Drawing.Size(110, 40);
            this.bt_Selected_All.TabIndex = 2;
            this.bt_Selected_All.Text = "Selected All";
            this.bt_Selected_All.UseVisualStyleBackColor = true;
            this.bt_Selected_All.Click += new System.EventHandler(this.bt_Selected_All_Click);
            // 
            // bt_Accept
            // 
            this.bt_Accept.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bt_Accept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Accept.Location = new System.Drawing.Point(339, 5);
            this.bt_Accept.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Accept.Name = "bt_Accept";
            this.bt_Accept.Size = new System.Drawing.Size(110, 40);
            this.bt_Accept.TabIndex = 0;
            this.bt_Accept.Text = "Accept";
            this.bt_Accept.UseVisualStyleBackColor = true;
            // 
            // bt_Cancel
            // 
            this.bt_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bt_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bt_Cancel.Location = new System.Drawing.Point(459, 5);
            this.bt_Cancel.Margin = new System.Windows.Forms.Padding(5);
            this.bt_Cancel.Name = "bt_Cancel";
            this.bt_Cancel.Size = new System.Drawing.Size(110, 40);
            this.bt_Cancel.TabIndex = 1;
            this.bt_Cancel.Text = "Cancel";
            this.bt_Cancel.UseVisualStyleBackColor = true;
            // 
            // tlp_Select_Line_Base
            // 
            this.tlp_Select_Line_Base.ColumnCount = 1;
            this.tlp_Select_Line_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Select_Line_Base.Controls.Add(this.tlp_Cmd, 0, 1);
            this.tlp_Select_Line_Base.Controls.Add(this.grb_Shift_Value, 0, 0);
            this.tlp_Select_Line_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Select_Line_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Select_Line_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Select_Line_Base.Name = "tlp_Select_Line_Base";
            this.tlp_Select_Line_Base.Padding = new System.Windows.Forms.Padding(5);
            this.tlp_Select_Line_Base.RowCount = 2;
            this.tlp_Select_Line_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Select_Line_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlp_Select_Line_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Select_Line_Base.Size = new System.Drawing.Size(584, 361);
            this.tlp_Select_Line_Base.TabIndex = 0;
            // 
            // frmSel_GraphLine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(584, 361);
            this.Controls.Add(this.tlp_Select_Line_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSel_GraphLine";
            this.Text = "ABTProV2 Analyzer - Select Draw Chart Line";
            this.Load += new System.EventHandler(this.frmSel_GraphLine_Load);
            this.grb_Shift_Value.ResumeLayout(false);
            this.tlp_Cmd.ResumeLayout(false);
            this.tlp_Select_Line_Base.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grb_Shift_Value;
        private System.Windows.Forms.FlowLayoutPanel flp_Grap_Check_Base;
        private System.Windows.Forms.TableLayoutPanel tlp_Cmd;
        private System.Windows.Forms.Button bt_Deselected_All;
        private System.Windows.Forms.Button bt_Selected_All;
        private System.Windows.Forms.Button bt_Accept;
        private System.Windows.Forms.Button bt_Cancel;
        private System.Windows.Forms.TableLayoutPanel tlp_Select_Line_Base;
    }
}