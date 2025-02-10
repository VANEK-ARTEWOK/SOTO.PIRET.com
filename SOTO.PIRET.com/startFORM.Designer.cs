namespace SOTO.PIRET.com
{
    partial class startFORMnotreg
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
            this.Vxod = new System.Windows.Forms.Button();
            this.REGISTR = new System.Windows.Forms.Button();
            this.NAME = new System.Windows.Forms.Label();
            this.NametextBox = new System.Windows.Forms.TextBox();
            this.NAMEfilm = new System.Windows.Forms.Label();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.Kotigor = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Vxod
            // 
            this.Vxod.Location = new System.Drawing.Point(929, 13);
            this.Vxod.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Vxod.Name = "Vxod";
            this.Vxod.Size = new System.Drawing.Size(248, 33);
            this.Vxod.TabIndex = 0;
            this.Vxod.Text = "Я УЖЕ ЭНТАЙМЕР ";
            this.Vxod.UseVisualStyleBackColor = true;
            this.Vxod.Click += new System.EventHandler(this.Vxod_Click);
            // 
            // REGISTR
            // 
            this.REGISTR.Location = new System.Drawing.Point(10, 14);
            this.REGISTR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.REGISTR.Name = "REGISTR";
            this.REGISTR.Size = new System.Drawing.Size(269, 32);
            this.REGISTR.TabIndex = 1;
            this.REGISTR.Text = "Я НОВЕНЬКИЙ ";
            this.REGISTR.UseVisualStyleBackColor = true;
            this.REGISTR.Click += new System.EventHandler(this.REGISTR_Click);
            // 
            // NAME
            // 
            this.NAME.AutoSize = true;
            this.NAME.Location = new System.Drawing.Point(1201, 22);
            this.NAME.Name = "NAME";
            this.NAME.Size = new System.Drawing.Size(44, 16);
            this.NAME.TabIndex = 2;
            this.NAME.Text = "label1";
            // 
            // NametextBox
            // 
            this.NametextBox.Location = new System.Drawing.Point(102, 2);
            this.NametextBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.NametextBox.Multiline = true;
            this.NametextBox.Name = "NametextBox";
            this.NametextBox.Size = new System.Drawing.Size(613, 32);
            this.NametextBox.TabIndex = 3;
            // 
            // NAMEfilm
            // 
            this.NAMEfilm.AutoSize = true;
            this.NAMEfilm.Location = new System.Drawing.Point(3, 10);
            this.NAMEfilm.Name = "NAMEfilm";
            this.NAMEfilm.Size = new System.Drawing.Size(84, 16);
            this.NAMEfilm.TabIndex = 4;
            this.NAMEfilm.Text = "НАЗВАНИЕ";
            // 
            // CategoryComboBox
            // 
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Location = new System.Drawing.Point(102, 40);
            this.CategoryComboBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.Size = new System.Drawing.Size(545, 24);
            this.CategoryComboBox.TabIndex = 5;
            this.CategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.CategoryComboBox_SelectedIndexChanged);
            // 
            // Kotigor
            // 
            this.Kotigor.AutoSize = true;
            this.Kotigor.Location = new System.Drawing.Point(3, 40);
            this.Kotigor.Name = "Kotigor";
            this.Kotigor.Size = new System.Drawing.Size(89, 16);
            this.Kotigor.TabIndex = 6;
            this.Kotigor.Text = "КАТИГОРИЯ";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(771, 2);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(147, 30);
            this.button1.TabIndex = 7;
            this.button1.Text = "НАЙТИ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.Resize += new System.EventHandler(this.button1_Resize);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Lime;
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.NAMEfilm);
            this.panel1.Controls.Add(this.NametextBox);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.Kotigor);
            this.panel1.Controls.Add(this.CategoryComboBox);
            this.panel1.Location = new System.Drawing.Point(2, 67);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1275, 84);
            this.panel1.TabIndex = 17;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1139, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(136, 32);
            this.button2.TabIndex = 8;
            this.button2.Text = "Скрыть ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.MainPanel.ForeColor = System.Drawing.Color.Red;
            this.MainPanel.Location = new System.Drawing.Point(2, 157);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1275, 468);
            this.MainPanel.TabIndex = 18;
            this.MainPanel.TabStop = true;
            this.MainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.MainPanel_Paint);
            this.MainPanel.Resize += new System.EventHandler(this.MainPanel_Resize);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.NAME);
            this.panel2.Controls.Add(this.Vxod);
            this.panel2.Controls.Add(this.REGISTR);
            this.panel2.Location = new System.Drawing.Point(2, -3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1282, 60);
            this.panel2.TabIndex = 19;
            // 
            // startFORMnotreg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(191)))), ((int)(((byte)(194)))));
            this.ClientSize = new System.Drawing.Size(1279, 626);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "startFORMnotreg";
            this.Text = "startFORM";
            this.Load += new System.EventHandler(this.startFORM_Load);
            this.Click += new System.EventHandler(this.picFilm_Click);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Vxod;
        private System.Windows.Forms.Button REGISTR;
        private System.Windows.Forms.Label NAME;
        private System.Windows.Forms.TextBox NametextBox;
        private System.Windows.Forms.Label NAMEfilm;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label Kotigor;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Panel panel2;
    }
}