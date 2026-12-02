namespace Tietovisa
{
    partial class Quiz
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
            labelQuestion = new Label();
            labelPoints = new Label();
            labelTimeLeft = new Label();
            SuspendLayout();
            // 
            // labelQuestion
            // 
            labelQuestion.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelQuestion.Location = new Point(37, 90);
            labelQuestion.Margin = new Padding(2, 0, 2, 0);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(788, 98);
            labelQuestion.TabIndex = 1;
            labelQuestion.Text = "ACEHOLDERTEXT PLACEHOLDERTEXT PLACEHOLDERTEXT PLACEHOLDERTEXT PLACEHOLDERTEXT PLACEHOLDERTEXT PLACEHOLDERTEXT PLACEHOLDERTEXT ";
            // 
            // labelPoints
            // 
            labelPoints.AutoSize = true;
            labelPoints.Location = new Point(707, 37);
            labelPoints.Name = "labelPoints";
            labelPoints.Size = new Size(51, 20);
            labelPoints.TabIndex = 2;
            labelPoints.Text = "Points:";
            // 
            // labelTimeLeft
            // 
            labelTimeLeft.AutoSize = true;
            labelTimeLeft.Location = new Point(55, 37);
            labelTimeLeft.Name = "labelTimeLeft";
            labelTimeLeft.Size = new Size(71, 20);
            labelTimeLeft.TabIndex = 2;
            labelTimeLeft.Text = "Time left:";
            // 
            // Quiz
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(869, 520);
            Controls.Add(labelTimeLeft);
            Controls.Add(labelPoints);
            Controls.Add(labelQuestion);
            Margin = new Padding(2);
            Name = "Quiz";
            Text = "QuizBoolean";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelQuestion;
        private Label labelPoints;
        private System.Windows.Forms.Timer timerQuiz;
        private System.Windows.Forms.Timer timer1;
        private Label labelTimeLeft;
    }
}