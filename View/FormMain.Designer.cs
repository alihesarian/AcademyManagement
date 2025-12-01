namespace View
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            PersonManagerToolStripMenuItem = new ToolStripMenuItem();
            ExitToolStripMenuItem = new ToolStripMenuItem();
            gridEducationClass = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridEducationClass).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { PersonManagerToolStripMenuItem, ExitToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1080, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // PersonManagerToolStripMenuItem
            // 
            PersonManagerToolStripMenuItem.Name = "PersonManagerToolStripMenuItem";
            PersonManagerToolStripMenuItem.Size = new Size(93, 20);
            PersonManagerToolStripMenuItem.Text = "مدیریت کاربران";
            PersonManagerToolStripMenuItem.Click += PersonManagerToolStripMenuItem_Click;
            // 
            // ExitToolStripMenuItem
            // 
            ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
            ExitToolStripMenuItem.Size = new Size(44, 20);
            ExitToolStripMenuItem.Text = "خروج";
            ExitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;
            // 
            // gridEducationClass
            // 
            gridEducationClass.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridEducationClass.Location = new Point(0, 27);
            gridEducationClass.Name = "gridEducationClass";
            gridEducationClass.Size = new Size(1080, 528);
            gridEducationClass.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 557);
            Controls.Add(gridEducationClass);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "مدیریت آموزشگاه";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridEducationClass).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem PersonManagerToolStripMenuItem;
        private ToolStripMenuItem ExitToolStripMenuItem;
        private DataGridView gridEducationClass;
    }
}
