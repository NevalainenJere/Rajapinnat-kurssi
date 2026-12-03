namespace Pelitarjoukset
{
    partial class MainMenu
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
            textBoxSearch = new TextBox();
            flowLayoutPanelResults = new FlowLayoutPanel();
            buttonSearch = new Button();
            SuspendLayout();
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(64, 62);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(623, 31);
            textBoxSearch.TabIndex = 0;
            // 
            // flowLayoutPanelResults
            // 
            flowLayoutPanelResults.Location = new Point(49, 147);
            flowLayoutPanelResults.Name = "flowLayoutPanelResults";
            flowLayoutPanelResults.Size = new Size(1027, 498);
            flowLayoutPanelResults.TabIndex = 1;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(785, 62);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(112, 34);
            buttonSearch.TabIndex = 2;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 697);
            Controls.Add(buttonSearch);
            Controls.Add(flowLayoutPanelResults);
            Controls.Add(textBoxSearch);
            Name = "MainMenu";
            Text = "Pelitarjousten seuranta";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxSearch;
        private FlowLayoutPanel flowLayoutPanelResults;
        private Button buttonSearch;
    }
}
