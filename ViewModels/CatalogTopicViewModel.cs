using BibleTalk.Models;
using BibleTalk.Views;
using CommunityToolkit.Mvvm.Input;
namespace BibleTalk.ViewModels;

public partial class CatalogTopicViewModel
{
    public CatalogTopicViewModel(Series series, Topic topic) { Series = series; Topic = topic; }
    public Series Series { get; }
    public Topic Topic { get; }
    public string Title => Topic.Title;
    public string CoverImage => Series.CoverImage;
    public string Category => TopicCategory.Normalize(Topic.Category) ?? (Series.Kind switch
    {
        SeriesKind.Discipleship => TopicCategory.Glaube,
        SeriesKind.BibleSeries => TopicCategory.Bibel,
        SeriesKind.Quarterly => "Standardausgabe",
        _ => ""
    });
    public string Details => string.IsNullOrWhiteSpace(Topic.ConversationReference)
        ? $"{Series.Title} · {Series.TopicWord} {Topic.Number}"
        : $"{Topic.ConversationReference} · ca. {Topic.DurationMinutes} Min.";
    public string ResumeDetails => $"Zuletzt geöffnet · {Series.TopicWord} {Topic.Number}";
    public string Symbol => Category switch { TopicCategory.Alltag => "☀", TopicCategory.Glaube => "♡", _ => "◇" };
    [RelayCommand]
    private Task ReadAsync() => TopicItemViewModel.OpenContentAsync(Series, Topic);

    [RelayCommand]
    private Task OpenAsync() => Shell.Current.GoToAsync(nameof(TopicPage), new Dictionary<string, object> {
        ["Series"] = Series, ["Topic"] = Topic });
}
