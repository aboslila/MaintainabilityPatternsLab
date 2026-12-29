namespace AfterApp.UI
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblPromptCaption = new Label();
            txtPrompt = new TextBox();
            btnGenerate = new Button();
            btnClear = new Button();
            lblStatusCaption = new Label();
            lblStatus = new Label();
            lblOutputCaption = new Label();
            txtOutput = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 49, 83);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "AI Service Pipeline Demo";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(26, 54);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(460, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Topic 44: Decorator, Chain, Strategy, Adapter, Factory & Facade Patterns";
            // 
            // lblPromptCaption
            // 
            lblPromptCaption.AutoSize = true;
            lblPromptCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPromptCaption.Location = new Point(26, 88);
            lblPromptCaption.Name = "lblPromptCaption";
            lblPromptCaption.Size = new Size(195, 19);
            lblPromptCaption.TabIndex = 2;
            lblPromptCaption.Text = "Prompt (max 100 chars):";
            // 
            // txtPrompt
            // 
            txtPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPrompt.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtPrompt.Location = new Point(26, 112);
            txtPrompt.Multiline = true;
            txtPrompt.Name = "txtPrompt";
            txtPrompt.PlaceholderText = "Enter a prompt, e.g. Explain the Decorator pattern in one sentence";
            txtPrompt.ScrollBars = ScrollBars.Vertical;
            txtPrompt.Size = new Size(648, 84);
            txtPrompt.TabIndex = 3;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(24, 90, 189);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(26, 210);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(200, 38);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generate AI Response";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(230, 234, 240);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 210);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnClear.ForeColor = Color.FromArgb(40, 48, 60);
            btnClear.Location = new Point(240, 210);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 38);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatusCaption.Location = new Point(26, 264);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(52, 17);
            lblStatusCaption.TabIndex = 6;
            lblStatusCaption.Text = "Status:";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.Location = new Point(84, 264);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(590, 22);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "";
            // 
            // lblOutputCaption
            // 
            lblOutputCaption.AutoSize = true;
            lblOutputCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOutputCaption.Location = new Point(26, 296);
            lblOutputCaption.Name = "lblOutputCaption";
            lblOutputCaption.Size = new Size(92, 19);
            lblOutputCaption.TabIndex = 8;
            lblOutputCaption.Text = "AI Output:";
            // 
            // txtOutput
            // 
            txtOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOutput.BackColor = Color.White;
            txtOutput.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtOutput.Location = new Point(26, 320);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(648, 174);
            txtOutput.TabIndex = 9;
            // 
            // Form1
            // 
            AcceptButton = btnGenerate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(700, 520);
            Controls.Add(txtOutput);
            Controls.Add(lblOutputCaption);
            Controls.Add(lblStatus);
            Controls.Add(lblStatusCaption);
            Controls.Add(btnClear);
            Controls.Add(btnGenerate);
            Controls.Add(txtPrompt);
            Controls.Add(lblPromptCaption);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            MinimumSize = new Size(560, 440);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MaintainabilityPatternsLab - AfterApp AI Demo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblPromptCaption;
        private TextBox txtPrompt;
        private Button btnGenerate;
        private Button btnClear;
        private Label lblStatusCaption;
        private Label lblStatus;
        private Label lblOutputCaption;
        private TextBox txtOutput;
    }
}
