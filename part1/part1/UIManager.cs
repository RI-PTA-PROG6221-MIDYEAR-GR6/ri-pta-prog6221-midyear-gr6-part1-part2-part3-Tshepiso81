using System;
using System.Threading;
using System.IO;

namespace CybersecurityChatbot
{
    public class UIManager
    {
        public void DisplayTextGreeting()
        {
            // Clear console for clean start
            Console.Clear();

            // Display greeting with animation
            DisplayColoredText("🔊 [VOICE GREETING]", ConsoleColor.Magenta);
            DisplayColoredText("═══════════════════════════════════════════════════════════", ConsoleColor.DarkGray);

            string greeting = "Hello! Welcome to the Cybersecurity Awareness Bot. I'm here to help you stay safe online.";

            // Display with typing effect
            TypeText(greeting, 30);

            // Add a brief pause to simulate voice playback
            Thread.Sleep(1000);
            DisplayColoredText("═══════════════════════════════════════════════════════════", ConsoleColor.DarkGray);
            Console.WriteLine();
        }

        public void DisplayAsciiArt()
        {
            string asciiArt = @"
        ╔════════════════════════════════════════════════════════════════╗
        ║ ____ _ _ ║
        ║ / ___| ___ ___| |_| |_ ___ _ __ ║
        ║ \___ \ / _ \/ __| __| __/ _ \ '_ \ ║
        ║ ___) | __/ (__| |_| || __/ | | | ║
        ║ |____/ \___|\___|\__|\__\___|_| |_| ║
        ║ ║
        ║ 🔐 CYBERSECURITY 🔐 ║
        ║ AWARENESS ASSISTANT ║
        ║ ║
        ║ ╔══════════════════════════════╗ ║
        ║ ║ PROTECTING YOU ONLINE ║ ║
        ║ ╚══════════════════════════════╝ ║
        ╚════════════════════════════════════════════════════════════════╝";

            DisplayColoredText(asciiArt, ConsoleColor.Cyan);
            Thread.Sleep(800);
        }

        public void DisplayColoredText(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public void DisplaySectionHeader(string title)
        {
            Console.WriteLine();
            string border = "═".PadLeft(title.Length + 6, '═');
            DisplayColoredText($"╔{border}╗", ConsoleColor.Cyan);
            DisplayColoredText($"║ {title} ║", ConsoleColor.Cyan);
            DisplayColoredText($"╚{border}╝", ConsoleColor.Cyan);
            Console.WriteLine();
        }

        public void DisplayDivider()
        {
            DisplayColoredText($"\n{"─".PadLeft(60, '─')}", ConsoleColor.DarkGray);
        }

        public void TypeText(string text, int delayMs = 20)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delayMs);
            }
            Console.WriteLine();
        }

        public void DisplayResponseWithTyping(string response)
        {
            Console.Write("\nChatbot: ");
            TypeText(response, 25);
        }

        public void DisplayMenuOption(string option, string description)
        {
            DisplayColoredText($" • {option,-12}: {description}", ConsoleColor.White);
        }

        public void DisplayWarning(string message)
        {
            DisplayColoredText($"⚠️ {message}", ConsoleColor.Red);
        }

        public void DisplaySuccess(string message)
        {
            DisplayColoredText($"✅ {message}", ConsoleColor.Green);
        }

        public void DisplayInfo(string message)
        {
            DisplayColoredText($"ℹ️ {message}", ConsoleColor.Blue);
        }

        public void DisplayProgressBar(int progress, int total, string label = "Progress")
        {
            int barWidth = 30;
            int progressPercent = (int)((double)progress / total * 100);
            int filledChars = (int)((double)progress / total * barWidth);
            int emptyChars = barWidth - filledChars;

            string bar = new string('█', filledChars) + new string('░', emptyChars);
            Console.Write($"\r{label}: [{bar}] {progressPercent}%");
        }

        public void DisplayVoiceGreetingText()
        {
            string[] voiceLines = {
                "🔊 [PLAYING VOICE GREETING]",
                "╔═══════════════════════════════════════════════════════════╗",
                "║ ║",
                "║ 'Hello! Welcome to the Cybersecurity Awareness Bot.' ║",
                "║ 'I'm here to help you stay safe online.' ║",
                "║ ║",
                "╚═══════════════════════════════════════════════════════════╝"
            };

            foreach (string line in voiceLines)
            {
                if (line.Contains("PLAYING"))
                {
                    DisplayColoredText(line, ConsoleColor.Magenta);
                }
                else if (line.Contains("Hello"))
                {
                    DisplayColoredText(line, ConsoleColor.Green);
                    Thread.Sleep(200);
                }
                else if (line.Contains("help"))
                {
                    DisplayColoredText(line, ConsoleColor.Green);
                    Thread.Sleep(200);
                }
                else
                {
                    DisplayColoredText(line, ConsoleColor.DarkGray);
                }
            }
            Thread.Sleep(500);
        }
    }
}
