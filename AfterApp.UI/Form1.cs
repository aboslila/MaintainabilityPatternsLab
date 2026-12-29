using System;
using System.Drawing;
using System.Windows.Forms;
using AfterApp.Facade;
using AfterApp.Factories;
using AfterApp.Interfaces;

namespace AfterApp.UI
{
    public partial class Form1 : Form
    {
        private const int MaxPromptLength = 100;

        private static readonly Color CardBorderColor = Color.FromArgb(203, 213, 225);
        private static readonly Color NeutralAccentColor = Color.FromArgb(203, 213, 225);
        private static readonly Color SuccessAccentColor = Color.FromArgb(16, 185, 129);
        private static readonly Color SuccessBackgroundColor = Color.FromArgb(236, 253, 245);
        private static readonly Color SuccessTextColor = Color.FromArgb(4, 120, 87);
        private static readonly Color ErrorAccentColor = Color.FromArgb(220, 38, 38);
        private static readonly Color ErrorBackgroundColor = Color.FromArgb(254, 242, 242);
        private static readonly Color ErrorTextColor = Color.FromArgb(185, 28, 28);
        private static readonly Color WarningTextColor = Color.FromArgb(180, 83, 9);
        private static readonly Color MutedTextColor = Color.FromArgb(100, 116, 139);
        private static readonly Color EmptyOutputTextColor = Color.FromArgb(148, 163, 184);
        private static readonly Color OutputTextColor = Color.FromArgb(15, 23, 42);

        private readonly AiGatewayFacade _aiGateway;

        public Form1()
        {
            InitializeComponent();
            _aiGateway = CreateAiGateway();
            UpdateCharacterCount();
            ApplyIdleState();
        }

        private static AiGatewayFacade CreateAiGateway()
        {
            IAiService productionService = AiServiceFactory.CreateProduction();
            return new AiGatewayFacade(productionService);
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

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ResetForm();
        }

        private void txtPrompt_TextChanged(object? sender, EventArgs e)
        {
            UpdateCharacterCount();
        }

        private void CardPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel)
            {
                return;
            }

            using var borderPen = new Pen(CardBorderColor, 1);
            var borderBounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            e.Graphics.DrawRectangle(borderPen, borderBounds);
        }

        private void DisplayResponse(AiResponse response)
        {
            txtOutput.ForeColor = OutputTextColor;
            txtOutput.Text = FormatResponseText(response.Output);

            string timestamp = DateTime.Now.ToString("HH:mm:ss");

            if (response.Success)
            {
                lblOutputMeta.Text = $"Completed at {timestamp}  ·  Offline Mock Pipeline";
                pnlOutputAccent.BackColor = SuccessAccentColor;
                SetStatus("Success", SuccessTextColor, SuccessBackgroundColor);
            }
            else
            {
                lblOutputMeta.Text = $"Failed at {timestamp}";
                pnlOutputAccent.BackColor = ErrorAccentColor;
                SetStatus("AI error", ErrorTextColor, ErrorBackgroundColor);
            }
        }

        private void DisplayError(string message)
        {
            txtOutput.Clear();
            lblOutputMeta.Text = "No response generated";
            pnlOutputAccent.BackColor = ErrorAccentColor;
            SetStatus(message, ErrorTextColor, ErrorBackgroundColor);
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
            txtOutput.ForeColor = EmptyOutputTextColor;
            pnlOutputAccent.BackColor = NeutralAccentColor;
            SetStatus(string.Empty, MutedTextColor, BackColor);
            pnlStatusBar.Visible = false;
        }

        private void SetStatus(string message, Color textColor, Color backgroundColor)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = textColor;
            pnlStatusBar.BackColor = backgroundColor;
            pnlStatusBar.Visible = !string.IsNullOrEmpty(message);
        }

        private void UpdateCharacterCount()
        {
            int currentLength = txtPrompt.Text.Length;
            lblCharCount.Text = $"{currentLength} / {MaxPromptLength}";

            if (currentLength > MaxPromptLength)
            {
                lblCharCount.ForeColor = ErrorTextColor;
            }
            else if (currentLength >= 85)
            {
                lblCharCount.ForeColor = WarningTextColor;
            }
            else
            {
                lblCharCount.ForeColor = MutedTextColor;
            }
        }

        private static string FormatResponseText(string rawOutput)
        {
            const string responsePrefix = "[AI RESPONSE] ";
            string trimmedOutput = rawOutput.Trim();

            if (trimmedOutput.StartsWith(responsePrefix, StringComparison.Ordinal))
            {
                return trimmedOutput.Substring(responsePrefix.Length);
            }

            return trimmedOutput;
        }
    }
}
