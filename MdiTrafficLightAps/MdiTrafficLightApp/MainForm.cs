using System;
using System.Windows.Forms;

namespace MdiTrafficLightApp
{
    public partial class MainForm : Form
    {
        private LogForm logForm = null;

        public MainForm()
        {
            InitializeComponent();
        }
        private void tsmiExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void tsmiCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
        private void tsmiTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
        private void tsmiOpenTraffic_Click(object sender, EventArgs e)
        {
            TrafficLightForm trafficForm = new TrafficLightForm();
            trafficForm.MdiParent = this;
            trafficForm.Show();
        }
        private void tsmiOpenLog_Click(object sender, EventArgs e)
        {
            if (logForm == null || logForm.IsDisposed)
            {
                logForm = new LogForm();
                logForm.MdiParent = this;
                logForm.Show();
            }
            else
            {
                logForm.BringToFront();
            }
        }
        private void tsmiOpenControl_Click(object sender, EventArgs e)
        {
            ControlForm controlForm = new ControlForm();
            controlForm.Owner = this;
            controlForm.Show();
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }
    }
}