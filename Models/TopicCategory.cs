namespace BibleTalk.Models;

public static class TopicCategory
{
    public const string Alltag = "Alltag";
    public const string Glaube = "Glaube";
    public const string Bibel = "Bibel";

    // Ältere Downloads und Cache-Dateien können noch die bisherigen Namen enthalten.
    public static string? Normalize(string? category) => category?.Trim() switch
    {
        Alltag => Alltag,
        Glaube or "Glaubensfragen" => Glaube,
        Bibel or "Bibel entdecken" => Bibel,
        _ => null
    };
}
