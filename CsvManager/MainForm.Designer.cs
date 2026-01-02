namespace CsvManager
{
    partial class MainForm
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
            novoCsvToolStripMenuItem = new ToolStripMenuItem();
            importarCsvToolStripMenuItem = new ToolStripMenuItem();
            btnSaveChanges = new ToolStripMenuItem();
            btnSaveNew = new ToolStripMenuItem();
            panel = new Panel();
            statusStrip1 = new StatusStrip();
            txtFooter = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ButtonFace;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { novoCsvToolStripMenuItem, importarCsvToolStripMenuItem, btnSaveChanges, btnSaveNew });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 48);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // novoCsvToolStripMenuItem
            // 
            novoCsvToolStripMenuItem.Image = Properties.Resources.add_circle_FILL0_wght200_GRAD0_opsz40__1_;
            novoCsvToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            novoCsvToolStripMenuItem.Name = "novoCsvToolStripMenuItem";
            novoCsvToolStripMenuItem.Size = new Size(125, 44);
            novoCsvToolStripMenuItem.Text = "Novo Csv";
            novoCsvToolStripMenuItem.Click += NewCsvMenuItem_Click;
            // 
            // importarCsvToolStripMenuItem
            // 
            importarCsvToolStripMenuItem.Image = Properties.Resources.arrow_downward_alt_40dp_000000_FILL0_wght200_GRAD0_opsz40;
            importarCsvToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            importarCsvToolStripMenuItem.Name = "importarCsvToolStripMenuItem";
            importarCsvToolStripMenuItem.Size = new Size(147, 44);
            importarCsvToolStripMenuItem.Text = "Importar Csv";
            importarCsvToolStripMenuItem.Click += ImportCsvMenuItem_Click;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Image = Properties.Resources.save_40dp_000000_FILL0_wght200_GRAD0_opsz40;
            btnSaveChanges.ImageScaling = ToolStripItemImageScaling.None;
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(177, 44);
            btnSaveChanges.Text = "Salvar Alterações";
            btnSaveChanges.Click += BtnSaveChanges_Click;
            // 
            // btnSaveNew
            // 
            btnSaveNew.Image = Properties.Resources.save_40dp_000000_FILL0_wght200_GRAD0_opsz40;
            btnSaveNew.ImageScaling = ToolStripItemImageScaling.None;
            btnSaveNew.Name = "btnSaveNew";
            btnSaveNew.Size = new Size(103, 44);
            btnSaveNew.Text = "Salvar";
            btnSaveNew.Click += BtnSaveNew_Click;
            // 
            // panel
            // 
            panel.Dock = DockStyle.Fill;
            panel.Location = new Point(0, 48);
            panel.Name = "panel";
            panel.Size = new Size(800, 402);
            panel.TabIndex = 1;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { txtFooter });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // txtFooter
            // 
            txtFooter.Name = "txtFooter";
            txtFooter.Size = new Size(0, 16);
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(panel);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            ShowIcon = false;
            Text = "Gerenciador Csv";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem btnSaveChanges;
        private ToolStripMenuItem importarCsvToolStripMenuItem;
        private Panel panel;
        private ToolStripMenuItem novoCsvToolStripMenuItem;
        private ToolStripMenuItem btnSaveNew;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel txtFooter;
    }
}
