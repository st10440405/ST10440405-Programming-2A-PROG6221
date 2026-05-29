using System;
using System.Media;
using System.IO;

public class AudioManager
{
    private readonly SoundPlayer soundPlayer;

    public AudioManager()
    {
        soundPlayer = new SoundPlayer();
    }

    public void PlayAudioAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: Audio file not found at '{filePath}'");
                return;
            }

            soundPlayer.SoundLocation = filePath;
            soundPlayer.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error playing audio: {ex.Message}");
        }
    }

    public void Dispose()
    {
        soundPlayer.Dispose();
    }
}
