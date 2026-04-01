using System;

/// <summary>
/// Entry point for the Cybersecurity Awareness Chatbot Console Application.
/// Initializes the audio manager and plays the greeting audio on startup.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        // Initialize the AudioManager
        AudioManager audioManager = new AudioManager();

        // Display welcome message
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║   Cybersecurity Awareness Chatbot - Welcome                ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        // Play the greeting audio file
        Console.WriteLine("Playing greeting audio...");
        audioManager.PlayAudio("greeting.wav");

        Console.WriteLine("Greeting audio completed.");
        Console.WriteLine();

        // Display main menu
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("Main Menu:");
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();

        // Clean up resources
        audioManager.Dispose();

        Console.WriteLine("Thank you for using the Cybersecurity Awareness Chatbot. Goodbye!");
    }
}
