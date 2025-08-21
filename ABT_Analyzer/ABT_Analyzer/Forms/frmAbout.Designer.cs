
namespace ABT_Analyzer
{
    partial class frmAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAbout));
            this.tlp_About_Base = new System.Windows.Forms.TableLayoutPanel();
            this.pic_Icon = new System.Windows.Forms.PictureBox();
            this.grb_About_Info = new System.Windows.Forms.GroupBox();
            this.tlp_About_Info = new System.Windows.Forms.TableLayoutPanel();
            this.lb_V_Contact = new System.Windows.Forms.Label();
            this.lb_V_App_Name = new System.Windows.Forms.Label();
            this.lb_T_Contact = new System.Windows.Forms.Label();
            this.lb_V_Version = new System.Windows.Forms.Label();
            this.lb_V_Copyright = new System.Windows.Forms.Label();
            this.lb_V_Description = new System.Windows.Forms.Label();
            this.lb_T_Description = new System.Windows.Forms.Label();
            this.lb_T_Copyright = new System.Windows.Forms.Label();
            this.lb_T_Version = new System.Windows.Forms.Label();
            this.lb_T_App_Name = new System.Windows.Forms.Label();
            this.lb_T_Company_Name = new System.Windows.Forms.Label();
            this.Pic_Company = new System.Windows.Forms.PictureBox();
            this.tlp_About_Base.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Icon)).BeginInit();
            this.grb_About_Info.SuspendLayout();
            this.tlp_About_Info.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Company)).BeginInit();
            this.SuspendLayout();
            // 
            // tlp_About_Base
            // 
            this.tlp_About_Base.ColumnCount = 2;
            this.tlp_About_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlp_About_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_About_Base.Controls.Add(this.pic_Icon, 0, 0);
            this.tlp_About_Base.Controls.Add(this.grb_About_Info, 1, 0);
            this.tlp_About_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_About_Base.Location = new System.Drawing.Point(5, 5);
            this.tlp_About_Base.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_About_Base.Name = "tlp_About_Base";
            this.tlp_About_Base.RowCount = 1;
            this.tlp_About_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_About_Base.Size = new System.Drawing.Size(674, 301);
            this.tlp_About_Base.TabIndex = 0;
            // 
            // pic_Icon
            // 
            this.pic_Icon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pic_Icon.Image = global::ABT_Analyzer.Properties.Resources.MBT_Icon1;
            this.pic_Icon.InitialImage = global::ABT_Analyzer.Properties.Resources.MBT_Icon1;
            this.pic_Icon.Location = new System.Drawing.Point(5, 5);
            this.pic_Icon.Margin = new System.Windows.Forms.Padding(5);
            this.pic_Icon.Name = "pic_Icon";
            this.pic_Icon.Size = new System.Drawing.Size(190, 291);
            this.pic_Icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_Icon.TabIndex = 0;
            this.pic_Icon.TabStop = false;
            // 
            // grb_About_Info
            // 
            this.grb_About_Info.Controls.Add(this.tlp_About_Info);
            this.grb_About_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grb_About_Info.Location = new System.Drawing.Point(205, 5);
            this.grb_About_Info.Margin = new System.Windows.Forms.Padding(5);
            this.grb_About_Info.Name = "grb_About_Info";
            this.grb_About_Info.Padding = new System.Windows.Forms.Padding(5);
            this.grb_About_Info.Size = new System.Drawing.Size(464, 291);
            this.grb_About_Info.TabIndex = 1;
            this.grb_About_Info.TabStop = false;
            this.grb_About_Info.Text = "Information";
            // 
            // tlp_About_Info
            // 
            this.tlp_About_Info.ColumnCount = 2;
            this.tlp_About_Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlp_About_Info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_About_Info.Controls.Add(this.lb_V_Contact, 1, 5);
            this.tlp_About_Info.Controls.Add(this.lb_V_App_Name, 1, 0);
            this.tlp_About_Info.Controls.Add(this.lb_T_Contact, 0, 5);
            this.tlp_About_Info.Controls.Add(this.lb_V_Version, 1, 1);
            this.tlp_About_Info.Controls.Add(this.lb_V_Copyright, 1, 3);
            this.tlp_About_Info.Controls.Add(this.lb_V_Description, 1, 4);
            this.tlp_About_Info.Controls.Add(this.lb_T_Description, 0, 4);
            this.tlp_About_Info.Controls.Add(this.lb_T_Copyright, 0, 3);
            this.tlp_About_Info.Controls.Add(this.lb_T_Version, 0, 1);
            this.tlp_About_Info.Controls.Add(this.lb_T_App_Name, 0, 0);
            this.tlp_About_Info.Controls.Add(this.lb_T_Company_Name, 0, 2);
            this.tlp_About_Info.Controls.Add(this.Pic_Company, 1, 2);
            this.tlp_About_Info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_About_Info.Location = new System.Drawing.Point(5, 20);
            this.tlp_About_Info.Margin = new System.Windows.Forms.Padding(0);
            this.tlp_About_Info.Name = "tlp_About_Info";
            this.tlp_About_Info.RowCount = 6;
            this.tlp_About_Info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlp_About_Info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlp_About_Info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlp_About_Info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlp_About_Info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlp_About_Info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlp_About_Info.Size = new System.Drawing.Size(454, 266);
            this.tlp_About_Info.TabIndex = 1;
            // 
            // lb_V_Contact
            // 
            this.lb_V_Contact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Contact.Location = new System.Drawing.Point(165, 188);
            this.lb_V_Contact.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_Contact.Name = "lb_V_Contact";
            this.lb_V_Contact.Size = new System.Drawing.Size(284, 73);
            this.lb_V_Contact.TabIndex = 10;
            this.lb_V_Contact.Text = "TEL : (+82) 042-719-8893\r\nFax : (+82) 042-719-8895\r\nE-Mail : info@g-mintech.co.kr" +
    "\r\nhttp://www.g-mintech.co.kr";
            this.lb_V_Contact.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_V_App_Name
            // 
            this.lb_V_App_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_App_Name.Location = new System.Drawing.Point(165, 5);
            this.lb_V_App_Name.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_App_Name.Name = "lb_V_App_Name";
            this.lb_V_App_Name.Size = new System.Drawing.Size(284, 24);
            this.lb_V_App_Name.TabIndex = 4;
            this.lb_V_App_Name.Text = "ABT v2 Analyzer";
            this.lb_V_App_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Contact
            // 
            this.lb_T_Contact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Contact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Contact.Location = new System.Drawing.Point(5, 188);
            this.lb_T_Contact.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Contact.Name = "lb_T_Contact";
            this.lb_T_Contact.Size = new System.Drawing.Size(150, 73);
            this.lb_T_Contact.TabIndex = 9;
            this.lb_T_Contact.Text = "Contact us.";
            this.lb_T_Contact.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_V_Version
            // 
            this.lb_V_Version.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Version.Location = new System.Drawing.Point(165, 39);
            this.lb_V_Version.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_Version.Name = "lb_V_Version";
            this.lb_V_Version.Size = new System.Drawing.Size(284, 24);
            this.lb_V_Version.TabIndex = 6;
            this.lb_V_Version.Text = "1.0.0.0";
            this.lb_V_Version.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_V_Copyright
            // 
            this.lb_V_Copyright.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Copyright.Location = new System.Drawing.Point(165, 120);
            this.lb_V_Copyright.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_Copyright.Name = "lb_V_Copyright";
            this.lb_V_Copyright.Size = new System.Drawing.Size(284, 24);
            this.lb_V_Copyright.TabIndex = 7;
            this.lb_V_Copyright.Text = "ⓒ Mintech.Ltd 2022";
            this.lb_V_Copyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_V_Description
            // 
            this.lb_V_Description.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_V_Description.Location = new System.Drawing.Point(165, 154);
            this.lb_V_Description.Margin = new System.Windows.Forms.Padding(5);
            this.lb_V_Description.Name = "lb_V_Description";
            this.lb_V_Description.Size = new System.Drawing.Size(284, 24);
            this.lb_V_Description.TabIndex = 8;
            this.lb_V_Description.Text = "Analyzer is Analyze all data generated by ABT v2.";
            this.lb_V_Description.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Description
            // 
            this.lb_T_Description.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Description.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Description.Location = new System.Drawing.Point(5, 154);
            this.lb_T_Description.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Description.Name = "lb_T_Description";
            this.lb_T_Description.Size = new System.Drawing.Size(150, 24);
            this.lb_T_Description.TabIndex = 3;
            this.lb_T_Description.Text = "Description";
            this.lb_T_Description.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Copyright
            // 
            this.lb_T_Copyright.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Copyright.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Copyright.Location = new System.Drawing.Point(5, 120);
            this.lb_T_Copyright.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Copyright.Name = "lb_T_Copyright";
            this.lb_T_Copyright.Size = new System.Drawing.Size(150, 24);
            this.lb_T_Copyright.TabIndex = 4;
            this.lb_T_Copyright.Text = "Copyright";
            this.lb_T_Copyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Version
            // 
            this.lb_T_Version.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Version.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Version.Location = new System.Drawing.Point(5, 39);
            this.lb_T_Version.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Version.Name = "lb_T_Version";
            this.lb_T_Version.Size = new System.Drawing.Size(150, 24);
            this.lb_T_Version.TabIndex = 5;
            this.lb_T_Version.Text = "Version";
            this.lb_T_Version.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_App_Name
            // 
            this.lb_T_App_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_App_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_App_Name.Location = new System.Drawing.Point(5, 5);
            this.lb_T_App_Name.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_App_Name.Name = "lb_T_App_Name";
            this.lb_T_App_Name.Size = new System.Drawing.Size(150, 24);
            this.lb_T_App_Name.TabIndex = 1;
            this.lb_T_App_Name.Text = "Application";
            this.lb_T_App_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_T_Company_Name
            // 
            this.lb_T_Company_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_T_Company_Name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_T_Company_Name.Location = new System.Drawing.Point(5, 73);
            this.lb_T_Company_Name.Margin = new System.Windows.Forms.Padding(5);
            this.lb_T_Company_Name.Name = "lb_T_Company_Name";
            this.lb_T_Company_Name.Size = new System.Drawing.Size(150, 37);
            this.lb_T_Company_Name.TabIndex = 2;
            this.lb_T_Company_Name.Text = "Company";
            this.lb_T_Company_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Pic_Company
            // 
            this.Pic_Company.Image = global::ABT_Analyzer.Properties.Resources.Company_Logo;
            this.Pic_Company.Location = new System.Drawing.Point(165, 73);
            this.Pic_Company.Margin = new System.Windows.Forms.Padding(5);
            this.Pic_Company.Name = "Pic_Company";
            this.Pic_Company.Size = new System.Drawing.Size(244, 37);
            this.Pic_Company.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pic_Company.TabIndex = 11;
            this.Pic_Company.TabStop = false;
            // 
            // frmAbout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(684, 311);
            this.Controls.Add(this.tlp_About_Base);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAbout";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "ABTProV2 Analyzer - About";
            this.Deactivate += new System.EventHandler(this.frmAbout_Deactivate);
            this.tlp_About_Base.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_Icon)).EndInit();
            this.grb_About_Info.ResumeLayout(false);
            this.tlp_About_Info.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Company)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlp_About_Base;
        private System.Windows.Forms.PictureBox pic_Icon;
        private System.Windows.Forms.TableLayoutPanel tlp_About_Info;
        private System.Windows.Forms.GroupBox grb_About_Info;
        private System.Windows.Forms.Label lb_T_App_Name;
        private System.Windows.Forms.Label lb_V_Contact;
        private System.Windows.Forms.Label lb_V_App_Name;
        private System.Windows.Forms.Label lb_T_Contact;
        private System.Windows.Forms.Label lb_V_Version;
        private System.Windows.Forms.Label lb_V_Copyright;
        private System.Windows.Forms.Label lb_V_Description;
        private System.Windows.Forms.Label lb_T_Description;
        private System.Windows.Forms.Label lb_T_Copyright;
        private System.Windows.Forms.Label lb_T_Version;
        private System.Windows.Forms.Label lb_T_Company_Name;
        private System.Windows.Forms.PictureBox Pic_Company;
    }
}