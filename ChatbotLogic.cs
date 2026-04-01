using System;

/// <summary>
/// ChatbotLogic class handles the conversational logic and responses for the Cybersecurity Awareness Chatbot.
/// Processes user input and generates appropriate responses using the UIFormatter for display.
/// </summary>
public class ChatbotLogic
{
    private UIFormatter uiFormatter;
    private string userName;

    /// <summary>
    /// Initializes a new instance of the ChatbotLogic class.
    /// </summary>
    /// <param name="uiFormatter">The UIFormatter instance for displaying messages.</param>
    public ChatbotLogic(UIFormatter uiFormatter)
    {
        this.uiFormatter = uiFormatter;
        this.userName = string.Empty;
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
    }

    /// <summary>
    /// Processes user input and generates an appropriate bot response.
    /// Handles three specific questions with relevant cybersecurity awareness responses.
    /// </summary>
    /// <param name="userInput">The user's input message.</param>
    public void ProcessUserInput(string userInput)
    {
        // Normalize input for comparison (lowercase, trimmed)
        string normalizedInput = userInput.ToLower().Trim();

        // Check for specific questions and respond accordingly
        if (normalizedInput == "how are you?" || normalizedInput == "how are you")
        {
            RespondToHowAreYou();
        }
        else if (normalizedInput == "what's your purpose?" || normalizedInput == "whats your purpose?" || normalizedInput == "what is your purpose?")
        {
            RespondToPurpose();
        }
        else if (normalizedInput == "what can i ask you about?" || normalizedInput == "what can i ask you about" || normalizedInput == "what can you help me with?")
        {
            RespondToCapabilities();
        }
        else if (normalizedInput == "exit" || normalizedInput == "quit" || normalizedInput == "bye")
        {
            // Exit signal will be handled in Program.cs
            return;
        }
        else
        {
            RespondToUnknownQuestion(userInput);
        }
    }

    /// <summary>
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
        string response = "Great question! I can help you learn about: Password Security, Phishing Awareness, " +
                         "Data Protection, Multi-Factor Authentication, Social Engineering, Malware Prevention, " +
                         "Secure Browsing, and more! Try asking me about any of these topics, or simply type 'help' " +
                         "to see all available commands.";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 35);
    }

    /// <summary>
    /// Responds to questions that don't match predefined responses.
    /// </summary>
    /// <param name="userInput">The user's original input.</param>
    private void RespondToUnknownQuestion(string userInput)
    {
        string response = $"That's an interesting question, {userName}! I don't have a specific response for that yet. " +
                         "Try asking me: 'How are you?', 'What's your purpose?', or 'What can I ask you about?' " +
                         "For a full list of commands, type 'help'.";
        uiFormatter.DisplayBotMessageWithTypingEffect(response, 35);
    }

    /// <summary>
    /// Displays a help message with available commands.
    /// </summary>
    public void DisplayHelp()
    {
        Console.WriteLine();
        uiFormatter.DisplaySectionHeader("AVAILABLE COMMANDS");
        Console.WriteLine();
        Console.WriteLine("  • How are you?              - Ask the bot how it's doing");
        Console.WriteLine("  • What's your purpose?      - Learn about the bot's mission");
        Console.WriteLine("  • What can I ask you about? - See available topics");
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
