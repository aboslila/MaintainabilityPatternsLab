using AfterApp.UI.Controls;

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
            pnlHeader = new HeroHeaderPanel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            badgeOffline = new PillBadgeLabel();
            chipDecorator = new PillBadgeLabel();
            chipChain = new PillBadgeLabel();
            chipStrategy = new PillBadgeLabel();
            chipAdapter = new PillBadgeLabel();
            chipFactory = new PillBadgeLabel();
            chipFacade = new PillBadgeLabel();
            pnlPromptCard = new RoundedCardPanel();
            lblPromptCaption = new Label();
            badgeCharCount = new PillBadgeLabel();
            pnlPromptInputWrap = new RoundedCardPanel();
            txtPrompt = new TextBox();
            barPromptLength = new PromptProgressBar();
            btnGenerate = new ModernButton();
            btnClear = new ModernButton();
            lblHint = new Label();
            pnlStatusBar = new RoundedCardPanel();
            pnlStatusIcon = new Panel();
            lblStatus = new Label();
            pnlOutputCard = new RoundedCardPanel();
            lblOutputCaption = new Label();
            badgeOutputState = new PillBadgeLabel();
            lblOutputMeta = new Label();
            pnlOutputDivider = new Panel();
            lblEmptyOutputHint = new Label();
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
            pnlHeader.Controls.Add(chipFacade);
            pnlHeader.Controls.Add(chipFactory);
            pnlHeader.Controls.Add(chipAdapter);
            pnlHeader.Controls.Add(chipStrategy);
            pnlHeader.Controls.Add(chipChain);
            pnlHeader.Controls.Add(chipDecorator);
            pnlHeader.Controls.Add(badgeOffline);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(880, 128);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(258, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "AI Service Pipeline";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(32, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Topic 44  —  Clean Design Patterns Architecture in C#";
            // 
            // badgeOffline
            // 
            badgeOffline.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            badgeOffline.BorderColor = Color.FromArgb(67, 56, 202);
            badgeOffline.DotColor = Color.FromArgb(129, 140, 248);
            badgeOffline.FillColor = Color.FromArgb(30, 27, 75);
            badgeOffline.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            badgeOffline.ForeColor = Color.FromArgb(199, 210, 254);
            badgeOffline.Location = new Point(718, 26);
            badgeOffline.Name = "badgeOffline";
            badgeOffline.ShowDot = true;
            badgeOffline.Size = new Size(130, 28);
            badgeOffline.TabIndex = 2;
            badgeOffline.Text = "OFFLINE DEMO";
            // 
            // chipDecorator
            // 
            chipDecorator.BorderColor = Color.FromArgb(67, 56, 202);
            chipDecorator.FillColor = Color.FromArgb(26, 29, 64);
            chipDecorator.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipDecorator.ForeColor = Color.FromArgb(199, 210, 254);
            chipDecorator.Location = new Point(32, 88);
            chipDecorator.Name = "chipDecorator";
            chipDecorator.ShowDot = false;
            chipDecorator.Size = new Size(80, 24);
            chipDecorator.TabIndex = 3;
            chipDecorator.Text = "Decorator";
            // 
            // chipChain
            // 
            chipChain.BorderColor = Color.FromArgb(51, 65, 85);
            chipChain.FillColor = Color.FromArgb(21, 30, 50);
            chipChain.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipChain.ForeColor = Color.FromArgb(148, 163, 184);
            chipChain.Location = new Point(120, 88);
            chipChain.Name = "chipChain";
            chipChain.ShowDot = false;
            chipChain.Size = new Size(64, 24);
            chipChain.TabIndex = 4;
            chipChain.Text = "Chain";
            // 
            // chipStrategy
            // 
            chipStrategy.BorderColor = Color.FromArgb(51, 65, 85);
            chipStrategy.FillColor = Color.FromArgb(21, 30, 50);
            chipStrategy.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipStrategy.ForeColor = Color.FromArgb(148, 163, 184);
            chipStrategy.Location = new Point(192, 88);
            chipStrategy.Name = "chipStrategy";
            chipStrategy.ShowDot = false;
            chipStrategy.Size = new Size(76, 24);
            chipStrategy.TabIndex = 5;
            chipStrategy.Text = "Strategy";
            // 
            // chipAdapter
            // 
            chipAdapter.BorderColor = Color.FromArgb(51, 65, 85);
            chipAdapter.FillColor = Color.FromArgb(21, 30, 50);
            chipAdapter.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipAdapter.ForeColor = Color.FromArgb(148, 163, 184);
            chipAdapter.Location = new Point(276, 88);
            chipAdapter.Name = "chipAdapter";
            chipAdapter.ShowDot = false;
            chipAdapter.Size = new Size(74, 24);
            chipAdapter.TabIndex = 6;
            chipAdapter.Text = "Adapter";
            // 
            // chipFactory
            // 
            chipFactory.BorderColor = Color.FromArgb(51, 65, 85);
            chipFactory.FillColor = Color.FromArgb(21, 30, 50);
            chipFactory.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipFactory.ForeColor = Color.FromArgb(148, 163, 184);
            chipFactory.Location = new Point(358, 88);
            chipFactory.Name = "chipFactory";
            chipFactory.ShowDot = false;
            chipFactory.Size = new Size(70, 24);
            chipFactory.TabIndex = 7;
            chipFactory.Text = "Factory";
            // 
            // chipFacade
            // 
            chipFacade.BorderColor = Color.FromArgb(51, 65, 85);
            chipFacade.FillColor = Color.FromArgb(21, 30, 50);
            chipFacade.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipFacade.ForeColor = Color.FromArgb(148, 163, 184);
            chipFacade.Location = new Point(436, 88);
            chipFacade.Name = "chipFacade";
            chipFacade.ShowDot = false;
            chipFacade.Size = new Size(70, 24);
            chipFacade.TabIndex = 8;
            chipFacade.Text = "Facade";
            // 
            // pnlPromptCard
            // 
            pnlPromptCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPromptCard.BorderColor = Color.FromArgb(38, 51, 77);
            pnlPromptCard.BorderThickness = 1;
            pnlPromptCard.Controls.Add(lblHint);
            pnlPromptCard.Controls.Add(btnClear);
            pnlPromptCard.Controls.Add(btnGenerate);
            pnlPromptCard.Controls.Add(barPromptLength);
            pnlPromptCard.Controls.Add(pnlPromptInputWrap);
            pnlPromptCard.Controls.Add(badgeCharCount);
            pnlPromptCard.Controls.Add(lblPromptCaption);
            pnlPromptCard.CornerRadius = 16;
            pnlPromptCard.FillColor = Color.FromArgb(21, 30, 50);
            pnlPromptCard.Location = new Point(30, 150);
            pnlPromptCard.Name = "pnlPromptCard";
            pnlPromptCard.ShowLeftAccent = false;
            pnlPromptCard.Size = new Size(820, 224);
            pnlPromptCard.TabIndex = 1;
            // 
            // lblPromptCaption
            // 
            lblPromptCaption.AutoSize = true;
            lblPromptCaption.BackColor = Color.FromArgb(21, 30, 50);
            lblPromptCaption.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPromptCaption.ForeColor = Color.FromArgb(148, 163, 184);
            lblPromptCaption.Location = new Point(24, 21);
            lblPromptCaption.Name = "lblPromptCaption";
            lblPromptCaption.Size = new Size(100, 15);
            lblPromptCaption.TabIndex = 0;
            lblPromptCaption.Text = "YOUR PROMPT";
            // 
            // badgeCharCount
            // 
            badgeCharCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            badgeCharCount.BorderColor = Color.FromArgb(51, 65, 85);
            badgeCharCount.FillColor = Color.FromArgb(30, 41, 59);
            badgeCharCount.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            badgeCharCount.ForeColor = Color.FromArgb(148, 163, 184);
            badgeCharCount.Location = new Point(718, 16);
            badgeCharCount.Name = "badgeCharCount";
            badgeCharCount.ShowDot = false;
            badgeCharCount.Size = new Size(78, 24);
            badgeCharCount.TabIndex = 1;
            badgeCharCount.Text = "0 / 100";
            // 
            // pnlPromptInputWrap
            // 
            pnlPromptInputWrap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPromptInputWrap.BorderColor = Color.FromArgb(51, 65, 85);
            pnlPromptInputWrap.BorderThickness = 1;
            pnlPromptInputWrap.Controls.Add(txtPrompt);
            pnlPromptInputWrap.CornerRadius = 12;
            pnlPromptInputWrap.FillColor = Color.FromArgb(11, 17, 32);
            pnlPromptInputWrap.Location = new Point(24, 48);
            pnlPromptInputWrap.Name = "pnlPromptInputWrap";
            pnlPromptInputWrap.Padding = new Padding(14, 12, 14, 12);
            pnlPromptInputWrap.ShowLeftAccent = false;
            pnlPromptInputWrap.Size = new Size(772, 92);
            pnlPromptInputWrap.TabIndex = 2;
            // 
            // txtPrompt
            // 
            txtPrompt.BackColor = Color.FromArgb(11, 17, 32);
            txtPrompt.BorderStyle = BorderStyle.None;
            txtPrompt.Dock = DockStyle.Fill;
            txtPrompt.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtPrompt.ForeColor = Color.FromArgb(248, 250, 252);
            txtPrompt.Location = new Point(14, 12);
            txtPrompt.Multiline = true;
            txtPrompt.Name = "txtPrompt";
            txtPrompt.PlaceholderText = "Ask anything, e.g. Explain the Decorator pattern in one sentence...";
            txtPrompt.ScrollBars = ScrollBars.Vertical;
            txtPrompt.Size = new Size(744, 68);
            txtPrompt.TabIndex = 0;
            txtPrompt.TextChanged += txtPrompt_TextChanged;
            txtPrompt.Enter += txtPrompt_Enter;
            txtPrompt.KeyDown += txtPrompt_KeyDown;
            txtPrompt.Leave += txtPrompt_Leave;
            // 
            // barPromptLength
            // 
            barPromptLength.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            barPromptLength.FillColor = Color.FromArgb(99, 102, 241);
            barPromptLength.Location = new Point(26, 148);
            barPromptLength.Maximum = 100;
            barPromptLength.Name = "barPromptLength";
            barPromptLength.Size = new Size(768, 4);
            barPromptLength.TabIndex = 3;
            barPromptLength.TrackColor = Color.FromArgb(30, 41, 59);
            barPromptLength.Value = 0;
            // 
            // btnGenerate
            // 
            btnGenerate.CornerRadius = 11;
            btnGenerate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.GradientEndColor = Color.FromArgb(59, 130, 246);
            btnGenerate.GradientStartColor = Color.FromArgb(99, 102, 241);
            btnGenerate.IconKind = ModernButtonIcon.Sparkle;
            btnGenerate.Location = new Point(24, 166);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(226, 42);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generate AI Response";
            btnGenerate.UseGradient = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnClear
            // 
            btnClear.BorderColor = Color.FromArgb(51, 65, 85);
            btnClear.CornerRadius = 11;
            btnClear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(203, 213, 225);
            btnClear.IconKind = ModernButtonIcon.Reset;
            btnClear.Location = new Point(262, 166);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(116, 42);
            btnClear.SurfaceColor = Color.FromArgb(30, 41, 59);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseGradient = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHint.BackColor = Color.FromArgb(21, 30, 50);
            lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblHint.Location = new Point(526, 178);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(270, 20);
            lblHint.TabIndex = 6;
            lblHint.Text = "Enter to generate  ·  Shift+Enter for new line";
            lblHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlStatusBar
            // 
            pnlStatusBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStatusBar.BorderColor = Color.FromArgb(5, 150, 105);
            pnlStatusBar.BorderThickness = 1;
            pnlStatusBar.Controls.Add(lblStatus);
            pnlStatusBar.Controls.Add(pnlStatusIcon);
            pnlStatusBar.CornerRadius = 12;
            pnlStatusBar.FillColor = Color.FromArgb(6, 55, 42);
            pnlStatusBar.Location = new Point(30, 388);
            pnlStatusBar.Name = "pnlStatusBar";
            pnlStatusBar.ShowLeftAccent = false;
            pnlStatusBar.Size = new Size(820, 44);
            pnlStatusBar.TabIndex = 2;
            pnlStatusBar.Visible = false;
            // 
            // pnlStatusIcon
            // 
            pnlStatusIcon.BackColor = Color.Transparent;
            pnlStatusIcon.Location = new Point(16, 12);
            pnlStatusIcon.Name = "pnlStatusIcon";
            pnlStatusIcon.Size = new Size(20, 20);
            pnlStatusIcon.TabIndex = 0;
            pnlStatusIcon.Paint += pnlStatusIcon_Paint;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(110, 231, 183);
            lblStatus.Location = new Point(46, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(756, 44);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlOutputCard
            // 
            pnlOutputCard.AccentColor = Color.FromArgb(71, 85, 105);
            pnlOutputCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlOutputCard.BorderColor = Color.FromArgb(38, 51, 77);
            pnlOutputCard.BorderThickness = 1;
            pnlOutputCard.Controls.Add(lblEmptyOutputHint);
            pnlOutputCard.Controls.Add(txtOutput);
            pnlOutputCard.Controls.Add(pnlOutputDivider);
            pnlOutputCard.Controls.Add(lblOutputMeta);
            pnlOutputCard.Controls.Add(badgeOutputState);
            pnlOutputCard.Controls.Add(lblOutputCaption);
            pnlOutputCard.CornerRadius = 16;
            pnlOutputCard.FillColor = Color.FromArgb(21, 30, 50);
            pnlOutputCard.Location = new Point(30, 446);
            pnlOutputCard.Name = "pnlOutputCard";
            pnlOutputCard.ShowLeftAccent = true;
            pnlOutputCard.Size = new Size(820, 206);
            pnlOutputCard.TabIndex = 3;
            // 
            // lblOutputCaption
            // 
            lblOutputCaption.AutoSize = true;
            lblOutputCaption.BackColor = Color.FromArgb(21, 30, 50);
            lblOutputCaption.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblOutputCaption.ForeColor = Color.FromArgb(148, 163, 184);
            lblOutputCaption.Location = new Point(26, 20);
            lblOutputCaption.Name = "lblOutputCaption";
            lblOutputCaption.Size = new Size(86, 15);
            lblOutputCaption.TabIndex = 0;
            lblOutputCaption.Text = "AI RESPONSE";
            // 
            // badgeOutputState
            // 
            badgeOutputState.BorderColor = Color.FromArgb(5, 150, 105);
            badgeOutputState.DotColor = Color.FromArgb(16, 185, 129);
            badgeOutputState.FillColor = Color.FromArgb(6, 55, 42);
            badgeOutputState.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
            badgeOutputState.ForeColor = Color.FromArgb(110, 231, 183);
            badgeOutputState.Location = new Point(122, 17);
            badgeOutputState.Name = "badgeOutputState";
            badgeOutputState.ShowDot = true;
            badgeOutputState.Size = new Size(76, 22);
            badgeOutputState.TabIndex = 1;
            badgeOutputState.Text = "READY";
            badgeOutputState.Visible = false;
            // 
            // lblOutputMeta
            // 
            lblOutputMeta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblOutputMeta.BackColor = Color.FromArgb(21, 30, 50);
            lblOutputMeta.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblOutputMeta.ForeColor = Color.FromArgb(100, 116, 139);
            lblOutputMeta.Location = new Point(440, 18);
            lblOutputMeta.Name = "lblOutputMeta";
            lblOutputMeta.Size = new Size(356, 18);
            lblOutputMeta.TabIndex = 2;
            lblOutputMeta.Text = "Waiting for a prompt...";
            lblOutputMeta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlOutputDivider
            // 
            pnlOutputDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOutputDivider.BackColor = Color.FromArgb(34, 48, 74);
            pnlOutputDivider.Location = new Point(26, 48);
            pnlOutputDivider.Name = "pnlOutputDivider";
            pnlOutputDivider.Size = new Size(770, 1);
            pnlOutputDivider.TabIndex = 3;
            // 
            // lblEmptyOutputHint
            // 
            lblEmptyOutputHint.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEmptyOutputHint.BackColor = Color.FromArgb(21, 30, 50);
            lblEmptyOutputHint.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            lblEmptyOutputHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmptyOutputHint.Location = new Point(26, 62);
            lblEmptyOutputHint.Name = "lblEmptyOutputHint";
            lblEmptyOutputHint.Size = new Size(748, 126);
            lblEmptyOutputHint.TabIndex = 5;
            lblEmptyOutputHint.Text = "Your AI response will appear here once you submit a prompt.";
            lblEmptyOutputHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtOutput
            // 
            txtOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOutput.BackColor = Color.FromArgb(21, 30, 50);
            txtOutput.BorderStyle = BorderStyle.None;
            txtOutput.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            txtOutput.ForeColor = Color.FromArgb(226, 232, 240);
            txtOutput.Location = new Point(26, 62);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(770, 126);
            txtOutput.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 17, 32);
            ClientSize = new Size(880, 680);
            Controls.Add(pnlOutputCard);
            Controls.Add(pnlStatusBar);
            Controls.Add(pnlPromptCard);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            MinimumSize = new Size(740, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AI Service Pipeline  —  AfterApp Demo";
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

        private HeroHeaderPanel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private PillBadgeLabel badgeOffline;
        private PillBadgeLabel chipDecorator;
        private PillBadgeLabel chipChain;
        private PillBadgeLabel chipStrategy;
        private PillBadgeLabel chipAdapter;
        private PillBadgeLabel chipFactory;
        private PillBadgeLabel chipFacade;
        private RoundedCardPanel pnlPromptCard;
        private Label lblPromptCaption;
        private PillBadgeLabel badgeCharCount;
        private RoundedCardPanel pnlPromptInputWrap;
        private TextBox txtPrompt;
        private PromptProgressBar barPromptLength;
        private ModernButton btnGenerate;
        private ModernButton btnClear;
        private Label lblHint;
        private RoundedCardPanel pnlStatusBar;
        private Panel pnlStatusIcon;
        private Label lblStatus;
        private RoundedCardPanel pnlOutputCard;
        private Label lblOutputCaption;
        private PillBadgeLabel badgeOutputState;
        private Label lblOutputMeta;
        private Panel pnlOutputDivider;
        private Label lblEmptyOutputHint;
        private TextBox txtOutput;
    }
}
