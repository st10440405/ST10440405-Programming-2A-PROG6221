using System;
using System.Media;
using System.IO;

/// <summary>
/// AudioManager class handles all audio-related operations for the Cybersecurity Awareness Chatbot.
/// Uses System.Media.SoundPlayer to play .wav files.
/// </summary>
public class AudioManager
{
    private SoundPlayer soundPlayer;

    /// <summary>
    /// Initializes a new instance of the AudioManager class.
    /// </summary>
    public AudioManager()
    {
        soundPlayer = new SoundPlayer();
    }

    /// <summary>
    /// Plays a .wav audio file from the specified file path.
    /// </summary>
    /// <param name="filePath">The full or relative path to the .wav file to be played.</param>
    public void PlayAudio(string filePath)
    {
        try
        {
            // Check if the file exists before attempting to play it
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: Audio file not found at '{filePath}'");
                return;
            }

            // Load and play the audio file
            soundPlayer.SoundLocation = filePath;
            soundPlayer.PlaySync(); // PlaySync waits for the sound to finish before continuing
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error playing audio: {ex.Message}");
        }
    }

    /// <summary>
    /// Plays a .wav audio file asynchronously (non-blocking).
    /// </summary>
    /// <param name="filePath">The full or relative path to the .wav file to be played.</param>
    public void PlayAudioAsync(string filePath)
    {
        try
        {
            // Check if the file exists before attempting to play it
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: Audio file not found at '{filePath}'");
                return;
            }

            // Load and play the audio file asynchronously
            soundPlayer.SoundLocation = filePath;
            soundPlayer.Play(); // Play starts asynchronously
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error playing audio: {ex.Message}");
        }
    }

    /// <summary>
    /// Stops the currently playing audio.
    /// </summary>
    public void StopAudio()
    {
        try
        {
            soundPlayer.Stop();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error stopping audio: {ex.Message}");
        }
    }

    /// <summary>
    /// Disposes of the SoundPlayer resource.
    /// Should be called when the audio manager is no longer needed.
    /// </summary>
    public void Dispose()
    {
        soundPlayer?.Dispose();
    }
}
