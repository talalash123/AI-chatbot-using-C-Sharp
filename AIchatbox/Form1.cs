using System;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIchatbox
{
    public partial class Form1 : Form
    {
        private Panel pnlHeader;
        private Panel pnlInputArea;
        private TextBox txtInput;
        private Button btnAsk;
        private RichTextBox rtbOutput;
        private Label lblStatus;
        private Button btnClear;

        private static readonly HttpClient client = new HttpClient();
        private List<object> conversationHistory = new List<object>();

        // ✅ Paste your Groq API key here
        private const string API_KEY = "YOUR_API_KEY_HERE";
        private const string API_URL = "https://api.groq.com/openai/v1/chat/completions";

        // Modern Colors
        Color ClrBackground = Color.FromArgb(32, 33, 35);
        Color ClrInputBg = Color.FromArgb(64, 65, 79);
        Color ClrAccent = Color.FromArgb(16, 163, 127); // ChatGPT Green
        Color ClrText = Color.FromArgb(236, 236, 241);

        public Form1()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            // Form Settings
            this.Text = "  AI Assistant - Llama 3";
            this.Size = new Size(700, 750);
            this.BackColor = ClrBackground;
            this.ForeColor = ClrText;
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Header Panel
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(45, 45, 50) };
            Label lblTitle = new Label
            {
                Text = "Groq AI Assistant",
                Font = new Font("Segoe UI Semibold", 14),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // Output Chat Window
            rtbOutput = new RichTextBox
            {
                Location = new Point(20, 80),
                Size = new Size(645, 500),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = ClrBackground,
                ForeColor = ClrText,
                Font = new Font("Segoe UI", 11),
                Padding = new Padding(10)
            };
            this.Controls.Add(rtbOutput);

            // Input Area Panel
            pnlInputArea = new Panel { Dock = DockStyle.Bottom, Height = 120, BackColor = Color.FromArgb(45, 45, 50) };
            this.Controls.Add(pnlInputArea);

            txtInput = new TextBox
            {
                Location = new Point(20, 20),
                Size = new Size(480, 40),
                Multiline = true,
                BackColor = ClrInputBg,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11)
            };
            pnlInputArea.Controls.Add(txtInput);

            btnAsk = new Button
            {
                Text = "Send",
                Location = new Point(515, 20),
                Size = new Size(130, 40),
                BackColor = ClrAccent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAsk.FlatAppearance.BorderSize = 0;
            btnAsk.Click += BtnAsk_Click;
            pnlInputArea.Controls.Add(btnAsk);

            lblStatus = new Label
            {
                Text = "● System Ready",
                ForeColor = Color.Gray,
                Location = new Point(20, 75),
                AutoSize = true
            };
            pnlInputArea.Controls.Add(lblStatus);

            btnClear = new Button
            {
                Text = "Clear Chat",
                Location = new Point(515, 70),
                Size = new Size(130, 30),
                BackColor = Color.Transparent,
                ForeColor = Color.Gray,
                FlatStyle = FlatStyle.Flat
            };
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.Click += (s, e) => { rtbOutput.Clear(); conversationHistory.Clear(); };
            pnlInputArea.Controls.Add(btnClear);

            this.AcceptButton = btnAsk;
        }

        private void AppendMessage(string role, string message)
        {
            bool isUser = role == "You";

            rtbOutput.SelectionStart = rtbOutput.TextLength;
            rtbOutput.SelectionLength = 0;

            // Role Header
            rtbOutput.SelectionFont = new Font("Segoe UI Bold", 10);
            rtbOutput.SelectionColor = isUser ? Color.FromArgb(173, 216, 230) : ClrAccent;
            rtbOutput.AppendText($"\n {role.ToUpper()}\n");

            // Message Body
            rtbOutput.SelectionFont = new Font("Segoe UI", 11);
            rtbOutput.SelectionColor = Color.White;
            rtbOutput.SelectionIndent = 10; // Simple padding
            rtbOutput.AppendText(message + "\n");
            rtbOutput.SelectionIndent = 0;

            rtbOutput.ScrollToCaret();
        }

        private async void BtnAsk_Click(object sender, EventArgs e)
        {
            string userInput = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(userInput)) return;

            btnAsk.Enabled = false;
            lblStatus.Text = "● AI is typing...";
            lblStatus.ForeColor = ClrAccent;

            AppendMessage("You", userInput);
            txtInput.Clear();

            conversationHistory.Add(new { role = "user", content = userInput });

            try
            {
                var requestData = new
                {
                    model = "llama-3.1-8b-instant",
                    messages = conversationHistory
                };

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + API_KEY);

                string json = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(API_URL, content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic data = JsonConvert.DeserializeObject(result);
                    string reply = data.choices[0].message.content;

                    conversationHistory.Add(new { role = "assistant", content = reply });
                    AppendMessage("AI", reply);

                    lblStatus.Text = "● Ready";
                    lblStatus.ForeColor = Color.Gray;
                }
                else
                {
                    AppendMessage("Error", "Failed to get response.");
                }
            }
            catch (Exception ex)
            {
                AppendMessage("Error", ex.Message);
            }
            finally
            {
                btnAsk.Enabled = true;
                txtInput.Focus();
            }
        }
    }
}