using System;
using System.Threading;

/// <summary>
/// UIFormatter class handles all visual and console formatting for the Cybersecurity Awareness Chatbot.
/// Provides methods for ASCII art, typing effects, headers, dividers, and colored text output.
/// </summary>
public class UIFormatter
{
    // ANSI color codes for console text coloring
    private const string COLOR_RESET = "\u001b[0m";
    private const string COLOR_GREEN = "\u001b[32m";
    private const string COLOR_CYAN = "\u001b[36m";
    private const string COLOR_YELLOW = "\u001b[33m";
    private const string COLOR_RED = "\u001b[31m";

    /// <summary>
    /// Displays the cybersecurity-themed ASCII art logo for the application.
    /// Creates an impactful visual introduction when the bot launches.
    /// </summary>
    public void DisplayLogo()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(@"
    ╔═══════════════════════════════════════════════════════════════════╗
    ║                                                                   ║
    ║          ██████╗ ██╗   ██╗██████╗ ███████╗██████╗ ███████╗██╗    ║
    ║          ██╔════╝ ██║   ██║██╔══██╗██╔════╝██╔══██╗██╔════╝██║    ║
    ║          ██║  ███╗██║   ██║██████╔╝█████╗  ██████╔╝█████╗  ██║    ║
    ║          ██║   ██║██║   ██║██╔══██╗██╔══╝  ██╔══██╗██╔══╝  ██║    ║
    ║          ╚██████╔╝╚██████╔╝██████╔╝███████╗██║  ██║███████╗███████╗║
    ║           ╚═════╝  ╚═════╝ ╚═════╝ ╚══════╝╚═╝  ╚═╝╚══════╝╚══════╝║
    ║                                                                   ║
    ║        🔒 CYBERSECURITY AWARENESS CHATBOT 🔒                     ║
    ║                                                                   ║
    ║              Protecting Your Digital Assets                      ║
    ║                                                                   ║
    ╚═══════════════════════════════════════════════════════════════════╝
");
        Console.ResetColor();
        Console.WriteLine();
    }

    /// <summary>
    /// Displays text with a typing effect, simulating a real conversation.
    /// Characters appear one at a time with slight delays.
    /// </summary>
    /// <param name="text">The text to display with typing effect.</param>
    /// <param name="delayMilliseconds">Delay in milliseconds between each character (default: 50ms).</param>
    public void DisplayWithTypingEffect(string text, int delayMilliseconds = 50)
    {
        foreach (char character in text)
        {
            Console.Write(character);
            Thread.Sleep(delayMilliseconds);
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Displays a section header with decorative borders and cyan coloring.
    /// Used to introduce new topics or sections in the conversation.
    /// </summary>
    /// <param name="headerText">The header text to display.</param>
    public void DisplaySectionHeader(string headerText)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        
        // Center the text within the header
        int padding = (60 - headerText.Length) / 2;
        Console.Write("║");
        Console.Write(new string(' ', padding));
        Console.Write(headerText);
        Console.Write(new string(' ', 60 - padding - headerText.Length));
        Console.WriteLine("║");
        
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    /// <summary>
    /// Displays a decorative divider line to separate content sections.
    /// </summary>
    public void DisplayDivider()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.ResetColor();
    }

    /// <summary>
    /// Displays text as bot response with green coloring and a bot prefix.
    /// </summary>
    /// <param name="message">The bot's message to display.</param>
    public void DisplayBotMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("[🤖 BOT]: ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    /// <summary>
    /// Displays text as bot response with typing effect.
    /// </summary>
    /// <param name="message">The bot's message to display with typing effect.</param>
    /// <param name="delayMilliseconds">Delay in milliseconds between each character.</param>
    public void DisplayBotMessageWithTypingEffect(string message, int delayMilliseconds = 50)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("[🤖 BOT]: ");
        Console.ResetColor();
        DisplayWithTypingEffect(message, delayMilliseconds);
    }

    /// <summary>
    /// Displays text as user input with yellow coloring and a user prefix.
    /// </summary>
    /// <param name="message">The user's message to display.</param>
    public void DisplayUserMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("[👤 YOU]: ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    /// <summary>
    /// Displays an important warning or security alert message in red.
    /// </summary>
    /// <param name="message">The warning message to display.</param>
    public void DisplayWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"⚠️  WARNING: {message}");
        Console.ResetColor();
    }

    /// <summary>
    /// Displays a success message in green.
    /// </summary>
    /// <param name="message">The success message to display.</param>
    public void DisplaySuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ {message}");
        Console.ResetColor();
    }

    /// <summary>
    /// Displays a tip or information message in cyan.
    /// </summary>
    /// <param name="message">The information/tip message to display.</param>
    public void DisplayTip(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"💡 TIP: {message}");
        Console.ResetColor();
    }

    /// <summary>
    /// Creates a pause and waits for user input before continuing.
    /// </summary>
    /// <param name="message">Optional message to display before pausing (default: "Press any key to continue...").</param>
    public void PauseAndContinue(string message = "Press any key to continue...")
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine(message);
        Console.ResetColor();
        Console.ReadKey();
    }

    /// <summary>
    /// Clears the console screen.
    /// </summary>
    public void ClearScreen()
    {
        Console.Clear();
    }
}
