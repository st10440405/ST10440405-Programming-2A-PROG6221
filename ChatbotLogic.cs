using System;
using System.Collections.Generic;

/// <summary>
/// ChatbotLogic class handles the conversational logic and responses for the Cybersecurity Awareness Chatbot.
/// Processes user input and generates appropriate responses using the UIFormatter for display.
/// Handles cybersecurity topics with detailed, educational responses.
/// </summary>
public class ChatbotLogic
{
    private UIFormatter uiFormatter;
    private string userName;

    // Dictionary to store cybersecurity topic keywords and their corresponding response methods
    private Dictionary<string[], Action> topicResponses;

    /// <summary>
    /// Initializes a new instance of the ChatbotLogic class.
    /// </summary>
    /// <param name="uiFormatter">The UIFormatter instance for displaying messages.</param>
    public ChatbotLogic(UIFormatter uiFormatter)
    {
        this.uiFormatter = uiFormatter;
        this.userName = string.Empty;
        InitializeTopicResponses();
    }

    /// <summary>
    /// Initializes the dictionary mapping keywords to cybersecurity topic responses.
    /// </summary>
    private void InitializeTopicResponses()
    {
        topicResponses = new Dictionary<string[], Action>
        {
            { new[] { "password", "passwords", "password safety", "password security" }, RespondToPasswordSafety },
            { new[] { "phishing", "phishing attack", "phishing email", "phishing scam" }, RespondToPhishing },
            { new[] { "browsing", "safe browsing", "browse safely", "browser security" }, RespondToSafeBrowsing }
        };
    }

    /// <summary>
    /// Asks the user for their name using the typing effect and stores it.
    /// </summary>
    public void AskForUserName()
    {
        Console.WriteLine();
        uiFormatter.DisplayBotMessageWithTypingEffect("Before we begin, what's your name?", 40);
        Console.Write("[👤 YOU]: ");
        userName = Console.ReadLine() ?? "Friend";
        
        Console.WriteLine();
        uiFormatter.DisplayBotMessageWithTypingEffect($"Pleasure to meet you, {userName}! Let's keep your digital assets secure.", 35);
        Console.WriteLine();
    }

    /// <summary>
    /// Gets the stored user name.
    /// </summary>
    /// <returns>The user's name.</returns>
    public string GetUserName()
    {
        return userName;
    }    /// <summary>
    /// Processes user input and generates an appropriate bot response.
    /// Implements strict input validation and handles cybersecurity topics.
    /// Gracefully handles empty or unrecognized input.
    /// </summary>
    /// <param name="userInput">The user's input message.</param>
    public void ProcessUserInput(string userInput)
    {
        // Validate input: check for null, empty, or whitespace
        if (string.IsNullOrWhiteSpace(userInput))
        {
            RespondToInvalidInput();
            return;
        }

        // Normalize input for comparison (lowercase, trimmed)
        string normalizedInput = userInput.ToLower().Trim();

        // Remove extra spaces and special characters for more flexible matching
        string cleanedInput = System.Text.RegularExpressions.Regex.Replace(normalizedInput, @"\s+", " ");

        // Check for exit commands
        if (normalizedInput == "exit" || normalizedInput == "quit" || normalizedInput == "bye")
        {
            return; // Exit signal will be handled in Program.cs
        }

        // Check for specific greeting questions
        if (normalizedInput == "how are you?" || normalizedInput == "how are you")
        {
            RespondToHowAreYou();
            return;
        }

        if (normalizedInput == "what's your purpose?" || normalizedInput == "whats your purpose?" || normalizedInput == "what is your purpose?")
        {
            RespondToPurpose();
            return;
        }

        if (normalizedInput == "what can i ask you about?" || normalizedInput == "what can i ask you about" || normalizedInput == "what can you help me with?")
        {
            RespondToCapabilities();
            return;
        }

        // Check for cybersecurity topics
        if (CheckAndRespondToTopics(cleanedInput))
        {
            return;
        }

        // If no match found, respond with a helpful default message
        RespondToUnknownQuestion();
    }

    /// <summary>
    /// Checks if the user input matches any known cybersecurity topics.
    /// </summary>
    /// <param name="cleanedInput">The normalized and cleaned user input.</param>
    /// <returns>True if a topic match was found and response was provided; otherwise, false.</returns>
    private bool CheckAndRespondToTopics(string cleanedInput)
    {
        // Iterate through all topic keywords
        foreach (var topicEntry in topicResponses)
        {
            // Check if any keyword matches the user input
            foreach (var keyword in topicEntry.Key)
            {
                if (cleanedInput.Contains(keyword))
                {
                    // Invoke the corresponding response method
                    topicEntry.Value.Invoke();
                    return true;
                }
            }
        }

        return false;
    }    /// <summary>
    /// Responds to the "How are you?" question.
    /// </summary>
    private void RespondToHowAreYou()
    {
        string response = $"I'm functioning optimally and ready to help you learn about cybersecurity, {userName}! " +
                         "My systems are secure and fully operational. How can I assist you today?";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 35);
    }

    /// <summary>
    /// Responds to the "What's your purpose?" question.
    /// </summary>
    private void RespondToPurpose()
    {
        string response = "My purpose is to educate you about cybersecurity best practices and help you develop " +
                         "a security-first mindset. I'm here to make you aware of digital threats and teach you how to " +
                         "protect yourself, your organization, and your data from cyber attacks. Together, we can build " +
                         "a stronger defense against threats!";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 35);
    }

    /// <summary>
    /// Responds to the "What can I ask you about?" question.
    /// </summary>
    private void RespondToCapabilities()
    {
        string response = "Great question! I can help you learn about: Password Safety, Phishing Awareness, " +
                         "Safe Browsing, Data Protection, Multi-Factor Authentication, Social Engineering, Malware Prevention, " +
                         "and more! Try asking me about any of these topics, or simply type 'help' to see all available commands.";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 35);
    }

    /// <summary>
    /// Provides detailed educational response about password safety and best practices.
    /// </summary>
    private void RespondToPasswordSafety()
    {
        string response = "Excellent question! Password safety is crucial for protecting your accounts. Here are key best practices:\n\n" +
                         "✓ Use Strong Passwords: Combine uppercase, lowercase, numbers, and special characters (minimum 12 characters).\n" +
                         "✓ Never Reuse Passwords: Use unique passwords for each important account.\n" +
                         "✓ Use a Password Manager: Tools like Bitwarden, 1Password, or KeePass securely store complex passwords.\n" +
                         "✓ Enable Multi-Factor Authentication (MFA): Add an extra layer of security beyond just passwords.\n" +
                         "✓ Change Passwords Regularly: Update passwords every 3-6 months, especially for sensitive accounts.\n" +
                         "✓ Never Share Passwords: Don't share passwords via email, chat, or phone calls.\n" +
                         "✓ Beware of Shoulder Surfing: Cover your screen when entering passwords in public areas.\n\n" +
                         "Remember: A strong password is your first line of defense! 🔐";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 25);
    }

    /// <summary>
    /// Provides detailed educational response about phishing attacks and prevention.
    /// </summary>
    private void RespondToPhishing()
    {
        string response = "Phishing is a critical threat! It's when attackers trick you into revealing sensitive information. Here's what you need to know:\n\n" +
                         "🚨 Common Phishing Tactics:\n" +
                         "• Fake emails impersonating banks, PayPal, Amazon, or other trusted companies.\n" +
                         "• Urgent messages demanding immediate action (\"Your account will be closed!\").\n" +
                         "• Suspicious links leading to fake websites.\n" +
                         "• Attachments containing malware.\n\n" +
                         "🛡️ How to Protect Yourself:\n" +
                         "• NEVER click links in unsolicited emails - go directly to the official website instead.\n" +
                         "• Hover over links to see the actual URL before clicking.\n" +
                         "• Check email sender addresses carefully (attackers use look-alike addresses).\n" +
                         "• Look for spelling and grammar errors (often a red flag).\n" +
                         "• Legitimate companies never ask for passwords or personal info via email.\n" +
                         "• Use email filters and spam detection tools.\n" +
                         "• Report suspicious emails to your IT department or the company.\n\n" +
                         "Trust your instincts - when in doubt, ask IT support! 🔒";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 25);
    }

    /// <summary>
    /// Provides detailed educational response about safe browsing practices.
    /// </summary>
    private void RespondToSafeBrowsing()
    {
        string response = "Safe browsing is essential in today's digital world. Follow these best practices:\n\n" +
                         "🌐 Browser Security:\n" +
                         "• Keep your browser updated - security patches fix vulnerabilities.\n" +
                         "• Use reputable browsers (Chrome, Firefox, Edge, Safari).\n" +
                         "• Install security extensions (uBlock Origin, HTTPS Everywhere, NoScript).\n\n" +
                         "🔐 HTTPS and Certificates:\n" +
                         "• Only enter sensitive info on HTTPS websites (look for the lock icon).\n" +
                         "• Be suspicious of self-signed certificate warnings.\n" +
                         "• Check website certificates for legitimacy.\n\n" +
                         "⚠️ Avoid These Dangers:\n" +
                         "• Don't download files from untrusted sources.\n" +
                         "• Avoid clicking on ads or suspicious pop-ups.\n" +
                         "• Don't accept browser extension permissions you don't understand.\n" +
                         "• Disable JavaScript for untrusted websites.\n\n" +
                         "🛡️ Additional Safety:\n" +
                         "• Use a VPN on public Wi-Fi networks.\n" +
                         "• Clear cookies and cache regularly.\n" +
                         "• Review browser history and installed extensions periodically.\n" +
                         "• Use strong, unique passwords for accounts you access online.\n\n" +
                         "Browse smart, stay safe! 🔒";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 25);
    }

    /// <summary>
    /// Responds when user input is empty, null, or whitespace.
    /// </summary>
    private void RespondToInvalidInput()
    {
        string response = $"It seems like you didn't enter anything, {userName}. " +
                         "Please type a question or message. Try asking 'What can I ask you about?' or 'help' for a list of topics.";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 35);
    }

    /// <summary>
    /// Responds when user input doesn't match any known topics or questions.
    /// </summary>
    private void RespondToUnknownQuestion()
    {
        string response = $"I didn't quite understand that, {userName}. Could you rephrase? " +
                         "Try asking about: Password Safety, Phishing, Safe Browsing, or type 'help' to see all available topics.";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 35);
    }    /// <summary>
    /// Displays a help message with available commands and topics.
    /// </summary>
    public void DisplayHelp()
    {
        Console.WriteLine();
        uiFormatter.DisplaySectionHeader("AVAILABLE COMMANDS & TOPICS");
        Console.WriteLine();
        Console.WriteLine("  GENERAL QUESTIONS:");
        Console.WriteLine("  • How are you?              - Ask the bot how it's doing");
        Console.WriteLine("  • What's your purpose?      - Learn about the bot's mission");
        Console.WriteLine("  • What can I ask you about? - See available topics");
        Console.WriteLine();
        Console.WriteLine("  CYBERSECURITY TOPICS:");
        Console.WriteLine("  • Password Safety           - Learn about creating strong passwords");
        Console.WriteLine("  • Phishing                  - Understand phishing attacks and prevention");
        Console.WriteLine("  • Safe Browsing             - Best practices for secure web browsing");
        Console.WriteLine();
        Console.WriteLine("  SYSTEM COMMANDS:");
        Console.WriteLine("  • help                      - Display this help menu");
        Console.WriteLine("  • exit / quit / bye         - Exit the chatbot");
        Console.WriteLine();
        uiFormatter.DisplayDivider();
        Console.WriteLine();
    }

    /// <summary>
    /// Determines if the user wants to exit the chatbot.
    /// </summary>
    /// <param name="userInput">The user's input message.</param>
    /// <returns>True if the user wants to exit; otherwise, false.</returns>
    public bool ShouldExit(string userInput)
    {
        string normalizedInput = userInput.ToLower().Trim();
        return normalizedInput == "exit" || normalizedInput == "quit" || normalizedInput == "bye";
    }
}
