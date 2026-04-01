using System;

/// <summary>
/// Entry point for the Cybersecurity Awareness Chatbot Console Application.
/// Initializes the audio manager, UI formatter, and displays the greeting with audio and logo.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        // Initialize the AudioManager and UIFormatter
        AudioManager audioManager = new AudioManager();
        UIFormatter uiFormatter = new UIFormatter();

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

        // Pause and wait for user to continue
        uiFormatter.PauseAndContinue();

        // Clean up resources
        audioManager.Dispose();

        // Display goodbye message
        Console.WriteLine();
        uiFormatter.DisplaySuccess("Thank you for using the Cybersecurity Awareness Chatbot!");
        Console.WriteLine("Stay secure! 🔒");
    }
}
