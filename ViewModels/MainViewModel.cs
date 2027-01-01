using System.Collections.ObjectModel;
using BibleTalk.Models;
using BibleTalk.Services;
using BibleTalk.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace BibleTalk.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IContentService _content;
    private readonly List<Series> _all = [];
    private bool _loaded;
    private bool _isFetching;
    public MainViewModel(IContentService content) => _content = content;
    public ObservableCollection<SeriesItemViewModel> Quarterlies { get; } = [];
    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private bool isRefreshing;
    [ObservableProperty] private CatalogTopicViewModel? resume;
    [ObservableProperty] private string? errorMessage;
    public bool HasResume => Resume is not null;
    public bool HasNoResume => Resume is null;
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    partial void OnResumeChanged(CatalogTopicViewModel? value)
    {
        OnPropertyChanged(nameof(HasResume));
        OnPropertyChanged(nameof(HasNoResume));
    }
    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));
    [RelayCommand] private Task LoadAsync() => FetchAsync(false);
    [RelayCommand] private Task RefreshAsync() => FetchAsync(true);
    private async Task FetchAsync(bool force)
    {
        // The RefreshView sets IsRefreshing before invoking RefreshCommand.
        if (_isFetching) return;
        if (_loaded && !force) { UpdateResume(); return; }
        _isFetching = true;
        try
        {
            IsRefreshing = force;
            IsLoading = !force;
            ErrorMessage = null;
            var groups = await Task.WhenAll(
                _content.GetSeriesAsync("quarterlies/index.json", SeriesKind.Quarterly),
                _content.GetSeriesAsync("conversations/index.json", SeriesKind.Conversation),
                _content.GetSeriesAsync("discipleship/index.json", SeriesKind.Discipleship),
                _content.GetSeriesAsync("bible-series/index.json", SeriesKind.BibleSeries));
            _all.Clear(); _all.AddRange(groups.SelectMany(x => x).Where(x => x.Topics.Count > 0));
            Quarterlies.Clear();
            foreach (var series in _all.Where(x => x.Kind == SeriesKind.Quarterly).Take(4))
                Quarterlies.Add(new(series));
            _loaded = true; UpdateResume();
            if (Quarterlies.Count == 0 && !_all.Any(series =>
                    series.Kind == SeriesKind.Conversation && series.Topics.Any(topic => topic.HasContent)))
                ErrorMessage = "Inhalte konnten nicht geladen werden. Bitte erneut versuchen.";
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); ErrorMessage = "Inhalte konnten nicht geladen werden. Bitte erneut versuchen."; }
        finally
        {
            IsLoading = false;
            IsRefreshing = false;
            _isFetching = false;
        }
    }
    private void UpdateResume()
    {
        var last = ReadingHistory.Last;
        var series = _all.FirstOrDefault(x => x.Id == last.Id && x.Kind == last.Kind);
        var topic = series?.Topics.FirstOrDefault(x => x.Number == last.Number);
        Resume = series is not null && topic is not null ? new(series, topic) : null;
    }
    
    [RelayCommand]
    private Task OpenTopicCatalogAsync(string? category) => Shell.Current.GoToAsync(
        nameof(TopicCatalogPage),
        new ShellNavigationQueryParameters
        {
            ["Category"] = category ?? "",
            ["SeriesList"] = _all.Where(series => series.Kind is SeriesKind.BibleSeries or SeriesKind.Discipleship or SeriesKind.Conversation).ToArray()
        });
    [RelayCommand]
    private Task OpenArchiveAsync() => Shell.Current.GoToAsync(
        nameof(ArchivePage),
        new ShellNavigationQueryParameters
        {
            ["SeriesList"] = _all.Where(series => series.Kind == SeriesKind.Quarterly).ToArray()
        });
}
