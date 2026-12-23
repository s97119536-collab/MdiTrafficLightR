using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MdiTrafficLightApp
{
    public partial class LogForm : Form
    {
        public LogForm()
        {
            InitializeComponent();
        }

        private void tsmiClearLog_Click(object sender, EventArgs e)
        {
            rtxtLog.Clear();
        }
        private void tsmiChangeColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlgColor = new ColorDialog();
            if (dlgColor.ShowDialog() == DialogResult.OK)
            {
                rtxtLog.ForeColor = dlgColor.Color;
            }
        }
    }
}
