
namespace ABT_Analyzer
{
    partial class ucBase_Result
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
            this.tc_CH_Base = new System.Windows.Forms.TabControl();
            this.SuspendLayout();
            // 
            // tc_CH_Base
            // 
            this.tc_CH_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tc_CH_Base.ItemSize = new System.Drawing.Size(60, 25);
            this.tc_CH_Base.Location = new System.Drawing.Point(0, 0);
            this.tc_CH_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tc_CH_Base.Multiline = true;
            this.tc_CH_Base.Name = "tc_CH_Base";
            this.tc_CH_Base.SelectedIndex = 0;
            this.tc_CH_Base.Size = new System.Drawing.Size(900, 900);
            this.tc_CH_Base.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tc_CH_Base.TabIndex = 2;
            // 
            // ucBase_Result
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tc_CH_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ucBase_Result";
            this.Size = new System.Drawing.Size(900, 900);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tc_CH_Base;
    }
}
