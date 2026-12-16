namespace Pelitarjoukset
{
    partial class GameForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            pictureBoxGame = new PictureBox();
            pictureBoxStoreLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGame).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxStoreLogo).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(73, 46);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "LABEL1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 112);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 0;
            label2.Text = "LABEL2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(73, 181);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 0;
            label3.Text = "LABEL3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(73, 248);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 0;
            label4.Text = "LABEL4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(73, 314);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 0;
            label5.Text = "LABEL5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(73, 382);
            label6.Name = "label6";
            label6.Size = new Size(58, 20);
            label6.TabIndex = 0;
            label6.Text = "LABEL6";
            // 
            // pictureBoxGame
            // 
            pictureBoxGame.Location = new Point(557, 135);
            pictureBoxGame.Name = "pictureBoxGame";
            pictureBoxGame.Size = new Size(198, 198);
            pictureBoxGame.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxGame.TabIndex = 1;
            pictureBoxGame.TabStop = false;
            // 
            // pictureBoxStoreLogo
            // 
            pictureBoxStoreLogo.Location = new Point(319, 112);
            pictureBoxStoreLogo.Name = "pictureBoxStoreLogo";
            pictureBoxStoreLogo.Size = new Size(100, 100);
            pictureBoxStoreLogo.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxStoreLogo.TabIndex = 2;
            pictureBoxStoreLogo.TabStop = false;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBoxStoreLogo);
            Controls.Add(pictureBoxGame);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GameForm";
            Text = "GameForm";
            ((System.ComponentModel.ISupportInitialize)pictureBoxGame).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxStoreLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private PictureBox pictureBoxGame;
        private PictureBox pictureBoxStoreLogo;
    }
}