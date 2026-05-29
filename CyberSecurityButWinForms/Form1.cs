//using CyberSecurityButWinForms.Models;
using CyberSecurityButWinForms.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

 using CyberSecurityBotWinForms.Models;
using CyberSecurityBotWinForms.Services;
using System.Media;

namespace CyberSecurityBotWinForms
{
    public partial class Form1 : Form
    {
        private UserProfile user;
        private ResponseService responseService;
        private RichTextBox txtChatHistory;
        private TextBox txtUserInput;
        private Button btnSend;
        private Button btnExit;
        private Label lblTitle;
        private Panel pnlArt;
        private Label lblArt;
        private Label lblStatus;

        public Form1()
        {
            InitializeComponent();
            LoadArt();
            PlayGreeting();
            InitializeChat();
        }

        private void InitializeComponent()
        {
            this.txtChatHistory = new RichTextBox();
            this.txtUserInput = new TextBox();
            this.btnSend = new Button();
            this.btnExit = new Button();
            this.lblTitle = new Label();
            this.pnlArt = new Panel();
            this.lblArt = new Label();
            this.lblStatus = new Label();
            this.pnlArt.SuspendLayout();
            this.SuspendLayout();

            // Form settings
            this.Text = "Cybersecurity Awareness Bot";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.ForeColor = Color.White;

            // Title Label
            lblTitle.Text = "🔒 CYBERSECURITY AWARENESS BOT 🔒";
            lblTitle.Font = new Font("Consolas", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.Cyan;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 50;

            // Art Panel
            pnlArt.Dock = DockStyle.Top;
            pnlArt.Height = 120;
            pnlArt.BackColor = Color.FromArgb(20, 20, 40);
            pnlArt.Controls.Add(lblArt);

            lblArt.Text = @"
    ╔════════════════════════════════════════╗
    ║     [🤖]  SYSTEM ONLINE  [🔒]         ║
    ║     THREAT MONITOR | AWARENESS ACTIVE ║
    ╚════════════════════════════════════════╝
         FIREWALL: ON    ENCRYPTION: OK    2FA: ENABLED";
            lblArt.Font = new Font("Consolas", 9, FontStyle.Bold);
            lblArt.ForeColor = Color.LimeGreen;
            lblArt.TextAlign = ContentAlignment.MiddleCenter;
            lblArt.Dock = DockStyle.Fill;

            // Status Label
            lblStatus.Text = "✅ BOT READY | Stay alert. Stay secure.";
            lblStatus.Dock = DockStyle.Top;
            lblStatus.Height = 30;
            lblStatus.BackColor = Color.DarkBlue;
            lblStatus.ForeColor = Color.White;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            // Chat History
            txtChatHistory.Dock = DockStyle.Fill;
            txtChatHistory.BackColor = Color.Black;
            txtChatHistory.ForeColor = Color.White;
            txtChatHistory.Font = new Font("Segoe UI", 10);
            txtChatHistory.ReadOnly = true;
            txtChatHistory.BorderStyle = BorderStyle.FixedSingle;

            // User Input Panel (Bottom)
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Bottom;
            inputPanel.Height = 60;
            inputPanel.BackColor = Color.FromArgb(30, 30, 30);

            txtUserInput.Dock = DockStyle.Fill;
            txtUserInput.BackColor = Color.Black;
            txtUserInput.ForeColor = Color.White;
            txtUserInput.Font = new Font("Segoe UI", 10);
            txtUserInput.BorderStyle = BorderStyle.FixedSingle;

            btnSend.Text = "Send";
            btnSend.BackColor = Color.DarkGreen;
            btnSend.ForeColor = Color.White;
            btnSend.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSend.Width = 80;
            btnSend.Dock = DockStyle.Right;
            btnSend.Click += BtnSend_Click;

            btnExit.Text = "Exit";
            btnExit.BackColor = Color.DarkRed;
            btnExit.ForeColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnExit.Width = 80;
            btnExit.Dock = DockStyle.Right;
            btnExit.Click += (s, e) => Application.Exit();

            inputPanel.Controls.Add(btnExit);
            inputPanel.Controls.Add(btnSend);
            inputPanel.Controls.Add(txtUserInput);

            // Add controls to form
            this.Controls.Add(txtChatHistory);
            this.Controls.Add(inputPanel);
            this.Controls.Add(lblStatus);
            this.Controls.Add(pnlArt);
            this.Controls.Add(lblTitle);

            this.pnlArt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void LoadArt()
        {
            // Art already in lblArt inside InitializeComponent
        }

        private void PlayGreeting()
        {
            try
            {
                string audioPath = Path.Combine(Application.StartupPath, "Assets", "greetings.wav");
                if (File.Exists(audioPath))
                {
                    using (SoundPlayer player = new SoundPlayer(audioPath))
                    {
                        player.Play();
                    }
                }
            }
            catch (Exception ex)
            {
                AppendMessage("[System]", $"Audio not played: {ex.Message}", Color.Gray);
            }
        }

        private void InitializeChat()
        {
            user = new UserProfile();
            responseService = new ResponseService();

            AppendMessage("Cybersecurity Bot", "Hello! Welcome to the CybersecurityBot.", Color.Cyan);
            AppendMessage("Cybersecurity Bot", "What is your name?", Color.Cyan);

            txtUserInput.Focus();
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            string userInput = txtUserInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                AppendMessage("System", "Please enter a message.", Color.Red);
                return;
            }

            AppendMessage(user.Name == string.Empty ? "You" : user.Name, userInput, Color.LightGreen);

            // If name not set yet
            if (string.IsNullOrEmpty(user.Name))
            {
                user.Name = userInput;
                AppendMessage("Cybersecurity Bot", $"Great to meet you, {user.Name}!", Color.Yellow);
                AppendMessage("Cybersecurity Bot", "You can ask about:\n- How are you?\n- What's your purpose?\n- What can I ask you about?\n- About password safety\n- What is phishing?\n- How to browse safely online?\nType 'exit' to close.", Color.Cyan);
                txtUserInput.Clear();
                return;
            }

            if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                AppendMessage("Cybersecurity Bot", $"Goodbye, {user.Name}. Stay safe and alert online!", Color.Magenta);
                btnSend.Enabled = false;
                txtUserInput.Enabled = false;
                return;
            }

            string response = responseService.GetResponse(userInput, user.Name);
            AppendMessage("Cybersecurity Bot", response, Color.White);

            txtUserInput.Clear();
            txtUserInput.Focus();
        }

        private void AppendMessage(string sender, string message, Color color)
        {
            txtChatHistory.SelectionStart = txtChatHistory.TextLength;
            txtChatHistory.SelectionLength = 0;

            txtChatHistory.SelectionColor = Color.Gray;
            txtChatHistory.AppendText($"[{DateTime.Now:HH:mm:ss}] ");

            txtChatHistory.SelectionColor = color;
            txtChatHistory.AppendText($"{sender}: ");
            txtChatHistory.SelectionColor = Color.White;
            txtChatHistory.AppendText($"{message}\n");

            txtChatHistory.ScrollToCaret();
        }
    }
}
