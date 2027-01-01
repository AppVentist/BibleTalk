using BibleTalk.Models;
using BibleTalk.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BibleTalk.ViewModels
{
    // Empfängt das gewählte Heft über die Shell-Navigation
    public partial class SeriesViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private Series? series;
        private IReadOnlyList<Topic>? _shownTopics;

        public ObservableCollection<TopicItemViewModel> Topics { get; } = [];

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (!query.TryGetValue("Series", out var value) || value is not Series s)
                return;

            // Beim Zurücknavigieren ruft Shell erneut mit denselben Parametern auf, daher prüfen wir, ob die Serie bereits gesetzt ist
            var shownTopics = query.TryGetValue("Topics", out var selected) && selected is IReadOnlyList<Topic> topics
                ? topics
                : s.Topics;
            if (ReferenceEquals(Series, s) && ReferenceEquals(_shownTopics, shownTopics))
                return;

            Series = s;
            _shownTopics = shownTopics;
            Topics.Clear();
            var orderedTopics = s.Kind == SeriesKind.Quarterly
                ? shownTopics.OrderByDescending(topic => topic.Number)
                : shownTopics.OrderBy(topic => topic.Number);
            foreach (var topic in orderedTopics)
                Topics.Add(new TopicItemViewModel(topic, s));
        }
    }
}
