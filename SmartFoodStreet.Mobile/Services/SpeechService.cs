using Microsoft.Maui.Media;

namespace SmartFoodStreet.Mobile.Services;

public class SpeechService
{
    private bool _isSpeaking = false;

    public async Task SpeakAsync(string text)
    {
        if (_isSpeaking) return;

        try
        {
            _isSpeaking = true;
            await TextToSpeech.Default.SpeakAsync(text);
        }
        finally
        {
            _isSpeaking = false;
        }
    }
}