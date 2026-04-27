namespace WindowsSignIn
{
    partial class StopWatchGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StopWatchGame));
            MainPanel = new Panel();
            Return = new Button();
            Display = new Label();
            MainPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.Controls.Add(Return);
            MainPanel.Controls.Add(Display);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(800, 450);
            MainPanel.TabIndex = 0;
            MainPanel.Tag = "MainPanel";
            // 
            // Return
            // 
            Return.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Return.Location = new Point(698, 393);
            Return.Name = "Return";
            Return.Size = new Size(90, 45);
            Return.TabIndex = 1;
            Return.Tag = "Return";
            Return.Text = "돌아가기";
            Return.UseVisualStyleBackColor = true;
            // 
            // Display
            // 
            Display.Font = new Font("Yu Gothic UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Display.Location = new Point(12, 152);
            Display.Name = "Display";
            Display.Size = new Size(776, 114);
            Display.TabIndex = 0;
            Display.Tag = "Display";
            Display.TextAlign = ContentAlignment.MiddleCenter;
            Display.Click += label1_Click;
            // 
            // StopWatchGame
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(MainPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "StopWatchGame";
            Text = "StopWatchGame";
            MainPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel MainPanel;
        private Label Display;
        private Button Return;
    }
}