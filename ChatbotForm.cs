using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

public class ChatbotForm : Form
{
    private readonly ChatbotLogic chatbotLogic;
    private readonly AudioManager audioManager;

    private RichTextBox chatHistory = null!;
    private TextBox inputBox = null!;
    private Button sendButton = null!;
    private Label nameValue = null!;
    private Label topicValue = null!;
    private Label lastTopicValue = null!;
    private Label sentimentValue = null!;
    private Label activeTasksValue = null!;
    private Label quizStatusValue = null!;
    private Label activityLogValue = null!;

    private readonly Color backgroundColour = Color.FromArgb(18, 25, 32);
    private readonly Color panelColour = Color.FromArgb(28, 39, 48);
    private readonly Color accentColour = Color.FromArgb(42, 177, 121);
    private readonly Color secondAccentColour = Color.FromArgb(77, 166, 255);
    private readonly Color textColour = Color.FromArgb(235, 241, 245);

    public ChatbotForm()
    {
        chatbotLogic = new ChatbotLogic();
        audioManager = new AudioManager();

        InitializeWindow();
        InitializeLayout();

        Load += ChatbotForm_Load;
        FormClosed += ChatbotForm_FormClosed;
    }

    private void InitializeWindow()
    {
        Text = "Cybersecurity Awareness Chatbot";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 680);
        Size = new Size(1100, 740);
        BackColor = backgroundColour;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);
    }

    private void InitializeLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = backgroundColour,
            Padding = new Padding(14)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        Controls.Add(root);

        root.Controls.Add(BuildHeader(), 0, 0);
        root.Controls.Add(BuildMainArea(), 0, 1);
        root.Controls.Add(BuildInputArea(), 0, 2);
    }

    private Control BuildHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = panelColour,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 12)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        header.Controls.Add(BuildLogoControl(), 0, 0);

        var titlePanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = panelColour
        };
        titlePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        titlePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        titlePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        titlePanel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "Cybersecurity Awareness Chatbot",
            ForeColor = textColour,
            Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        titlePanel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "Part 3 GUI with tasks, reminders, quiz support, NLP-style commands and an activity log",
            ForeColor = Color.FromArgb(190, 205, 214),
            Font = new Font("Segoe UI", 11.5F, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);

        titlePanel.Controls.Add(BuildTopicButtons(), 0, 2);
        header.Controls.Add(titlePanel, 1, 0);

        return header;
    }

    private Control BuildLogoControl()
    {
        string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ascii_art.png");
        if (File.Exists(logoPath))
        {
            return new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(12, 20, 25),
                Image = Image.FromFile(logoPath),
                SizeMode = PictureBoxSizeMode.Zoom,
                Margin = new Padding(0, 0, 14, 0)
            };
        }

        return new Label
        {
            Dock = DockStyle.Fill,
            Text = "  ____   __   __  ____  _____  ____\r\n / ___|  \\ \\ / / | __ )| ____||  _ \\\r\n| |       \\ V /  |  _ \\|  _|  | |_) |\r\n| |___     | |   | |_) | |___ |  _ <\r\n \\____|    |_|   |____/|_____||_| \\_\\\r\n\r\nCYBER SAFETY BOT",
            Font = new Font("Consolas", 9.5F, FontStyle.Regular),
            ForeColor = accentColour,
            BackColor = Color.FromArgb(12, 20, 25),
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 14, 0)
        };
    }

    private Control BuildTopicButtons()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = panelColour
        };

        foreach (string topic in chatbotLogic.Topics)
        {
            var button = new Button
            {
                Text = CultureLabel(topic),
                Tag = topic,
                Width = 112,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(38, 54, 66),
                Margin = new Padding(0, 4, 8, 4),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(65, 87, 100);
            button.Click += TopicButton_Click;
            panel.Controls.Add(button);
        }

        return panel;
    }

    private Control BuildMainArea()
    {
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = backgroundColour
        };
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270));

        chatHistory = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(10, 18, 23),
            ForeColor = textColour,
            Font = new Font("Segoe UI", 11F, FontStyle.Regular),
            DetectUrls = true,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(8)
        };

        main.Controls.Add(chatHistory, 0, 0);
        main.Controls.Add(BuildMemoryPanel(), 1, 0);
        return main;
    }

    private Control BuildMemoryPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 15,
            BackColor = panelColour,
            Padding = new Padding(14)
        };

        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        for (int i = 0; i < 14; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        }

        panel.Controls.Add(new Label
        {
            Text = "Session Status",
            ForeColor = textColour,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        nameValue = AddMemoryItem(panel, "Name", 1);
        topicValue = AddMemoryItem(panel, "Favourite topic", 3);
        lastTopicValue = AddMemoryItem(panel, "Last topic", 5);
        sentimentValue = AddMemoryItem(panel, "Sentiment", 7);
        activeTasksValue = AddMemoryItem(panel, "Open tasks", 9);
        quizStatusValue = AddMemoryItem(panel, "Quiz", 11);
        activityLogValue = AddMemoryItem(panel, "Activity entries", 13);

        return panel;
    }

    private Label AddMemoryItem(TableLayoutPanel panel, string heading, int row)
    {
        panel.Controls.Add(new Label
        {
            Text = heading,
            ForeColor = Color.FromArgb(160, 178, 188),
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            TextAlign = ContentAlignment.BottomLeft
        }, 0, row);

        var valueLabel = new Label
        {
            Text = "",
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
            TextAlign = ContentAlignment.TopLeft
        };
        panel.Controls.Add(valueLabel, 0, row + 1);
        return valueLabel;
    }

    private Control BuildInputArea()
    {
        var inputPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = backgroundColour,
            Padding = new Padding(0, 12, 0, 0)
        };
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));

        inputBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Regular),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(18, 25, 32),
            Margin = new Padding(0, 0, 10, 0)
        };
        inputBox.KeyDown += InputBox_KeyDown;

        sendButton = new Button
        {
            Dock = DockStyle.Fill,
            Text = "Send",
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
            BackColor = accentColour,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        sendButton.FlatAppearance.BorderColor = accentColour;
        sendButton.Click += SendButton_Click;

        inputPanel.Controls.Add(inputBox, 0, 0);
        inputPanel.Controls.Add(sendButton, 1, 0);
        return inputPanel;
    }

    private void ChatbotForm_Load(object? sender, EventArgs e)
    {
        string greetingPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");
        audioManager.PlayAudioAsync(greetingPath);

        ChatbotReply welcome = chatbotLogic.CreateWelcomeReply();
        AppendMessage("Bot", welcome.Response, accentColour);
        UpdateMemoryPanel(welcome);
        inputBox.Focus();
    }

    private void SendButton_Click(object? sender, EventArgs e)
    {
        SubmitMessage();
    }

    private void InputBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            SubmitMessage();
        }
    }

    private void TopicButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button button && button.Tag is string topic)
        {
            HandleUserMessage($"Tell me about {topic}");
        }
    }

    private void SubmitMessage()
    {
        string message = inputBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        inputBox.Clear();
        HandleUserMessage(message);
    }

    private void HandleUserMessage(string message)
    {
        AppendMessage("You", message, secondAccentColour);
        ChatbotReply reply = chatbotLogic.ProcessUserInput(message);
        AppendMessage("Bot", reply.Response, accentColour);
        UpdateMemoryPanel(reply);

        if (reply.ShouldClose)
        {
            Close();
        }
    }

    private void AppendMessage(string speaker, string message, Color colour)
    {
        chatHistory.SelectionStart = chatHistory.TextLength;
        chatHistory.SelectionLength = 0;
        chatHistory.SelectionColor = colour;
        chatHistory.SelectionFont = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        chatHistory.AppendText($"{speaker}: ");

        chatHistory.SelectionColor = textColour;
        chatHistory.SelectionFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        chatHistory.AppendText(message + Environment.NewLine + Environment.NewLine);
        chatHistory.ScrollToCaret();
    }

    private void UpdateMemoryPanel(ChatbotReply reply)
    {
        nameValue.Text = reply.UserName;
        topicValue.Text = reply.FavouriteTopic;
        lastTopicValue.Text = reply.LastTopic;
        sentimentValue.Text = reply.Sentiment;
        activeTasksValue.Text = reply.ActiveTaskCount.ToString();
        quizStatusValue.Text = reply.QuizStatus;
        activityLogValue.Text = reply.ActivityLogCount.ToString();
    }

    private void ChatbotForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        audioManager.Dispose();
    }

    private static string CultureLabel(string value)
    {
        return string.Join(" ", value.Split(' ').Select(part => char.ToUpperInvariant(part[0]) + part.Substring(1)));
    }
}
