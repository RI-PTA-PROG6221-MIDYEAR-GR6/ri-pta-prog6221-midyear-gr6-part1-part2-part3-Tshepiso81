using System;
using System.Threading;

namespace CybersecurityChatbot
{
    class Program
    {
        static void Main(string[] args)
        {
            // Configure console settings
            Console.Title = "Cybersecurity Awareness Bot";
            Console.WindowWidth = 100;
            Console.WindowHeight = 40;

            // Initialize the chatbot
            Chatbot chatbot = new Chatbot();

            // Start the chatbot
            chatbot.Start();

            // Wait for user input before closing
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
