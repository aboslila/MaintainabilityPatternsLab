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
        private static readonly Color SuccessStatusColor = Color.SeaGreen;
        private static readonly Color ErrorStatusColor = Color.Firebrick;

        private readonly AiGatewayFacade _aiGateway;

        public Form1()
        {
            InitializeComponent();
            _aiGateway = CreateAiGateway();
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

        private void DisplayResponse(AiResponse response)
        {
            txtOutput.Text = response.Output;

            if (response.Success)
            {
                SetStatus("Success", SuccessStatusColor);
            }
            else
            {
                SetStatus("AI error", ErrorStatusColor);
            }
        }

        private void DisplayError(string message)
        {
            txtOutput.Clear();
            SetStatus(message, ErrorStatusColor);
        }

        private void ResetForm()
        {
            txtPrompt.Clear();
            txtOutput.Clear();
            SetStatus(string.Empty, SystemColors.ControlText);
            txtPrompt.Focus();
        }

        private void SetStatus(string message, Color textColor)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = textColor;
        }
    }
}
