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
            chipFacade = new PillBadgeLabel();
            chipFactory = new PillBadgeLabel();
            chipAdapter = new PillBadgeLabel();
            chipStrategy = new PillBadgeLabel();
            chipChain = new PillBadgeLabel();
            chipDecorator = new PillBadgeLabel();
            badgeOffline = new PillBadgeLabel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlPromptCard = new RoundedCardPanel();
            lblHint = new Label();
            btnClear = new ModernButton();
            btnGenerate = new ModernButton();
            barPromptLength = new PromptProgressBar();
            pnlPromptInputWrap = new RoundedCardPanel();
            txtPrompt = new TextBox();
            badgeCharCount = new PillBadgeLabel();
            lblPromptCaption = new Label();
            pnlStatusBar = new RoundedCardPanel();
            lblStatus = new Label();
            pnlStatusIcon = new Panel();
            pnlOutputCard = new RoundedCardPanel();
            lblEmptyOutputHint = new Label();
            txtOutput = new TextBox();
            pnlOutputDivider = new Panel();
            lblOutputMeta = new Label();
            badgeOutputState = new PillBadgeLabel();
            lblOutputCaption = new Label();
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
            pnlHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1257, 213);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // chipFacade
            // 
            chipFacade.BackColor = Color.Transparent;
            chipFacade.BorderColor = Color.FromArgb(51, 65, 85);
            chipFacade.DotColor = Color.Empty;
            chipFacade.FillColor = Color.FromArgb(21, 30, 50);
            chipFacade.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipFacade.ForeColor = Color.FromArgb(148, 163, 184);
            chipFacade.Location = new Point(623, 147);
            chipFacade.Margin = new Padding(4, 5, 4, 5);
            chipFacade.Name = "chipFacade";
            chipFacade.Size = new Size(100, 40);
            chipFacade.TabIndex = 8;
            chipFacade.Text = "Facade";
            // 
            // chipFactory
            // 
            chipFactory.BackColor = Color.Transparent;
            chipFactory.BorderColor = Color.FromArgb(51, 65, 85);
            chipFactory.DotColor = Color.Empty;
            chipFactory.FillColor = Color.FromArgb(21, 30, 50);
            chipFactory.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipFactory.ForeColor = Color.FromArgb(148, 163, 184);
            chipFactory.Location = new Point(511, 147);
            chipFactory.Margin = new Padding(4, 5, 4, 5);
            chipFactory.Name = "chipFactory";
            chipFactory.Size = new Size(100, 40);
            chipFactory.TabIndex = 7;
            chipFactory.Text = "Factory";
            // 
            // chipAdapter
            // 
            chipAdapter.BackColor = Color.Transparent;
            chipAdapter.BorderColor = Color.FromArgb(51, 65, 85);
            chipAdapter.DotColor = Color.Empty;
            chipAdapter.FillColor = Color.FromArgb(21, 30, 50);
            chipAdapter.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipAdapter.ForeColor = Color.FromArgb(148, 163, 184);
            chipAdapter.Location = new Point(394, 147);
            chipAdapter.Margin = new Padding(4, 5, 4, 5);
            chipAdapter.Name = "chipAdapter";
            chipAdapter.Size = new Size(106, 40);
            chipAdapter.TabIndex = 6;
            chipAdapter.Text = "Adapter";
            // 
            // chipStrategy
            // 
            chipStrategy.BackColor = Color.Transparent;
            chipStrategy.BorderColor = Color.FromArgb(51, 65, 85);
            chipStrategy.DotColor = Color.Empty;
            chipStrategy.FillColor = Color.FromArgb(21, 30, 50);
            chipStrategy.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipStrategy.ForeColor = Color.FromArgb(148, 163, 184);
            chipStrategy.Location = new Point(274, 147);
            chipStrategy.Margin = new Padding(4, 5, 4, 5);
            chipStrategy.Name = "chipStrategy";
            chipStrategy.Size = new Size(109, 40);
            chipStrategy.TabIndex = 5;
            chipStrategy.Text = "Strategy";
            // 
            // chipChain
            // 
            chipChain.BackColor = Color.Transparent;
            chipChain.BorderColor = Color.FromArgb(51, 65, 85);
            chipChain.DotColor = Color.Empty;
            chipChain.FillColor = Color.FromArgb(21, 30, 50);
            chipChain.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipChain.ForeColor = Color.FromArgb(148, 163, 184);
            chipChain.Location = new Point(171, 147);
            chipChain.Margin = new Padding(4, 5, 4, 5);
            chipChain.Name = "chipChain";
            chipChain.Size = new Size(91, 40);
            chipChain.TabIndex = 4;
            chipChain.Text = "Chain";
            // 
            // chipDecorator
            // 
            chipDecorator.BackColor = Color.Transparent;
            chipDecorator.BorderColor = Color.FromArgb(67, 56, 202);
            chipDecorator.DotColor = Color.Empty;
            chipDecorator.FillColor = Color.FromArgb(26, 29, 64);
            chipDecorator.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            chipDecorator.ForeColor = Color.FromArgb(199, 210, 254);
            chipDecorator.Location = new Point(46, 147);
            chipDecorator.Margin = new Padding(4, 5, 4, 5);
            chipDecorator.Name = "chipDecorator";
            chipDecorator.Size = new Size(114, 40);
            chipDecorator.TabIndex = 3;
            chipDecorator.Text = "Decorator";
            // 
            // badgeOffline
            // 
            badgeOffline.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            badgeOffline.BackColor = Color.Transparent;
            badgeOffline.BorderColor = Color.FromArgb(67, 56, 202);
            badgeOffline.DotColor = Color.FromArgb(129, 140, 248);
            badgeOffline.FillColor = Color.FromArgb(30, 27, 75);
            badgeOffline.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            badgeOffline.ForeColor = Color.FromArgb(199, 210, 254);
            badgeOffline.Location = new Point(1026, 43);
            badgeOffline.Margin = new Padding(4, 5, 4, 5);
            badgeOffline.Name = "badgeOffline";
            badgeOffline.ShowDot = true;
            badgeOffline.Size = new Size(186, 47);
            badgeOffline.TabIndex = 2;
            badgeOffline.Text = "OFFLINE DEMO";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(46, 100);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(461, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Topic 44  —  Clean Design Patterns Architecture in C#";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblTitle.Location = new Point(43, 33);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(356, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "AI Service Pipeline";
            // 
            // pnlPromptCard
            // 
            pnlPromptCard.AccentColor = Color.Empty;
            pnlPromptCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPromptCard.BackColor = Color.Transparent;
            pnlPromptCard.BorderColor = Color.FromArgb(38, 51, 77);
            pnlPromptCard.Controls.Add(lblHint);
            pnlPromptCard.Controls.Add(btnClear);
            pnlPromptCard.Controls.Add(btnGenerate);
            pnlPromptCard.Controls.Add(barPromptLength);
            pnlPromptCard.Controls.Add(pnlPromptInputWrap);
            pnlPromptCard.Controls.Add(badgeCharCount);
            pnlPromptCard.Controls.Add(lblPromptCaption);
            pnlPromptCard.CornerRadius = 16;
            pnlPromptCard.FillColor = Color.FromArgb(21, 30, 50);
            pnlPromptCard.Location = new Point(43, 250);
            pnlPromptCard.Margin = new Padding(4, 5, 4, 5);
            pnlPromptCard.Name = "pnlPromptCard";
            pnlPromptCard.Size = new Size(1171, 373);
            pnlPromptCard.TabIndex = 1;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHint.BackColor = Color.FromArgb(21, 30, 50);
            lblHint.Font = new Font("Segoe UI", 8.5F);
            lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblHint.Location = new Point(751, 297);
            lblHint.Margin = new Padding(4, 0, 4, 0);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(386, 33);
            lblHint.TabIndex = 6;
            lblHint.Text = "Enter to generate  ·  Shift+Enter for new line";
            lblHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Transparent;
            btnClear.BorderColor = Color.FromArgb(51, 65, 85);
            btnClear.CornerRadius = 11;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(203, 213, 225);
            btnClear.GradientEndColor = Color.FromArgb(59, 130, 246);
            btnClear.GradientStartColor = Color.FromArgb(99, 102, 241);
            btnClear.IconKind = ModernButtonIcon.Reset;
            btnClear.Location = new Point(374, 277);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(166, 70);
            btnClear.SurfaceColor = Color.FromArgb(30, 41, 59);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseGradient = false;
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.Transparent;
            btnGenerate.BorderColor = Color.FromArgb(51, 65, 85);
            btnGenerate.CornerRadius = 11;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.GradientEndColor = Color.FromArgb(59, 130, 246);
            btnGenerate.GradientStartColor = Color.FromArgb(99, 102, 241);
            btnGenerate.IconKind = ModernButtonIcon.Sparkle;
            btnGenerate.Location = new Point(34, 277);
            btnGenerate.Margin = new Padding(4, 5, 4, 5);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(323, 70);
            btnGenerate.SurfaceColor = Color.FromArgb(30, 41, 59);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generate AI Response";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // barPromptLength
            // 
            barPromptLength.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            barPromptLength.BackColor = Color.Transparent;
            barPromptLength.FillColor = Color.FromArgb(99, 102, 241);
            barPromptLength.Location = new Point(37, 247);
            barPromptLength.Margin = new Padding(4, 5, 4, 5);
            barPromptLength.Name = "barPromptLength";
            barPromptLength.Size = new Size(1097, 7);
            barPromptLength.TabIndex = 3;
            barPromptLength.TrackColor = Color.FromArgb(30, 41, 59);
            // 
            // pnlPromptInputWrap
            // 
            pnlPromptInputWrap.AccentColor = Color.Empty;
            pnlPromptInputWrap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPromptInputWrap.BackColor = Color.Transparent;
            pnlPromptInputWrap.BorderColor = Color.FromArgb(51, 65, 85);
            pnlPromptInputWrap.Controls.Add(txtPrompt);
            pnlPromptInputWrap.CornerRadius = 12;
            pnlPromptInputWrap.FillColor = Color.FromArgb(11, 17, 32);
            pnlPromptInputWrap.Location = new Point(34, 80);
            pnlPromptInputWrap.Margin = new Padding(4, 5, 4, 5);
            pnlPromptInputWrap.Name = "pnlPromptInputWrap";
            pnlPromptInputWrap.Padding = new Padding(20, 20, 20, 20);
            pnlPromptInputWrap.Size = new Size(1103, 153);
            pnlPromptInputWrap.TabIndex = 2;
            // 
            // txtPrompt
            // 
            txtPrompt.BackColor = Color.FromArgb(11, 17, 32);
            txtPrompt.BorderStyle = BorderStyle.None;
            txtPrompt.Dock = DockStyle.Fill;
            txtPrompt.Font = new Font("Segoe UI", 11F);
            txtPrompt.ForeColor = Color.FromArgb(248, 250, 252);
            txtPrompt.Location = new Point(20, 20);
            txtPrompt.Margin = new Padding(4, 5, 4, 5);
            txtPrompt.Multiline = true;
            txtPrompt.Name = "txtPrompt";
            txtPrompt.PlaceholderText = "Ask anything, e.g. Explain the Decorator pattern in one sentence...";
            txtPrompt.ScrollBars = ScrollBars.Vertical;
            txtPrompt.Size = new Size(1063, 113);
            txtPrompt.TabIndex = 0;
            txtPrompt.TextChanged += txtPrompt_TextChanged;
            txtPrompt.Enter += txtPrompt_Enter;
            txtPrompt.KeyDown += txtPrompt_KeyDown;
            txtPrompt.Leave += txtPrompt_Leave;
            // 
            // badgeCharCount
            // 
            badgeCharCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            badgeCharCount.BackColor = Color.Transparent;
            badgeCharCount.BorderColor = Color.FromArgb(51, 65, 85);
            badgeCharCount.DotColor = Color.Empty;
            badgeCharCount.FillColor = Color.FromArgb(30, 41, 59);
            badgeCharCount.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            badgeCharCount.ForeColor = Color.FromArgb(148, 163, 184);
            badgeCharCount.Location = new Point(1026, 27);
            badgeCharCount.Margin = new Padding(4, 5, 4, 5);
            badgeCharCount.Name = "badgeCharCount";
            badgeCharCount.Size = new Size(111, 40);
            badgeCharCount.TabIndex = 1;
            badgeCharCount.Text = "0 / 100";
            // 
            // lblPromptCaption
            // 
            lblPromptCaption.AutoSize = true;
            lblPromptCaption.BackColor = Color.FromArgb(21, 30, 50);
            lblPromptCaption.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPromptCaption.ForeColor = Color.FromArgb(148, 163, 184);
            lblPromptCaption.Location = new Point(34, 35);
            lblPromptCaption.Margin = new Padding(4, 0, 4, 0);
            lblPromptCaption.Name = "lblPromptCaption";
            lblPromptCaption.Size = new Size(139, 25);
            lblPromptCaption.TabIndex = 0;
            lblPromptCaption.Text = "YOUR PROMPT";
            // 
            // pnlStatusBar
            // 
            pnlStatusBar.AccentColor = Color.Empty;
            pnlStatusBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStatusBar.BackColor = Color.Transparent;
            pnlStatusBar.BorderColor = Color.FromArgb(5, 150, 105);
            pnlStatusBar.Controls.Add(lblStatus);
            pnlStatusBar.Controls.Add(pnlStatusIcon);
            pnlStatusBar.CornerRadius = 12;
            pnlStatusBar.FillColor = Color.FromArgb(6, 55, 42);
            pnlStatusBar.Location = new Point(43, 647);
            pnlStatusBar.Margin = new Padding(4, 5, 4, 5);
            pnlStatusBar.Name = "pnlStatusBar";
            pnlStatusBar.Size = new Size(1171, 73);
            pnlStatusBar.TabIndex = 2;
            pnlStatusBar.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(110, 231, 183);
            lblStatus.Location = new Point(66, 0);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1080, 73);
            lblStatus.TabIndex = 1;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlStatusIcon
            // 
            pnlStatusIcon.BackColor = Color.Transparent;
            pnlStatusIcon.Location = new Point(23, 20);
            pnlStatusIcon.Margin = new Padding(4, 5, 4, 5);
            pnlStatusIcon.Name = "pnlStatusIcon";
            pnlStatusIcon.Size = new Size(29, 33);
            pnlStatusIcon.TabIndex = 0;
            pnlStatusIcon.Paint += pnlStatusIcon_Paint;
            // 
            // pnlOutputCard
            // 
            pnlOutputCard.AccentColor = Color.FromArgb(71, 85, 105);
            pnlOutputCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlOutputCard.BackColor = Color.Transparent;
            pnlOutputCard.BorderColor = Color.FromArgb(38, 51, 77);
            pnlOutputCard.Controls.Add(lblEmptyOutputHint);
            pnlOutputCard.Controls.Add(txtOutput);
            pnlOutputCard.Controls.Add(pnlOutputDivider);
            pnlOutputCard.Controls.Add(lblOutputMeta);
            pnlOutputCard.Controls.Add(badgeOutputState);
            pnlOutputCard.Controls.Add(lblOutputCaption);
            pnlOutputCard.CornerRadius = 16;
            pnlOutputCard.FillColor = Color.FromArgb(21, 30, 50);
            pnlOutputCard.Location = new Point(43, 743);
            pnlOutputCard.Margin = new Padding(4, 5, 4, 5);
            pnlOutputCard.Name = "pnlOutputCard";
            pnlOutputCard.ShowLeftAccent = true;
            pnlOutputCard.Size = new Size(1171, 343);
            pnlOutputCard.TabIndex = 3;
            // 
            // lblEmptyOutputHint
            // 
            lblEmptyOutputHint.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEmptyOutputHint.BackColor = Color.FromArgb(21, 30, 50);
            lblEmptyOutputHint.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            lblEmptyOutputHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmptyOutputHint.Location = new Point(37, 103);
            lblEmptyOutputHint.Margin = new Padding(4, 0, 4, 0);
            lblEmptyOutputHint.Name = "lblEmptyOutputHint";
            lblEmptyOutputHint.Size = new Size(1069, 210);
            lblEmptyOutputHint.TabIndex = 5;
            lblEmptyOutputHint.Text = "Your AI response will appear here once you submit a prompt.";
            lblEmptyOutputHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtOutput
            // 
            txtOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOutput.BackColor = Color.FromArgb(21, 30, 50);
            txtOutput.BorderStyle = BorderStyle.None;
            txtOutput.Font = new Font("Segoe UI", 12F);
            txtOutput.ForeColor = Color.FromArgb(226, 232, 240);
            txtOutput.Location = new Point(37, 103);
            txtOutput.Margin = new Padding(4, 5, 4, 5);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(1100, 210);
            txtOutput.TabIndex = 4;
            // 
            // pnlOutputDivider
            // 
            pnlOutputDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOutputDivider.BackColor = Color.FromArgb(34, 48, 74);
            pnlOutputDivider.Location = new Point(37, 80);
            pnlOutputDivider.Margin = new Padding(4, 5, 4, 5);
            pnlOutputDivider.Name = "pnlOutputDivider";
            pnlOutputDivider.Size = new Size(1100, 2);
            pnlOutputDivider.TabIndex = 3;
            // 
            // lblOutputMeta
            // 
            lblOutputMeta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblOutputMeta.BackColor = Color.FromArgb(21, 30, 50);
            lblOutputMeta.Font = new Font("Segoe UI", 8.5F);
            lblOutputMeta.ForeColor = Color.FromArgb(100, 116, 139);
            lblOutputMeta.Location = new Point(629, 30);
            lblOutputMeta.Margin = new Padding(4, 0, 4, 0);
            lblOutputMeta.Name = "lblOutputMeta";
            lblOutputMeta.Size = new Size(509, 30);
            lblOutputMeta.TabIndex = 2;
            lblOutputMeta.Text = "Waiting for a prompt...";
            lblOutputMeta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // badgeOutputState
            // 
            badgeOutputState.BackColor = Color.Transparent;
            badgeOutputState.BorderColor = Color.FromArgb(5, 150, 105);
            badgeOutputState.DotColor = Color.FromArgb(16, 185, 129);
            badgeOutputState.FillColor = Color.FromArgb(6, 55, 42);
            badgeOutputState.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
            badgeOutputState.ForeColor = Color.FromArgb(110, 231, 183);
            badgeOutputState.Location = new Point(174, 28);
            badgeOutputState.Margin = new Padding(4, 5, 4, 5);
            badgeOutputState.Name = "badgeOutputState";
            badgeOutputState.ShowDot = true;
            badgeOutputState.Size = new Size(109, 37);
            badgeOutputState.TabIndex = 1;
            badgeOutputState.Text = "READY";
            badgeOutputState.Visible = false;
            // 
            // lblOutputCaption
            // 
            lblOutputCaption.AutoSize = true;
            lblOutputCaption.BackColor = Color.FromArgb(21, 30, 50);
            lblOutputCaption.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblOutputCaption.ForeColor = Color.FromArgb(148, 163, 184);
            lblOutputCaption.Location = new Point(37, 33);
            lblOutputCaption.Margin = new Padding(4, 0, 4, 0);
            lblOutputCaption.Name = "lblOutputCaption";
            lblOutputCaption.Size = new Size(122, 25);
            lblOutputCaption.TabIndex = 0;
            lblOutputCaption.Text = "AI RESPONSE";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 17, 32);
            ClientSize = new Size(1257, 1133);
            Controls.Add(pnlOutputCard);
            Controls.Add(pnlStatusBar);
            Controls.Add(pnlPromptCard);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1048, 963);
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
