namespace MdiTrafficLightApp
{
    partial class MainForm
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
            this.msMain = new System.Windows.Forms.MenuStrip();
            this.tsmiSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOpenTraffic = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOpenLog = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiExit = new System.Windows.Forms.ToolStripMenuItem();
            this.כליםToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOpenControl = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiWindows = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTileVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.msMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // msMain
            // 
            this.msMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiSystem,
            this.כליםToolStripMenuItem,
            this.tsmiWindows,
            this.tsmiHelp});
            this.msMain.Location = new System.Drawing.Point(0, 0);
            this.msMain.MdiWindowListItem = this.tsmiWindows;
            this.msMain.Name = "msMain";
            this.msMain.Size = new System.Drawing.Size(800, 24);
            this.msMain.TabIndex = 1;
            this.msMain.Text = "menuStrip1";
            // 
            // tsmiSystem
            // 
            this.tsmiSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiOpenTraffic,
            this.tsmiOpenLog,
            this.toolStripMenuItem1,
            this.tsmiExit});
            this.tsmiSystem.Name = "tsmiSystem";
            this.tsmiSystem.Size = new System.Drawing.Size(57, 20);
            this.tsmiSystem.Text = "מערכת";
            // 
            // tsmiOpenTraffic
            // 
            this.tsmiOpenTraffic.Name = "tsmiOpenTraffic";
            this.tsmiOpenTraffic.Size = new System.Drawing.Size(169, 22);
            this.tsmiOpenTraffic.Text = "פתיחת רמזור חדש";
            this.tsmiOpenTraffic.Click += new System.EventHandler(this.tsmiOpenTraffic_Click);
            // 
            // tsmiOpenLog
            // 
            this.tsmiOpenLog.Name = "tsmiOpenLog";
            this.tsmiOpenLog.Size = new System.Drawing.Size(169, 22);
            this.tsmiOpenLog.Text = "יומן אירועים";
            this.tsmiOpenLog.Click += new System.EventHandler(this.tsmiOpenLog_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(166, 6);
            // 
            // tsmiExit
            // 
            this.tsmiExit.Name = "tsmiExit";
            this.tsmiExit.Size = new System.Drawing.Size(169, 22);
            this.tsmiExit.Text = "יציאה";
            this.tsmiExit.Click += new System.EventHandler(this.tsmiExit_Click);
            // 
            // כליםToolStripMenuItem
            // 
            this.כליםToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiOpenControl});
            this.כליםToolStripMenuItem.Name = "כליםToolStripMenuItem";
            this.כליםToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.כליםToolStripMenuItem.Text = "כלים";
            // 
            // tsmiOpenControl
            // 
            this.tsmiOpenControl.Name = "tsmiOpenControl";
            this.tsmiOpenControl.Size = new System.Drawing.Size(142, 22);
            this.tsmiOpenControl.Text = "לוח בקרה צף";
            this.tsmiOpenControl.Click += new System.EventHandler(this.tsmiOpenControl_Click);
            // 
            // tsmiWindows
            // 
            this.tsmiWindows.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiCascade,
            this.tsmiTileVertical});
            this.tsmiWindows.Name = "tsmiWindows";
            this.tsmiWindows.Size = new System.Drawing.Size(54, 20);
            this.tsmiWindows.Text = "חלונות";
            // 
            // tsmiCascade
            // 
            this.tsmiCascade.Name = "tsmiCascade";
            this.tsmiCascade.Size = new System.Drawing.Size(133, 22);
            this.tsmiCascade.Text = "סידור מדורג";
            this.tsmiCascade.Click += new System.EventHandler(this.tsmiCascade_Click);
            // 
            // tsmiTileVertical
            // 
            this.tsmiTileVertical.Name = "tsmiTileVertical";
            this.tsmiTileVertical.Size = new System.Drawing.Size(133, 22);
            this.tsmiTileVertical.Text = "סידור אנכי";
            this.tsmiTileVertical.Click += new System.EventHandler(this.tsmiTileVertical_Click);
            // 
            // tsmiHelp
            // 
            this.tsmiHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiAbout});
            this.tsmiHelp.Name = "tsmiHelp";
            this.tsmiHelp.Size = new System.Drawing.Size(45, 20);
            this.tsmiHelp.Text = "עזרה";
            // 
            // tsmiAbout
            // 
            this.tsmiAbout.Name = "tsmiAbout";
            this.tsmiAbout.Size = new System.Drawing.Size(180, 22);
            this.tsmiAbout.Text = "אודות המערכת";
            this.tsmiAbout.Click += new System.EventHandler(this.tsmiAbout_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.msMain);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.msMain;
            this.Name = "MainForm";
            this.Text = "Form1";
            this.msMain.ResumeLayout(false);
            this.msMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msMain;
        private System.Windows.Forms.ToolStripMenuItem tsmiSystem;
        private System.Windows.Forms.ToolStripMenuItem tsmiOpenTraffic;
        private System.Windows.Forms.ToolStripMenuItem tsmiOpenLog;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem כליםToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiOpenControl;
        private System.Windows.Forms.ToolStripMenuItem tsmiWindows;
        private System.Windows.Forms.ToolStripMenuItem tsmiCascade;
        private System.Windows.Forms.ToolStripMenuItem tsmiTileVertical;
        private System.Windows.Forms.ToolStripMenuItem tsmiHelp;
        private System.Windows.Forms.ToolStripMenuItem tsmiAbout;
        private System.Windows.Forms.ToolStripMenuItem tsmiExit;
    }
}

