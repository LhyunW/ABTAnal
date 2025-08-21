using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABT_Analyzer
{
    public partial class frmShift_Set : Form
    {
        public double Get_Shift_X
        {
            get
            {
                return (double)nud_Input_X.Value;
            }
        }

        public double Get_Shift_Y
        {
            get
            {
                return (double)nud_Input_Y.Value;
            }
        }

        public frmShift_Set()
        {
            InitializeComponent();
        }

        private void Shift_ValueChanged(object sender, EventArgs e)
        {
            if (chb_Simultaneous.Checked)
            {
                if (nud_Input_X.Value != nud_Input_Y.Value)
                {
                    NumericUpDown n_Ctrl_Num = (NumericUpDown)sender;

                    switch (n_Ctrl_Num.Tag)
                    {
                        case "X":
                            nud_Input_Y.Value = nud_Input_X.Value;
                            break;
                        case "Y":
                            nud_Input_X.Value = nud_Input_Y.Value;
                            break;
                    }
                }
            }
        }
    }
}
