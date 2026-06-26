# Cybersecurity Awareness Bot — Part 3 (Final Submission)
### GUI · Quiz Mini-Game · NLP Simulation · Activity Log · Tasks & Reminders

---

## Table of Contents
1. [Project Overview](#project-overview)
2. [Prerequisites & Setup](#prerequisites--setup)
3. [How to Run](#how-to-run)
4. [GUI Layout & Features](#gui-layout--features)
5. [Task 2 – Quiz Mini-Game](#task-2--quiz-mini-game)
6. [Task 3 – NLP Simulation](#task-3--nlp-simulation)
7. [Task 4 – Activity Log](#task-4--activity-log)
8. [Feature Demonstrations](#feature-demonstrations)
9. [Keyword Reference](#keyword-reference)
10. [Requirements Coverage](#requirements-coverage)
11. [Project Structure](#project-structure)
12. [Version History](#version-history)

---

## Project Overview

This project is the complete **Cybersecurity Awareness Chatbot** built across three parts:

- **Part 1:** Console-based chatbot (keyword detection, memory, sentiment, responses)
- **Part 2:** WinForms GUI migration (dark theme, side panel, voice greeting, task assistant)
- **Part 3 (this submission):** Added Quiz Mini-Game (Task 2), NLP Simulation (Task 3), and Activity Log (Task 4)

The chatbot educates South African users about cybersecurity threats — phishing, scams, malware, privacy, passwords, VPNs, and more — through personalised, interactive conversation.

**Module:** PROG6221
**Student Number:** ST10483119
---

## Prerequisites & Setup

| Software | Version | Download |
|----------|---------|----------|
| .NET SDK | 8.0 or later | https://dotnet.microsoft.com/download/dotnet/8.0 |
| Windows OS | Windows 10 / 11 | — |
| Visual Studio (optional) | 2022 v17.8+ | https://visualstudio.microsoft.com |

> **Note:** WinForms is a Windows-only technology. The app will not build on macOS or Linux.

### Verify Installation
```bash
dotnet --version
# Should output: 8.x.x
```

---

## How to Run

### Option A — Visual Studio 2022 (Recommended)
1. Open Visual Studio 2022
2. Click **File → Open → Project/Solution**
3. Select `CybersecurityAwarenessBot.csproj`
4. Press **F5** to build and run

### Option B — .NET CLI
```bash
cd CybersecurityAwarenessBot
dotnet restore
dotnet run
```

### Option C — Pre-built Executable
1. Download the `.zip` from the latest GitHub Release
2. Extract and double-click `CybersecurityAwarenessBot.exe`

---

## GUI Layout & Features

```
┌─────────────────────────────────────────────────────────────┬──────────────────┐
│  🛡 CYBERSECURITY AWARENESS BOT                              │  BOT MEMORY      │
│  ██████╗██╗██████╗ ███████╗██████╗  | Stay Safe            │  Name:  ...      │
│  Stay Safe · Stay Informed · Stay Secure                     │  Topic: ...      │
├─────────────────────────────────────────────────────────────│  Msgs:  ...      │
│                                                             │  Tasks: ...      │
│  Chat Display Area (RichTextBox)                            │──────────────────│
│                                                             │ MOOD DETECTED    │
│  🤖 CyberBot:  [bot responses in cyan]                      │  😐 Neutral      │
│  🎮 Quiz:      [quiz questions in amber]                    │──────────────────│
│  📊 Result:    [feedback in green/red]                      │ ACTIVITY SUMMARY │
│  You (Name):  [user messages in green]                      │ Tasks: 0         │
│                                                             │ Reminders: 0     │
│                                                             │ Quizzes: 0       │
│                                                             │──────────────────│
│                                                             │ QUICK TOPICS     │
│                                                             │ [Passwords] etc. │
├─────────────────────────────────────────────────────────────┴──────────────────┤
│  [📜 Log] [🎮 Quiz] [Help] [Clear]  [ Type message... ]          [Send ▶]     │
├──────────────────────────────────────────────────────────────────────────────  │
│  🟢 Connected  |  Chatting as [Name]                                           │
└────────────────────────────────────────────────────────────────────────────────┘
```

**New in Part 3:**
- **🎮 Quiz button** — launches the cybersecurity mini-game instantly
- **📜 Log button** — opens the activity log instantly
- **Activity Summary panel** — live counts of tasks, reminders, and quizzes in the side panel

---

## Task 2 – Quiz Mini-Game

### How to Start
- Type `quiz`, `start quiz`, `test me`, or click the **🎮 Quiz** button

### Questions
The quiz includes **12 questions** (exceeds the required 10) covering:
- Phishing email recognition
- Password safety and reuse
- Two-factor authentication (2FA)
- HTTPS and website safety
- Ransomware and malware
- Social engineering / vishing
- Public Wi-Fi risks
- POPIA and data protection
- Software updates
- Backup strategies

### Question Types (mixed)
- **Multiple Choice** — select A, B, C, or D
- **True/False** — type True or False

### Scoring
At the end, your score is shown with a performance rating:

| Score | Rating |
|-------|--------|
| 90%+  | 🏆 Outstanding! You're a cybersecurity pro! |
| 75%+  | 🌟 Great job! Solid grasp of cybersecurity. |
| 60%+  | 👍 Good effort! Keep learning. |
| 40%+  | 📚 Keep learning to stay safe online! |
| <40%  | 🔒 Don't give up! Try the quiz again! |

### Example Interaction
```
You:    quiz

Bot:    Welcome to the Cybersecurity Quiz! 🎮
        You'll answer 12 questions covering phishing, passwords, malware...

Quiz:   ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
        Question 1 of 12
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

        What should you do if you receive an email asking for your password?

        A)  Reply with your password
        B)  Delete the email
        C)  Report the email as phishing
        D)  Ignore it

        ➤  Type A, B, C, or D:

You:    C

Result: ✅  Correct! Well done!
        💡 Always report phishing emails! Reporting helps email providers
           block the scammer and warn other users...
```

---

## Task 3 – NLP Simulation

The chatbot uses keyword detection (`string.Contains()`) to recognise user intent across many different phrasings. The `NlpProcessor` class analyses input before passing it to the response engine.

### Recognised Intents

| Intent | Example Phrases |
|--------|----------------|
| Add Task | "Add a task to enable 2FA", "I need to update my password", "Don't forget to install antivirus" |
| Set Reminder | "Remind me to update my password tomorrow", "Set a reminder to check privacy settings", "Alert me to review backups" |
| Start Quiz | "Start the quiz", "Test me on cybersecurity", "I want to play the mini-game" |
| Show Log | "Show activity log", "What have you done for me?", "Show recent actions" |
| Show Tasks | "Show tasks", "My task list", "What tasks do I have?" |
| Mark Done | "Mark done [task]", "I've completed enabling 2FA", "Task done" |
| Show Memory | "What do you remember?", "Memory", "What do you know about me?" |

### Example Interaction
```
You:    Remind me to update my password tomorrow.
Bot:    Reminder set for 'Update my password tomorrow'.
        I've added it to your task list with a reminder.

You:    Add a task to enable two-factor authentication.
Bot:    Task added: 'Enable two-factor authentication'
        Would you like to set a reminder for this task?

You:    What have you done for me?
Bot:    ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
          📜  RECENT ACTIVITY LOG
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
          1. ⏰  [14:22:01]  Reminder set: 'Update my password tomorrow'
          2. 📋  [14:22:15]  Task added: 'Enable two-factor authentication'
          3. 🧠  [14:22:15]  NLP recognised: AddTask from user input
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
```

---

## Task 4 – Activity Log

### Overview
Every significant chatbot action is recorded in the `ActivityLog` with a timestamp and category icon.

### Logged Actions
| Category | Icon | Examples |
|----------|------|---------|
| Task | 📋 | Task added, completed, updated |
| Reminder | ⏰ | Reminder set for... |
| Quiz | 🎮 | Quiz started, Quiz completed (score) |
| NLP | 🧠 | Intent recognised from user phrase |
| Topic | 🔐 | Cybersecurity topic discussed |
| System | ⚙️ | Session started, session ended |

### Viewing the Log
- Type `show activity log` — shows the **last 5 actions**
- Type `show more log` — shows the **last 10 actions**
- Click the **📜 Log** button for instant access
- The **Activity Summary** panel in the sidebar shows live counts

### Example
```
You:    Show activity log.

Bot:    ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
          📜  RECENT ACTIVITY LOG
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
          1. ⚙️  [13:45:01]  Session started — user: Caleb
          2. 🧠  [13:45:30]  NLP recognised: AddTask recognised from: "Add a task..."
          3. 📋  [13:45:30]  Task added: 'Enable two-factor authentication'
          4. 🎮  [13:46:00]  Quiz started — cybersecurity mini-game
          5. 🎮  [13:48:22]  Quiz completed — score: 9/12 (75%)
        ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
          Showing 5 of 7 total actions. Type 'show more log' to see all.
```

---

## Feature Demonstrations

### NLP – Flexible Input Handling
```
You:    I need to update my antivirus.
Bot:    Task added: 'Update my antivirus'

You:    Don't forget to back up my files.
Bot:    Task added: 'Back up my files'

You:    Alert me to review my privacy settings.
Bot:    Reminder set for 'Review my privacy settings'.
```

### Sentiment Detection
```
You:    I'm worried about getting hacked.
Bot:    It's completely understandable to feel that way — online threats are
        real and scammers can be very convincing. Let me share some practical
        steps to help you feel more in control.
        [Relevant advice follows]
        💛 Remember: feeling aware of the risks is actually a strength.
```

### Memory & Recall
```
You:    memory

Bot:    Here is everything I remember about you, Caleb:
         👤  Name:             Caleb
         ⭐  Favourite topic:  Passwords
         📚  Topics explored: Passwords, Phishing, VPN
         💬  Messages sent:   6
```

---

## Keyword Reference

| Topic | Trigger Words |
|-------|--------------|
| Passwords | password, passphrase, credential |
| Phishing | phishing, phish, fake email, spam |
| Scams | scam, fraud, con, swindle |
| Privacy | privacy, personal data, popia |
| Malware | malware, virus, ransomware, trojan |
| Social Engineering | social engineering, vishing, smishing |
| VPN | vpn, virtual private network |
| 2FA | 2fa, two-factor, mfa, authenticator |
| Safe Browsing | browsing, https, browser, internet safety |
| Backups | backup, back up, restore, recovery |
| Quiz | quiz, mini-game, test me, trivia |
| Activity Log | show activity log, what have you done, log |
| Tasks | add task, i need to, don't forget to |
| Reminders | remind me, set reminder, alert me |

---

## Requirements Coverage

| Task | Requirement | File | Status |
|------|------------|------|--------|
| Part 2 Task 1 | GUI design with all Part 1 features | `MainForm.cs` | ✅ |
| Part 3 Task 2 | Cybersecurity Mini-Game Quiz (12 questions, mixed types, scoring) | `QuizEngine.cs` | ✅ |
| Part 3 Task 3 | NLP Simulation (keyword detection, flexible phrasing, intent recognition) | `NlpProcessor.cs` | ✅ |
| Part 3 Task 4 | Activity Log (timestamps, categories, show 5–10, show more) | `ActivityLog.cs` | ✅ |
| All | Task & Reminder management (List + Dictionary) | `TaskManager.cs` | ✅ |
| All | Sentiment Detection (5 moods, dynamic responses) | `SentimentDetector.cs` | ✅ |
| All | Memory & Recall (seamless integration) | `ChatbotMemory.cs` | ✅ |
| All | Keyword recognition + random responses | `ResponseEngine.cs` | ✅ |

---

## Project Structure

```
CybersecurityAwarenessBot/
├── CybersecurityAwarenessBot.csproj   .NET 8 WinForms project file
├── Program.cs                          Application entry point [STAThread]
├── MainForm.cs                         Main GUI — integrates all features
├── VoiceGreeting.cs                    Voice greeting (TTS + WAV fallback)
├── ChatbotMemory.cs                    Memory & Recall (Req 5)
├── SentimentDetector.cs                Sentiment Detection — 5 moods (Req 6)
├── ResponseEngine.cs                   Keyword matching + random responses (Req 2,3,4)
├── QuizEngine.cs                       Cybersecurity Mini-Game — Task 2 ★ NEW
├── NlpProcessor.cs                     NLP Simulation — Task 3 ★ NEW
├── ActivityLog.cs                      Activity Log — Task 4 ★ NEW
├── TaskManager.cs                      Task & Reminder management ★ ENHANCED
└── README.md                           This file
```

---

## Version History

| Tag | Description |
|-----|-------------|
| v1.0 | Initial Part 1 console application |
| v1.1 | Added keyword recognition and response engine |
| v2.0 | Part 2: WinForms GUI with dark cyber theme |
| v2.1 | Added sentiment detection and memory panel |
| v2.2 | Added voice greeting (TTS + WAV), conversation flow |
| v3.0 | Part 3: Added Quiz Mini-Game (Task 2) |
| v3.1 | Part 3: Added NLP Simulation (Task 3) |
| v3.2 | Part 3: Added Activity Log (Task 4) + full integration |

---

## Submission Checklist

- [ ] GitHub repository link submitted on ARC
- [ ] YouTube video (unlisted) link submitted on ARC / in this README
- [ ] Minimum 6 commits with meaningful messages
- [ ] Minimum 3 release tags on GitHub (v1.0, v2.0, v3.0 minimum)
- [ ] README covers usage instructions, examples, and setup steps
- [ ] All source code, README, and project files in the repository
#   U p d a t e d  
 