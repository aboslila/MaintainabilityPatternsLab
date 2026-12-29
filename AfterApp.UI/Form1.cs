using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AfterApp.Facade;
using AfterApp.Factories;
using AfterApp.Interfaces;

namespace AfterApp.UI
{
    public partial class Form1 : Form
    {
        private const int MaxPromptLength = 100;
        private const int WarningPromptThreshold = 85;
        private const int DwmUseImmersiveDarkModeAttribute = 20;

        private static readonly Color CardBorderDefaultColor = Color.FromArgb(38, 51, 77);
        private static readonly Color InputBorderDefaultColor = Color.FromArgb(51, 65, 85);
        private static readonly Color InputBorderFocusedColor = Color.FromArgb(99, 102, 241);

        private static readonly Color IndigoAccentColor = Color.FromArgb(99, 102, 241);
        private static readonly Color AmberAccentColor = Color.FromArgb(245, 158, 11);
        private static readonly Color RoseAccentColor = Color.FromArgb(244, 63, 94);
        private static readonly Color EmeraldAccentColor = Color.FromArgb(16, 185, 129);
        private static readonly Color NeutralAccentColor = Color.FromArgb(71, 85, 105);

        private static readonly Color SuccessFillColor = Color.FromArgb(6, 55, 42);
        private static readonly Color SuccessBorderColor = Color.FromArgb(5, 150, 105);
        private static readonly Color SuccessTextColor = Color.FromArgb(110, 231, 183);

        private static readonly Color ErrorFillColor = Color.FromArgb(68, 15, 30);
        private static readonly Color ErrorBorderColor = Color.FromArgb(190, 18, 60);
        private static readonly Color ErrorTextColor = Color.FromArgb(253, 164, 175);

        private static readonly Color CounterNormalFillColor = Color.FromArgb(30, 41, 59);
        private static readonly Color CounterNormalTextColor = Color.FromArgb(148, 163, 184);
        private static readonly Color CounterWarningFillColor = Color.FromArgb(69, 43, 8);
        private static readonly Color CounterWarningTextColor = Color.FromArgb(252, 211, 77);
        private static readonly Color CounterErrorFillColor = Color.FromArgb(76, 17, 32);
        private static readonly Color CounterErrorTextColor = Color.FromArgb(253, 164, 175);

        private static readonly Color OutputBodyTextColor = Color.FromArgb(226, 232, 240);
        private static readonly Color OutputPlaceholderColor = Color.FromArgb(100, 116, 139);

        // Not readonly anymore — the toggle replaces the gateway
        private AiGatewayFacade _aiGateway;
        private bool _isStatusSuccess;

        // Manual offline override (used by the badge toggle)
        private bool _manualOffline;

        // True when an API key exists in the environment
        private static bool IsOnlineMode =>
            !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GROQ_API_KEY")) ||
            !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OPENROUTER_API_KEY"));

        // Active mode: key exists AND user has not manually forced offline
        private bool IsActiveOnline => !_manualOffline && IsOnlineMode;

        // Label shown in the output meta line
        private string ActiveModeLabel =>
            IsActiveOnline ? "Online AI" : "Offline Mock Pipeline";

        public Form1()
        {
            InitializeComponent();
            RecreateGateway();
            UpdateCharacterCount();
            ApplyIdleState();
            UpdateModeBadge();

            // Make the top-right pill clickable to toggle Online <-> Offline
            badgeOffline.Click += BadgeOffline_Click;
            badgeOffline.Cursor = Cursors.Hand;
        }

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string? subIdList);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            EnableDarkTitleBar();
            ApplyDarkScrollbarTheme(txtPrompt);
            ApplyDarkScrollbarTheme(txtOutput);
        }

        private void EnableDarkTitleBar()
        {
            try
            {
                int useDarkMode = 1;
                DwmSetWindowAttribute(Handle, DwmUseImmersiveDarkModeAttribute, ref useDarkMode, sizeof(int));
            }
            catch { }
        }

        private static void ApplyDarkScrollbarTheme(TextBox textBox)
        {
            try { SetWindowTheme(textBox.Handle, "DarkMode_Explorer", null); }
            catch { }
        }

        // Builds the gateway from the active mode
        private void RecreateGateway()
        {
            IAiService productionService = IsActiveOnline
                ? AiServiceFactory.CreateFromEnvironment()
                : AiServiceFactory.CreateProduction();
            _aiGateway = new AiGatewayFacade(productionService);
        }

        // Click on the pill toggles Online <-> Offline (only if a key exists)
        private void BadgeOffline_Click(object? sender, EventArgs e)
        {
            if (!IsOnlineMode) return; // no key -> already offline, nothing to toggle
            _manualOffline = !_manualOffline;
            RecreateGateway();
            UpdateModeBadge();
        }

        // Updates the pill text and colors according to active mode
        private void UpdateModeBadge()
        {
            badgeOffline.Text = IsActiveOnline ? "ONLINE AI" : "OFFLINE DEMO";

            if (IsActiveOnline)
            {
                badgeOffline.BorderColor = Color.FromArgb(5, 150, 105);
                badgeOffline.DotColor = Color.FromArgb(16, 185, 129);
                badgeOffline.FillColor = Color.FromArgb(6, 55, 42);
                badgeOffline.ForeColor = Color.FromArgb(110, 231, 183);
            }
            else
            {
                badgeOffline.BorderColor = Color.FromArgb(67, 56, 202);
                badgeOffline.DotColor = Color.FromArgb(129, 140, 248);
                badgeOffline.FillColor = Color.FromArgb(30, 27, 75);
                badgeOffline.ForeColor = Color.FromArgb(199, 210, 254);
            }

            badgeOffline.Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var backgroundBrush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(11, 17, 32),
                Color.FromArgb(15, 23, 42),
                LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(backgroundBrush, ClientRectangle);
        }

        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            try
            {
                AiResponse response = _aiGateway.ProcessPrompt(txtPrompt.Text);
                DisplayResponse(response);
            }
            catch (ArgumentException validationException)
            {
                DisplayError("Validation error: " + validationException.Message);
            }
            catch (Exception unexpectedException)
            {
                DisplayError("Unexpected error: " + unexpectedException.Message);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e) => ResetForm();

        private void txtPrompt_TextChanged(object? sender, EventArgs e) => UpdateCharacterCount();
        private void txtPrompt_Enter(object? sender, EventArgs e) =>
            pnlPromptInputWrap.BorderColor = InputBorderFocusedColor;
        private void txtPrompt_Leave(object? sender, EventArgs e) =>
            pnlPromptInputWrap.BorderColor = InputBorderDefaultColor;

        private void txtPrompt_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnGenerate.PerformClick();
            }
        }

        private void pnlStatusIcon_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color iconColor = _isStatusSuccess ? SuccessTextColor : ErrorTextColor;
            var circleBounds = new RectangleF(1f, 1f, 18f, 18f);

            using var pen = new Pen(iconColor, 1.8f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            graphics.DrawEllipse(pen, circleBounds);

            if (_isStatusSuccess)
            {
                PointF[] checkPoints =
                {
                    new PointF(6f, 10.2f),
                    new PointF(9f, 13.2f),
                    new PointF(14.2f, 7.2f)
                };
                graphics.DrawLines(pen, checkPoints);
            }
            else
            {
                graphics.DrawLine(pen, 10f, 5.8f, 10f, 10.8f);
                using var dotBrush = new SolidBrush(iconColor);
                graphics.FillEllipse(dotBrush, 8.9f, 12.8f, 2.2f, 2.2f);
            }
        }

        private void DisplayResponse(AiResponse response)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            lblEmptyOutputHint.Visible = false;
            txtOutput.Visible = true;
            txtOutput.ForeColor = OutputBodyTextColor;
            txtOutput.Text = FormatResponseText(response.Output);

            if (response.Success)
            {
                lblOutputMeta.Text = $"Completed at {timestamp}  ·  {ActiveModeLabel}";
                pnlOutputCard.AccentColor = EmeraldAccentColor;
                pnlOutputCard.BorderColor = Color.FromArgb(20, 83, 65);
                badgeOutputState.Text = "READY";
                badgeOutputState.FillColor = SuccessFillColor;
                badgeOutputState.BorderColor = SuccessBorderColor;
                badgeOutputState.ForeColor = SuccessTextColor;
                badgeOutputState.DotColor = EmeraldAccentColor;
                badgeOutputState.Visible = true;
                ShowStatus("Success", isSuccess: true);
            }
            else
            {
                lblOutputMeta.Text = $"Failed at {timestamp}  ·  {ActiveModeLabel}";
                pnlOutputCard.AccentColor = RoseAccentColor;
                pnlOutputCard.BorderColor = ErrorBorderColor;
                badgeOutputState.Text = "ERROR";
                badgeOutputState.FillColor = ErrorFillColor;
                badgeOutputState.BorderColor = ErrorBorderColor;
                badgeOutputState.ForeColor = ErrorTextColor;
                badgeOutputState.DotColor = RoseAccentColor;
                badgeOutputState.Visible = true;
                ShowStatus("AI error", isSuccess: false);
            }
        }

        private void DisplayError(string message)
        {
            txtOutput.Clear();
            txtOutput.Visible = false;
            lblEmptyOutputHint.Text = "Fix the validation issue above and try again.";
            lblEmptyOutputHint.Visible = true;
            lblOutputMeta.Text = "No response generated";
            pnlOutputCard.AccentColor = RoseAccentColor;
            pnlOutputCard.BorderColor = Color.FromArgb(95, 29, 46);
            badgeOutputState.Visible = false;
            ShowStatus(message, isSuccess: false);
        }

        private void ResetForm()
        {
            txtPrompt.Clear();
            txtOutput.Clear();
            ApplyIdleState();
            UpdateCharacterCount();
            txtPrompt.Focus();
        }

        private void ApplyIdleState()
        {
            lblOutputMeta.Text = "Waiting for a prompt...";
            lblEmptyOutputHint.Text = "Your AI response will appear here once you submit a prompt.";
            lblEmptyOutputHint.Visible = true;
            txtOutput.Visible = false;
            txtOutput.ForeColor = OutputPlaceholderColor;
            pnlOutputCard.AccentColor = NeutralAccentColor;
            pnlOutputCard.BorderColor = CardBorderDefaultColor;
            badgeOutputState.Visible = false;
            lblStatus.Text = string.Empty;
            pnlStatusBar.Visible = false;
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            _isStatusSuccess = isSuccess;
            lblStatus.Text = message;
            lblStatus.ForeColor = isSuccess ? SuccessTextColor : ErrorTextColor;
            pnlStatusBar.FillColor = isSuccess ? SuccessFillColor : ErrorFillColor;
            pnlStatusBar.BorderColor = isSuccess ? SuccessBorderColor : ErrorBorderColor;
            pnlStatusBar.Visible = true;
            pnlStatusIcon.Invalidate();
        }

        private void UpdateCharacterCount()
        {
            int currentLength = txtPrompt.Text.Length;
            badgeCharCount.Text = $"{currentLength} / {MaxPromptLength}";
            barPromptLength.Value = currentLength;

            if (currentLength > MaxPromptLength)
            {
                badgeCharCount.FillColor = CounterErrorFillColor;
                badgeCharCount.BorderColor = ErrorBorderColor;
                badgeCharCount.ForeColor = CounterErrorTextColor;
                barPromptLength.FillColor = RoseAccentColor;
            }
            else if (currentLength >= WarningPromptThreshold)
            {
                badgeCharCount.FillColor = CounterWarningFillColor;
                badgeCharCount.BorderColor = AmberAccentColor;
                badgeCharCount.ForeColor = CounterWarningTextColor;
                barPromptLength.FillColor = AmberAccentColor;
            }
            else
            {
                badgeCharCount.FillColor = CounterNormalFillColor;
                badgeCharCount.BorderColor = InputBorderDefaultColor;
                badgeCharCount.ForeColor = CounterNormalTextColor;
                barPromptLength.FillColor = IndigoAccentColor;
            }
        }

        private static string FormatResponseText(string rawOutput)
        {
            const string responsePrefix = "[AI RESPONSE] ";
            string trimmedOutput = rawOutput.Trim();
            if (trimmedOutput.StartsWith(responsePrefix, StringComparison.Ordinal))
                return trimmedOutput.Substring(responsePrefix.Length);
            return trimmedOutput;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }
    }
}