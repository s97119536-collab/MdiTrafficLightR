using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MdiTrafficLightApp
{
    public partial class TrafficLightForm : Form
    {
        int interval = 1000;
        bool goingToRed = true;

        public TrafficLightForm()
        {
            InitializeComponent();
            MakeCircle(RedLight);
            MakeCircle(OrangeLight);
            MakeCircle(GreenLight);
        }

        private void MakeCircle(Panel p)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, p.Width, p.Height);
            p.Region = new Region(path);
        }

        private void tmrLight_Tick(object sender, EventArgs e)
        {
            if (GreenLight.BackColor == Color.LightGreen)
            {
                GreenLight.BackColor = Color.DarkGreen;
                OrangeLight.BackColor = Color.Orange;
                RedLight.BackColor = Color.DarkRed;
                goingToRed = true;
                interval = 1000;
            }
            else if (OrangeLight.BackColor == Color.Orange)
            {
                if (goingToRed)
                {
                    GreenLight.BackColor = Color.DarkGreen;
                    OrangeLight.BackColor = Color.DarkOrange;
                    RedLight.BackColor = Color.Red;
                    interval = 2000;
                }
                else
                {
                    GreenLight.BackColor = Color.LightGreen;
                    OrangeLight.BackColor = Color.DarkOrange;
                    RedLight.BackColor = Color.DarkRed;
                    interval = 2000;
                }
            }
            else if (RedLight.BackColor == Color.Red)
            {
                GreenLight.BackColor = Color.DarkGreen;
                OrangeLight.BackColor = Color.Orange;
                RedLight.BackColor = Color.DarkRed;
                goingToRed = false;
                interval = 1000;
            }

            tmrLight.Interval = interval;
        }

        private void ResetLights()
        {
            GreenLight.BackColor = Color.LightGreen;
            OrangeLight.BackColor = Color.DarkOrange;
            RedLight.BackColor = Color.DarkRed;
            goingToRed = true;
            interval = 1000;
            tmrLight.Interval = interval;
        }

        private void tsmiStartTraffic_Click_1(object sender, EventArgs e)
        {
            tmrLight.Start();
        }

        private void tsmiStopTraffic_Click_1(object sender, EventArgs e)
        {
            tmrLight.Stop();
        }

        private void tsmiResetLights_Click_1(object sender, EventArgs e)
        {
            tmrLight.Stop();
            ResetLights();
        }
    }
}