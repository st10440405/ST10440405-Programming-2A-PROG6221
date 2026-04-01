using System;

/// <summary>
/// Entry point for the Cybersecurity Awareness Chatbot Console Application.
/// Initializes the audio manager, UI formatter, chatbot logic, and manages the main conversation loop.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        // Initialize the AudioManager, UIFormatter, and ChatbotLogic
        AudioManager audioManager = new AudioManager();
        UIFormatter uiFormatter = new UIFormatter();
        ChatbotLogic chatbotLogic = new ChatbotLogic(uiFormatter);

        // Play the greeting audio file on startup
        Console.WriteLine("Playing greeting audio...");
        audioManager.PlayAudio("greeting.wav");
        Console.WriteLine("Greeting audio completed.");
        Console.WriteLine();

        // Display the cybersecurity-themed ASCII art logo
        uiFormatter.DisplayLogo();

        // Display a welcome message with typing effect
        uiFormatter.DisplayBotMessageWithTypingEffect("Welcome to the Cybersecurity Awareness Chatbot!", 30);
        Console.WriteLine();

        // Display section header for main menu
        uiFormatter.DisplaySectionHeader("MAIN MENU");
        Console.WriteLine();

        // Display menu options
        uiFormatter.DisplayTip("This chatbot will help you learn about cybersecurity best practices.");
        Console.WriteLine();
        uiFormatter.DisplayDivider();
        Console.WriteLine();

        // Ask for user's name and greet them
        chatbotLogic.AskForUserName();

        // Display help menu
        chatbotLogic.DisplayHelp();

        // Main conversation loop
        bool isRunning = true;
        while (isRunning)
        {
            // Prompt user for input
            Console.Write("[👤 YOU]: ");
            string userInput = Console.ReadLine() ?? "";

            // Skip empty input
            if (string.IsNullOrWhiteSpace(userInput))
            {
                continue;
            }

            // Check if user wants to exit
            if (chatbotLogic.ShouldExit(userInput))
            {
                isRunning = false;
            }
            // Display help menu if requested
            else if (userInput.ToLower().Trim() == "help")
            {
                chatbotLogic.DisplayHelp();
            }
            // Process user input and get bot response
            else
            {
                Console.WriteLine();
                chatbotLogic.ProcessUserInput(userInput);
                Console.WriteLine();
            }
        }

        // Clean up resources
        audioManager.Dispose();

        // Display goodbye message
        Console.WriteLine();
        uiFormatter.DisplaySuccess($"Thank you for using the Cybersecurity Awareness Chatbot, {chatbotLogic.GetUserName()}!");
        Console.WriteLine("Stay secure! 🔒");
        Console.WriteLine();
    }
}
