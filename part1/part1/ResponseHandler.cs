using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    public class ResponseHandler
    {
        private Dictionary<string, string[]> _responsePatterns;
        private Random _random;

        public ResponseHandler()
        {
            _random = new Random();
            InitializeResponsePatterns();
        }

        private void InitializeResponsePatterns()
        {
            _responsePatterns = new Dictionary<string, string[]>
            {
                // Greeting responses
                { "how are you", new string[] {
                    "I'm doing great, thanks for asking! How are you today?",
                    "I'm functioning perfectly, always ready to help you stay secure online!",
                    "I'm excellent! Your cybersecurity is my top priority."
                }},
                
                // Purpose responses
                { "purpose", new string[] {
                    "My purpose is to educate South African citizens about cybersecurity and help you stay safe online.",
                    "I'm here to raise awareness about cyber threats and provide guidance on protecting yourself.",
                    "My goal is to make cybersecurity accessible and understandable for everyone."
                }},
                
                // What can I ask about
                { "what can i ask", new string[] {
                    "You can ask me about password safety, phishing scams, safe browsing, and general cybersecurity tips.",
                    "Feel free to ask about recognizing phishing emails, creating strong passwords, or staying safe while browsing.",
                    "I'm knowledgeable about password security, phishing prevention, and safe online practices."
                }},
                
                // Password safety
                { "password", new string[] {
                    "🔐 Password Safety Tip: Use strong passwords with at least 12 characters, mixing uppercase, lowercase, numbers, and special characters.",
                    "🔐 Remember: Never reuse passwords across different accounts. Consider using a password manager!",
                    "🔐 A strong password should be unique, complex, and changed regularly. Enable 2FA when possible!"
                }},
                
                // Phishing
                { "phish", new string[] {
                    "🎣 Phishing Warning: Never click on suspicious links or download attachments from unknown senders.",
                    "🎣 Always verify the sender's email address and look for spelling mistakes in urgent emails asking for personal info.",
                    "🎣 Legitimate companies never ask for your password or banking details via email. When in doubt, contact them directly!"
                }},
                
                // Safe browsing
                { "brows", new string[] {
                    "🌐 Safe Browsing Tip: Always check for 'https://' and the padlock icon in the address bar.",
                    "🌐 Avoid entering personal information on unsecured websites. Use a VPN for added privacy.",
                    "🌐 Keep your browser updated and consider using privacy-focused extensions like ad blockers."
                }},
                
                // Default responses
                { "default", new string[] {
                    "I didn't quite understand that. Could you rephrase?",
                    "I'm not sure I follow. Can you ask in a different way?",
                    "That's an interesting question! Could you clarify what you'd like to know about cybersecurity?"
                }},
                
                // Help
                { "help", new string[] {
                    "I can help you with password safety, phishing prevention, and safe browsing tips.",
                    "You can ask me: 'How are you?', 'What's your purpose?', 'What can I ask you about?', or specific questions about password, phishing, or browsing security."
                }},
                
                // Thank you
                { "thank", new string[] {
                    "You're welcome! Stay safe online! 😊",
                    "Happy to help! Remember, cybersecurity is everyone's responsibility.",
                    "My pleasure! Together we can make South Africa more cyber-aware!"
                }}
            };
        }

        public string GetResponse(string userInput, string userName)
        {
            string lowercaseInput = userInput.ToLower();
            string response = "";

            // Check for specific patterns
            if (lowercaseInput.Contains("how are you") || lowercaseInput.Contains("how's it going"))
            {
                response = GetRandomResponse("how are you");
            }
            else if (lowercaseInput.Contains("purpose") || lowercaseInput.Contains("what do you do") || lowercaseInput.Contains("mission"))
            {
                response = GetRandomResponse("purpose");
            }
            else if (lowercaseInput.Contains("what can i ask") || lowercaseInput.Contains("what can i ask you"))
            {
                response = GetRandomResponse("what can i ask");
            }
            else if (lowercaseInput.Contains("password") || lowercaseInput.Contains("passcode") || lowercaseInput.Contains("login"))
            {
                response = GetRandomResponse("password");
            }
            else if (lowercaseInput.Contains("phish") || lowercaseInput.Contains("scam") || lowercaseInput.Contains("fraud"))
            {
                response = GetRandomResponse("phish");
            }
            else if (lowercaseInput.Contains("brows") || lowercaseInput.Contains("internet") || lowercaseInput.Contains("website") || lowercaseInput.Contains("online"))
            {
                response = GetRandomResponse("brows");
            }
            else if (lowercaseInput.Contains("help") || lowercaseInput.Contains("support"))
            {
                response = GetRandomResponse("help");
            }
            else if (lowercaseInput.Contains("thank") || lowercaseInput.Contains("thanks") || lowercaseInput.Contains("appreciate"))
            {
                response = GetRandomResponse("thank");
            }
            else if (lowercaseInput.Contains("hello") || lowercaseInput.Contains("hi") || lowercaseInput.Contains("hey"))
            {
                response = $"Hello there, {userName}! How can I assist you with cybersecurity today?";
            }
            else
            {
                response = GetRandomResponse("default");
            }

            return response;
        }

        private string GetRandomResponse(string key)
        {
            if (_responsePatterns.ContainsKey(key))
            {
                string[] responses = _responsePatterns[key];
                return responses[_random.Next(responses.Length)];
            }
            return GetRandomResponse("default");
        }

        public void AddCustomResponse(string key, string[] responses)
        {
            if (_responsePatterns.ContainsKey(key))
            {
                _responsePatterns[key] = responses;
            }
            else
            {
                _responsePatterns.Add(key, responses);
            }
        }
    }
}
