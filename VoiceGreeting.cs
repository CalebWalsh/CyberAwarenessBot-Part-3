// ============================================================
//  VoiceGreeting.cs – Voice Greeting (Requirement 1)
// ============================================================
//
//  Uses Windows built-in Text-to-Speech via PowerShell.
//  No NuGet packages required — works on any Windows 10/11 machine.
//
//  How it works:
//    Launches a hidden PowerShell process that calls the built-in
//    Windows.Speech.Synthesis COM object (same engine as Narrator).
//    Runs on a background thread so the UI loads instantly.
//
//  Fallback order:
//    1. greeting.wav  (drop a WAV next to the .exe to override)
//    2. PowerShell TTS (Windows built-in, zero dependencies)
//    3. Silent — if both fail, the app continues normally
// ============================================================

using System.Diagnostics;
using System.Media;

namespace CybersecurityAwarenessBot
{
    /// <summary>
    /// Plays the welcome voice greeting using Windows built-in TTS
    /// via a hidden PowerShell process. No NuGet packages needed.
    /// </summary>
    public static class VoiceGreeting
    {
        private const string GreetingText =
            "Hello and welcome to the Cybersecurity Awareness Bot. " +
            "I am here to help keep you safe in South Africa's digital landscape. " +
            "Please enter your name to get started.";

        /// <summary>
        /// Fires the greeting asynchronously so the UI loads instantly.
        /// All failures are swallowed — audio is always non-critical.
        /// </summary>
        public static void PlayAsync()
        {
            Task.Run(() =>
            {
                try
                {
                    // ── Option 1: greeting.wav if present ─────────────────
                    string wavPath = Path.Combine(AppContext.BaseDirectory, "greeting.wav");
                    if (File.Exists(wavPath))
                    {
                        using var player = new SoundPlayer(wavPath);
                        player.PlaySync();
                        return;
                    }

                    // ── Option 2: Windows built-in TTS via PowerShell ─────
                    // Escapes single quotes in the greeting text for PowerShell safety
                    string safeText = GreetingText.Replace("'", "''");

                    string psScript =
                        $"Add-Type -AssemblyName System.Speech; " +
                        $"$s = New-Object System.Speech.Synthesis.SpeechSynthesizer; " +
                        $"$s.Rate = -1; " +
                        $"$s.Volume = 100; " +
                        $"$s.Speak('{safeText}');";

                    var psi = new ProcessStartInfo
                    {
                        FileName               = "powershell.exe",
                        Arguments              = $"-NoProfile -WindowStyle Hidden -Command \"{psScript}\"",
                        UseShellExecute        = false,
                        CreateNoWindow         = true,
                        RedirectStandardOutput = false,
                        RedirectStandardError  = false
                    };

                    using var process = Process.Start(psi);
                    process?.WaitForExit(10_000); // max 10 seconds, then give up
                }
                catch
                {
                    // Audio failure is non-fatal — silently continue.
                }
            });
        }
    }
}
