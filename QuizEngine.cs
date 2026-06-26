// ============================================================
//  QuizEngine.cs – Cybersecurity Mini-Game (Quiz) – Task 2
// ============================================================
//
//  Implements:
//    • 12+ cybersecurity questions (exceeds 10 minimum)
//    • Mixed question types: multiple-choice (A–D) and True/False
//    • One question shown at a time
//    • Immediate feedback after each answer (correct/wrong + explanation)
//    • Score tracking with final tally and performance rating
//    • Fully integrated into the existing GUI chatbot project
//
//  Data stored using List<QuizQuestion> dictionaries (as per brief).
// ============================================================

namespace CybersecurityAwarenessBot
{
    /// <summary>Supported question formats for the quiz.</summary>
    public enum QuestionType
    {
        MultipleChoice,  // options A, B, C, D
        TrueFalse        // options True, False
    }

    /// <summary>
    /// Represents a single quiz question with all its metadata.
    /// Uses a Dictionary<string, string> for answer options (key = "A"/"B"/"True" etc.)
    /// </summary>
    public class QuizQuestion
    {
        public QuestionType Type        { get; init; }
        public string       QuestionText { get; init; } = "";
        public Dictionary<string, string> Options { get; init; } = new();
        public string       CorrectKey  { get; init; } = "";   // e.g. "C" or "True"
        public string       Explanation { get; init; } = "";    // shown after answer
    }

    /// <summary>
    /// Manages the quiz game state and question bank.
    /// All questions cover basic cybersecurity topics as required.
    /// </summary>
    public class QuizEngine
    {
        // ── Question Bank ──────────────────────────────────────────────────
        private readonly List<QuizQuestion> _questions;

        // ── Game State ─────────────────────────────────────────────────────
        private List<QuizQuestion> _shuffled   = new();
        private int                _current    = -1;       // index into _shuffled
        private int                _score      = 0;
        private bool               _inProgress = false;

        // ── Properties ─────────────────────────────────────────────────────
        public bool   IsInProgress  => _inProgress;
        public int    CurrentScore  => _score;
        public int    TotalQuestions => _shuffled.Count;
        public int    QuestionNumber => _current + 1;      // 1-based for display

        // =================================================================
        //  Constructor
        // =================================================================

        public QuizEngine()
        {
            _questions = BuildQuestionBank();
        }

        // =================================================================
        //  Public API
        // =================================================================

        /// <summary>Starts a new quiz session. Shuffles all questions.</summary>
        public QuizQuestion StartQuiz()
        {
            _shuffled   = _questions.OrderBy(_ => Guid.NewGuid()).ToList();
            _current    = 0;
            _score      = 0;
            _inProgress = true;
            return _shuffled[_current];
        }

        /// <summary>
        /// Returns the current question without advancing.
        /// Used to re-display the question if needed.
        /// </summary>
        public QuizQuestion? CurrentQuestion =>
            _inProgress && _current >= 0 && _current < _shuffled.Count
                ? _shuffled[_current]
                : null;

        /// <summary>
        /// Submits an answer for the current question.
        /// Returns (isCorrect, explanation, hasNext).
        /// </summary>
        public (bool IsCorrect, string Explanation, bool HasNext) SubmitAnswer(string userKey)
        {
            if (!_inProgress || _current >= _shuffled.Count)
                return (false, "No active quiz question.", false);

            QuizQuestion q  = _shuffled[_current];
            bool isCorrect  = string.Equals(userKey.Trim(),
                                             q.CorrectKey,
                                             StringComparison.OrdinalIgnoreCase);
            if (isCorrect) _score++;

            _current++;
            bool hasNext = _current < _shuffled.Count;
            if (!hasNext) _inProgress = false;

            return (isCorrect, q.Explanation, hasNext);
        }

        /// <summary>Advances to the next question and returns it, or null if quiz over.</summary>
        public QuizQuestion? NextQuestion() =>
            _inProgress && _current < _shuffled.Count
                ? _shuffled[_current]
                : null;

        /// <summary>
        /// Generates the final score summary with a performance rating message.
        /// </summary>
        public string GetFinalSummary()
        {
            int    total   = _shuffled.Count;
            double percent = total > 0 ? (double)_score / total * 100 : 0;

            string rating = percent switch
            {
                >= 90 => "🏆 Outstanding! You're a cybersecurity pro! Stay safe and keep sharing your knowledge!",
                >= 75 => "🌟 Great job! You have a solid grasp of cybersecurity. Just a few areas to brush up on.",
                >= 60 => "👍 Good effort! You know the basics — keep learning to stay one step ahead of threats.",
                >= 40 => "📚 Keep learning to stay safe online! Review the topics you missed and try again.",
                _     => "🔒 Don't give up! Cybersecurity knowledge is built step by step — try the quiz again!"
            };

            return $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   $"  🎯  QUIZ COMPLETE!\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   $"  Final Score:  {_score} / {total}  ({percent:0}%)\n\n" +
                   $"  {rating}\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                   $"Type 'quiz' to play again, or ask me about any cybersecurity topic!";
        }

        // =================================================================
        //  Question Bank (12 questions, mixed types)
        // =================================================================

        private static List<QuizQuestion> BuildQuestionBank()
        {
            return new List<QuizQuestion>
            {
                // ── Q1: Multiple Choice – Phishing ──────────────────────────
                new()
                {
                    Type         = QuestionType.MultipleChoice,
                    QuestionText = "What should you do if you receive an email asking for your password?",
                    Options      = new Dictionary<string, string>
                    {
                        { "A", "Reply with your password" },
                        { "B", "Delete the email" },
                        { "C", "Report the email as phishing" },
                        { "D", "Ignore it" }
                    },
                    CorrectKey  = "C",
                    Explanation = "Always report phishing emails! Deleting alone doesn't protect others. " +
                                  "Reporting helps email providers block the scammer and warn other users. " +
                                  "Legitimate organisations will NEVER ask for your password by email."
                },

                // ── Q2: True/False – Passwords ──────────────────────────────
                new()
                {
                    Type         = QuestionType.TrueFalse,
                    QuestionText = "Using the same password for multiple accounts is safe if the password is strong.",
                    Options      = new Dictionary<string, string>
                    {
                        { "True",  "True — a strong password is safe anywhere" },
                        { "False", "False — reusing passwords puts all accounts at risk" }
                    },
                    CorrectKey  = "False",
                    Explanation = "Even a strong password becomes a liability when reused! " +
                                  "If one website is breached, attackers use 'credential stuffing' — " +
                                  "trying the same credentials everywhere. Always use unique passwords per account."
                },

                // ── Q3: Multiple Choice – 2FA ───────────────────────────────
                new()
                {
                    Type         = QuestionType.MultipleChoice,
                    QuestionText = "Which of the following is the MOST secure form of two-factor authentication (2FA)?",
                    Options      = new Dictionary<string, string>
                    {
                        { "A", "SMS code sent to your phone" },
                        { "B", "Security question" },
                        { "C", "Authenticator app (e.g. Google Authenticator)" },
                        { "D", "Email verification link" }
                    },
                    CorrectKey  = "C",
                    Explanation = "Authenticator apps generate time-based codes locally on your device, " +
                                  "making them immune to SIM-swapping attacks. SMS codes can be intercepted " +
                                  "if attackers convince your carrier to transfer your number to their SIM."
                },

                // ── Q4: True/False – HTTPS ──────────────────────────────────
                new()
                {
                    Type         = QuestionType.TrueFalse,
                    QuestionText = "A website with HTTPS is guaranteed to be legitimate and trustworthy.",
                    Options      = new Dictionary<string, string>
                    {
                        { "True",  "True — HTTPS means the site is safe" },
                        { "False", "False — HTTPS only means the connection is encrypted" }
                    },
                    CorrectKey  = "False",
                    Explanation = "HTTPS only means the connection between you and the site is encrypted — " +
                                  "not that the site itself is legitimate. Scammers routinely use HTTPS on " +
                                  "fake phishing sites. Always verify the full domain name carefully."
                },

                // ── Q5: Multiple Choice – Malware ───────────────────────────
                new()
                {
                    Type         = QuestionType.MultipleChoice,
                    QuestionText = "What does ransomware do to your computer?",
                    Options      = new Dictionary<string, string>
                    {
                        { "A", "Slows down your internet connection" },
                        { "B", "Encrypts your files and demands payment to restore them" },
                        { "C", "Sends spam emails from your account" },
                        { "D", "Deletes your browser history" }
                    },
                    CorrectKey  = "B",
                    Explanation = "Ransomware encrypts all your files, making them completely inaccessible, " +
                                  "then demands a ransom (often in cryptocurrency) for the decryption key. " +
                                  "The best defence is regular backups using the 3-2-1 rule."
                },

                // ── Q6: Multiple Choice – Social Engineering ────────────────
                new()
                {
                    Type         = QuestionType.MultipleChoice,
                    QuestionText = "An unknown caller claims to be from your bank and asks for your one-time PIN (OTP). What should you do?",
                    Options      = new Dictionary<string, string>
                    {
                        { "A", "Provide the OTP — your bank needs it to verify you" },
                        { "B", "Ask them to email you instead" },
                        { "C", "Hang up and call the bank directly using the number on their official website" },
                        { "D", "Give them your account number but not the OTP" }
                    },
                    CorrectKey  = "C",
                    Explanation = "This is a vishing (voice phishing) attack. Your bank will NEVER ask " +
                                  "for your OTP over the phone. Always hang up and independently verify " +
                                  "by calling the official number found on the bank's website or your card."
                },

                // ── Q7: True/False – Public Wi-Fi ───────────────────────────
                new()
                {
                    Type         = QuestionType.TrueFalse,
                    QuestionText = "It is safe to do your online banking on public Wi-Fi if the network has a password.",
                    Options      = new Dictionary<string, string>
                    {
                        { "True",  "True — password-protected networks are secure" },
                        { "False", "False — public Wi-Fi can still be intercepted" }
                    },
                    CorrectKey  = "False",
                    Explanation = "A Wi-Fi password only controls who connects — not what happens on the network. " +
                                  "Other users on the same public network can still intercept traffic. " +
                                  "Always use a VPN for sensitive activities on public Wi-Fi."
                },

                // ── Q8: Multiple Choice – Password Strength ─────────────────
                new()
                {
                    Type         = QuestionType.MultipleChoice,
                    QuestionText = "Which of the following passwords is the STRONGEST?",
                    Options      = new Dictionary<string, string>
                    {
                        { "A", "password123" },
                        { "B", "MyBirthday1990!" },
                        { "C", "Tr0ub4dor&3" },
                        { "D", "xK#9mP!qL2@zW" }
                    },
                    CorrectKey  = "D",
                    Explanation = "xK#9mP!qL2@zW is strongest: 13 random characters mixing uppercase, " +
                                  "lowercase, numbers, and symbols — no patterns or personal info. " +
                                  "Options A and B contain common patterns; C uses predictable letter substitutions."
                },

                // ── Q9: True/False – Software Updates ───────────────────────
                new()
                {
                    Type         = QuestionType.TrueFalse,
                    QuestionText = "Delaying software updates is generally harmless if your device is working fine.",
                    Options      = new Dictionary<string, string>
                    {
                        { "True",  "True — updates can wait until convenient" },
                        { "False", "False — unpatched software leaves you exposed to known attacks" }
                    },
                    CorrectKey  = "False",
                    Explanation = "Most successful cyberattacks exploit vulnerabilities that were already patched " +
                                  "in available updates. When a patch is released, attackers immediately target " +
                                  "unpatched systems. Update as soon as possible, especially for security patches."
                },

                // ── Q10: Multiple Choice – Privacy / POPIA ──────────────────
                new()
                {
                    Type         = QuestionType.MultipleChoice,
                    QuestionText = "Under South Africa's POPIA (Protection of Personal Information Act), " +
                                   "what right do citizens have regarding their personal data?",
                    Options      = new Dictionary<string, string>
                    {
                        { "A", "No rights — companies can use your data freely" },
                        { "B", "The right to know what data is held and request its deletion" },
                        { "C", "The right to sell your own data to advertisers" },
                        { "D", "The right to access any company's database" }
                    },
                    CorrectKey  = "B",
                    Explanation = "POPIA gives South Africans the right to access their personal data, " +
                                  "correct inaccuracies, and request deletion. Organisations must obtain " +
                                  "consent before processing your data and must protect it from breaches."
                },

                // ── Q11: Multiple Choice – Phishing indicators ──────────────
                new()
                {
                    Type         = QuestionType.MultipleChoice,
                    QuestionText = "Which of the following is a RED FLAG that an email is a phishing attempt?",
                    Options      = new Dictionary<string, string>
                    {
                        { "A", "The email comes from a colleague's known address" },
                        { "B", "The email uses your full name in the greeting" },
                        { "C", "The email creates urgency: 'Your account will be suspended in 24 hours!'" },
                        { "D", "The email links to https://absa.co.za" }
                    },
                    CorrectKey  = "C",
                    Explanation = "Artificial urgency is one of the most common phishing tactics. " +
                                  "Scammers want to stop you from thinking critically. Legitimate organisations " +
                                  "do not threaten immediate account suspension in unsolicited emails."
                },

                // ── Q12: True/False – Backups ────────────────────────────────
                new()
                {
                    Type         = QuestionType.TrueFalse,
                    QuestionText = "Having a single backup stored on an external drive connected to your computer is a complete backup strategy.",
                    Options      = new Dictionary<string, string>
                    {
                        { "True",  "True — one backup is enough for protection" },
                        { "False", "False — the 3-2-1 rule recommends at least 3 copies in different locations" }
                    },
                    CorrectKey  = "False",
                    Explanation = "The 3-2-1 rule is the gold standard: 3 copies of data, on 2 different " +
                                  "media types, with 1 stored off-site (e.g. cloud). A single connected drive " +
                                  "can be encrypted by ransomware or stolen along with the computer."
                }
            };
        }
    }
}
