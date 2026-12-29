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
            pnlHeader = new Panel();
            pnlHeaderAccent = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblBadge = new Label();
            pnlPromptCard = new Panel();
            lblPromptCaption = new Label();
            lblCharCount = new Label();
            pnlPromptInputWrap = new Panel();
            txtPrompt = new TextBox();
            btnGenerate = new Button();
            btnClear = new Button();
            pnlStatusBar = new Panel();
            lblStatus = new Label();
            pnlOutputCard = new Panel();
            pnlOutputAccent = new Panel();
            lblOutputCaption = new Label();
            lblOutputMeta = new Label();
            pnlOutputDivider = new Panel();
            txtOutput = new TextBox();
            pnlHeader.SuspendLayout();
            pnlPromptCard.SuspendLayout();
            pnlPromptInputWrap.SuspendLayout();
            pnlStatusBar.SuspendLayout();
            pnlOutputCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(lblBadge);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlHeaderAccent);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(780, 92);
            pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderAccent
            // 
            pnlHeaderAccent.BackColor = Color.FromArgb(59, 130, 246);
            pnlHeaderAccent.Dock = DockStyle.Bottom;
            pnlHeaderAccent.Location = new Point(0, 88);
            pnlHeaderAccent.Name = "pnlHeaderAccent";
            pnlHeaderAccent.Size = new Size(780, 4);
            pnlHeaderAccent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(28, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(274, 31);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "AI Service Pipeline Demo";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(30, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(462, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Topic 44  ·  Decorator  ·  Chain  ·  Strategy  ·  Adapter  ·  Factory  ·  Facade";
            // 
            // lblBadge
            // 
            lblBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBadge.BackColor = Color.FromArgb(30, 41, 59);
            lblBadge.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblBadge.ForeColor = Color.FromArgb(147, 197, 253);
            lblBadge.Location = new Point(628, 30);
            lblBadge.Name = "lblBadge";
            lblBadge.Size = new Size(124, 28);
            lblBadge.TabIndex = 3;
            lblBadge.Text = "OFFLINE DEMO";
            lblBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPromptCard
            // 
            pnlPromptCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPromptCard.BackColor = Color.White;
            pnlPromptCard.Controls.Add(lblPromptCaption);
            pnlPromptCard.Controls.Add(lblCharCount);
            pnlPromptCard.Controls.Add(pnlPromptInputWrap);
            pnlPromptCard.Controls.Add(btnGenerate);
            pnlPromptCard.Controls.Add(btnClear);
            pnlPromptCard.Location = new Point(28, 114);
            pnlPromptCard.Name = "pnlPromptCard";
            pnlPromptCard.Size = new Size(724, 200);
            pnlPromptCard.TabIndex = 1;
            pnlPromptCard.Paint += CardPanel_Paint;
            // 
            // lblPromptCaption
            // 
            lblPromptCaption.AutoSize = true;
            lblPromptCaption.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPromptCaption.ForeColor = Color.FromArgb(30, 41, 59);
            lblPromptCaption.Location = new Point(20, 16);
            lblPromptCaption.Name = "lblPromptCaption";
            lblPromptCaption.Size = new Size(92, 19);
            lblPromptCaption.TabIndex = 0;
            lblPromptCaption.Text = "Your Prompt";
            // 
            // lblCharCount
            // 
            lblCharCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCharCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblCharCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblCharCount.Location = new Point(604, 18);
            lblCharCount.Name = "lblCharCount";
            lblCharCount.Size = new Size(100, 18);
            lblCharCount.TabIndex = 1;
            lblCharCount.Text = "0 / 100";
            lblCharCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlPromptInputWrap
            // 
            pnlPromptInputWrap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPromptInputWrap.BackColor = Color.FromArgb(248, 250, 252);
            pnlPromptInputWrap.Controls.Add(txtPrompt);
            pnlPromptInputWrap.Location = new Point(20, 44);
            pnlPromptInputWrap.Name = "pnlPromptInputWrap";
            pnlPromptInputWrap.Padding = new Padding(10, 8, 10, 8);
            pnlPromptInputWrap.Size = new Size(684, 88);
            pnlPromptInputWrap.TabIndex = 2;
            pnlPromptInputWrap.Paint += CardPanel_Paint;
            // 
            // txtPrompt
            // 
            txtPrompt.BackColor = Color.FromArgb(248, 250, 252);
            txtPrompt.BorderStyle = BorderStyle.None;
            txtPrompt.Dock = DockStyle.Fill;
            txtPrompt.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtPrompt.ForeColor = Color.FromArgb(15, 23, 42);
            txtPrompt.Location = new Point(10, 8);
            txtPrompt.Multiline = true;
            txtPrompt.Name = "txtPrompt";
            txtPrompt.PlaceholderText = "Type a prompt here, e.g. Explain the Decorator pattern in one sentence";
            txtPrompt.ScrollBars = ScrollBars.Vertical;
            txtPrompt.Size = new Size(664, 72);
            txtPrompt.TabIndex = 0;
            txtPrompt.TextChanged += txtPrompt_TextChanged;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(37, 99, 235);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(20, 146);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(206, 38);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Generate AI Response";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(241, 245, 249);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            btnClear.ForeColor = Color.FromArgb(51, 65, 85);
            btnClear.Location = new Point(238, 146);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 38);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // pnlStatusBar
            // 
            pnlStatusBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStatusBar.BackColor = Color.FromArgb(236, 253, 245);
            pnlStatusBar.Controls.Add(lblStatus);
            pnlStatusBar.Location = new Point(28, 328);
            pnlStatusBar.Name = "pnlStatusBar";
            pnlStatusBar.Padding = new Padding(14, 0, 14, 0);
            pnlStatusBar.Size = new Size(724, 38);
            pnlStatusBar.TabIndex = 2;
            pnlStatusBar.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(4, 120, 87);
            lblStatus.Location = new Point(14, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(696, 38);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlOutputCard
            // 
            pnlOutputCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlOutputCard.BackColor = Color.White;
            pnlOutputCard.Controls.Add(txtOutput);
            pnlOutputCard.Controls.Add(pnlOutputDivider);
            pnlOutputCard.Controls.Add(lblOutputMeta);
            pnlOutputCard.Controls.Add(lblOutputCaption);
            pnlOutputCard.Controls.Add(pnlOutputAccent);
            pnlOutputCard.Location = new Point(28, 380);
            pnlOutputCard.Name = "pnlOutputCard";
            pnlOutputCard.Size = new Size(724, 212);
            pnlOutputCard.TabIndex = 3;
            pnlOutputCard.Paint += CardPanel_Paint;
            // 
            // pnlOutputAccent
            // 
            pnlOutputAccent.BackColor = Color.FromArgb(203, 213, 225);
            pnlOutputAccent.Dock = DockStyle.Left;
            pnlOutputAccent.Location = new Point(0, 0);
            pnlOutputAccent.Name = "pnlOutputAccent";
            pnlOutputAccent.Size = new Size(5, 212);
            pnlOutputAccent.TabIndex = 0;
            // 
            // lblOutputCaption
            // 
            lblOutputCaption.AutoSize = true;
            lblOutputCaption.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblOutputCaption.ForeColor = Color.FromArgb(30, 41, 59);
            lblOutputCaption.Location = new Point(22, 14);
            lblOutputCaption.Name = "lblOutputCaption";
            lblOutputCaption.Size = new Size(92, 19);
            lblOutputCaption.TabIndex = 1;
            lblOutputCaption.Text = "AI Response";
            // 
            // lblOutputMeta
            // 
            lblOutputMeta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblOutputMeta.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblOutputMeta.ForeColor = Color.FromArgb(100, 116, 139);
            lblOutputMeta.Location = new Point(380, 15);
            lblOutputMeta.Name = "lblOutputMeta";
            lblOutputMeta.Size = new Size(324, 18);
            lblOutputMeta.TabIndex = 2;
            lblOutputMeta.Text = "Waiting for a prompt...";
            lblOutputMeta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlOutputDivider
            // 
            pnlOutputDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOutputDivider.BackColor = Color.FromArgb(226, 232, 240);
            pnlOutputDivider.Location = new Point(22, 42);
            pnlOutputDivider.Name = "pnlOutputDivider";
            pnlOutputDivider.Size = new Size(682, 1);
            pnlOutputDivider.TabIndex = 3;
            // 
            // txtOutput
            // 
            txtOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOutput.BackColor = Color.White;
            txtOutput.BorderStyle = BorderStyle.None;
            txtOutput.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            txtOutput.ForeColor = Color.FromArgb(15, 23, 42);
            txtOutput.Location = new Point(22, 56);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(682, 138);
            txtOutput.TabIndex = 4;
            // 
            // Form1
            // 
            AcceptButton = btnGenerate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(780, 620);
            Controls.Add(pnlOutputCard);
            Controls.Add(pnlStatusBar);
            Controls.Add(pnlPromptCard);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            MinimumSize = new Size(640, 540);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MaintainabilityPatternsLab  —  AfterApp AI Demo";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlPromptCard.ResumeLayout(false);
            pnlPromptCard.PerformLayout();
            pnlPromptInputWrap.ResumeLayout(false);
            pnlPromptInputWrap.PerformLayout();
            pnlStatusBar.ResumeLayout(false);
            pnlOutputCard.ResumeLayout(false);
            pnlOutputCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlHeaderAccent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblBadge;
        private Panel pnlPromptCard;
        private Label lblPromptCaption;
        private Label lblCharCount;
        private Panel pnlPromptInputWrap;
        private TextBox txtPrompt;
        private Button btnGenerate;
        private Button btnClear;
        private Panel pnlStatusBar;
        private Label lblStatus;
        private Panel pnlOutputCard;
        private Panel pnlOutputAccent;
        private Label lblOutputCaption;
        private Label lblOutputMeta;
        private Panel pnlOutputDivider;
        private TextBox txtOutput;
    }
}
