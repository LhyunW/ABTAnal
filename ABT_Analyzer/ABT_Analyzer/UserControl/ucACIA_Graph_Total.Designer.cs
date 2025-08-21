
namespace ABT_Analyzer
{
    partial class ucACIA_Graph_Total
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
            this.ts_ACIA_Graph = new System.Windows.Forms.ToolStrip();
            this.tss_Export_Chart_Data = new System.Windows.Forms.ToolStripSeparator();
            this.tss_Shift_Chart_Data = new System.Windows.Forms.ToolStripSeparator();
            this.Graph_ACIA = new ScottPlot.FormsPlot();
            this.tsb_Export_Chart_Image = new System.Windows.Forms.ToolStripButton();
            this.tsb_Copy_Chart_Image = new System.Windows.Forms.ToolStripButton();
            this.tsb_Export_Chart_Data = new System.Windows.Forms.ToolStripButton();
            this.tsb_Shift_Chart_Data = new System.Windows.Forms.ToolStripButton();
            this.tsb_Sel_Chart_Line = new System.Windows.Forms.ToolStripButton();
            this.ts_ACIA_Graph.SuspendLayout();
            this.SuspendLayout();
            // 
            // ts_ACIA_Graph
            // 
            this.ts_ACIA_Graph.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ts_ACIA_Graph.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.ts_ACIA_Graph.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsb_Export_Chart_Image,
            this.tsb_Copy_Chart_Image,
            this.tss_Export_Chart_Data,
            this.tsb_Export_Chart_Data,
            this.tss_Shift_Chart_Data,
            this.tsb_Shift_Chart_Data,
            this.tsb_Sel_Chart_Line});
            this.ts_ACIA_Graph.Location = new System.Drawing.Point(0, 0);
            this.ts_ACIA_Graph.Name = "ts_ACIA_Graph";
            this.ts_ACIA_Graph.Size = new System.Drawing.Size(280, 39);
            this.ts_ACIA_Graph.TabIndex = 5;
            // 
            // tss_Export_Chart_Data
            // 
            this.tss_Export_Chart_Data.Name = "tss_Export_Chart_Data";
            this.tss_Export_Chart_Data.Size = new System.Drawing.Size(6, 39);
            // 
            // tss_Shift_Chart_Data
            // 
            this.tss_Shift_Chart_Data.Name = "tss_Shift_Chart_Data";
            this.tss_Shift_Chart_Data.Size = new System.Drawing.Size(6, 39);
            this.tss_Shift_Chart_Data.Visible = false;
            // 
            // Graph_ACIA
            // 
            this.Graph_ACIA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Graph_ACIA.Location = new System.Drawing.Point(0, 39);
            this.Graph_ACIA.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Graph_ACIA.Name = "Graph_ACIA";
            this.Graph_ACIA.Size = new System.Drawing.Size(280, 241);
            this.Graph_ACIA.TabIndex = 6;
            // 
            // tsb_Export_Chart_Image
            // 
            this.tsb_Export_Chart_Image.AutoSize = false;
            this.tsb_Export_Chart_Image.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Export_Chart_Image.Image = global::ABT_Analyzer.Properties.Resources.Export_Chart;
            this.tsb_Export_Chart_Image.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Export_Chart_Image.Name = "tsb_Export_Chart_Image";
            this.tsb_Export_Chart_Image.Size = new System.Drawing.Size(50, 36);
            this.tsb_Export_Chart_Image.Text = "Export Chart Image";
            this.tsb_Export_Chart_Image.Click += new System.EventHandler(this.tsb_Export_Chart_Image_Click);
            // 
            // tsb_Copy_Chart_Image
            // 
            this.tsb_Copy_Chart_Image.AutoSize = false;
            this.tsb_Copy_Chart_Image.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Copy_Chart_Image.Image = global::ABT_Analyzer.Properties.Resources.Copy_Chart;
            this.tsb_Copy_Chart_Image.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Copy_Chart_Image.Name = "tsb_Copy_Chart_Image";
            this.tsb_Copy_Chart_Image.Size = new System.Drawing.Size(50, 36);
            this.tsb_Copy_Chart_Image.Text = "Copy Chart Image";
            this.tsb_Copy_Chart_Image.Click += new System.EventHandler(this.tsb_Copy_Chart_Image_Click);
            // 
            // tsb_Export_Chart_Data
            // 
            this.tsb_Export_Chart_Data.AutoSize = false;
            this.tsb_Export_Chart_Data.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Export_Chart_Data.Image = global::ABT_Analyzer.Properties.Resources.Work_Export;
            this.tsb_Export_Chart_Data.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Export_Chart_Data.Name = "tsb_Export_Chart_Data";
            this.tsb_Export_Chart_Data.Size = new System.Drawing.Size(50, 36);
            this.tsb_Export_Chart_Data.Text = "Export Chart Data";
            this.tsb_Export_Chart_Data.Click += new System.EventHandler(this.tsb_Export_Chart_Data_Click);
            // 
            // tsb_Shift_Chart_Data
            // 
            this.tsb_Shift_Chart_Data.AutoSize = false;
            this.tsb_Shift_Chart_Data.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Shift_Chart_Data.Image = global::ABT_Analyzer.Properties.Resources.Shift_Chart;
            this.tsb_Shift_Chart_Data.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Shift_Chart_Data.Name = "tsb_Shift_Chart_Data";
            this.tsb_Shift_Chart_Data.Size = new System.Drawing.Size(50, 36);
            this.tsb_Shift_Chart_Data.Text = "Shift Chart Data";
            this.tsb_Shift_Chart_Data.Visible = false;
            this.tsb_Shift_Chart_Data.Click += new System.EventHandler(this.tsb_Shift_Chart_Data_Click);
            // 
            // tsb_Sel_Chart_Line
            // 
            this.tsb_Sel_Chart_Line.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsb_Sel_Chart_Line.Image = global::ABT_Analyzer.Properties.Resources.Select_Line;
            this.tsb_Sel_Chart_Line.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_Sel_Chart_Line.Name = "tsb_Sel_Chart_Line";
            this.tsb_Sel_Chart_Line.Size = new System.Drawing.Size(36, 36);
            this.tsb_Sel_Chart_Line.Text = "Select Draw Chart Line";
            this.tsb_Sel_Chart_Line.Click += new System.EventHandler(this.tsb_Sel_Chart_Line_Click);
            // 
            // ucACIA_Graph_Total
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.Graph_ACIA);
            this.Controls.Add(this.ts_ACIA_Graph);
            this.Name = "ucACIA_Graph_Total";
            this.Size = new System.Drawing.Size(280, 280);
            this.Load += new System.EventHandler(this.ucACIA_Graph_Load);
            this.ts_ACIA_Graph.ResumeLayout(false);
            this.ts_ACIA_Graph.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStrip ts_ACIA_Graph;
        private System.Windows.Forms.ToolStripButton tsb_Export_Chart_Image;
        private ScottPlot.FormsPlot Graph_ACIA;
        private System.Windows.Forms.ToolStripButton tsb_Copy_Chart_Image;
        private System.Windows.Forms.ToolStripButton tsb_Export_Chart_Data;
        private System.Windows.Forms.ToolStripSeparator tss_Shift_Chart_Data;
        private System.Windows.Forms.ToolStripButton tsb_Shift_Chart_Data;
        private System.Windows.Forms.ToolStripSeparator tss_Export_Chart_Data;
        private System.Windows.Forms.ToolStripButton tsb_Sel_Chart_Line;
    }
}
