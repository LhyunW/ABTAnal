
namespace ABT_Analyzer
{
    partial class frmLoad_Status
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
            this.prog_CH = new System.Windows.Forms.ProgressBar();
            this.tlp_Base = new System.Windows.Forms.TableLayoutPanel();
            this.lb_Status_CH = new System.Windows.Forms.Label();
            this.tlp_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // prog_CH
            // 
            this.prog_CH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prog_CH.Location = new System.Drawing.Point(5, 46);
            this.prog_CH.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.prog_CH.Name = "prog_CH";
            this.prog_CH.Size = new System.Drawing.Size(474, 28);
            this.prog_CH.TabIndex = 0;
            // 
            // tlp_Base
            // 
            this.tlp_Base.ColumnCount = 1;
            this.tlp_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Base.Controls.Add(this.prog_CH, 0, 1);
            this.tlp_Base.Controls.Add(this.lb_Status_CH, 0, 0);
            this.tlp_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Base.Name = "tlp_Base";
            this.tlp_Base.RowCount = 2;
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp_Base.Size = new System.Drawing.Size(484, 80);
            this.tlp_Base.TabIndex = 2;
            // 
            // lb_Status_CH
            // 
            this.lb_Status_CH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_Status_CH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_Status_CH.Location = new System.Drawing.Point(5, 6);
            this.lb_Status_CH.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lb_Status_CH.Name = "lb_Status_CH";
            this.lb_Status_CH.Size = new System.Drawing.Size(474, 28);
            this.lb_Status_CH.TabIndex = 2;
            this.lb_Status_CH.Text = "CH : Total - 0, Progress - 0";
            this.lb_Status_CH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmLoad_Status
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 80);
            this.Controls.Add(this.tlp_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLoad_Status";
            this.Text = "frmLoad_Status";
            this.Load += new System.EventHandler(this.frmLoad_Status_Load);
            this.tlp_Base.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ProgressBar prog_CH;
        private System.Windows.Forms.TableLayoutPanel tlp_Base;
        private System.Windows.Forms.Label lb_Status_CH;
    }
}