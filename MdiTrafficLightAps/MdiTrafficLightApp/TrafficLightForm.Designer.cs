namespace MdiTrafficLightApp
{
    partial class TrafficLightForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlLights = new System.Windows.Forms.Panel();
            this.RedLight = new System.Windows.Forms.Panel();
            this.OrangeLight = new System.Windows.Forms.Panel();
            this.GreenLight = new System.Windows.Forms.Panel();
            this.tmrLight = new System.Windows.Forms.Timer(this.components);
            this.cmsTraffic = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiStartTraffic = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiStopTraffic = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiResetLights = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlLights.SuspendLayout();
            this.cmsTraffic.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLights
            // 
            this.pnlLights.BackColor = System.Drawing.Color.DarkGray;
            this.pnlLights.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLights.ContextMenuStrip = this.cmsTraffic;
            this.pnlLights.Controls.Add(this.OrangeLight);
            this.pnlLights.Controls.Add(this.GreenLight);
            this.pnlLights.Controls.Add(this.RedLight);
            this.pnlLights.Location = new System.Drawing.Point(32, 38);
            this.pnlLights.Name = "pnlLights";
            this.pnlLights.Size = new System.Drawing.Size(120, 320);
            this.pnlLights.TabIndex = 0;
            // 
            // RedLight
            // 
            this.RedLight.BackColor = System.Drawing.Color.DarkRed;
            this.RedLight.ContextMenuStrip = this.cmsTraffic;
            this.RedLight.Location = new System.Drawing.Point(20, 20);
            this.RedLight.Name = "RedLight";
            this.RedLight.Size = new System.Drawing.Size(80, 80);
            this.RedLight.TabIndex = 1;
            // 
            // OrangeLight
            // 
            this.OrangeLight.BackColor = System.Drawing.Color.DarkOrange;
            this.OrangeLight.ContextMenuStrip = this.cmsTraffic;
            this.OrangeLight.Location = new System.Drawing.Point(20, 120);
            this.OrangeLight.Name = "OrangeLight";
            this.OrangeLight.Size = new System.Drawing.Size(80, 80);
            this.OrangeLight.TabIndex = 2;
            // 
            // GreenLight
            // 
            this.GreenLight.BackColor = System.Drawing.Color.LightGreen;
            this.GreenLight.ContextMenuStrip = this.cmsTraffic;
            this.GreenLight.Location = new System.Drawing.Point(20, 220);
            this.GreenLight.Name = "GreenLight";
            this.GreenLight.Size = new System.Drawing.Size(80, 80);
            this.GreenLight.TabIndex = 3;
            // 
            // tmrLight
            // 
            this.tmrLight.Interval = 1000;
            this.tmrLight.Tick += new System.EventHandler(this.tmrLight_Tick);
            // 
            // cmsTraffic
            // 
            this.cmsTraffic.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiStartTraffic,
            this.tsmiStopTraffic,
            this.tsmiResetLights});
            this.cmsTraffic.Name = "cmsTraffic";
            this.cmsTraffic.Size = new System.Drawing.Size(138, 70);
            // 
            // tsmiStartTraffic
            // 
            this.tsmiStartTraffic.Name = "tsmiStartTraffic";
            this.tsmiStartTraffic.Size = new System.Drawing.Size(180, 22);
            this.tsmiStartTraffic.Text = "הפעל רמזור";
            this.tsmiStartTraffic.Click += new System.EventHandler(this.tsmiStartTraffic_Click_1);
            // 
            // tsmiStopTraffic
            // 
            this.tsmiStopTraffic.Name = "tsmiStopTraffic";
            this.tsmiStopTraffic.Size = new System.Drawing.Size(180, 22);
            this.tsmiStopTraffic.Text = "עצור רמזור";
            this.tsmiStopTraffic.Click += new System.EventHandler(this.tsmiStopTraffic_Click_1);
            // 
            // tsmiResetLights
            // 
            this.tsmiResetLights.Name = "tsmiResetLights";
            this.tsmiResetLights.Size = new System.Drawing.Size(180, 22);
            this.tsmiResetLights.Text = "איפוס אורות";
            this.tsmiResetLights.Click += new System.EventHandler(this.tsmiResetLights_Click_1);
            // 
            // TrafficLightForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlLights);
            this.Name = "TrafficLightForm";
            this.Text = "TrafficLightForm";
            this.pnlLights.ResumeLayout(false);
            this.cmsTraffic.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLights;
        private System.Windows.Forms.Panel RedLight;
        private System.Windows.Forms.Panel OrangeLight;
        private System.Windows.Forms.Panel GreenLight;
        private System.Windows.Forms.Timer tmrLight;
        private System.Windows.Forms.ContextMenuStrip cmsTraffic;
        private System.Windows.Forms.ToolStripMenuItem tsmiStartTraffic;
        private System.Windows.Forms.ToolStripMenuItem tsmiStopTraffic;
        private System.Windows.Forms.ToolStripMenuItem tsmiResetLights;
    }
}