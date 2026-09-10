using System;
using System.Threading;

namespace CybersecurityChatbot
{
    public class Chatbot
    {
        private UIManager _uiManager;
        private ResponseHandler _responseHandler;
        private string _userName;
        private bool _isRunning;

        public Chatbot()
        {
            _uiManager = new UIManager();
            _responseHandler = new ResponseHandler();
            _isRunning = true;
        }

        public void Start()
        {
            // 1. Voice Greeting (Text-based)
            _uiManager.DisplayTextGreeting();

            // 2. Display ASCII Art
            _uiManager.DisplayAsciiArt();

            // 3. Text-based greeting and user interaction
            _userName = GetUserName();

            // 4. Main conversation loop
            RunConversation();
        }

        private string GetUserName()
        {
            string name = "";
            bool validInput = false;

            while (!validInput)
            {
                _uiManager.DisplaySectionHeader("WELCOME TO THE BOT");
                _uiManager.DisplayDivider();
                _uiManager.DisplayColoredText("Hello! I'm your Cybersecurity Awareness Assistant.", ConsoleColor.Green);
                _uiManager.DisplayColoredText("Before we begin, may I ask for your name?", ConsoleColor.Yellow);
                Console.Write("\nEnter your name: ");

                name = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    _uiManager.DisplayColoredText("I didn't catch that. Please tell me your name.", ConsoleColor.Red);
                    _uiManager.DisplayDivider();
                }
                else
                {
                    validInput = true;
                    _uiManager.DisplayDivider();
                    _uiManager.DisplayColoredText($"\nThank you, {name}! Let's get started with cybersecurity awareness!", ConsoleColor.Green);
                    _uiManager.DisplayDivider();
                }
            }

            return name;
        }

        private void RunConversation()
        {
            _uiManager.DisplaySectionHeader("LET'S TALK CYBERSECURITY");
            _uiManager.DisplayColoredText($"Welcome, {_userName}! You can ask me about:", ConsoleColor.Cyan);
            _uiManager.DisplayMenuOption("Password", "Learn about password safety");
            _uiManager.DisplayMenuOption("Phishing", "Understand phishing scams");
            _uiManager.DisplayMenuOption("Browsing", "Safe browsing practices");
            _uiManager.DisplayMenuOption("Help", "Get general assistance");
            _uiManager.DisplayDivider();

            while (_isRunning)
            {
                Console.Write($"\n{_userName}: ");
                string userInput = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    _uiManager.DisplayColoredText("I didn't quite understand that. Could you rephrase?", ConsoleColor.Red);
                    continue;
                }

                // Check for exit commands
                if (userInput.ToLower() == "exit" || userInput.ToLower() == "quit" || userInput.ToLower() == "bye")
                {
                    _uiManager.DisplayColoredText($"\nGoodbye, {_userName}! Stay safe online!", ConsoleColor.Green);
                    _uiManager.DisplayColoredText("Remember: Cybersecurity is everyone's responsibility! 🔐", ConsoleColor.Yellow);
                    _isRunning = false;
                    break;
                }

                // Process the user input
                string response = _responseHandler.GetResponse(userInput, _userName);

                // Display response with typing effect
                _uiManager.DisplayResponseWithTyping(response);
                _uiManager.DisplayDivider();
            }
        }
    }
}