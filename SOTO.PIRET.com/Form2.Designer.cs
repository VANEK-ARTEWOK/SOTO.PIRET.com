namespace SOTO.PIRET.com
{
    partial class Film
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
            this.Filmlabel = new System.Windows.Forms.Label();
            this.FilmPictureBox = new System.Windows.Forms.PictureBox();
            this.cotegory = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.FilmPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // Filmlabel
            // 
            this.Filmlabel.AutoSize = true;
            this.Filmlabel.Location = new System.Drawing.Point(29, 367);
            this.Filmlabel.Name = "Filmlabel";
            this.Filmlabel.Size = new System.Drawing.Size(44, 16);
            this.Filmlabel.TabIndex = 0;
            this.Filmlabel.Text = "label1";
            this.Filmlabel.Click += new System.EventHandler(this.FILMlabel_Click);
            // 
            // FilmPictureBox
            // 
            this.FilmPictureBox.Location = new System.Drawing.Point(21, 28);
            this.FilmPictureBox.Name = "FilmPictureBox";
            this.FilmPictureBox.Size = new System.Drawing.Size(263, 298);
            this.FilmPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.FilmPictureBox.TabIndex = 1;
            this.FilmPictureBox.TabStop = false;
            // 
            // cotegory
            // 
            this.cotegory.AutoSize = true;
            this.cotegory.Location = new System.Drawing.Point(29, 411);
            this.cotegory.Name = "cotegory";
            this.cotegory.Size = new System.Drawing.Size(44, 16);
            this.cotegory.TabIndex = 2;
            this.cotegory.Text = "label1";
            // 
            // Film
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(1092, 648);
            this.Controls.Add(this.cotegory);
            this.Controls.Add(this.FilmPictureBox);
            this.Controls.Add(this.Filmlabel);
            this.Name = "Film";
            this.Text = "FILM";
            ((System.ComponentModel.ISupportInitialize)(this.FilmPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Filmlabel;
        private System.Windows.Forms.PictureBox FilmPictureBox;
        private System.Windows.Forms.Label cotegory;
    }
}