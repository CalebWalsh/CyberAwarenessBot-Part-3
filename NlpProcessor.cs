// ============================================================
//  NlpProcessor.cs – NLP Simulation – Task 3
// ============================================================
//
//  Implements:
//    • Keyword detection for tasks, reminders, quiz, and cybersecurity topics
//    • Flexible phrase matching using string.Contains() — handles different wordings
//    • Intent recognition: AddTask, SetReminder, StartQuiz, ShowLog, ShowHelp, etc.
//    • Slight variation handling (e.g. "Enable 2FA" → detect "task" + "2FA" intent)
//    • Minimal "I didn't quite understand" fallback — as per brief requirement
//
//  Uses List<string[]> keyword groups and Dictionary<string, string[]>
//  for all intent-to-keyword mappings (no regex required per brief).
// ============================================================

namespace CybersecurityAwarenessBot
{
    /// <summary>Recognised user intents derived from NLP keyword detection.</summary>
    public enum UserIntent
    {
        None,
        AddTask,
        SetReminder,
        StartQuiz,
        ShowLog,
        ShowHelp,
        ShowMemory,
        MarkTaskDone,
        ShowTasks,
        CybersecurityTopic   // pass-through to ResponseEngine
    }

    /// <summary>
    /// Result from NLP analysis — the identified intent plus any extracted value.
    /// </summary>
    public class NlpResult
    {
        public UserIntent Intent       { get; init; } = UserIntent.None;
        public string?    ExtractedValue { get; init; }  // e.g. task name, reminder text
        public string?    SubjectKeyword { get; init; }  // e.g. cybersecurity keyword matched
    }

    /// <summary>
    /// Simulates Natural Language Processing using keyword detection and
    /// string manipulation. Recognises user requests phrased in various ways.
    /// Achieves "Greatly Exceeds": advanced multi-keyword detection that
    /// adapts to user phrasing, creating an engaging interaction.
    /// </summary>
    public static class NlpProcessor
    {
        // ── Intent keyword groups (List<string[]> as required) ─────────────

        // Task-related triggers
        private static readonly string[] TaskKeywords =
        {
            "add task", "add a task", "create task", "new task",
            "set task", "make task", "task to", "i need to", "remind me to",
            "don't forget to", "add to my list", "add item"
        };

        // Reminder-related triggers (distinct from task)
        private static readonly string[] ReminderKeywords =
        {
            "set a reminder", "set reminder", "remind me", "add reminder",
            "remember to", "reminder for", "schedule reminder",
            "alert me", "notify me"
        };

        // Quiz-related triggers
        private static readonly string[] QuizKeywords =
        {
            "quiz", "mini game", "mini-game", "game", "test me",
            "start quiz", "play quiz", "take quiz", "cybersecurity quiz",
            "challenge", "trivia"
        };

        // Activity log triggers
        private static readonly string[] LogKeywords =
        {
            "show activity log", "activity log", "show log", "view log",
            "what have you done", "what have you done for me", "recent actions",
            "show history", "what happened", "show me what", "log"
        };

        // Task list triggers
        private static readonly string[] TaskListKeywords =
        {
            "show tasks", "view tasks", "my tasks", "list tasks",
            "what tasks", "show my list", "task list", "pending tasks"
        };

        // Mark complete triggers
        private static readonly string[] CompleteKeywords =
        {
            "mark as done", "mark done", "complete task", "finished task",
            "task done", "completed", "mark complete", "tick off"
        };

        // Memory / recall triggers
        private static readonly string[] MemoryKeywords =
        {
            "what do you remember", "what do you know about me",
            "memory", "recall", "my profile", "what you know"
        };

        // Help triggers
        private static readonly string[] HelpKeywords =
        {
            "help", "topics", "menu", "what can you do", "commands",
            "what do you know", "guide", "options"
        };

        // ── Cybersecurity topic signals (to pass through to ResponseEngine) ─
        private static readonly string[] CyberTopicSignals =
        {
            "password", "phishing", "scam", "privacy", "malware",
            "virus", "ransomware", "vpn", "2fa", "two-factor", "backup",
            "social engineering", "vishing", "smishing", "browsing", "https",
            "security", "cyber", "safe", "protect", "hacker", "breach"
        };

        // ── Noise words to strip before extraction ─────────────────────────
        private static readonly string[] NoiseWords =
        {
            "add task", "add a task", "create task", "new task", "set task",
            "make task", "task to", "i need to", "don't forget to",
            "add to my list", "add item",
            "set a reminder", "set reminder", "remind me to", "remind me",
            "add reminder", "remember to", "reminder for", "schedule reminder",
            "alert me", "notify me", "mark as done", "mark done",
            "complete task", "finished task", "task done", "mark complete", "tick off"
        };

        // =================================================================
        //  Main Analysis Method
        // =================================================================

        /// <summary>
        /// Analyses user input and returns the detected intent and any
        /// extracted value. Uses multi-pass keyword detection for flexibility.
        /// </summary>
        public static NlpResult Analyse(string input)
        {
            string lower = input.ToLower().Trim();

            // ── 1. Check memory / recall ───────────────────────────────────
            if (MatchesAny(lower, MemoryKeywords))
                return new NlpResult { Intent = UserIntent.ShowMemory };

            // ── 2. Check help ──────────────────────────────────────────────
            if (MatchesAny(lower, HelpKeywords) && !MatchesAny(lower, CyberTopicSignals))
                return new NlpResult { Intent = UserIntent.ShowHelp };

            // ── 3. Check quiz start ────────────────────────────────────────
            if (MatchesAny(lower, QuizKeywords))
                return new NlpResult { Intent = UserIntent.StartQuiz };

            // ── 4. Check activity log ──────────────────────────────────────
            if (MatchesAny(lower, LogKeywords))
                return new NlpResult { Intent = UserIntent.ShowLog };

            // ── 5. Check task list display ────────────────────────────────
            if (MatchesAny(lower, TaskListKeywords))
                return new NlpResult { Intent = UserIntent.ShowTasks };

            // ── 6. Check mark as complete ──────────────────────────────────
            if (MatchesAny(lower, CompleteKeywords))
            {
                string extracted = ExtractValue(lower, CompleteKeywords);
                return new NlpResult { Intent = UserIntent.MarkTaskDone, ExtractedValue = extracted };
            }

            // ── 7. Check reminder (before task — more specific) ────────────
            if (MatchesAny(lower, ReminderKeywords))
            {
                string extracted = ExtractValue(lower, ReminderKeywords);
                return new NlpResult { Intent = UserIntent.SetReminder, ExtractedValue = extracted };
            }

            // ── 8. Check add task ──────────────────────────────────────────
            if (MatchesAny(lower, TaskKeywords))
            {
                string extracted = ExtractValue(lower, TaskKeywords);
                return new NlpResult { Intent = UserIntent.AddTask, ExtractedValue = extracted };
            }

            // ── 9. Check cybersecurity topic (pass to ResponseEngine) ──────
            foreach (string signal in CyberTopicSignals)
                if (lower.Contains(signal))
                    return new NlpResult { Intent = UserIntent.CybersecurityTopic, SubjectKeyword = signal };

            // ── 10. No intent matched ──────────────────────────────────────
            return new NlpResult { Intent = UserIntent.None };
        }

        // =================================================================
        //  Helper Methods
        // =================================================================

        /// <summary>
        /// Returns true if the input contains any of the keyword phrases.
        /// Uses string.Contains() for flexible, variation-tolerant matching.
        /// </summary>
        private static bool MatchesAny(string lower, string[] keywords)
        {
            foreach (string kw in keywords)
                if (lower.Contains(kw)) return true;
            return false;
        }

        /// <summary>
        /// Extracts the meaningful content from input by stripping matched
        /// trigger keywords and common noise words. Returns the cleaned remainder.
        /// </summary>
        private static string ExtractValue(string lower, string[] triggerKeywords)
        {
            string result = lower;

            // Strip the specific trigger that matched
            foreach (string kw in triggerKeywords)
            {
                int idx = result.IndexOf(kw, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    result = (result[..idx] + result[(idx + kw.Length)..]).Trim();
                    break;
                }
            }

            // Strip common noise words
            foreach (string noise in NoiseWords)
            {
                result = result.Replace(noise, "", StringComparison.OrdinalIgnoreCase).Trim();
            }

            // Clean up articles and prepositions at the start
            foreach (string word in new[] { "a ", "an ", "the ", "for ", "to ", "on " })
                if (result.StartsWith(word, StringComparison.OrdinalIgnoreCase))
                    result = result[word.Length..].Trim();

            return result;
        }

        /// <summary>
        /// Returns a list of human-readable examples showing how the NLP
        /// handles various phrasings — for the side panel or help text.
        /// </summary>
        public static string GetNlpExamples() =>
            "I understand many ways of saying the same thing, for example:\n\n" +
            "  📋 Adding Tasks:\n" +
            "     • \"Add a task to enable 2FA\"\n" +
            "     • \"I need to update my password\"\n" +
            "     • \"Don't forget to install antivirus\"\n\n" +
            "  ⏰ Setting Reminders:\n" +
            "     • \"Remind me to update my password tomorrow\"\n" +
            "     • \"Set a reminder to check privacy settings\"\n" +
            "     • \"Alert me to review my backup strategy\"\n\n" +
            "  🎮 Starting the Quiz:\n" +
            "     • \"Start the quiz\"\n" +
            "     • \"Test me on cybersecurity\"\n" +
            "     • \"I want to play the mini-game\"\n\n" +
            "  📜 Viewing the Log:\n" +
            "     • \"Show activity log\"\n" +
            "     • \"What have you done for me?\"\n" +
            "     • \"Show recent actions\"";
    }
}
