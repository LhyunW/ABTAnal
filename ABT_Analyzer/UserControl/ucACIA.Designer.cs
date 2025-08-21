
namespace ABT_Analyzer
{
    partial class ucACIA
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
            this.grb_ACIA_Graph_Nyquist = new System.Windows.Forms.GroupBox();
            this.tc_Nyquist = new System.Windows.Forms.TabControl();
            this.tlp_Graph_Base = new System.Windows.Forms.TableLayoutPanel();
            this.grb_ACIA_Graph_Bode_Z = new System.Windows.Forms.GroupBox();
            this.tc_Bode_Z = new System.Windows.Forms.TabControl();
            this.grb_ACIA_Graph_Bode_Ph = new System.Windows.Forms.GroupBox();
            this.tc_Bode_Phase = new System.Windows.Forms.TabControl();
            this.tlp_Data_Base = new System.Windows.Forms.TableLayoutPanel();
            this.grb_ACIA_Data = new System.Windows.Forms.GroupBox();
            this.tc_RawData = new System.Windows.Forms.TabControl();
            this.grb_ACIA_Meas_Info = new System.Windows.Forms.GroupBox();
            this.tc_Meas_Info = new System.Windows.Forms.TabControl();
            this.grb_ACIA_Graph_Nyquist.SuspendLayout();
            this.tlp_Graph_Base.SuspendLayout();
            this.grb_ACIA_Graph_Bode_Z.SuspendLayout();
            this.grb_ACIA_Graph_Bode_Ph.SuspendLayout();
            this.tlp_Data_Base.SuspendLayout();
            this.grb_ACIA_Data.SuspendLayout();
            this.grb_ACIA_Meas_Info.SuspendLayout();
            this.SuspendLayout();
            // 
            // grb_ACIA_Graph_Nyquist
            // 
            this.grb_ACIA_Graph_Nyquist.Controls.Add(this.tc_Nyquist);
            this.grb_ACIA_Graph_Nyquist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_ACIA_Graph_Nyquist.Location = new System.Drawing.Point(5, 5);
            this.grb_ACIA_Graph_Nyquist.Margin = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Graph_Nyquist.Name = "grb_ACIA_Graph_Nyquist";
            this.grb_ACIA_Graph_Nyquist.Padding = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Graph_Nyquist.Size = new System.Drawing.Size(410, 380);
            this.grb_ACIA_Graph_Nyquist.TabIndex = 35;
            this.grb_ACIA_Graph_Nyquist.TabStop = false;
            this.grb_ACIA_Graph_Nyquist.Text = "Nyquist Graph";
            // 
            // tc_Nyquist
            // 
            this.tc_Nyquist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tc_Nyquist.Location = new System.Drawing.Point(5, 19);
            this.tc_Nyquist.Margin = new System.Windows.Forms.Padding(0);
            this.tc_Nyquist.Name = "tc_Nyquist";
            this.tc_Nyquist.SelectedIndex = 0;
            this.tc_Nyquist.Size = new System.Drawing.Size(400, 356);
            this.tc_Nyquist.TabIndex = 35;
            // 
            // tlp_Graph_Base
            // 
            this.tlp_Graph_Base.ColumnCount = 1;
            this.tlp_Graph_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Graph_Base.Controls.Add(this.grb_ACIA_Graph_Nyquist, 0, 0);
            this.tlp_Graph_Base.Controls.Add(this.grb_ACIA_Graph_Bode_Z, 0, 1);
            this.tlp_Graph_Base.Controls.Add(this.grb_ACIA_Graph_Bode_Ph, 0, 2);
            this.tlp_Graph_Base.Dock = System.Windows.Forms.DockStyle.Right;
            this.tlp_Graph_Base.Location = new System.Drawing.Point(880, 0);
            this.tlp_Graph_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_Graph_Base.Name = "tlp_Graph_Base";
            this.tlp_Graph_Base.RowCount = 3;
            this.tlp_Graph_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 390F));
            this.tlp_Graph_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Graph_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_Graph_Base.Size = new System.Drawing.Size(420, 800);
            this.tlp_Graph_Base.TabIndex = 40;
            // 
            // grb_ACIA_Graph_Bode_Z
            // 
            this.grb_ACIA_Graph_Bode_Z.Controls.Add(this.tc_Bode_Z);
            this.grb_ACIA_Graph_Bode_Z.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_ACIA_Graph_Bode_Z.Location = new System.Drawing.Point(5, 395);
            this.grb_ACIA_Graph_Bode_Z.Margin = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Graph_Bode_Z.Name = "grb_ACIA_Graph_Bode_Z";
            this.grb_ACIA_Graph_Bode_Z.Padding = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Graph_Bode_Z.Size = new System.Drawing.Size(410, 195);
            this.grb_ACIA_Graph_Bode_Z.TabIndex = 37;
            this.grb_ACIA_Graph_Bode_Z.TabStop = false;
            this.grb_ACIA_Graph_Bode_Z.Text = "Bode(Z) Graph";
            // 
            // tc_Bode_Z
            // 
            this.tc_Bode_Z.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tc_Bode_Z.Location = new System.Drawing.Point(5, 19);
            this.tc_Bode_Z.Margin = new System.Windows.Forms.Padding(0);
            this.tc_Bode_Z.Name = "tc_Bode_Z";
            this.tc_Bode_Z.SelectedIndex = 0;
            this.tc_Bode_Z.Size = new System.Drawing.Size(400, 171);
            this.tc_Bode_Z.TabIndex = 35;
            // 
            // grb_ACIA_Graph_Bode_Ph
            // 
            this.grb_ACIA_Graph_Bode_Ph.Controls.Add(this.tc_Bode_Phase);
            this.grb_ACIA_Graph_Bode_Ph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_ACIA_Graph_Bode_Ph.Location = new System.Drawing.Point(5, 600);
            this.grb_ACIA_Graph_Bode_Ph.Margin = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Graph_Bode_Ph.Name = "grb_ACIA_Graph_Bode_Ph";
            this.grb_ACIA_Graph_Bode_Ph.Padding = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Graph_Bode_Ph.Size = new System.Drawing.Size(410, 195);
            this.grb_ACIA_Graph_Bode_Ph.TabIndex = 38;
            this.grb_ACIA_Graph_Bode_Ph.TabStop = false;
            this.grb_ACIA_Graph_Bode_Ph.Text = "Bode(Z_phase) Graph";
            // 
            // tc_Bode_Phase
            // 
            this.tc_Bode_Phase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tc_Bode_Phase.Location = new System.Drawing.Point(5, 19);
            this.tc_Bode_Phase.Margin = new System.Windows.Forms.Padding(0);
            this.tc_Bode_Phase.Name = "tc_Bode_Phase";
            this.tc_Bode_Phase.SelectedIndex = 0;
            this.tc_Bode_Phase.Size = new System.Drawing.Size(400, 171);
            this.tc_Bode_Phase.TabIndex = 35;
            // 
            // tlp_Data_Base
            // 
            this.tlp_Data_Base.ColumnCount = 1;
            this.tlp_Data_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_Data_Base.Controls.Add(this.grb_ACIA_Data, 0, 1);
            this.tlp_Data_Base.Controls.Add(this.grb_ACIA_Meas_Info, 0, 0);
            this.tlp_Data_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_Data_Base.Location = new System.Drawing.Point(0, 0);
            this.tlp_Data_Base.Name = "tlp_Data_Base";
            this.tlp_Data_Base.RowCount = 2;
            this.tlp_Data_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlp_Data_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlp_Data_Base.Size = new System.Drawing.Size(880, 800);
            this.tlp_Data_Base.TabIndex = 41;
            // 
            // grb_ACIA_Data
            // 
            this.grb_ACIA_Data.Controls.Add(this.tc_RawData);
            this.grb_ACIA_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_ACIA_Data.Location = new System.Drawing.Point(5, 245);
            this.grb_ACIA_Data.Margin = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Data.Name = "grb_ACIA_Data";
            this.grb_ACIA_Data.Padding = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Data.Size = new System.Drawing.Size(870, 550);
            this.grb_ACIA_Data.TabIndex = 41;
            this.grb_ACIA_Data.TabStop = false;
            this.grb_ACIA_Data.Text = "ACIA Data";
            // 
            // tc_RawData
            // 
            this.tc_RawData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tc_RawData.Location = new System.Drawing.Point(5, 19);
            this.tc_RawData.Name = "tc_RawData";
            this.tc_RawData.SelectedIndex = 0;
            this.tc_RawData.Size = new System.Drawing.Size(860, 526);
            this.tc_RawData.TabIndex = 34;
            // 
            // grb_ACIA_Meas_Info
            // 
            this.grb_ACIA_Meas_Info.Controls.Add(this.tc_Meas_Info);
            this.grb_ACIA_Meas_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_ACIA_Meas_Info.Location = new System.Drawing.Point(5, 5);
            this.grb_ACIA_Meas_Info.Margin = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Meas_Info.Name = "grb_ACIA_Meas_Info";
            this.grb_ACIA_Meas_Info.Padding = new System.Windows.Forms.Padding(5);
            this.grb_ACIA_Meas_Info.Size = new System.Drawing.Size(870, 230);
            this.grb_ACIA_Meas_Info.TabIndex = 36;
            this.grb_ACIA_Meas_Info.TabStop = false;
            this.grb_ACIA_Meas_Info.Text = "Measurement Infomation";
            // 
            // tc_Meas_Info
            // 
            this.tc_Meas_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tc_Meas_Info.Location = new System.Drawing.Point(5, 19);
            this.tc_Meas_Info.Margin = new System.Windows.Forms.Padding(0);
            this.tc_Meas_Info.Name = "tc_Meas_Info";
            this.tc_Meas_Info.SelectedIndex = 0;
            this.tc_Meas_Info.Size = new System.Drawing.Size(860, 206);
            this.tc_Meas_Info.TabIndex = 35;
            // 
            // ucACIA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tlp_Data_Base);
            this.Controls.Add(this.tlp_Graph_Base);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ucACIA";
            this.Size = new System.Drawing.Size(1300, 800);
            this.Load += new System.EventHandler(this.ucACIA_Load);
            this.grb_ACIA_Graph_Nyquist.ResumeLayout(false);
            this.tlp_Graph_Base.ResumeLayout(false);
            this.grb_ACIA_Graph_Bode_Z.ResumeLayout(false);
            this.grb_ACIA_Graph_Bode_Ph.ResumeLayout(false);
            this.tlp_Data_Base.ResumeLayout(false);
            this.grb_ACIA_Data.ResumeLayout(false);
            this.grb_ACIA_Meas_Info.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grb_ACIA_Graph_Nyquist;
        private System.Windows.Forms.TabControl tc_Nyquist;
        private System.Windows.Forms.TableLayoutPanel tlp_Graph_Base;
        private System.Windows.Forms.GroupBox grb_ACIA_Graph_Bode_Z;
        private System.Windows.Forms.TabControl tc_Bode_Z;
        private System.Windows.Forms.GroupBox grb_ACIA_Graph_Bode_Ph;
        private System.Windows.Forms.TabControl tc_Bode_Phase;
        private System.Windows.Forms.TableLayoutPanel tlp_Data_Base;
        private System.Windows.Forms.GroupBox grb_ACIA_Data;
        private System.Windows.Forms.TabControl tc_RawData;
        private System.Windows.Forms.GroupBox grb_ACIA_Meas_Info;
        private System.Windows.Forms.TabControl tc_Meas_Info;
    }
}
