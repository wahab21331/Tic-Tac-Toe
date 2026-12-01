namespace Cours14_XO_Game
{
    partial class Form1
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
            this.lTitlePrincipal = new System.Windows.Forms.Label();
            this.bStart = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lTitlePrincipal
            // 
            this.lTitlePrincipal.AutoSize = true;
            this.lTitlePrincipal.BackColor = System.Drawing.Color.Transparent;
            this.lTitlePrincipal.Font = new System.Drawing.Font("Chiller", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTitlePrincipal.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lTitlePrincipal.Location = new System.Drawing.Point(426, 55);
            this.lTitlePrincipal.Name = "lTitlePrincipal";
            this.lTitlePrincipal.Size = new System.Drawing.Size(323, 92);
            this.lTitlePrincipal.TabIndex = 1;
            this.lTitlePrincipal.Text = "X-O GAME";
            // 
            // bStart
            // 
            this.bStart.BackColor = System.Drawing.SystemColors.InfoText;
            this.bStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.bStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bStart.FlatAppearance.BorderSize = 0;
            this.bStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bStart.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bStart.ForeColor = System.Drawing.Color.Brown;
            this.bStart.Location = new System.Drawing.Point(476, 270);
            this.bStart.Name = "bStart";
            this.bStart.Size = new System.Drawing.Size(223, 84);
            this.bStart.TabIndex = 2;
            this.bStart.Text = "START";
            this.bStart.UseVisualStyleBackColor = false;
            this.bStart.Click += new System.EventHandler(this.bStart_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Cours14_XO_Game.Properties.Resources.Gemini_Generated_Image_w948rcw948rcw948;
            this.pictureBox1.Location = new System.Drawing.Point(3, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1113, 530);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1115, 534);
            this.Controls.Add(this.bStart);
            this.Controls.Add(this.lTitlePrincipal);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lTitlePrincipal;
        private System.Windows.Forms.Button bStart;
    }
}

