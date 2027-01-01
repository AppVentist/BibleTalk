using System.Collections.ObjectModel;
using BibleTalk.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Input;

namespace BibleTalk.ViewModels;

public record TopicCatalogEntry(string Title, string Subtitle, string CoverImage, ICommand OpenCommand)
{
    public bool HasSubtitle => !string.IsNullOrWhiteSpace(Subtitle);
    public bool HasCover => !string.IsNullOrWhiteSpace(CoverImage);
}

public sealed class TopicCatalogGroup(string title, IEnumerable<TopicCatalogEntry> entries) : List<TopicCatalogEntry>(entries)
{
    public string Title { get; } = title;
    public bool HasTitle => Title.Length > 0;
}

public partial class TopicCatalogViewModel : ObservableObject, IQueryAttributable
{
    private readonly List<CatalogTopicViewModel> _all = [];
    public ObservableCollection<TopicCatalogGroup> Groups { get; } = [];
    [ObservableProperty] private string searchText = "";
    private string _category = "";

    public string Heading => !string.IsNullOrWhiteSpace(SearchText) ? "Suchergebnisse"
        : _category.Length > 0 ? _category : "Themen suchen";
    public string Introduction => !string.IsNullOrWhiteSpace(SearchText)
        ? _category.Length > 0 ? $"Ergebnisse für {_category}" : "Ergebnisse aus allen drei Themenbereichen"
        : _category switch
        {
            TopicCategory.Alltag => "Was beschäftigt mich gerade?",
            TopicCategory.Glaube => "Was möchte ich besser verstehen?",
            TopicCategory.Bibel => "Welchen Bibeltext möchte ich studieren?",
            _ => "Alltag, Glaube und Bibel"
        };

    partial void OnSearchTextChanged(string value) => RefreshResults();

    private void RefreshResults()
    {
        OnPropertyChanged(nameof(Heading));
        OnPropertyChanged(nameof(Introduction));
        Filter();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("SeriesList", out var value) || value is not Series[] series) return;
        query.TryGetValue("Category", out var category);
        _category = TopicCategory.Normalize(category as string) ?? "";
        _all.Clear();
        foreach (var entry in series)
            foreach (var topic in entry.Topics.Where(t => t.HasContent))
                _all.Add(new(entry, topic));
        if (string.IsNullOrEmpty(SearchText))
            RefreshResults();
        else
            SearchText = "";
    }

    private void Filter()
    {
        Groups.Clear();
        var topics = _all.Where(item => _category.Length == 0 || item.Category == _category);
        var search = Normalize(SearchText?.Trim() ?? "");
        if (search.Length > 0)
        {
            AddGroup("", topics.Where(item => Matches(item, search)).Select(ToEntry));
            return;
        }

        AddGroup("Einzelthemen", topics.Where(item => item.Series.Kind == SeriesKind.Conversation).Select(ToEntry));
        var seriesTopics = topics.Where(item => item.Series.Kind != SeriesKind.Conversation);
        if (_category.Length == 0)
        {
            AddGroup("Themen aus Reihen", seriesTopics.Select(ToEntry));
            return;
        }

        AddGroup("Reihen", seriesTopics.GroupBy(item => item.Series).Select(group =>
        {
            var selectedTopics = group.Select(item => item.Topic).ToArray();
            var entry = new SeriesItemViewModel(group.Key, selectedTopics);
            var topicLabel = selectedTopics.Length == 1 ? group.Key.TopicWord : group.Key.TopicListHeader;
            return new TopicCatalogEntry(entry.Title, $"{selectedTopics.Length} {topicLabel}",
                entry.CoverImage, entry.OpenCommand);
        }));
    }

    private void AddGroup(string title, IEnumerable<TopicCatalogEntry> entries)
    {
        var group = new TopicCatalogGroup(title, entries);
        if (group.Count > 0)
            Groups.Add(group);
    }

    private static TopicCatalogEntry ToEntry(CatalogTopicViewModel item) =>
        new(item.Title, item.Details, "", item.ReadCommand);

    private static bool Matches(CatalogTopicViewModel item, string search)
    {
        var topic = item.Topic;
        var terms = new[] { item.Title, item.Details, item.Category, item.Series.Title, topic.MemoryVerse }
            .Concat(topic.Questions.SelectMany(question => question.ValidPassages
                .Append(question.BibleReference).Append(question.Label)))
            .Concat(topic.Sections.SelectMany(section => section.ValidPassages));
        return terms.Any(term => term is not null &&
            Normalize(term).Contains(search, StringComparison.CurrentCultureIgnoreCase));
    }

    private static string Normalize(string value) => value.Replace('–', '-').Replace('—', '-');
}
