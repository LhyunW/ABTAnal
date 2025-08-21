
namespace ABT_Analyzer
{
    partial class ucResult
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
            this.tlp_Result_Base = new System.Windows.Forms.TableLayoutPanel();
            this.grb_Result_Raw = new System.Windows.Forms.GroupBox();
            this.dgv_Data_Raw = new System.Windows.Forms.DataGridView();
            this.grb_Result_End = new System.Windows.Forms.GroupBox();
            this.dgv_Data_End = new System.Windows.Forms.DataGridView();
            this.tlp_Res_Raw_Base = new System.Windows.Forms.TableLayoutPanel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsb_RawData_Sel_Save = new System.Windows.Forms.ToolStripButton();
            this.tsb_RawData_Sel_Copy = new System.Windows.Forms.ToolStripButton();
            this.tlp_Result_Base.SuspendLayout();
            this.grb_Result_Raw.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_Raw)).BeginInit();
            this.grb_Result_End.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_End)).BeginInit();
            this.tlp_Res_Raw_Base.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlp_Result_Base
            // 
            this.tlp_Result_Base.ColumnCount = 1;
            this.tlp_Result_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Result_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Result_Base.Controls.Add(this.grb_Result_Raw, 0, 1);
            this.tlp_Result_Base.Controls.Add(this.grb_Result_End, 0, 0);
            this.tlp_Result_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Result_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Result_Base.Name = "tlp_Result_Base";
            this.tlp_Result_Base.RowCount = 2;
            this.tlp_Result_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Result_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Result_Base.Size = new System.Drawing.Size(900, 900);
            this.tlp_Result_Base.TabIndex = 2;
            // 
            // grb_Result_Raw
            // 
            this.grb_Result_Raw.Controls.Add(this.tlp_Res_Raw_Base);
            this.grb_Result_Raw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Result_Raw.Location = new System.Drawing.Point(5, 456);
            this.grb_Result_Raw.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Result_Raw.Name = "grb_Result_Raw";
            this.grb_Result_Raw.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Result_Raw.Size = new System.Drawing.Size(890, 438);
            this.grb_Result_Raw.TabIndex = 2;
            this.grb_Result_Raw.TabStop = false;
            this.grb_Result_Raw.Text = "Result Raw Data";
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
            this.dgv_Data_Raw.Size = new System.Drawing.Size(874, 360);
            this.dgv_Data_Raw.TabIndex = 32;
            this.dgv_Data_Raw.DataSourceChanged += new System.EventHandler(this.dgv_Data_Raw_DataSourceChanged);
            // 
            // grb_Result_End
            // 
            this.grb_Result_End.Controls.Add(this.dgv_Data_End);
            this.grb_Result_End.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_Result_End.Location = new System.Drawing.Point(5, 6);
            this.grb_Result_End.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Result_End.Name = "grb_Result_End";
            this.grb_Result_End.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.grb_Result_End.Size = new System.Drawing.Size(890, 438);
            this.grb_Result_End.TabIndex = 3;
            this.grb_Result_End.TabStop = false;
            this.grb_Result_End.Text = "Step End Data";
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
            this.dgv_Data_End.Size = new System.Drawing.Size(880, 411);
            this.dgv_Data_End.TabIndex = 31;
            this.dgv_Data_End.DataSourceChanged += new System.EventHandler(this.dgv_Data_End_DataSourceChanged);
            this.dgv_Data_End.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgv_Data_End_MouseDoubleClick);
            // 
            // tlp_Res_Raw_Base
            // 
            this.tlp_Res_Raw_Base.ColumnCount = 1;
            this.tlp_Res_Raw_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Res_Raw_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Res_Raw_Base.Controls.Add(this.toolStrip1, 0, 0);
            this.tlp_Res_Raw_Base.Controls.Add(this.dgv_Data_Raw, 0, 1);
            this.tlp_Res_Raw_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Res_Raw_Base.Location = new System.Drawing.Point(5, 21);
            this.tlp_Res_Raw_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Res_Raw_Base.Name = "tlp_Res_Raw_Base";
            this.tlp_Res_Raw_Base.RowCount = 2;
            this.tlp_Res_Raw_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlp_Res_Raw_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Res_Raw_Base.Size = new System.Drawing.Size(880, 411);
            this.tlp_Res_Raw_Base.TabIndex = 33;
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
            this.toolStrip1.Size = new System.Drawing.Size(880, 45);
            this.toolStrip1.TabIndex = 35;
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
            // ucResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tlp_Result_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ucResult";
            this.Size = new System.Drawing.Size(900, 900);
            this.Load += new System.EventHandler(this.ucResult_Load);
            this.tlp_Result_Base.ResumeLayout(false);
            this.grb_Result_Raw.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_Raw)).EndInit();
            this.grb_Result_End.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data_End)).EndInit();
            this.tlp_Res_Raw_Base.ResumeLayout(false);
            this.tlp_Res_Raw_Base.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_Result_Base;
        private System.Windows.Forms.GroupBox grb_Result_Raw;
        private System.Windows.Forms.DataGridView dgv_Data_Raw;
        private System.Windows.Forms.GroupBox grb_Result_End;
        private System.Windows.Forms.DataGridView dgv_Data_End;
        private System.Windows.Forms.TableLayoutPanel tlp_Res_Raw_Base;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsb_RawData_Sel_Save;
        private System.Windows.Forms.ToolStripButton tsb_RawData_Sel_Copy;
    }
}
