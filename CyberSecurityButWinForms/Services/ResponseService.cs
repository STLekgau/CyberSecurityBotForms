using System;
using System.Collections;

namespace CyberSecurityBotWinForms.Services
{
    public class ResponseService
    {
        private ArrayList _responseRules;
        private Random _random;

        public ResponseService()
        {
            _random = new Random();
            InitializeResponseRules();
        }

        private void InitializeResponseRules()
        {
            _responseRules = new ArrayList
            {
                new ResponseRule
                {
                    Keywords = new ArrayList { "how are you" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => $"I am a Bot, {userName}. I don't have feelings, thank you for asking. I am ready to help you with cybersecurity awareness."),
                        new Func<string, string>((string userName) => $"Doing great, {userName}! Always scanning for security threats and ready to help you."),
                        new Func<string, string>((string userName) => $"I'm functioning perfectly, {userName}. Thanks for checking in! How can I help you stay secure online today?"),
                        new Func<string, string>((string userName) => $"Running on all cylinders, {userName}! Ready to share cybersecurity knowledge with you.")
                    }
                },
                new ResponseRule
                {
                    Keywords = new ArrayList { "what's your purpose", "what is your purpose" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => "My purpose is to educate users about cybersecurity risks and help them stay safe when browsing online."),
                        new Func<string, string>((string userName) => "I'm here to be your cybersecurity guide! I help you recognize threats and protect your digital life."),
                        new Func<string, string>((string userName) => "My mission is to make cybersecurity accessible to everyone. Ask me anything about online safety!"),
                        new Func<string, string>((string userName) => "Think of me as your personal cybersecurity tutor. I'm here to answer questions and keep you safe online.")
                    }
                },
                new ResponseRule
                {
                    Keywords = new ArrayList { "what can i ask you about" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => "You can ask me about password safety, phishing, suspicious links, scams, safe browsing, and online protection."),
                        new Func<string, string>((string userName) => "Feel free to ask about passwords, phishing attempts, suspicious links, online scams, or how to browse safely!"),
                        new Func<string, string>((string userName) => "I specialize in: password security, phishing detection, link safety, scam identification, and safe browsing practices. What would you like to know?"),
                        new Func<string, string>((string userName) => "Ask me anything about cybersecurity! Topics include: password management, recognizing phishing, avoiding scams, and safe browsing habits.")
                    }
                },
                new ResponseRule
                {
                    Keywords = new ArrayList { "phishing" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => "Phishing is a scam where attackers pretend to be trusted organisations to steal your personal information. Do not click suspicious links or share passwords."),
                        new Func<string, string>((string userName) => "Phishing attacks trick you into revealing sensitive data. Always verify the sender's email address and never click unexpected links!"),
                        new Func<string, string>((string userName) => "Think of phishing as digital fishing - cybercriminals cast baited hooks (fake emails/links) hoping you'll bite. Stay vigilant!"),
                        new Func<string, string>((string userName) => "Phishing can happen via email, text, or phone calls. Look for red flags like urgent language, spelling errors, and suspicious URLs.")
                    }
                },
                new ResponseRule
                {
                    Keywords = new ArrayList { "password" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => "Use strong passwords with a mix of uppercase letters, lowercase letters, numbers, and special characters. Eliminate using your name and birth date for passwords and pins."),
                        new Func<string, string>((string userName) => "Create passwords that are long and unique. Consider using a passphrase like 'Purple-Dinosaur-Rainbow-2024!' instead of a single word."),
                        new Func<string, string>((string userName) => "Never reuse passwords across different sites! Use a password manager to generate and store complex passwords securely."),
                        new Func<string, string>((string userName) => "A good password should be at least 12 characters long and impossible to guess. Avoid dictionary words, personal info, and common patterns like '123456'.")
                    }
                },
                new ResponseRule
                {
                    Keywords = new ArrayList { "suspicious link", "link" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => "Before clicking a link, hover it to check the URL. If it looks strange, shortened, or not related to the sender, do not click it."),
                        new Func<string, string>((string userName) => "Fake links often have misspellings or unusual domains. When in doubt, type the website address manually into your browser."),
                        new Func<string, string>((string userName) => "Cybercriminals use link shorteners like bit.ly to hide malicious destinations. Use a link previewer or URL checker service before clicking."),
                        new Func<string, string>((string userName) => "If a link claims to be from your bank but has extra words or symbols, it's likely fake. Always verify through official channels.")
                    }
                },
                new ResponseRule
                {
                    Keywords = new ArrayList { "safe browsing", "browse safely", "browsing","browse" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => "To browse safely, only visit trusted websites, check for HTTPS, don't click on unknown pop-ups and keep your browser up-to-date."),
                        new Func<string, string>((string userName) => "Use browser security features like pop-up blockers and safe browsing modes. Consider adding ad-blockers and script blockers as extra protection."),
                        new Func<string, string>((string userName) => "Public WiFi is risky for browsing sensitive information. Use a VPN when possible and avoid logging into bank accounts on public networks."),
                        new Func<string, string>((string userName) => "Keep your browser extensions minimal - each one is a potential security risk. Regularly clear your cache and browsing history as well.")
                    }
                },
                new ResponseRule
                {
                    Keywords = new ArrayList { "scam" },
                    Responses = new ArrayList
                    {
                        new Func<string, string>((string userName) => "Online scams often create urgency or fear. Be cautious of messages asking for money, OTPs, passwords, or banking details. Scams also come in a form of stores on social media platforms do not purchase unless there is a strong real foundation of customers and the store."),
                        new Func<string, string>((string userName) => "Romance scams, investment scams, and tech support scams are common. Never send money or personal info to someone you haven't met in person."),
                        new Func<string, string>((string userName) => "If an offer seems too good to be true, it probably is! Lottery wins, free gifts, or miracle cures are almost always scams."),
                        new Func<string, string>((string userName) => "Scammers impersonate government agencies, utility companies, and family members in distress. Always verify through a second channel before taking action.")
                    }
                }
            };
        }

        public string GetResponse(string userInput, string userName)
        {
            string input = userInput.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(input))
                return "You entered nothing. Please type a question so I can help you.";

            if (input == "exit")
                return $"Goodbye, {userName}. Stay safe and alert online!";

            // Search through ArrayList for matching keywords
            foreach (ResponseRule rule in _responseRules)
            {
                foreach (string keyword in rule.Keywords)
                {
                    if (input.Contains(keyword))
                    {
                        return rule.GetRandomResponse(userName, _random);
                    }
                }
            }

            // Default response if no match found
            string[] defaultResponses = new string[]
            {
                "I didn't quite understand that. Could you rephrase? You can ask about phishing, safe browsing, or passwords.",
                "Hmm, I'm not sure I follow. Try asking about password safety, phishing, or online scams.",
                "I'm not programmed to answer that yet. Can you ask me something about cybersecurity instead?",
                "Let me understand better - are you asking about password security, phishing protection, or safe browsing?"
            };

            return defaultResponses[_random.Next(defaultResponses.Length)];
        }
    }

    //  class to store response rules with multiple responses
    public class ResponseRule
    {
        public ArrayList Keywords { get; set; } = new ArrayList();
        public ArrayList Responses { get; set; } = new ArrayList();

        public string GetRandomResponse(string userName, Random random)
        {
            if (Responses == null || Responses.Count == 0)
                return "I don't have a response for that.";

            int index = random.Next(Responses.Count);
            var responseFunc = (Func<string, string>)Responses[index];
            return responseFunc?.Invoke(userName) ?? "I don't have a response for that.";
        }
    }
}