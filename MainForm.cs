// ============================================================
//  MainForm.cs – GUI Interface (Part 2 + Part 3 enhancements)
// ============================================================
//
//  ENHANCED with:
//    Task 2 – Cybersecurity Mini-Game (Quiz) via QuizEngine
//    Task 3 – NLP Simulation via NlpProcessor
//    Task 4 – Activity Log via ActivityLog
//
//  All Part 1 + Part 2 features are preserved and extended.
// ============================================================

using System.Drawing.Text;
using System.Media;

namespace CybersecurityAwarenessBot
{
    public class MainForm : Form
    {
        // =================================================================
        //  Core Logic Objects
        // =================================================================
        private readonly ChatbotMemory  _memory         = new();
        private readonly ResponseEngine _responseEngine;
        private readonly QuizEngine     _quiz           = new();
        private readonly ActivityLog    _activityLog    = new();
        private readonly TaskManager    _taskManager    = new();

        // =================================================================
        //  UI Controls
        // =================================================================
        private Panel       _headerPanel    = null!;
        private Label       _logoLabel      = null!;
        private Label       _subtitleLabel  = null!;
        private RichTextBox _chatDisplay    = null!;
        private TextBox     _inputBox       = null!;
        private Button      _sendButton     = null!;
        private Button      _clearButton    = null!;
        private Button      _helpButton     = null!;
        private Button      _quizButton     = null!;
        private Button      _logButton      = null!;
        private Panel       _inputPanel     = null!;
        private Panel       _sidePanel      = null!;
        private Label       _memoryLabel    = null!;
        private Label       _sentimentLabel = null!;
        private Label       _logSummaryLabel = null!;
        private Panel       _statusBar      = null!;
        private Label       _statusLabel    = null!;

        // =================================================================
        //  Colours (dark cybersecurity theme)
        // =================================================================
        private static readonly Color BgDark       = Color.FromArgb(18,  20,  30);
        private static readonly Color BgMid        = Color.FromArgb(26,  30,  44);
        private static readonly Color BgPanel      = Color.FromArgb(32,  36,  52);
        private static readonly Color AccentCyan   = Color.FromArgb(0,   210, 200);
        private static readonly Color AccentGreen  = Color.FromArgb(57,  255, 130);
        private static readonly Color AccentAmber  = Color.FromArgb(255, 195, 0);
        private static readonly Color AccentPurple = Color.FromArgb(180, 120, 255);
        private static readonly Color TextPrimary  = Color.FromArgb(220, 225, 240);
        private static readonly Color TextSecond   = Color.FromArgb(130, 140, 160);
        private static readonly Color BotMsgColour = Color.FromArgb(90,  200, 255);
        private static readonly Color UserMsgColor = AccentGreen;
        private static readonly Color BorderColour = Color.FromArgb(45,  55,  75);
        private static readonly Color QuizColour   = Color.FromArgb(255, 180, 50);

        // =================================================================
        //  State flags
        // =================================================================
        private bool _awaitingName       = true;
        private bool _awaitingQuizAnswer = false;

        // =================================================================
        //  Constructor
        // =================================================================
        public MainForm()
        {
            _responseEngine = new ResponseEngine(_memory);
            InitializeComponent();
            ShowGreeting();
            VoiceGreeting.PlayAsync();
        }

        // =================================================================
        //  UI Initialisation
        // =================================================================
        private void InitializeComponent()
        {
            SuspendLayout();

            Text          = "Cybersecurity Awareness Bot  |  Stay Safe Online";
            Size          = new Size(1050, 720);
            MinimumSize   = new Size(820, 580);
            BackColor     = BgDark;
            ForeColor     = TextPrimary;
            Font          = new Font("Segoe UI", 10f);
            StartPosition = FormStartPosition.CenterScreen;

            // ── Header ──────────────────────────────────────────────────────
            _headerPanel = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 110,
                BackColor = BgMid,
                Padding   = new Padding(16, 10, 16, 10)
            };

            _logoLabel = new Label
            {
                Text      = "🛡  CYBERSECURITY AWARENESS BOT",
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = AccentCyan,
                AutoSize  = true,
                Location  = new Point(16, 14)
            };

            _subtitleLabel = new Label
            {
                Text      = "  ██████╗██╗   ██╗██████╗ ███████╗██████╗  | " +
                            "Stay Safe · Stay Informed · Stay Secure",
                Font      = new Font("Courier New", 8f),
                ForeColor = Color.FromArgb(0, 140, 135),
                AutoSize  = true,
                Location  = new Point(16, 50)
            };

            var tagLine = new Label
            {
                Text      = "Your personal guide to staying safe in South Africa's digital landscape.",
                Font      = new Font("Segoe UI", 9f, FontStyle.Italic),
                ForeColor = TextSecond,
                AutoSize  = true,
                Location  = new Point(18, 82)
            };

            _headerPanel.Controls.AddRange(new Control[] { _logoLabel, _subtitleLabel, tagLine });

            // ── Side Panel ──────────────────────────────────────────────────
            _sidePanel = new Panel
            {
                Dock      = DockStyle.Right,
                Width     = 230,
                BackColor = BgPanel,
                Padding   = new Padding(12)
            };

            var sideTitle = new Label
            {
                Text      = "BOT MEMORY",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AccentAmber,
                Dock      = DockStyle.Top,
                Height    = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _memoryLabel = new Label
            {
                Text      = "Nothing stored yet.\nTell me your name\nto get started.",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = TextSecond,
                Dock      = DockStyle.Top,
                Height    = 80,
                Padding   = new Padding(0, 4, 0, 0)
            };

            var div1 = MakeDivider();

            var sentimentTitle = new Label
            {
                Text      = "MOOD DETECTED",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AccentAmber,
                Dock      = DockStyle.Top,
                Height    = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _sentimentLabel = new Label
            {
                Text      = "😐  Neutral",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = TextSecond,
                Dock      = DockStyle.Top,
                Height    = 30
            };

            var div2 = MakeDivider();

            // Activity log summary label (Task 4)
            var logTitle = new Label
            {
                Text      = "ACTIVITY SUMMARY",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AccentAmber,
                Dock      = DockStyle.Top,
                Height    = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _logSummaryLabel = new Label
            {
                Text      = "Tasks: 0  |  Reminders: 0\nQuizzes: 0",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = TextSecond,
                Dock      = DockStyle.Top,
                Height    = 44,
                Padding   = new Padding(0, 4, 0, 0)
            };

            var div3 = MakeDivider();

            var topicsTitle = new Label
            {
                Text      = "QUICK TOPICS",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AccentAmber,
                Dock      = DockStyle.Top,
                Height    = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            string[] quickTopics = { "Passwords", "Phishing", "Scams", "Privacy", "Malware", "VPN", "2FA" };
            var topicFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Top,
                Height        = 170,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true,
                BackColor     = BgPanel
            };

            foreach (string topic in quickTopics)
            {
                string t   = topic;
                var btn    = new Button
                {
                    Text      = t,
                    Font      = new Font("Segoe UI", 8f),
                    ForeColor = AccentCyan,
                    BackColor = Color.FromArgb(40, 50, 70),
                    FlatStyle = FlatStyle.Flat,
                    Margin    = new Padding(2),
                    Size      = new Size(95, 26),
                    Cursor    = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(60, 80, 110);
                btn.Click += (_, _) => SendMessage($"Tell me about {t}");
                topicFlow.Controls.Add(btn);
            }

            // Stack bottom-to-top (DockStyle.Top reverses visual order)
            _sidePanel.Controls.Add(topicFlow);
            _sidePanel.Controls.Add(topicsTitle);
            _sidePanel.Controls.Add(div3);
            _sidePanel.Controls.Add(_logSummaryLabel);
            _sidePanel.Controls.Add(logTitle);
            _sidePanel.Controls.Add(div2);
            _sidePanel.Controls.Add(_sentimentLabel);
            _sidePanel.Controls.Add(sentimentTitle);
            _sidePanel.Controls.Add(div1);
            _sidePanel.Controls.Add(_memoryLabel);
            _sidePanel.Controls.Add(sideTitle);

            // ── Chat Display ───────────────────────────────────────────────
            _chatDisplay = new RichTextBox
            {
                Dock        = DockStyle.Fill,
                ReadOnly    = true,
                BackColor   = BgDark,
                ForeColor   = TextPrimary,
                Font        = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.None,
                ScrollBars  = RichTextBoxScrollBars.Vertical,
                Padding     = new Padding(8),
                WordWrap    = true
            };

            // ── Input Panel ────────────────────────────────────────────────
            _inputPanel = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 56,
                BackColor = BgMid,
                Padding   = new Padding(10, 8, 10, 8)
            };

            _inputBox = new TextBox
            {
                Font        = new Font("Segoe UI", 10.5f),
                BackColor   = Color.FromArgb(30, 35, 50),
                ForeColor   = TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Dock        = DockStyle.Fill
            };
            _inputBox.KeyDown += InputBox_KeyDown;

            _sendButton = new Button
            {
                Text      = "Send  ▶",
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = AccentCyan,
                ForeColor = BgDark,
                FlatStyle = FlatStyle.Flat,
                Dock      = DockStyle.Right,
                Width     = 90,
                Cursor    = Cursors.Hand
            };
            _sendButton.FlatAppearance.BorderSize = 0;
            _sendButton.Click += SendButton_Click;

            _clearButton = new Button
            {
                Text      = "Clear",
                Font      = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(50, 55, 75),
                ForeColor = TextSecond,
                FlatStyle = FlatStyle.Flat,
                Dock      = DockStyle.Right,
                Width     = 60,
                Cursor    = Cursors.Hand
            };
            _clearButton.FlatAppearance.BorderColor = BorderColour;
            _clearButton.Click += (_, _) => { _chatDisplay.Clear(); ShowGreeting(); };

            _helpButton = new Button
            {
                Text      = "Help",
                Font      = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(50, 55, 75),
                ForeColor = AccentAmber,
                FlatStyle = FlatStyle.Flat,
                Dock      = DockStyle.Right,
                Width     = 55,
                Cursor    = Cursors.Hand
            };
            _helpButton.FlatAppearance.BorderColor = BorderColour;
            _helpButton.Click += (_, _) => SendMessage("help");

            // ── Quiz shortcut button (Task 2) ──────────────────────────────
            _quizButton = new Button
            {
                Text      = "🎮 Quiz",
                Font      = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(70, 50, 20),
                ForeColor = QuizColour,
                FlatStyle = FlatStyle.Flat,
                Dock      = DockStyle.Right,
                Width     = 68,
                Cursor    = Cursors.Hand
            };
            _quizButton.FlatAppearance.BorderColor = Color.FromArgb(100, 70, 20);
            _quizButton.Click += (_, _) => SendMessage("quiz");

            // ── Log shortcut button (Task 4) ───────────────────────────────
            _logButton = new Button
            {
                Text      = "📜 Log",
                Font      = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(30, 50, 60),
                ForeColor = AccentPurple,
                FlatStyle = FlatStyle.Flat,
                Dock      = DockStyle.Right,
                Width     = 62,
                Cursor    = Cursors.Hand
            };
            _logButton.FlatAppearance.BorderColor = Color.FromArgb(50, 70, 90);
            _logButton.Click += (_, _) => SendMessage("show activity log");

            _inputPanel.Controls.Add(_inputBox);
            _inputPanel.Controls.Add(_sendButton);
            _inputPanel.Controls.Add(_clearButton);
            _inputPanel.Controls.Add(_helpButton);
            _inputPanel.Controls.Add(_quizButton);
            _inputPanel.Controls.Add(_logButton);

            // ── Status Bar ─────────────────────────────────────────────────
            _statusBar = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 22,
                BackColor = Color.FromArgb(15, 17, 26)
            };
            _statusLabel = new Label
            {
                Text      = "  🟢 Connected  |  Type your name to begin",
                Font      = new Font("Segoe UI", 8f),
                ForeColor = TextSecond,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _statusBar.Controls.Add(_statusLabel);

            // ── Assemble ───────────────────────────────────────────────────
            Controls.Add(_chatDisplay);
            Controls.Add(_sidePanel);
            Controls.Add(_inputPanel);
            Controls.Add(_statusBar);
            Controls.Add(_headerPanel);

            ResumeLayout(true);
            _inputBox.Focus();
        }

        // =================================================================
        //  Greeting
        // =================================================================
        private void ShowGreeting()
        {
            _awaitingName       = true;
            _awaitingQuizAnswer = false;
            UpdateStatus("Waiting for your name...");

            AppendLine("");
            AppendLine("  ██████╗██╗   ██╗██████╗ ███████╗██████╗ ", AccentCyan, bold: true);
            AppendLine(" ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗", AccentCyan, bold: true);
            AppendLine(" ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝", AccentCyan, bold: true);
            AppendLine(" ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗", AccentCyan, bold: true);
            AppendLine(" ╚██████╗   ██║   ██████╔╝███████╗██║  ██║", AccentCyan, bold: true);
            AppendLine("  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝", AccentCyan, bold: true);
            AppendLine("");
            AppendLine("  Cybersecurity Awareness Bot  –  Keeping South Africa Safe Online",
                       AccentAmber, bold: true);
            AppendLine("  ─────────────────────────────────────────────────────────────",
                       BorderColour);
            AppendLine("");
            AppendBotMessage("Hello! Welcome to the Cybersecurity Awareness Bot.\n" +
                             "I am here to help you stay safe in the digital world.\n\n" +
                             "Please enter your name to get started:");
        }

        // =================================================================
        //  Event Handlers
        // =================================================================
        private void InputBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendButton_Click(sender, e);
            }
        }

        private void SendButton_Click(object? sender, EventArgs e)
        {
            string input = _inputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;
            _inputBox.Clear();

            if (_awaitingName)
            {
                CollectName(input);
                return;
            }

            SendMessage(input);
        }

        // =================================================================
        //  Name Collection
        // =================================================================
        private void CollectName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                AppendBotMessage("Name cannot be empty. Please enter your name to continue.");
                return;
            }

            string name      = char.ToUpper(input[0]) + input[1..].ToLower();
            _memory.UserName = name;
            _awaitingName    = false;

            AppendUserMessage(input);
            AppendLine("");
            AppendBotMessage($"Great to meet you, {name}! 🎉\n\n" +
                             $"I'll remember your name throughout our conversation.\n\n" +
                             $"Here's what I can do for you:\n" +
                             $"  🔐  Answer cybersecurity questions (type any topic)\n" +
                             $"  🎮  Run the Cybersecurity Quiz (type 'quiz' or click 🎮 Quiz)\n" +
                             $"  📋  Manage your security tasks (e.g. 'Add a task to enable 2FA')\n" +
                             $"  ⏰  Set reminders (e.g. 'Remind me to update my password')\n" +
                             $"  📜  Show activity log (type 'show activity log' or click 📜 Log)\n" +
                             $"  🧠  Understand natural phrases (I recognise many ways of asking)\n\n" +
                             $"Type 'help' for the full command list, or just start chatting!");

            _activityLog.LogSystem($"Session started — user: {name}");
            UpdateMemoryPanel();
            UpdateLogSummary();
            UpdateStatus($"Chatting as {name}");
        }

        // =================================================================
        //  Message Dispatch (NLP-first, Task 3)
        // =================================================================
        private void SendMessage(string userText)
        {
            // Exit detection
            if (_responseEngine.IsExitCommand(userText))
            {
                AppendUserMessage(userText);
                AppendBotMessage($"Goodbye, {_memory.UserName}! 👋\n\n" +
                                 "Stay safe online and remember:\n" +
                                 "  • Use strong, unique passwords\n" +
                                 "  • Enable 2FA on all accounts\n" +
                                 "  • Stay alert for phishing and scams\n\n" +
                                 "Thanks for using the Cybersecurity Awareness Bot!");
                _activityLog.LogSystem("Session ended by user");
                UpdateStatus("Session ended. Press Clear to start again.");
                _sendButton.Enabled = false;
                _inputBox.Enabled   = false;
                return;
            }

            AppendUserMessage(userText);

            // ── Quiz answer handling (Task 2) ──────────────────────────────
            if (_awaitingQuizAnswer)
            {
                HandleQuizAnswer(userText);
                return;
            }

            // ── NLP analysis (Task 3) ──────────────────────────────────────
            NlpResult nlp = NlpProcessor.Analyse(userText);

            switch (nlp.Intent)
            {
                case UserIntent.StartQuiz:
                    StartQuiz();
                    return;

                case UserIntent.ShowLog:
                    bool showMore = userText.ToLower().Contains("more");
                    AppendBotMessage(_activityLog.GetRecentLog(showMore));
                    _activityLog.LogNlpAction("Viewed activity log");
                    UpdateLogSummary();
                    return;

                case UserIntent.ShowTasks:
                    AppendBotMessage(_taskManager.GetTaskList());
                    _activityLog.LogNlpAction("Viewed task list");
                    return;

                case UserIntent.AddTask:
                {
                    string taskName = nlp.ExtractedValue ?? userText;
                    if (string.IsNullOrWhiteSpace(taskName)) taskName = "New task";
                    var task = _taskManager.AddTask(taskName);
                    AppendBotMessage($"Task added: '{task.Name}'\n\n" +
                                     $"Would you like to set a reminder for this task?\n" +
                                     $"Say 'Remind me to {task.Name}' or just continue chatting.");
                    _activityLog.LogTaskAdded(task.Name);
                    _activityLog.LogNlpAction($"AddTask recognised from: \"{userText}\"");
                    UpdateLogSummary();
                    return;
                }

                case UserIntent.SetReminder:
                {
                    string reminderText = nlp.ExtractedValue ?? userText;
                    if (string.IsNullOrWhiteSpace(reminderText)) reminderText = "Security task";
                    string reminder = _taskManager.AddReminder(reminderText);
                    AppendBotMessage($"Reminder set for '{reminder}'.\n\n" +
                                     $"I've added it to your task list with a reminder. " +
                                     $"Type 'show tasks' to view all pending items.");
                    _activityLog.LogReminderSet(reminder);
                    _activityLog.LogNlpAction($"SetReminder recognised from: \"{userText}\"");
                    UpdateLogSummary();
                    return;
                }

                case UserIntent.MarkTaskDone:
                {
                    string fragment = nlp.ExtractedValue ?? userText;
                    bool success    = _taskManager.MarkComplete(fragment);
                    if (success)
                    {
                        AppendBotMessage($"✅ Task marked as completed! Great work staying on top of your cybersecurity.\n\n" +
                                         $"Type 'show tasks' to see your updated list.");
                        _activityLog.LogTaskCompleted(fragment);
                    }
                    else
                    {
                        AppendBotMessage($"I couldn't find an incomplete task matching '{fragment}'.\n" +
                                         $"Type 'show tasks' to see your current task list.");
                    }
                    UpdateLogSummary();
                    return;
                }

                case UserIntent.ShowMemory:
                    AppendBotMessage(_memory.GetMemorySummary());
                    return;

                case UserIntent.ShowHelp:
                    AppendBotMessage(BuildFullHelpMenu());
                    return;

                case UserIntent.CybersecurityTopic:
                case UserIntent.None:
                default:
                    // Check for "nlp examples" special command
                    if (userText.ToLower().Contains("nlp example"))
                    {
                        AppendBotMessage(NlpProcessor.GetNlpExamples());
                        return;
                    }
                    // Fall through to standard ResponseEngine
                    break;
            }

            // ── Standard response (sentiment + keyword matching) ───────────
            Sentiment sentiment = SentimentDetector.Detect(userText);
            UpdateSentimentPanel(sentiment);

            string response = _responseEngine.GetResponse(userText, sentiment);
            AppendBotMessage(response);

            // Log topic if NLP identified a cyber signal
            if (nlp.Intent == UserIntent.CybersecurityTopic && nlp.SubjectKeyword != null)
                _activityLog.LogTopicDiscussed(nlp.SubjectKeyword);

            UpdateMemoryPanel();
            UpdateLogSummary();
        }

        // =================================================================
        //  Task 2 – Quiz Methods
        // =================================================================

        private void StartQuiz()
        {
            _activityLog.LogQuizStarted();
            UpdateLogSummary();

            AppendLine("");
            AppendLine("  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━", QuizColour);
            AppendLine("    🎮  CYBERSECURITY MINI-GAME", QuizColour, bold: true);
            AppendLine("  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━", QuizColour);
            AppendLine("");

            AppendBotMessage("Welcome to the Cybersecurity Quiz! 🎮\n\n" +
                             $"You'll answer {_quiz.TotalQuestions} questions covering phishing, " +
                             "passwords, malware, privacy, and more.\n\n" +
                             "For multiple-choice questions: type A, B, C, or D\n" +
                             "For true/false questions: type True or False\n\n" +
                             "Let's begin! Good luck! 🍀");

            QuizQuestion q = _quiz.StartQuiz();
            _awaitingQuizAnswer = true;
            UpdateStatus($"Quiz in progress — Question 1/{_quiz.TotalQuestions}");
            DisplayQuizQuestion(q);
        }

        private void DisplayQuizQuestion(QuizQuestion q)
        {
            var sb = new System.Text.StringBuilder();

            sb.AppendLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine($"  Question {_quiz.QuestionNumber} of {_quiz.TotalQuestions}");
            sb.AppendLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine();
            sb.AppendLine($"  {q.QuestionText}");
            sb.AppendLine();

            foreach (var opt in q.Options)
                sb.AppendLine($"  {opt.Key})  {opt.Value}");

            sb.AppendLine();

            string prompt = q.Type == QuestionType.TrueFalse
                ? "  ➤  Type True or False:"
                : "  ➤  Type A, B, C, or D:";
            sb.Append(prompt);

            AppendQuizMessage(sb.ToString());
        }

        private void HandleQuizAnswer(string userAnswer)
        {
            QuizQuestion? current = _quiz.CurrentQuestion;
            if (current == null) return;

            // Validate the answer key
            string key = userAnswer.Trim().ToUpper();

            // Allow "true"/"false" variants
            if (current.Type == QuestionType.TrueFalse)
            {
                if (key is "T" or "TRUE") key = "True";
                else if (key is "F" or "FALSE") key = "False";
            }

            bool validKey = current.Options.ContainsKey(key) ||
                            (current.Type == QuestionType.TrueFalse &&
                             (key.Equals("True", StringComparison.OrdinalIgnoreCase) ||
                              key.Equals("False", StringComparison.OrdinalIgnoreCase)));

            if (!validKey)
            {
                string expected = current.Type == QuestionType.TrueFalse
                    ? "True or False" : "A, B, C, or D";
                AppendBotMessage($"Please type a valid answer ({expected}).  Try again:");
                DisplayQuizQuestion(current);
                return;
            }

            var (isCorrect, explanation, hasNext) = _quiz.SubmitAnswer(key);

            // ── Show feedback ────────────────────────────────────────────
            string feedback = isCorrect
                ? $"✅  Correct! Well done!\n\n💡 {explanation}"
                : $"❌  Incorrect. The correct answer was: {current.CorrectKey}\n\n💡 {explanation}";

            AppendQuizFeedback(feedback, isCorrect);

            // ── Advance or finish ────────────────────────────────────────
            if (hasNext)
            {
                QuizQuestion? next = _quiz.NextQuestion();
                if (next != null)
                {
                    UpdateStatus($"Quiz — Question {_quiz.QuestionNumber}/{_quiz.TotalQuestions}  |  Score: {_quiz.CurrentScore}");
                    DisplayQuizQuestion(next);
                }
            }
            else
            {
                _awaitingQuizAnswer = false;
                _activityLog.LogQuizCompleted(_quiz.CurrentScore, _quiz.TotalQuestions);
                UpdateLogSummary();
                UpdateStatus($"Quiz complete! Score: {_quiz.CurrentScore}/{_quiz.TotalQuestions}");
                AppendBotMessage(_quiz.GetFinalSummary());
            }
        }

        // =================================================================
        //  Help Menu (extended for Tasks 2, 3, 4)
        // =================================================================
        private string BuildFullHelpMenu() =>
            "Here's everything you can do:\n\n" +
            "  🔐  CYBERSECURITY TOPICS (just ask!)\n" +
            "      passwords, phishing, scams, privacy, malware,\n" +
            "      social engineering, VPN, 2FA, safe browsing, backups\n\n" +
            "  🎮  QUIZ\n" +
            "      Type 'quiz' or 'start quiz' to launch the mini-game\n\n" +
            "  📋  TASKS\n" +
            "      'Add a task to enable 2FA'\n" +
            "      'I need to update my password'\n" +
            "      'Show tasks' — view all tasks\n" +
            "      'Mark done [task name]' — complete a task\n\n" +
            "  ⏰  REMINDERS\n" +
            "      'Remind me to check my privacy settings'\n" +
            "      'Set a reminder to review my passwords'\n\n" +
            "  📜  ACTIVITY LOG\n" +
            "      'Show activity log' or 'What have you done for me?'\n" +
            "      'Show more log' — see older entries\n\n" +
            "  🧠  NLP EXAMPLES\n" +
            "      Type 'nlp examples' to see flexible phrase examples\n\n" +
            "  💾  MEMORY\n" +
            "      Type 'memory' or 'what do you remember'\n\n" +
            "  🔄  OTHER\n" +
            "      'tell me more' — follow-up on current topic\n" +
            "      'exit' / 'bye' — end session";

        // =================================================================
        //  Chat Display Helpers
        // =================================================================
        private void AppendUserMessage(string text)
        {
            AppendLine("");
            AppendColoured($"  You ({_memory.UserName}):  ", UserMsgColor, bold: true);
            AppendColoured(text + "\n", TextPrimary);
        }

        private void AppendBotMessage(string text)
        {
            AppendLine("");
            AppendColoured("  🤖 CyberBot:  ", BotMsgColour, bold: true);
            AppendColoured(text + "\n", TextPrimary);
            AppendLine("  ─────────────────────────────────────────────────────────",
                       BorderColour);
            ScrollToEnd();
        }

        private void AppendQuizMessage(string text)
        {
            AppendLine("");
            AppendColoured("  🎮 Quiz:  ", QuizColour, bold: true);
            AppendColoured(text + "\n", TextPrimary);
            ScrollToEnd();
        }

        private void AppendQuizFeedback(string text, bool correct)
        {
            AppendLine("");
            Color feedbackColor = correct
                ? Color.FromArgb(80, 220, 120)
                : Color.FromArgb(255, 110, 110);
            AppendColoured("  📊 Result:  ", feedbackColor, bold: true);
            AppendColoured(text + "\n", TextPrimary);
            AppendLine("  ─────────────────────────────────────────────────────────",
                       BorderColour);
            ScrollToEnd();
        }

        private void AppendLine(string text, Color? colour = null, bool bold = false)
            => AppendColoured(text + "\n", colour ?? TextPrimary, bold);

        private void AppendColoured(string text, Color colour, bool bold = false)
        {
            _chatDisplay.SelectionStart  = _chatDisplay.TextLength;
            _chatDisplay.SelectionLength = 0;
            _chatDisplay.SelectionColor  = colour;
            _chatDisplay.SelectionFont   = bold
                ? new Font(_chatDisplay.Font, FontStyle.Bold)
                : _chatDisplay.Font;
            _chatDisplay.AppendText(text);
            _chatDisplay.SelectionColor  = TextPrimary;
        }

        private void ScrollToEnd()
        {
            _chatDisplay.SelectionStart = _chatDisplay.TextLength;
            _chatDisplay.ScrollToCaret();
        }

        // =================================================================
        //  Side Panel Updates
        // =================================================================
        private void UpdateMemoryPanel()
        {
            _memoryLabel.Text =
                $"Name:  {_memory.UserName}\n" +
                $"Topic: {_memory.FavouriteTopic ?? "Not set yet"}\n" +
                $"Msgs:  {_memory.MessageCount}\n" +
                $"Tasks: {_taskManager.PendingCount} pending";
        }

        private void UpdateSentimentPanel(Sentiment sentiment)
        {
            var (emoji, label) = SentimentDetector.GetSentimentDisplay(sentiment);
            _sentimentLabel.Text      = $"{emoji}  {label}";
            _sentimentLabel.ForeColor = SentimentDetector.GetSentimentColour(sentiment);
        }

        private void UpdateLogSummary()
        {
            _logSummaryLabel.Text = _activityLog.GetQuickSummary() +
                                    $"\nTotal: {_activityLog.TotalEntries} actions";
        }

        private void UpdateStatus(string message)
            => _statusLabel.Text = $"  🟢 Connected  |  {message}";

        // =================================================================
        //  Helpers
        // =================================================================
        private Label MakeDivider() => new Label
        {
            Text      = "─────────────────",
            ForeColor = BorderColour,
            Font      = new Font("Segoe UI", 8f),
            Dock      = DockStyle.Top,
            Height    = 20
        };
    }
}
